using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.BranchStock;
using Admin.Core.Domain.Model.Admin.BranchStockRepository;
using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using Admin.Core.Domain.Logging;

namespace Admin.Core.Application.Features.Admin.BranchStock.Commands
{
    public class UpdateBranchStockCommand : IRequest<CommandResult>
    {
        public UpdateBranchStockModel Model { get; set; }
    }

    public class UpdateBranchStockHandler : IRequestHandler<UpdateBranchStockCommand, CommandResult>
    {
        private readonly IBranchStockRepository _branchStockRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public UpdateBranchStockHandler(IBranchStockRepository branchStockRepository, IMapper mapper, ILog log)
        {
            _branchStockRepository = branchStockRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(UpdateBranchStockCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<BranchStockAggregate>(request.Model);

                // Update the repository
                await _branchStockRepository.Update(model);

                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
