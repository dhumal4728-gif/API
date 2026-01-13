using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Text;

namespace Admin.Core.Infrastructure.Connection
{
    public class DbConnectionString : IDbConnectionString
    {
        private string dbConnectionString;
        //private string Excel03Connection { get; set; }
        //private string Excel07Connection { get; set; }
        private string ExcelPath { get; set; }
        private string HRExcelUploadPath { get; set; }

        private string ConnectionString { get; set; }
        private string ExternalConnectionString { get; set; }

        private string AdminConnectionName { get; set; }
        private string Excel03Connection { get; set; }
        private string Excel07Connection { get; set; }

        public DbConnectionString(string connectionName, string excel03Connection, string excel07Connection, string excelPath, string hrExcelUploadPath)
        {
            AdminConnectionName = connectionName ?? throw new ArgumentNullException($"{connectionName}", $"Argument {connectionName} is null");
            Excel03Connection = excel03Connection ?? throw new ArgumentNullException($"{excel03Connection}", "Argument excel03Connection is null");
            Excel07Connection = excel07Connection ?? throw new ArgumentNullException($"{excel07Connection}", "Argument excel07Connection is null");
            ExcelPath = excelPath;
            HRExcelUploadPath = hrExcelUploadPath;
        }

        //aman
        //public SqlConnection GetAdminConnection()
        //{
        //    return new SqlConnection(ConfigurationManager.[AdminConnectionName].ConnectionString);
        //}

        public string ExcelUploadPath
        {
            get
            {
                return ExcelPath;
            }
        }

        public string HRExcelUploadFolderPath
        {
            get
            {
                return HRExcelUploadPath;
            }
        }
        public DbConnectionString(IConfiguration configuration)
        {
            ConnectionString = configuration.GetConnectionString("Admin.Core.ConnectionString");
            ExternalConnectionString = configuration.GetConnectionString("ETransMasterLive");
            //Excel03Connection = configuration.GetConnectionString("Admin.Core.Excel03ConString");
            //Excel07Connection = configuration.GetConnectionString("Admin.Core.Excel07ConString");
            ExcelPath = configuration["ApplicationVariables:UploadFolderPath"];
            HRExcelUploadPath = configuration["ApplicationVariables:HRExcelUploadFolderPath"];
        }
        public SqlConnection GetAdminConnection()
        {
            //Use for ref only
            return new SqlConnection();

            //Correct Code
            //     public SqlConnection GetAdminConnection()
            //{
            //    return new SqlConnection(ConfigurationManager.ConnectionStrings[AdminConnectionName].ConnectionString);
            //}
        }

        public DbConnectionString(string dbConnectionString)
        {
            this.dbConnectionString = dbConnectionString;
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public SqlConnection GetExternalConnection()
        {
            return new SqlConnection(ExternalConnectionString);
        }

        //public OleDbConnection Excel2003Connection()
        //{
        //    throw new NotImplementedException();
        //}

        //public OleDbConnection Excel2007Connection()
        //{
        //    throw new NotImplementedException();
        //}


    }
}
