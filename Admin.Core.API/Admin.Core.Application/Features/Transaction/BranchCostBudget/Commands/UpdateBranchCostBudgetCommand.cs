using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Transaction.BranchCostBudget;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Transaction.BranchCostBudgetRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Transaction.BranchCostBudget.Commands
{
    public class UpdateBranchCostBudgetCommand : IRequest<CommandResult>
    {
        public CreateBranchCostBudgetModel Model { get; set; }
    }

    public class UpdateBranchCostBudgetCommandHandler : IRequestHandler<UpdateBranchCostBudgetCommand, CommandResult>
    {
        private readonly IBranchCostBudgetRepository _branchCostBudgetRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;
        public UpdateBranchCostBudgetCommandHandler(IBranchCostBudgetRepository branchCostBudgetRepository, IMapper mapper, ILog log)
        {
            _branchCostBudgetRepository = branchCostBudgetRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(UpdateBranchCostBudgetCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<BranchCostBudgetAggregate>(request.Model);
                await _branchCostBudgetRepository.UpdateBranchCostBudget(result);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
