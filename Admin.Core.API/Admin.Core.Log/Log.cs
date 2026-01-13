#nullable enable
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Dapper;
using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace Admin.Core.Log
{
    public class DbLogger : ILog   // ✅ FIX: RENAMED CLASS
    {
        private readonly IDbConnectionString _dbConnectionString;

        public DbLogger(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public void LogException(Exception ex, string? module = null)
        {
            var message =
                $"[MODULE: {module ?? "N/A"}]{Environment.NewLine}" +
                $"Error Code: 201{Environment.NewLine}" +
                $"Message: {ex.Message}{Environment.NewLine}" +
                $"InnerException: {ex.InnerException?.Message}{Environment.NewLine}" +
                $"StackTrace: {ex.StackTrace}";

            LogExceptionToDb(message);
        }

        public void LogInfo(string message)
        {
            LogExceptionToDb($"INFO: {message}");
        }

        public void LogDetailedException(SqlException ex, string? module = null)
        {
            var sb = new StringBuilder();

            if (ex.Data?.Count > 0)
            {
                foreach (DictionaryEntry param in ex.Data)
                {
                    var key = Convert.ToString(param.Key);
                    if (key == null) continue;

                    if (key.StartsWith("HelpLink.", StringComparison.OrdinalIgnoreCase))
                        continue;

                    sb.Append($"{key} = {param.Value}{Environment.NewLine}");
                }
            }

            var msg =
                $"[MODULE: {module ?? "N/A"}]{Environment.NewLine}" +
                $"Error Code: 101{Environment.NewLine}" +
                $"Message: {ex.Message}{Environment.NewLine}" +
                $"InnerException: {ex.InnerException?.Message}{Environment.NewLine}" +
                $"StackTrace: {ex.StackTrace}{Environment.NewLine}" +
                $"Parameters:{Environment.NewLine}{sb}";

            LogExceptionToDb(msg);
        }

        public void LogUIException(string exceptionMessage, string? module = null)
        {
            var msg =
                $"[MODULE: {module ?? "UI"}]{Environment.NewLine}" +
                $"Error Code: 301{Environment.NewLine}" +
                $"Message: {exceptionMessage}";

            LogExceptionToDb(msg);
        }

        private void LogExceptionToDb(string errorMessage)
        {
            try
            {
                using var connection = _dbConnectionString.GetConnection();
                connection.Execute(
                    "usp_SaveErrorLogInfo",
                    new { ErrorMessage = errorMessage },
                    commandType: CommandType.StoredProcedure
                );
            }
            catch
            {
                // Intentionally swallow logging failures to avoid recursion.
            }
        }
    }
}
