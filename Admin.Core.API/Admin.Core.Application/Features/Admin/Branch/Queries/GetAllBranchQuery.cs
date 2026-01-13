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
    public class GetAllBranchQuery : IRequest<CommandResult>
    {
    }

    public class GetAllBranchHandler : IRequestHandler<GetAllBranchQuery, CommandResult>
    {
        private readonly IBranchRepository _branchRepository;

        public GetAllBranchHandler(IBranchRepository branchRepository)
        {
            _branchRepository = branchRepository;
        }

        public async Task<CommandResult> Handle(GetAllBranchQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _branchRepository.GetAll(cancellationToken);
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
