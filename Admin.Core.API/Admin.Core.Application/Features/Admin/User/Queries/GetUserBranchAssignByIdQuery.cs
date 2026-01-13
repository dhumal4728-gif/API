using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Model.Admin.AcessClassRepository;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using System;

namespace Admin.Core.Application.Features.Admin.User.Queries
{
    public class GetUserBranchAssignByIdQuery : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    internal class GetUserBranchAssignByIdHandler : IRequestHandler<GetUserBranchAssignByIdQuery, CommandResult>
    {
        private readonly IUserBranchAssignRepository _repository;

        public GetUserBranchAssignByIdHandler(IUserBranchAssignRepository repository)
        {
            _repository = repository;
        }

        public async Task<CommandResult> Handle(GetUserBranchAssignByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                return CommandResult.SuccessWithOutput(await _repository.Get(request.Id));
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
