using Admin.Core.Application.Common.Core;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Transaction.BranchCostBudgetRepository;
using Admin.Core.Application.Models.Transaction.BranchCostBudget;

namespace Admin.Core.Application.Features.Transaction.BranchCostBudget.Commands
{
    public class CreateBranchCostBudgetCommand : IRequest<CommandResult>
    {
        public CreateBranchCostBudgetModel Model { get; set; }
    }

    public class CreateBranchCostBudgetHandler : IRequestHandler<CreateBranchCostBudgetCommand, CommandResult>
    {
        private readonly IBranchCostBudgetRepository _branchCostBudgetRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;
        public CreateBranchCostBudgetHandler(IBranchCostBudgetRepository branchCostBudgetRepository, IMapper mapper, ILog log)
        {
            _branchCostBudgetRepository = branchCostBudgetRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateBranchCostBudgetCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<BranchCostBudgetAggregate>(request.Model);
                await _branchCostBudgetRepository.AddBranchCostBudget(result);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
