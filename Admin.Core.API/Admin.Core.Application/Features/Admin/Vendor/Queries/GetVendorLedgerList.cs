using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Core;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Dapper;

namespace Admin.Core.Application.Features.Admin.Vendor.Queries
{
    public class GetVendorLedgerListQuery : IRequest<CommandResult>
    {
    }

    public class GetVendorLedgerListQueryHandler : IRequestHandler<GetVendorLedgerListQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;

        public GetVendorLedgerListQueryHandler(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task<CommandResult> Handle(GetVendorLedgerListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.Vendor.SP_VendorMaster, new
                    {
                        mode = "vendorLedgerList"
                    }, commandType: CommandType.StoredProcedure);

                    return CommandResult.SuccessWithOutput(result);
                }
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
                throw;
            }
        }
    }
}
