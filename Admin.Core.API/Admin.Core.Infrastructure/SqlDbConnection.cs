using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure
{
    public class SqlDbConnection : ISqlDbConnection
    {
        private readonly string connectionString;
        private readonly string externalConnectionString;
        public SqlDbConnection(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("Admin.Core.ConnectionString");
            externalConnectionString = configuration.GetConnectionString("ETransMasterLive");
        }
        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public SqlConnection GetExternalConnection()
        {
            return new SqlConnection(externalConnectionString);
        }

     
    }
}
