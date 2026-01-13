using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.BranchUsers;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.BranchUsersRepository;
using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.BranchUserMaster.Commands
{
    public class CreateBranchUserCommand : IRequest<CommandResult>
    {
        public CreateBranchUserModel Model { get; set; }
    }

    public class CreateBranchUserHandler : IRequestHandler<CreateBranchUserCommand, CommandResult>
    {
        private readonly IBranchUsersRepository _branchUsersRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public CreateBranchUserHandler(IBranchUsersRepository branchUsersRepository, IMapper mapper, ILog log)
        {
            _branchUsersRepository = branchUsersRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateBranchUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<BranchUsersAggregate>(request.Model);
                await _branchUsersRepository.AddBranchUser(model);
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
