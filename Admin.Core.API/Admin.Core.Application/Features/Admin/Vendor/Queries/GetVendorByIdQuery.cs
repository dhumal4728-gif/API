using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.VendorRepository;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Vendor.Queries
{
    public class GetVendorByIdQuery : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class GetVendorByIdHandler : IRequestHandler<GetVendorByIdQuery, CommandResult>
    {
        private readonly IVendorRepository _vendorRepository;
        private readonly ILog _log;


        public GetVendorByIdHandler(IVendorRepository vendorRepository, ILog log)
        {
            _vendorRepository = vendorRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetVendorByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _vendorRepository.Get(request.Id);
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
