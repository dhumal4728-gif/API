using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.BranchUsersRepository;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.BranchUserMaster.Commands
{
    public class RemoveBranchUserCommand : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class RemoveBranchUserHandler : IRequestHandler<RemoveBranchUserCommand, CommandResult>
    {
        private readonly IBranchUsersRepository _branchUsersRepository;
        private readonly ILog _log;

        public RemoveBranchUserHandler(IBranchUsersRepository branchUsersRepository, ILog log)
        {
            _branchUsersRepository = branchUsersRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(RemoveBranchUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _branchUsersRepository.DeleteBranchUser(request.Id);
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
