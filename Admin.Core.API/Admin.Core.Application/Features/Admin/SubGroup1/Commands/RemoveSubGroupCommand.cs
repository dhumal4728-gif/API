using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.SubGroupRepository;
using Admin.Core.Infrastructure.Common;
using Admin.Core.Infrastructure.Constants;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.SubGroup1.Commands
{
    public class RemoveSubGroupCommand : IRequest<CommandResult>
    {
        public int Id { get; set; }
        public string GroupType { get; set; }
    }

    public class RemoveSubGroupHandler : IRequestHandler<RemoveSubGroupCommand, CommandResult>
    {
        private readonly ISubGroupRepository _subGroupRepository;
        private readonly IExecutionContext _executionContext;
        private readonly ILog _log;

        public RemoveSubGroupHandler(ISubGroupRepository subGroupRepository, IExecutionContext executionContext, ILog log)
        {
            _subGroupRepository = subGroupRepository;
            _executionContext = executionContext;
            _log = log;
        }

        public async Task<CommandResult> Handle(RemoveSubGroupCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _subGroupRepository.Remove
                    (request.Id,
                    request.GroupType?.ToLower() == "subgroup1" ? nameof(SubGroup1Aggregate) : nameof(SubGroup2Aggregate),
                    _executionContext?.User?.Claims?.FirstOrDefault(x => x?.Type == ClaimTypes.EmployeeCode)?.Value
                    );
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
