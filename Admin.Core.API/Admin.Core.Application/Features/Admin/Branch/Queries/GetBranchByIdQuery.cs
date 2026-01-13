using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Model.Admin.BranchRepository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Branch.Queries
{
    public class GetBranchByIdQuery : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class GetBranchByIdHandler : IRequestHandler<GetBranchByIdQuery, CommandResult>
    {
        private readonly IBranchRepository _branchRepository;

        public GetBranchByIdHandler(IBranchRepository branchRepository)
        {
            _branchRepository = branchRepository;
        }

        public async Task<CommandResult> Handle(GetBranchByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _branchRepository.Get(request.Id, cancellationToken);
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
