using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Transaction.BranchExpense.Commands;
using Admin.Core.Application.Models.Transaction.BranchExpense;
using Admin.Core.Domain.Model.Transaction.BranchExpenseRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Logging;

namespace Admin.Core.Application.Features.Transaction.BranchExpense.Commands
{
    public class UpdateBranchExpenseCommand : IRequest<CommandResult>
    {
        public UpdateBranchExpenseModel Model { get; set; }
    }
    public class UpdateBranchExpenseHandler : IRequestHandler<UpdateBranchExpenseCommand, CommandResult>
    {
        private readonly IBranchExpenseRepository _branchExpenseRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;
        public UpdateBranchExpenseHandler(IBranchExpenseRepository branchExpenseRepository, IMapper mapper, ILog log)
        {
            _branchExpenseRepository = branchExpenseRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(UpdateBranchExpenseCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<BranchExpenseAggregate>(request.Model);
                await _branchExpenseRepository.UpdateBranchExpenseDetails(result);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
