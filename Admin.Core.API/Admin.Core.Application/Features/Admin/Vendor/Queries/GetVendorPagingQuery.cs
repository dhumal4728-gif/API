using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.QuotationRepository;
using Admin.Core.Domain.Model.Admin.VendorRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Vendor.Queries
{
    public class GetVendorPagingQuery : IRequest<CommandResult>
    {
        public  Pagination Pagination { get; set; }
    }

    public class GetVendorPagingHandler : IRequestHandler<GetVendorPagingQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly IVendorRepository _vendorRepository;

        public GetVendorPagingHandler(IVendorRepository vendorRepository,IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
            _vendorRepository= vendorRepository;

        }

        public async Task<CommandResult> Handle(GetVendorPagingQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _vendorRepository.PagingVendor(request.Pagination);
                return CommandResult.SuccessWithOutput(data);
            }
            catch (Exception ex)
            {
                 return CommandResult.Fail(ex.Message);
            }
        }
    }
}
