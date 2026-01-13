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
    public class UpdateVendorCommand : IRequest<CommandResult>
    {
        public UpdateVendorModel Model { get; set; }
    }

    public class UpdateVendorHandler : IRequestHandler<UpdateVendorCommand, CommandResult>
    {
        private readonly IVendorRepository _vendorRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;


        public UpdateVendorHandler(IVendorRepository vendorRepository, IMapper mapper, ILog log)
        {
            _vendorRepository = vendorRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(UpdateVendorCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<VendorAggregate>(request.Model);
                await _vendorRepository.Update(model);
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
