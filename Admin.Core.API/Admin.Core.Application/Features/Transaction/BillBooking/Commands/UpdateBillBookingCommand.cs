using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Transaction.BillBooking;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Transaction.BillBookingRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Transaction.BillBooking.Commands
{
    public class UpdateBillBookingCommand : IRequest<CommandResult>
    {
        public UpdateBillBookingModel Model { get; set; }
    }
    public class UpdateBillBookingHandler : IRequestHandler<UpdateBillBookingCommand, CommandResult>
    {
        private readonly IBillBookingRepository _billBookingRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;
        public UpdateBillBookingHandler(IBillBookingRepository billBookingRepository, IMapper mapper, ILog log)
        {
            _billBookingRepository = billBookingRepository;
            _mapper = mapper;
            _log = log;
        }
        public async Task<CommandResult> Handle(UpdateBillBookingCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<BillBookingAggregate>(request.Model);
                await _billBookingRepository.UpdateBillBookingDetails(model);
                //TBD:
                //var result = await _billBookingService.PushDataToWebtransAndAccountEffect(billBooking.Id, SqlMode.Update, DocumentType.BillBooking);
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
