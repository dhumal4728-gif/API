using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Core;
using Admin.Core.Domain.Model.Admin.AcessClassRepository;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.User.Queries
{
    public class GetUserBranchAssignPagingQuery : IRequest<CommandResult>
    {
        public Pagination Pagination { get; set; }
    }

    internal class GetUserBranchAssignPagingHandler: IRequestHandler<GetUserBranchAssignPagingQuery, CommandResult>
    {
        private readonly IUserBranchAssignRepository _repository;

        public GetUserBranchAssignPagingHandler(IUserBranchAssignRepository repository)
        {
            _repository = repository;
        }

        public async Task<CommandResult> Handle(GetUserBranchAssignPagingQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var pagedResult = await _repository.Paging(request.Pagination);
                return CommandResult.SuccessWithOutput(pagedResult);
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
