using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.Vendor;
using Admin.Core.Domain.Model.Admin.VendorRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Vendor.Commands
{
    public class SaveVendorAttachmentCommand : IRequest<CommandResult>
    {
        public VendorAttachmentModel[] Model { get; set; }
    }

    public class SaveVendorAttachmentCommandHandler : IRequestHandler<SaveVendorAttachmentCommand, CommandResult>
    {
        private readonly IVendorRepository _vendorRepository;
        private readonly IMapper _mapper;
 

        public SaveVendorAttachmentCommandHandler(IVendorRepository vendorRepository, IMapper mapper)
        {
            _vendorRepository = vendorRepository;
            _mapper = mapper;
        }

        public async Task<CommandResult> Handle(SaveVendorAttachmentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<VendorAttachmentAggregate[]>(request.Model);
                 await _vendorRepository.AddAttachments(model);
                return CommandResult.SuccessWithOutput(true);
            }
            catch (Exception ex)
            {
                 return CommandResult.Fail(ex.Message);
            }
        }
    }
}
