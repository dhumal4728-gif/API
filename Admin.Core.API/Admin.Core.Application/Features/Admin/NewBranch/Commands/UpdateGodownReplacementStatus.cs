using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.NewBranch.Commands
{
    public class UpdateGodownReplacementStatus : IRequest<CommandResult>
    {
        public int GodownId { get; set; } 
    }

    public class UpdateGodownReplacementStatusCommandHandler : IRequestHandler<UpdateGodownReplacementStatus, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public UpdateGodownReplacementStatusCommandHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(UpdateGodownReplacementStatus request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    connection.Execute(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        mode = "ApproveGodownByGM",
                        Id = request.GodownId,
                       

                    }, commandType: CommandType.StoredProcedure);
                    return CommandResult.Success;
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
