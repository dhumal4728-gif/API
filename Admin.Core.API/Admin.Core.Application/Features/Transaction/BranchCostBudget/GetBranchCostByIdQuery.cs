using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Transaction.ChargeHead.Query;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Transaction.BranchCostBudgetRepository;
using Admin.Core.Domain.Model.Transaction.ChargeHeadRepository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Transaction.BranchCostBudget
{
    public class GetBranchCostByIdQuery : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class GetChargeHeadByIdQueryHandler : IRequestHandler<GetBranchCostByIdQuery, CommandResult>
    {
        private readonly IBranchCostBudgetRepository _branchCostBudgetRepository;
        private readonly ILog _log;


        public GetChargeHeadByIdQueryHandler(IBranchCostBudgetRepository branchCostBudgetRepository, ILog log)
        {
            _branchCostBudgetRepository = branchCostBudgetRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetBranchCostByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _branchCostBudgetRepository.Get(request.Id);
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                _log.LogException(ex); 
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
