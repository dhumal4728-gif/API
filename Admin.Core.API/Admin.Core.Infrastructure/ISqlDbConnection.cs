using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure
{
    public interface ISqlDbConnection
    {
        SqlConnection GetConnection();
        SqlConnection GetExternalConnection();
    }
}
