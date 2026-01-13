using Admin.Core.Domain.Model.Transaction.TDSRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Transaction
{
    public class TDSPaymentRepository : ITDSPaymentRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public TDSPaymentRepository(IDbConnectionString dbConnectionString) => _dbConnectionString = dbConnectionString;

        public async Task<int> AddTDSPayment(TDSPaymentAggregate tdsPayment)
        {
            int TDSPaymentId = 0;
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("TDSPaymentDate", tdsPayment.TDSPaymentDate);
                    dynamicParams.Add("ModeOfDocument", tdsPayment.ModeOfDocument);
                    dynamicParams.Add("DocumentDate", tdsPayment.DocumentDate);

                    //dynamicParams.Add("TransactionType", tdsPayment.TransactionType);
                    dynamicParams.Add("TDSLedgerId", tdsPayment.TDSLedgerId);
                    dynamicParams.Add("VendorId", tdsPayment.VendorId);
                    dynamicParams.Add("VendorLedgerId", tdsPayment.VendorLedgerId);
                    dynamicParams.Add("TDSRemarks", tdsPayment.TDSRemarks);
                    dynamicParams.Add("BillBookingId", tdsPayment.BillBookingId);
                    dynamicParams.Add("BillBookingNo", tdsPayment.BillBookingNo);
                    dynamicParams.Add("BillBookingAmount", tdsPayment.BillBookingAmount);
                    dynamicParams.Add("TDSAmount", tdsPayment.TDSAmount);
                    dynamicParams.Add("BillPaymentAmount", tdsPayment.BillPaymentAmount);
                    dynamicParams.Add("FinancialYear", tdsPayment.FinancialYear);
                    dynamicParams.Add("LoginBranchId", tdsPayment.LoginBranchId);
                    dynamicParams.Add("StatusId", tdsPayment.StatusId);
                    dynamicParams.Add("CreatedBy", tdsPayment.CreatedBy);
                    dynamicParams.Add("RefTDSPaymentCode", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);
                    dynamicParams.Add("TDSPaymentId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddTDSPayment, dynamicParams, commandType: CommandType.StoredProcedure);
                    var BillPaymentNo = dynamicParams.Get<string>("RefTDSPaymentCode");
                    TDSPaymentId = dynamicParams.Get<int>("TDSPaymentId");

                    return TDSPaymentId;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }


    }
}
