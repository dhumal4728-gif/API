using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.PurchaseOrder;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.PurchaseOrder;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.PurchaseOrder.Commands
{ 
    public class UpdateApproveRejectPOCommand : IRequest<CommandResult>
    {
       public int purchaseorderId  { get; set; }
        public int status { get; set; }
        public string remarks { get; set; }
        public string modifiedBy { get; set; }
    }

    public class UpdateApproveRejectPOHandler : IRequestHandler<UpdateApproveRejectPOCommand, CommandResult>
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly ILog _log;
        private readonly IMapper _mapper;

        public UpdateApproveRejectPOHandler(IPurchaseOrderRepository purchaseOrderRepository, ILog log, IMapper mapper)
        {
            _purchaseOrderRepository = purchaseOrderRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(UpdateApproveRejectPOCommand request, CancellationToken cancellationToken)
        {
            try
            {
                //var model = await _purchaseOrderRepository.UpdateApproveRejectPO(request.purchaseorderId,request.status,request.remarks,request.modifiedBy);
                await _purchaseOrderRepository.UpdateApproveRejectPO(request.purchaseorderId, request.status, request.remarks, request.modifiedBy);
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
