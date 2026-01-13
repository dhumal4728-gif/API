using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.NewBranch.Queries
{
    public class GetUsersNewBranchQuery : IRequest<CommandResult>
    {
        public string CreatedBy { get; set; }
        public bool IsAdmin { get; set; }

    }

    internal sealed class GetUsersNewBranchQueryHandler : IRequestHandler<GetUsersNewBranchQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetUsersNewBranchQueryHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetUsersNewBranchQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var newBranchObj = await connection.QueryMultipleAsync(SqlConstants.Branch.SP_NewBranchMaster, new
                    {
                        mode = "newBranchListForUser",
                        createdBy = request.CreatedBy,
                        IsAdmin = request.IsAdmin

                    }, commandType: CommandType.StoredProcedure);

                    var newBranchList = newBranchObj.Read<dynamic>().ToList();


                    return CommandResult.SuccessWithOutput(newBranchList);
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
