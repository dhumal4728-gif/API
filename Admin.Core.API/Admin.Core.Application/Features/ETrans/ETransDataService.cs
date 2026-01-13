using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Admin.Core.Infrastructure.Constants.SqlConstants;

namespace Admin.Core.Application.Features.ETrans
{
    public class ETransDataService:IETransDataService
    {
        private readonly IDbConnectionString _dbConnectionString;

        public ETransDataService(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }
        public List <dynamic> GetLedgerList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.ETransReference.SP_GetLedgerForAdmin, commandType: CommandType.StoredProcedure).ToList();
            }
        }


        public List<dynamic> GetEtransLedgersList(bool includeInActive, string searchText)
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.ETransReference.SP_GetLedgerForAdmin, new
                {
                    incInActive = includeInActive,
                    searchText = searchText,

                }, commandType: CommandType.StoredProcedure).ToList();
            }
        }
        


        public List<dynamic> GetLedgerListForVendor()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.ETransReference.SP_GetLedgerForAdmin, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> GetLedgerListForBranch()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.ETransReference.SP_GetLedgerForAdmin, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic>GetLedgerById(int ledgerId)
        {
            using (var connection = _dbConnectionString.GetConnection())
            {
                return connection.Query<dynamic>(SqlConstants.ETransReference.SP_GetLedgerMaster, new { mode = "select",Id= ledgerId }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> GetCostCategoriesByLedgerId(int id)
        {
            using (var connection = _dbConnectionString.GetConnection())
            {
                return connection.Query<dynamic>(SqlConstants.ETransReference.SP_GetLedgerMaster, new { mode = "CostCategoriesByLedger", Id = id }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

    }
}
