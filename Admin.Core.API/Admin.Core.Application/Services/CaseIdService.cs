using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Transaction.CaseId;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Admin.Core.Infrastructure.Constants.SqlConstants;

namespace Admin.Core.Application.Services
{
    public class CaseIdService
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public CaseIdService(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }
        public async Task<CommandResult> GetCaseIdTypeList()
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var invoiceNo = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_CaseIdMaster,
                   new { mode = "caseIdType" }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(invoiceNo.ToList());
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
        public async Task<CommandResult> GetCaseIdStatusList()
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    // Query the stored procedure
                    var invoiceNoDetail = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_CaseIdMaster,
                        new
                        {
                            mode = "caseIdStatusType"

                        },
                        commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(invoiceNoDetail.ToList());
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

      

        

       

    }
}
