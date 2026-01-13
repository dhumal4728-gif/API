using Admin.Core.Application.Common.Core;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Transaction.VoucherEntryRepository;
using Admin.Core.Application.Models.Transaction.VoucherEntry;

namespace Admin.Core.Application.Features.Transaction.VoucherEntry.Commands
{
    public class UpdateVoucherEntryCommand : IRequest<CommandResult>
    {
        public UpdateVoucherEntryModel Model { get; set; }
    }

    public class UpdateVoucherEntryHandler : IRequestHandler<UpdateVoucherEntryCommand, CommandResult>
    {
        private readonly IVoucherEntryRepository _reasonRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;
        public UpdateVoucherEntryHandler(IVoucherEntryRepository reasonRepository, IMapper mapper, ILog log)
        {
            _reasonRepository = reasonRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(UpdateVoucherEntryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<VoucherEntryAggregate>(request.Model);
                await _reasonRepository.UpdateVoucherEntry(result);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
