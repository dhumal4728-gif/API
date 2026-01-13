using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System.Data;
using System.Threading.Tasks;

namespace Admin.Core.Application.Services
{
    public class TransactionErrorLogService
    {
        private readonly IDbConnectionString _dbConnectionString;

        public TransactionErrorLogService(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        /// <summary>
        /// Function used to save transaction error log details
        /// </summary>
        /// <param name="transactionId"></param>
        /// <param name="transactionType"></param>
        /// <param name="errorLog"></param>
        /// <returns></returns>
        public async Task SaveTransationLogDetails(TransactionErrorLog model)
        {
            using (var connection = _dbConnectionString.GetConnection())
            {
                var dynamicParams = new DynamicParameters();
                dynamicParams.Add("TransactionId", model.TransactionId);
                dynamicParams.Add("TransactionType", model.TransactionType);
                dynamicParams.Add("ErrorDetails", model.ErrorLog);
                dynamicParams.Add("RequestObject", model.RequestObject);
                dynamicParams.Add("ResponseObject", model.ResponseObject);
                dynamicParams.Add("mode", model.TransactionType);
                dynamicParams.Add("ResponseType", model.ResponseType);
                dynamicParams.Add("OperationType", EnumHelper.GetEnumDescription(model.OperationType));
                await connection.ExecuteAsync(SqlConstants.Transaction.SP_SaveTransactionLogDetails, dynamicParams, commandType: CommandType.StoredProcedure);
            }
        }
    }

    public class TransactionErrorLog
    {
        public int TransactionId { get; set; }
        public string TransactionType { get; set; }        
        public string RequestObject { get; set; }
        public string ResponseObject { get; set; }
        public string ErrorLog { get; set; }
        public SqlMode OperationType { get; set; }
        public string ResponseType { get; set; }
    }
}
