#nullable enable

using System;
using System.IO;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging.Console;

namespace Admin.Core.API.Logging
{
    public sealed class ISTConsoleFormatter : ConsoleFormatter
    {
        public ISTConsoleFormatter() : base("istFormatter") { }

        public override void Write<TState>(
            in LogEntry<TState> logEntry,
            IExternalScopeProvider? scopeProvider,
            TextWriter textWriter)
        {
            // Convert UTC → IST
            var timeInIST = TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow,
                TimeZoneInfo.FindSystemTimeZoneById("Asia/Kolkata"));

            string timestamp = timeInIST.ToString("yyyy-MM-dd HH:mm:ss.fff");

            // Safely generate message
            string message = logEntry.Formatter?.Invoke(logEntry.State, logEntry.Exception)
                              ?? logEntry.State?.ToString()
                              ?? string.Empty;

            // Include exception if not already present
            if (logEntry.Exception != null && !message.Contains(logEntry.Exception.ToString()))
            {
                message += $" | EX: {logEntry.Exception}";
            }

            // Write formatted log
            textWriter.Write($"{timestamp} ");
            textWriter.Write($"{logEntry.LogLevel} ");
            textWriter.Write($"{logEntry.Category}: ");
            textWriter.Write(message);
            textWriter.Write(Environment.NewLine);
        }
    }
}
