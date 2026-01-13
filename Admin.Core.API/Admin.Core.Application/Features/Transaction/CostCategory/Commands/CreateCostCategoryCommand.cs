using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Transaction.CostCategory;
using Admin.Core.Domain.Model.Transaction.CostCategoryRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Logging;

namespace Admin.Core.Application.Features.Transaction.CostCategory.Commands
{
    public class CreateCostCategoryCommand : IRequest<CommandResult>
    {
        public CreateCostCategoryModel Model { get; set; }
    }
    public class CreateCostCategoryHandler : IRequestHandler<CreateCostCategoryCommand, CommandResult>
    {
        private readonly ICostCategoryRepository _costCategoryRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;
        public CreateCostCategoryHandler(ICostCategoryRepository costCategoryRepository, IMapper mapper, ILog log)
        {
            _costCategoryRepository = costCategoryRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateCostCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<CostCategoryAggregate>(request.Model);
                await _costCategoryRepository.AddCostCategory(result);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
