using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.BranchStock;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.BranchRepository;
using Admin.Core.Domain.Model.Admin.BranchStockRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.BranchStock.Commands
{
    public class CreateBranchStockCommand : IRequest<CommandResult>
    {
        public CreateBranchStockModel Model { get; set; }
    }

    public class CreateBranchStockHandler : IRequestHandler<CreateBranchStockCommand, CommandResult>
    {
        private readonly IBranchStockRepository _branchStockRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public CreateBranchStockHandler(IBranchStockRepository branchStockRepository, IMapper mapper, ILog log)
        {
            _branchStockRepository = branchStockRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateBranchStockCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<BranchStockAggregate>(request.Model);
                await _branchStockRepository.Add(model);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
