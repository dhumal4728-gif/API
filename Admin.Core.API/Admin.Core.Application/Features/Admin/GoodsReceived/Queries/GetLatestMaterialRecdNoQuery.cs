using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.GoodsReceived.Commands;
using Admin.Core.Application.Models.Admin.GoodsReceived;
using Admin.Core.Domain.Model.Admin.GoodsReceivedRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Infrastructure.Constants;
using System.Data;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Domain.Logging;
using Dapper;
using System.Linq;

namespace Admin.Core.Application.Features.Admin.GoodsReceived.Queries
{
    public class GetLatestMaterialRecdNoQuery : IRequest<CommandResult> { }

    public class GetLatestMaterialRecdNoHandler : IRequestHandler<GetLatestMaterialRecdNoQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetLatestMaterialRecdNoHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetLatestMaterialRecdNoQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync(SqlConstants.GoodReceived.SP_MaterialReceivedMaster, new { mode = "materialRecdNumber" }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(result.FirstOrDefault());
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
            }
            return null;
        }
    }
}
