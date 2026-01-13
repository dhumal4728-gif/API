using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.BranchStock.Commands;
using Admin.Core.Application.Models.Admin.BranchStock;
using Admin.Core.Domain.Model.Admin.BranchStockRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Logging;

namespace Admin.Core.Application.Features.Admin.BranchStock.Queries
{
    public class GetBranchStockByIdQuery : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class GetBranchStockByIdHandler : IRequestHandler<GetBranchStockByIdQuery, CommandResult>
    {
        private readonly IBranchStockRepository _branchStockRepository;
        private readonly ILog _log;

        public GetBranchStockByIdHandler(IBranchStockRepository branchStockRepository, ILog log)
        {
            _branchStockRepository = branchStockRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetBranchStockByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _branchStockRepository.GetBranchStockById(request.Id);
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
