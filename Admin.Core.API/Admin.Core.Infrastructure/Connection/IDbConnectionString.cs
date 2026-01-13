using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Text;

namespace Admin.Core.Infrastructure.Connection
{
    public interface IDbConnectionString
    {
        SqlConnection GetConnection();
        SqlConnection GetExternalConnection();
        //OleDbConnection Excel2003Connection();
        //OleDbConnection Excel2007Connection();
        string ExcelUploadPath { get; }
        string HRExcelUploadFolderPath { get; }
        SqlConnection GetAdminConnection();
    }
}
