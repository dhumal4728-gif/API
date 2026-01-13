using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.VendorRepository;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Vendor.Commands
{
    public class RemoveVendorCommand : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class RemoveVendorHandler : IRequestHandler<RemoveVendorCommand, CommandResult>
    {
        private readonly IVendorRepository _vendorRepository;
        private readonly ILog _log;


        public RemoveVendorHandler(IVendorRepository vendorRepository, ILog log)
        {
            _vendorRepository = vendorRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(RemoveVendorCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _vendorRepository.Delete(request.Id);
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
