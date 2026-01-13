using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.BranchUsers;
using Admin.Core.Domain.Model.Admin.BranchUsersRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Logging;

namespace Admin.Core.Application.Features.Admin.BranchUserMaster.Commands
{
    public class UpdateBranchUserCommand : IRequest<CommandResult>
    {
        public UpdateBranchUserModel Model { get; set; }
    }

    public class UpdateBranchUserHandler : IRequestHandler<UpdateBranchUserCommand, CommandResult>
    {
        private readonly IBranchUsersRepository _branchUsersRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public UpdateBranchUserHandler(IBranchUsersRepository branchUsersRepository, IMapper mapper, ILog log)
        {
            _branchUsersRepository = branchUsersRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(UpdateBranchUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<BranchUsersAggregate>(request.Model);
                await _branchUsersRepository.UpdateBranchUser(model);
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
