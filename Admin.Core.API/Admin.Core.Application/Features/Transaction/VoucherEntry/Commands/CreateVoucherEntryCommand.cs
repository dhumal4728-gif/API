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
    public class CreateVoucherEntryCommand : IRequest<CommandResult>
    {
        public CreateVoucherEntryModel Model { get; set; }
    }

    public class CreateVoucherEntryHandler : IRequestHandler<CreateVoucherEntryCommand, CommandResult>
    {
        private readonly IVoucherEntryRepository _reasonRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;
        public CreateVoucherEntryHandler(IVoucherEntryRepository reasonRepository, IMapper mapper, ILog log)
        {
            _reasonRepository = reasonRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateVoucherEntryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<VoucherEntryAggregate>(request.Model);
                await _reasonRepository.AddVoucherEntry(result);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
