using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Transaction.AccountEffect;
using Admin.Core.Application.Models.Transaction.BillBooking;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Transaction.BillBookingRepository;
using Admin.Core.Infrastructure.Constants;
using AutoMapper;
using Infinity.Application.Features.Transaction.AccountEffect;
using MediatR;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Transaction.BillBooking.Commands
{
    public class CreateBillBookingCommand : IRequest<CommandResult>
    {
        public CreateBillBookingModel Model { get; set; }
    }

    public class CreateBillBookingHandler : IRequestHandler<CreateBillBookingCommand, CommandResult>
    {
        private readonly IBillBookingRepository _billBookingRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;
        private readonly IAccountEffectService _accountEffectService;
        public CreateBillBookingHandler(IAccountEffectService accountEffectService,IBillBookingRepository billBookingRepository, IMapper mapper, ILog log)
        {
            _billBookingRepository = billBookingRepository;
            _mapper = mapper;
            _log = log;
            _accountEffectService= accountEffectService;
        }
        public async Task<CommandResult> Handle(CreateBillBookingCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<BillBookingAggregate>(request.Model);
                var billBookingId = await _billBookingRepository.AddBillBooking(result);
                //await _accountEffectService.PushDataToWebtransAndAccountEffect(billBookingId, SqlMode.Insert, DocumentType.BillBooking);

                //var result = await _billBookingService.PushDataToWebtransAndAccountEffect(billBookingId, SqlMode.Insert, DocumentType.BillBooking);
                //if (result.IsSuccess)
                //    return CommandResult.Success;
                //else
                //    return CommandResult.Fail(result.FailureReason);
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
