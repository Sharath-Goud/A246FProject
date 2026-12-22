
using ClosedXML.Excel;
using System.Data;

namespace A246FProject.Services
{
    public class SerinDestructiveExcelService
    {
        public byte[] GenerateReport(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                throw new InvalidOperationException(
                    "No data available to export.");
            }

            using var workbook = new XLWorkbook();

            var worksheet = workbook.Worksheets.Add(
                "Serin Destructive Report");

            // Exclude internal color column
            var columns = dt.Columns.Cast<DataColumn>()
                .Where(c => !string.Equals(
                    c.ColumnName,
                    "color",
                    StringComparison.OrdinalIgnoreCase))
                .ToList();

            // HEADER ROW - Excel Row 1
            int headerRow = 1;

            for (int col = 0; col < columns.Count; col++)
            {
                var cell = worksheet.Cell(headerRow, col + 1);

                cell.Value = columns[col].ColumnName;

                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;

                cell.Style.Fill.BackgroundColor =
                    XLColor.FromHtml("#203F70");

                cell.Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center;

                cell.Style.Alignment.Vertical =
                    XLAlignmentVerticalValues.Center;

                cell.Style.Border.OutsideBorder =
                    XLBorderStyleValues.Thin;
            }

            worksheet.Row(headerRow).Height = 25;

            // DATA ROWS - Starting from Excel Row 2
            for (int row = 0; row < dt.Rows.Count; row++)
            {
                for (int col = 0; col < columns.Count; col++)
                {
                    var value = dt.Rows[row][columns[col]];

                    var cell = worksheet.Cell(
                        row + headerRow + 1,
                        col + 1);

                    cell.Value = value == DBNull.Value
                        ? string.Empty
                        : Convert.ToString(value) ?? "";

                    cell.Style.Border.OutsideBorder =
                        XLBorderStyleValues.Thin;

                    // Alternate row background
                    if (row % 2 == 0)
                    {
                        cell.Style.Fill.BackgroundColor =
                            XLColor.FromHtml("#EDEDF5");
                    }

                    // Apply existing SQL color information
                    if (dt.Columns.Contains("color") &&
                        (columns[col].ColumnName == "DataValue" ||
                         columns[col].ColumnName == "RootCause"))
                    {
                        string color = Convert.ToString(
                            dt.Rows[row]["color"]) ?? "";

                        if (color.Equals(
                            "red",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            cell.Style.Font.FontColor = XLColor.Red;
                        }
                        else if (color.Equals(
                            "green",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            cell.Style.Font.FontColor = XLColor.Green;
                        }
                        else if (color.Equals(
                            "orange",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            cell.Style.Font.FontColor = XLColor.Orange;
                        }
                        else if (color.Equals(
                            "blue",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            cell.Style.Font.FontColor = XLColor.Blue;
                        }
                    }
                }
            }

            // Excel formatting
            worksheet.Columns().AdjustToContents();

            // Keep column widths reasonable for long text
            foreach (var column in worksheet.ColumnsUsed())
            {
                if (column.Width > 40)
                {
                    column.Width = 40;
                }
            }

            // Freeze header row
            worksheet.SheetView.FreezeRows(1);

            // Generate workbook
            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            return stream.ToArray();
        }
    }
}
