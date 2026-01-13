using System.Collections.Generic;

namespace Admin.Core.Application.Common.Core
{
    public class CommandResult
    {
        private CommandResult() { }

        private CommandResult(string failureReason)
        {
            FailureReason = failureReason;
        }

        private CommandResult(object output)
        {
            Output = output;
        }

        public string FailureReason { get; }

        public bool IsSuccess => string.IsNullOrEmpty(FailureReason);

        public static CommandResult Success { get; } = new CommandResult();

        public object Output { get; }


        public static CommandResult Fail(string reason)
        {
            return new CommandResult(reason);
        }

        public static CommandResult Fail(IEnumerable<string> reasons)
        {
            return new CommandResult(string.Join(", ", reasons));
        }

        public static CommandResult SuccessWithOutput(object output)
        {
            return new CommandResult(output);
        }

        public static implicit operator bool(CommandResult result)
        {
            return result.IsSuccess;
        }
    }
}
