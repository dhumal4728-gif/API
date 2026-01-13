using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Admin.Core.Infrastructure;

namespace Admin.Core.Infrastructure
{
    public class SqlServerDataAccess : ISqlServerDataAccess
    {
        private readonly ISqlDbConnection _sqlDbConnection;
        // private readonly ILoggerWrapper logger;
        public SqlServerDataAccess(ISqlDbConnection sqlDbConnection)
        // ILoggerWrapper logger)
        {
            _sqlDbConnection = sqlDbConnection;
            //this.logger = logger;
        }
        public SqlConnection GetSqlConnection()
        {
            return _sqlDbConnection.GetConnection();
        }

        public SqlConnection GetSqlExternalConnection()
        {
            return _sqlDbConnection.GetExternalConnection();
        }

        public async Task<dynamic> QueryAsync(string commandText, object parameteres, CommandType commandType)
        {
            using var connection = _sqlDbConnection.GetConnection();
            using var externalConnection = _sqlDbConnection.GetExternalConnection();
            return await connection.QueryAsync<dynamic>(commandText, parameteres, commandType: commandType);
        }

      
    }
}
