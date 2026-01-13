using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.UniqueAssetCode.Queries
{
    public class GetUniqueAssetCodePagingQuery : IRequest<CommandResult>
    {
     }

    internal class GetUniqueAssetCodePagingHandler : IRequestHandler<GetUniqueAssetCodePagingQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetUniqueAssetCodePagingHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetUniqueAssetCodePagingQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var results = await connection.QueryAsync(SqlConstants.DispatchRequest.SP_UniqueAssetCodeMaster, new
                    {
                         mode = "getItemUACCode"
                    }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(results);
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
