using A246FProject.BAL;
using A246FProject.BAL.SerinReports;
using A246FProject.Models;
using A246FProject.Models.SerinReports;
using A246FProject.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Infrastructure;
using System.Data;

namespace A246FProject.Controllers.SerinReports
{
    public class SerinDestructiveReportController : Controller
    {
        private const string ViewPath = "~/Views/SerinReports/SerinDestructiveReport.cshtml";

        private readonly SerinDestructiveReportBAL _bal;
        private readonly MasterBAL _master;
        private readonly SerinDestructivePdfService _pdf;
        private readonly SerinDestructiveExcelService _excel;

        static SerinDestructiveReportController()
        {
            // Safe to set again if it is already set elsewhere
            QuestPDF.Settings.License = LicenseType.Community;
        }

        // IWebHostEnvironment is injected by ASP.NET Core automatically
        public SerinDestructiveReportController(IWebHostEnvironment env)
        {
            _bal = new SerinDestructiveReportBAL();
            _master = new MasterBAL();
            _pdf = new SerinDestructivePdfService(env.WebRootPath);
            _excel = new SerinDestructiveExcelService();
        }


        [HttpGet]
        public IActionResult Index()
        {
            SerinDestructiveReportViewModel model = new();

            model.dtReports = new DataTable();

            model.Lines = _master.GetLine();
            model.Shifts = _master.GetShift();
            model.Projects = _master.GetProject();
            model.Machines = _master.GetA246FMachines();

            model.ModelNos = new List<ModelNo>();
            model.PartNos = new List<PartNo>();

            // Export dropdown options
            model.ExportTypes = new List<string>
            {
                "PDF",
                "Excel"
            };

            // Default export format
            model.ExportType = "PDF";

            return View(ViewPath, model);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(
            SerinDestructiveReportViewModel model,
            string command)
        {
            model.Lines = _master.GetLine();
            model.Shifts = _master.GetShift();
            model.Projects = _master.GetProject();
            model.Machines = _master.GetA246FMachines();

            model.ModelNos = model.ProjectId > 0
                ? _master.GetModelNoByProject(model.ProjectId)
                : new List<ModelNo>();

            model.PartNos = model.ModelId > 0
                ? _master.GetPartNoByModel(model.ModelId)
                : new List<PartNo>();

            // Export dropdown options
            model.ExportTypes = new List<string>
            {
                "PDF",
                "Excel"
            };

            // Preserve selected format
            if (string.IsNullOrWhiteSpace(model.ExportType))
            {
                model.ExportType = "PDF";
            }

            // Search and Export use the same SQL query
            if (command == "Search" || command == "Export")
            {
                // Date picker sends MM/dd/yyyy
                string date = model.FromDate;

                if (string.IsNullOrWhiteSpace(date))
                {
                    model.dtReports = new DataTable();
                }
                else
                {
                    model.dtReports = _bal.GetDestructiveReport(
                        date,
                        model.LineId,
                        model.ShiftId,
                        model.ProjectId,
                        model.MachineId
                    );
                }

                HttpContext.Session.SetString("SearchDone", "true");

                if (command == "Export")
                {
                    if (model.dtReports == null ||
                        model.dtReports.Rows.Count == 0)
                    {
                        TempData["Error"] = "No data found to export.";

                        return View(ViewPath, model);
                    }

                    string exportType =
                        model.ExportType?.Trim().ToUpperInvariant() ?? "PDF";

                    if (exportType == "EXCEL")
                    {
                        byte[] excelBytes = _excel.GenerateReport(
                            model.dtReports
                        );

                        string excelFileName =
                            $"Serin_Destructive_Report_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                        return File(
                            excelBytes,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            excelFileName
                        );
                    }

                    if (exportType == "PDF")
                    {
                        string line = model.Lines?
                            .FirstOrDefault(x => x.LineId == model.LineId)?.LineName ?? "";

                        string shift = model.Shifts?
                            .FirstOrDefault(x => x.ShiftId == model.ShiftId)?.ShiftName ?? "";

                        string project = model.Projects?
                            .FirstOrDefault(x => x.ProjectId == model.ProjectId)?.ProjectName ?? "";

                        string machine = model.Machines?
                            .FirstOrDefault(x => x.MachineId == model.MachineId)?.Machine ?? "";

                        byte[] pdfBytes = _pdf.GenerateReport(
                            model.dtReports,
                            line,
                            shift,
                            date,
                            project,
                            machine
                        );

                        string pdfFileName =
                            $"Serin_Destructive_Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                        return File(
                            pdfBytes,
                            "application/pdf",
                            pdfFileName
                        );
                    }

                    TempData["Error"] =
                        "Please select a valid export format.";

                    return View(ViewPath, model);
                }
            }

            return View(ViewPath, model);
        }

    }
}