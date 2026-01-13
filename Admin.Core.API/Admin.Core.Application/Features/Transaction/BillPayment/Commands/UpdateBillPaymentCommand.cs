using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Transaction.BillPaymentModel;
using Admin.Core.Domain.Model.Admin.AreaRepository;
using Admin.Core.Domain.Model.Transaction.BillPaymentRepository;
using Admin.Core.Infrastructure.Repositories.Admin;
using Admin.Core.Infrastructure.Repositories.Transaction;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Application.Features.Admin.Area.Commands;

namespace Admin.Core.Application.Features.Transaction.BillPayment.Commands
{
    public class UpdateBillPaymentCommand : IRequest<CommandResult>
    {
        public UpdateBillPaymentModel Model { get; set; }
    }

    public class UpdateBillPaymentHandler : IRequestHandler<UpdateBillPaymentCommand, CommandResult>
    {
        private readonly IBillPaymentRepository _billPaymentRepository;
        private readonly IMapper _mapper;
        public UpdateBillPaymentHandler(IBillPaymentRepository billPaymentRepository, IMapper mapper)
        {
            _billPaymentRepository = billPaymentRepository;
            _mapper = mapper;
        }

        public async Task<CommandResult> Handle(UpdateBillPaymentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<BillPaymentAggregate>(request.Model);
                await _billPaymentRepository.UpdateBillPaymentDetails(result);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}

