using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.Vendor;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.VendorRepository;
using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Vendor.Commands
{
    public class CreateVendorCommand : IRequest<CommandResult>
    {
        public CreateVendorModel Model { get; set; }
    }

    public class CreateVendorHandler : IRequestHandler<CreateVendorCommand, CommandResult>
    {
        private readonly IVendorRepository _vendorRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;


        public CreateVendorHandler(IVendorRepository vendorRepository, IMapper mapper, ILog log)
        {
            _vendorRepository = vendorRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateVendorCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<VendorAggregate>(request.Model);
                var vendorId = await _vendorRepository.Add(model);
                return CommandResult.SuccessWithOutput(vendorId);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
