using Admin.Core.Domain.Model.Admin.ImportRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Admin
{
    public class DataImportRepository : IDataImportRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public DataImportRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        //[Obsolete("This is the older version of import API using OLE Db Connection which is not used anymore")]
        //public async Task ImportData(ImportAggregate import)
        //{
        //    try
        //    {
        //        string conString = string.Empty;
        //        string excelPath = $"{_dbConnectionString.ExcelUploadPath}{import.FileName}";
        //        string extension = Path.GetExtension(excelPath);
        //        switch (extension)
        //        {
        //            case ".xls": //Excel 97-03
        //                conString = _dbConnectionString.Excel2003Connection().ConnectionString;
        //                break;
        //            case ".xlsx": //Excel 07 or higher
        //                conString = _dbConnectionString.Excel2007Connection().ConnectionString;
        //                break;

        //        }
        //        conString = string.Format(conString, excelPath);
        //        using (OleDbConnection excelConnection = new OleDbConnection(conString))
        //        {
        //            //Checking if connection state is already open and closing the connection if true
        //            if (excelConnection.State == ConnectionState.Open)
        //            {
        //                excelConnection.Close();
        //            }

        //            await excelConnection.OpenAsync();
        //            string excelSheetName = excelConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();

        //            DataTable dtExcelData = CreateDataTableColumnsFromExcel(import.ImportColumns);

        //            using (OleDbDataAdapter oda = new OleDbDataAdapter($"{ SqlConstants.GetConsumtionTableSql() } [{ excelSheetName }]", excelConnection))
        //            {
        //                oda.Fill(dtExcelData);
        //            }

        //            excelConnection.Close();
        //            excelConnection.Dispose();

        //            using (var con = _dbConnectionString.GetConnection())
        //            {
        //                using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
        //                {
        //                    //Setting the database table name
        //                    sqlBulkCopy.DestinationTableName = import.BulkImportTableName;
        //                    //Increasing the timeout inorder to prevent timeout
        //                    sqlBulkCopy.BulkCopyTimeout = import.BulkImportTimeOut;

        //                    //Mapping the excel columns with that of the database table
        //                    foreach (var column in import.ImportColumns)
        //                    {
        //                        sqlBulkCopy.ColumnMappings.Add(column.Key, column.Key);
        //                    }
        //                    con.Open();
        //                    await sqlBulkCopy.WriteToServerAsync(dtExcelData);
        //                    con.Close();
        //                    con.Dispose();
        //                    await CleanDataForImport();
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        public async Task ImportDataV2(ImportAggregate import, string type)
        {
            string excelPath = type == "GC" ? $"{_dbConnectionString.HRExcelUploadFolderPath}{import.FileName}" : $"{_dbConnectionString.ExcelUploadPath}{import.FileName}";

            var excelFileStream = File.OpenRead(excelPath);

            //USING EXCELDATAREADER
            IExcelDataReader reader = ExcelReaderFactory.CreateOpenXmlReader(excelFileStream);

            try
            {
                DataTable dtExcelData = CreateDataTableColumnsFromExcel(import.ImportColumns);
                dtExcelData = reader.AsDataSet(new ExcelDataSetConfiguration()
                {
                    ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                    {
                        UseHeaderRow = true
                    }
                }).Tables[0];

                using (var con = _dbConnectionString.GetConnection())
                {
                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                    {
                        //Setting the database table name
                        sqlBulkCopy.DestinationTableName = import.BulkImportTableName;
                        //Increasing the timeout inorder to prevent timeout
                        sqlBulkCopy.BulkCopyTimeout = import.BulkImportTimeOut;

                        //Mapping the excel columns with that of the database table
                        foreach (var column in import.ImportColumns)
                        {
                            sqlBulkCopy.ColumnMappings.Add(column.Key, column.Key);
                        }
                        con.Open();
                        await sqlBulkCopy.WriteToServerAsync(dtExcelData);
                        con.Close();
                        con.Dispose();
                        if (type == "consumption")
                        {
                            await CleanDataForImport();
                        }
                        else if (type == "GC")
                        {
                            await CleanDataForGCImport();
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                reader.Close();
                reader.Dispose();
                reader = null;
                excelFileStream.Close();
                excelFileStream.Dispose();
                excelFileStream = null;
            }
        }


        public async Task ImportWebTransData(ImportAggregate import)
        {
            try
            {
                DataTable dtExcelData = CreateDataTableColumnsFromExcel(import.ImportColumns);
                dtExcelData = import.ImportData;
                using (var con = _dbConnectionString.GetConnection())
                {
                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                    {
                        //Setting the database table name
                        sqlBulkCopy.DestinationTableName = import.BulkImportTableName;
                        //Increasing the timeout inorder to prevent timeout
                        sqlBulkCopy.BulkCopyTimeout = import.BulkImportTimeOut;

                        //Mapping the excel columns with that of the database table
                        foreach (var column in import.ImportColumns)
                        {
                            sqlBulkCopy.ColumnMappings.Add(column.Key, column.Key);
                        }
                        con.Open();
                        await sqlBulkCopy.WriteToServerAsync(dtExcelData);
                        con.Close();
                        con.Dispose();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }           
        }

        public async Task CleanDataForImport()
        {
            using (var connection = _dbConnectionString.GetConnection())
            {
                await connection.ExecuteAsync(SqlConstants.Reporting.SP_CleanDataForMigration, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task CleanDataForGCImport()
        {
            using (var connection = _dbConnectionString.GetConnection())
            {
                await connection.ExecuteAsync(SqlConstants.Reporting.SP_UpdateBranchGCCount, commandType: CommandType.StoredProcedure);
            }
        }

        

        #region Private Methods

        private DataTable CreateDataTableColumnsFromExcel(Dictionary<string, object> columnList)
        {
            DataTable dtExcelDataTable = new DataTable();
            foreach (var column in columnList)
            {
                var columnType = Type.GetType(column.Value.ToString(), false, true).Name;

                switch (columnType)
                {
                    case "Int32":
                        dtExcelDataTable.Columns.Add(column.Key, typeof(int));
                        break;
                    case "String":
                        dtExcelDataTable.Columns.Add(column.Key, typeof(string));
                        break;
                    case "DateTime":
                        dtExcelDataTable.Columns.Add(column.Key, typeof(DateTime));
                        break;
                    case "Int64":
                        dtExcelDataTable.Columns.Add(column.Key, typeof(long));
                        break;
                    case "Char":
                        dtExcelDataTable.Columns.Add(column.Key, typeof(char));
                        break;
                    case "Decimal":
                        dtExcelDataTable.Columns.Add(column.Key, typeof(decimal));
                        break;
                    case "Boolean":
                        dtExcelDataTable.Columns.Add(column.Key, typeof(bool));
                        break;
                    case "Single":
                        dtExcelDataTable.Columns.Add(column.Key, typeof(float));
                        break;
                    case "Double":
                        dtExcelDataTable.Columns.Add(column.Key, typeof(double));
                        break;
                    default:                            
                        dtExcelDataTable.Columns.Add(column.Key, typeof(string));
                        break;
                }
            }
            return dtExcelDataTable;
        }

        #endregion
    }
}
