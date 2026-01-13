using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.PurchaseOrder;
using Admin.Core.Domain.Model.Admin.PurchaseOrder;
using Admin.Core.Infrastructure.Connection;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Logging;

namespace Admin.Core.Application.Features.Admin.PurchaseOrder.Commands
{
    public class DeletePurchaseOrderCommand : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class DeletePurchaseOrderHandler : IRequestHandler<DeletePurchaseOrderCommand, CommandResult>
    {
        private readonly IPurchaseOrderRepository _purchaseorderRepository;
        private readonly ILog _log;

        public DeletePurchaseOrderHandler(IPurchaseOrderRepository purchaseorderRepository, ILog log)
        {
            _purchaseorderRepository = purchaseorderRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(DeletePurchaseOrderCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _purchaseorderRepository.Delete(request.Id);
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
