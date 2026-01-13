using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Model.Admin.VendorRepository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Vendor.Queries
{
    public class GetVendorAndAttachmentsByIdQuery : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class GetVendorByIdGetVendorByIdHandler : IRequestHandler<GetVendorAndAttachmentsByIdQuery, CommandResult>
    {
        private readonly IVendorRepository _vendorRepository;
 

        public GetVendorByIdGetVendorByIdHandler(IVendorRepository vendorRepository)
        {
            _vendorRepository = vendorRepository;
         }

        public async Task<CommandResult> Handle(GetVendorAndAttachmentsByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _vendorRepository.GetVendorWithAttachments(request.Id);
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                 return CommandResult.Fail(ex.Message);
            }
        }
    }
}
