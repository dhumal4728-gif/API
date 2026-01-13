using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Model.Admin.AcessClassRepository;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.User.Queries
{
    public class GetAllUserBranchAssignQuery : IRequest<CommandResult> { }

    internal class GetAllUserBranchAssignHandler : IRequestHandler<GetAllUserBranchAssignQuery, CommandResult>
    {
        private readonly IUserBranchAssignRepository _repository;

        public GetAllUserBranchAssignHandler(IUserBranchAssignRepository repository)
        {
            _repository = repository;
        }

        public async Task<CommandResult> Handle(GetAllUserBranchAssignQuery request, CancellationToken cancellationToken)
        {
            try
            {
                return CommandResult.SuccessWithOutput(await _repository.GetAll());
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
