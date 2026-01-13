using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Model.Admin.AcessClassRepository;
using Admin.Core.Infrastructure.Common;
using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.User.Commands
{
    public class RemoveUserBranchAssignCommand : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    internal class RemoveUserBranchAssignHandler : IRequestHandler<RemoveUserBranchAssignCommand, CommandResult>
    {
        private readonly IUserBranchAssignRepository _repository;

        public RemoveUserBranchAssignHandler(IUserBranchAssignRepository repository)
        {
            _repository = repository;
        }

        public async Task<CommandResult> Handle(RemoveUserBranchAssignCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _repository.Remove(request.Id);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
