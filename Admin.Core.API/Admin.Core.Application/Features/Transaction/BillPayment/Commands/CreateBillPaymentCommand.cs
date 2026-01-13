using Admin.Core.Application.Common.Core;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Transaction.BillPaymentRepository;
using Admin.Core.Application.Models.Transaction.BillPayment;
using Admin.Core.Infrastructure.Constants;
using Infinity.Application.Features.Transaction.AccountEffect;
using Admin.Core.Application.Models.Transaction.AccountEffect;

namespace Admin.Core.Application.Features.Transaction.BillPayment
{
    public class CreateBillPaymentCommand : IRequest<CommandResult>
    {
        public CreateBillPaymentModel Model { get; set; }
    }

    public class CreateBillPaymentHandler : IRequestHandler<CreateBillPaymentCommand, CommandResult>
    {
        private readonly IBillPaymentRepository _billPaymentRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;
        private readonly IAccountEffectService _accountEffectService;

        public CreateBillPaymentHandler(IAccountEffectService accountEffectService, IBillPaymentRepository billPaymentRepository, IMapper mapper, ILog log)
        {
            _billPaymentRepository = billPaymentRepository;
            _mapper = mapper;
            _log = log;
            _accountEffectService = accountEffectService;

        }

        public async Task<CommandResult> Handle(CreateBillPaymentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<BillPaymentAggregate>(request.Model);
                var billPaymentId = await _billPaymentRepository.AddBillPayment(result);
                await _accountEffectService.PushDataToWebtransAndAccountEffect(billPaymentId, SqlMode.Insert, DocumentType.BillPayment);

                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
