using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Admin.Core.Application.Services
{
    public class DashboardService
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public DashboardService(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<List<dynamic>> GetPendingApprovalList(int approvalOfficerId, string financialYear)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.Dashboard.SP_GetDataForAdminDashboard, new
                    {
                        approvalOfficerId,
                        financialYear,
                        mode = "dashboardPendingApprovalList"
                    }, commandType: CommandType.StoredProcedure);
                    return result?.ToList();
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
            }
            return null;
        }

        public async Task<List<dynamic>> GetPendingDispatchList(int adminId, string financialYear)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.Dashboard.SP_GetDataForAdminDashboard, new
                    {
                        adminId,
                        financialYear,
                        mode = "dashboardPendingDispatchList"
                    }, commandType: CommandType.StoredProcedure);
                    return result?.ToList();
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
            }
            return null;
        }
    }
}
