using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.Branch;
using Admin.Core.Domain.Model.Admin.BranchRepository;
using Admin.Core.Infrastructure.Common;
using Admin.Core.Infrastructure.Constants;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Branch.Commands
{
    public class UpdateBranchCommand : IRequest<CommandResult>
    {
        public UpdateBranchModel Model { get; set; }
    }

    public class UpdateBranchHandler : IRequestHandler<UpdateBranchCommand, CommandResult>
    {
        private readonly IBranchRepository _branchRepository;
        private readonly IExecutionContext _executionContext;
        private readonly IMapper _mapper;

        public UpdateBranchHandler(IBranchRepository branchRepository, IExecutionContext executionContext, IMapper mapper)
        {
            _branchRepository = branchRepository;
            _executionContext = executionContext;
            _mapper = mapper;
        }

        public async Task<CommandResult> Handle(UpdateBranchCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<BranchAggregate>(request.Model);
                result.ModifiedBy = _executionContext?.User?.Claims?.FirstOrDefault(x => x?.Type == ClaimTypes.EmployeeCode)?.Value;
                await _branchRepository.Update(result);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
