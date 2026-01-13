using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.BranchUsersRepository;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.BranchUserMaster.Queries
{
    public class GetBranchUserByIdQuery : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class GetBranchUserByIdHandler : IRequestHandler<GetBranchUserByIdQuery, CommandResult>
    {
        private readonly IBranchUsersRepository _branchUsersRepository;
        private readonly ILog _log;

        public GetBranchUserByIdHandler(IBranchUsersRepository branchUsersRepository, ILog log)
        {
            _branchUsersRepository = branchUsersRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetBranchUserByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _branchUsersRepository.GetBranchUserById(request.Id);
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
