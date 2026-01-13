using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.UniqueAssetCode.Queries
{
    public class GetUniqueAssetCodeQuery : IRequest<CommandResult>
    {
        public string OrderNumber { get; set; }
    }

    public class GetUniqueAssetCodeHandler : IRequestHandler<GetUniqueAssetCodeQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetUniqueAssetCodeHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetUniqueAssetCodeQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var uniqueAssetCode = await connection.QueryAsync<dynamic>(SqlConstants.GoodReceived.SP_MaterialReceivedMaster, new
                    {
                        mode = "getUniqueAssetCode",
                        OrderNumber = request.OrderNumber
                    }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(uniqueAssetCode?.ToList());
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
