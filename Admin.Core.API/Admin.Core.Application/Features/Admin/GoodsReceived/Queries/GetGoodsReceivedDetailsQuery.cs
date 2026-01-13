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

namespace Admin.Core.Application.Features.Admin.GoodsReceived.Queries
{
    public class GetGoodsReceivedDetailsQuery : IRequest<CommandResult>
    {
        public int Id { get; set; }
        public int BranchId { get; set; }
    }

    public class GetGoodsReceivedDetailsHandler : IRequestHandler<GetGoodsReceivedDetailsQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetGoodsReceivedDetailsHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetGoodsReceivedDetailsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var materialReceivedResult = await connection.QueryMultipleAsync(SqlConstants.GoodReceived.SP_MaterialReceivedMaster,
                                    new
                                    {
                                        mode = "materialDetails",
                                        request.Id,
                                        request.BranchId
                                    }, commandType: CommandType.StoredProcedure);

                    var materialReceivedDetails = materialReceivedResult.ReadFirstOrDefault<dynamic>();

                    if (materialReceivedDetails != null)
                    {
                        materialReceivedDetails.GoodsReceivedItems = materialReceivedResult.Read<dynamic>().ToList();
                    }

                    return CommandResult.SuccessWithOutput(materialReceivedDetails);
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
