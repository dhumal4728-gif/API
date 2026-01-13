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

namespace Admin.Core.Application.Features.Admin.NewBranch.Queries
{
    public class GetNewBranchItemListQuery : IRequest<CommandResult>
    {
        public string BranchType { get; set; }
    }

    internal sealed class GetNewBranchItemListHandler : IRequestHandler<GetNewBranchItemListQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetNewBranchItemListHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetNewBranchItemListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var newBranchItemList = await connection.QueryAsync<dynamic>(SqlConstants.Branch.SP_NewBranchMaster, new
                    {
                        mode = "newBranchItemList",
                        request.BranchType
                    }, commandType: CommandType.StoredProcedure);

                    return CommandResult.SuccessWithOutput(newBranchItemList.ToList());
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
