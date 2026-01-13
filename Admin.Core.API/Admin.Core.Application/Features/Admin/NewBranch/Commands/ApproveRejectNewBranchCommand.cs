using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.NewBranch.Commands;

public class ApproveRejectNewBranchCommand : IRequest<CommandResult>
{
    public int StatusId { get; set; }
    public int BranchId { get; set; }
    public int BranchCode { get; set; }
    public string Remarks { get; set; }
}

internal sealed class ApproveRejectNewBranchHandler : IRequestHandler<ApproveRejectNewBranchCommand, CommandResult>
{
    private readonly IDbConnectionString _dbConnectionString;
    private readonly ILog _log;

    public ApproveRejectNewBranchHandler(IDbConnectionString dbConnectionString, ILog log)
    {
        _dbConnectionString = dbConnectionString;
        _log = log;
    }

    public async Task<CommandResult> Handle(ApproveRejectNewBranchCommand request, CancellationToken cancellationToken)
    {
        try
        {
            using (var connection = _dbConnectionString.GetConnection())
            {
                  connection.Execute(SqlConstants.Branch.SP_NewBranchMaster, new
                {
                    mode = "approval",
                    Id = request.BranchId,
                    request.StatusId,
                    request.BranchCode,
                    request.Remarks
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