using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.PurchaseOrder.Queries;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.GoodsReceivedRepository;
using Admin.Core.Domain.Model.Admin.PurchaseOrder;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.GoodsReceived.Queries
{
    public class GetAllGoodsReceivedDetailsQuery : IRequest<CommandResult>
    {
        public string FinancialYear { get; set; }
    }

    public class GetAllGoodsReceivedDetailsHandler : IRequestHandler<GetAllGoodsReceivedDetailsQuery, CommandResult>
    {
        private readonly IGoodsReceivedRepository _goodsReceivedRepository;
        private readonly ILog _log;

        public GetAllGoodsReceivedDetailsHandler(IGoodsReceivedRepository goodsReceivedRepository, ILog log)
        {
            _goodsReceivedRepository = goodsReceivedRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetAllGoodsReceivedDetailsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var purchaseorders = await _goodsReceivedRepository.GetAll(request.FinancialYear);
                return CommandResult.SuccessWithOutput(purchaseorders);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
