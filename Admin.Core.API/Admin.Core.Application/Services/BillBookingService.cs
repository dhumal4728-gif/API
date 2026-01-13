using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Transaction.BillBooking;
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
    public class BillBookingService
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public BillBookingService(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }
        public async Task<CommandResult> GetBillBookingInvoiceNo(string financialYear)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var invoiceNo = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_BillBookingMaster,
                   new { mode = "getBillBookingInvoiceNo", FinancialYear = financialYear }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(invoiceNo.ToList());
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
        public async Task<CommandResult> GetBillBookingInvoiceNoDetails(string invoiceNo, string materialReceivedNumber)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    // Query the stored procedure
                    var invoiceNoDetail = await connection.QueryAsync<string>(SqlConstants.Transaction.SP_BillBookingMaster,
                        new
                        {
                            mode = "getBillBookingInvoiceNoDetail",
                            InvoiceNo = invoiceNo,
                            MaterialReceivedNumber = materialReceivedNumber
                        },
                        commandType: CommandType.StoredProcedure);

                    // Assuming the stored procedure returns a JSON result, parse it into a dynamic object or a defined model
                    // var jsonResult = invoiceNoDetail.FirstOrDefault();
                   
                    if (invoiceNoDetail.Count()>0)
                    {
                        StringBuilder sb = new StringBuilder();
                        foreach (var str in invoiceNoDetail)
                        {
                            sb.Append(str);
                        }
                        var parsedResult = JsonConvert.DeserializeObject<dynamic>(sb.ToString());
                        return CommandResult.SuccessWithOutput(parsedResult);
                    }

                    return CommandResult.Fail("No data returned");
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        /* public async Task<CommandResult> GetBillBookingInvoiceNoDetails(string invoiceNo, string materialReceivedNumber)
         {
             try
             {
                 using (var connection = _dbConnectionString.GetConnection())
                 {
                     var invoiceNoDetail = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_BillBookingMaster,
                     new { mode = "getBillBookingInvoiceNoDetail", InvoiceNo = invoiceNo, MaterialReceivedNumber = materialReceivedNumber }, commandType: CommandType.StoredProcedure);
                     return CommandResult.SuccessWithOutput(invoiceNoDetail.ToList());
                 }
             }
             catch (Exception ex)
             {
                 _log.LogException(ex);
                 return CommandResult.Fail(ex.Message);
             }
         }*/

        public async Task<CommandResult> GetBillBookingVendor()
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var vendorDetail = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_BillBookingMaster,
                    new { mode = "getBillBookingVendor" }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(vendorDetail.ToList());
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> GetBillBookingViewList(int loginBranchId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var viewList = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_BillBookingMaster,
                    new { mode = "getBillBookingViewList", LoginBranchId = loginBranchId }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(viewList.ToList());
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
