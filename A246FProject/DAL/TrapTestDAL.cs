using A246FProject.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace A246FProject.DAL
{
    public class TrapTestDAL
    {
        private readonly DbClass _db;

        public TrapTestDAL()
        {
            _db = DbClass.GetInstance();
        }

        public DataTable GetTrapTestData(
            int lineId,
            int projectId)
        {
            SqlParameter[] parms =
            {
                new SqlParameter("@LineId", lineId),
                new SqlParameter("@ProjectId", projectId)
            };

            return _db.ExecuteProcedureWithParameterForDataTable(
                "ipqc.A246FGetFormByTrapTest",
                parms);
        }


        public int InsertBulkTrapTest(
            DataTable dtChecklist,
            int lineId,
            int projectId,
            string leader,
            string checkedBy,
            string approvedBy,
            int modelId,
            int partId,
            string createdBy)
        {
            if (dtChecklist == null || dtChecklist.Rows.Count == 0)
            {
                return 0;
            }

            SqlParameter checklistParameter =
                new SqlParameter("@Checklist", SqlDbType.Structured)
                {
                    TypeName = "ipqc.A246FTrapTestCheckList",
                    Value = dtChecklist
                };

            SqlParameter insertedRowsParameter =
                new SqlParameter("@InsertedRows", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };

            SqlParameter[] parms =
            {
        checklistParameter,

        new SqlParameter("@CreatedBy",
            SqlDbType.NVarChar, 20)
        {
            Value = string.IsNullOrWhiteSpace(createdBy)
                ? "Admin"
                : createdBy
        },

        new SqlParameter("@LineId", SqlDbType.Int)
        {
            Value = lineId
        },

        new SqlParameter("@ProjectId", SqlDbType.Int)
        {
            Value = projectId
        },

        new SqlParameter("@ProdLineLeader",
            SqlDbType.NVarChar, 50)
        {
            Value = string.IsNullOrWhiteSpace(leader)
                ? ""
                : leader
        },

        new SqlParameter("@CheckedBy",
            SqlDbType.NVarChar, 50)
        {
            Value = string.IsNullOrWhiteSpace(checkedBy)
                ? ""
                : checkedBy
        },

        new SqlParameter("@ApprovedBy",
            SqlDbType.NVarChar, 50)
        {
            Value = string.IsNullOrWhiteSpace(approvedBy)
                ? ""
                : approvedBy
        },

        new SqlParameter("@ModelId", SqlDbType.Int)
        {
            Value = modelId
        },

        new SqlParameter("@PartId", SqlDbType.Int)
        {
            Value = partId
        },

        insertedRowsParameter
    };

            // Execute stored procedure
            _db.ExecuteNonQueryWithParameter(
                "ipqc.A246FInsertBulkTrapTest",
                parms);

            // Return actual inserted rows from SQL Server
            return insertedRowsParameter.Value == DBNull.Value
                ? 0
                : Convert.ToInt32(insertedRowsParameter.Value);
        }

    }
}