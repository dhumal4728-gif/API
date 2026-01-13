using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Model.Admin.BranchRepository;
using Admin.Core.Infrastructure.Common;
using Admin.Core.Infrastructure.Constants;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Branch.Commands
{
    public class RemoveBranchCommand : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class RemoveBranchHandler : IRequestHandler<RemoveBranchCommand, CommandResult>
    {
        private readonly IBranchRepository _branchRepository;
        private readonly IExecutionContext _executionContext;

        public RemoveBranchHandler(IBranchRepository branchRepository, IExecutionContext executionContext)
        {
            _branchRepository = branchRepository;
            _executionContext = executionContext;
        }

        public async Task<CommandResult> Handle(RemoveBranchCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _branchRepository.Remove
                    (request.Id,
                    _executionContext?.User?.Claims?.FirstOrDefault(x => x?.Type == ClaimTypes.EmployeeCode)?.Value);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}