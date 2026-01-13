using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.Vendor.Commands;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.VendorRepository;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Vendor.Queries
{
    public class GetAllVendorQuery : IRequest<CommandResult> { }

    public class GetAllVendorHandler : IRequestHandler<GetAllVendorQuery, CommandResult>
    {
        private readonly IVendorRepository _vendorRepository;
        private readonly ILog _log;


        public GetAllVendorHandler(IVendorRepository vendorRepository, ILog log)
        {
            _vendorRepository = vendorRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetAllVendorQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _vendorRepository.GetAll();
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
