#nullable enable
using System;
using System.Data.SqlClient;

namespace Admin.Core.Domain.Logging
{
    public interface ILog
    {
        void LogException(Exception ex, string? module = null);
        void LogInfo(string message);
        void LogDetailedException(SqlException ex, string? module = null);
        void LogUIException(string exceptionMessage, string? module = null);
    }
}
