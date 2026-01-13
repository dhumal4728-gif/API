using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using static Dapper.SqlMapper;
using Dapper;

namespace Admin.Core.Infrastructure
{
    public interface ISqlServerDataAccess
    {
     //   Task<dynamic> QueryAsync(CommandDefinition commandDefinition);
        Task<dynamic> QueryAsync(string commandText, object parameteres, CommandType commandType);
        SqlConnection GetSqlConnection();
        SqlConnection GetSqlExternalConnection();

    }
}
