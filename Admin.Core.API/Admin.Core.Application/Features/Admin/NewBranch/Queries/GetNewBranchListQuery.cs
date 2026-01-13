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
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.NewBranch.Queries;

public class GetNewBranchListQuery : IRequest<CommandResult>
{
    public int ApprovalOfficerId { get; set; }
    public int AdminOfficerId { get; set; }
    public int BranchId { get; set; }

}

internal sealed class GetNewBranchListHandler : IRequestHandler<GetNewBranchListQuery, CommandResult>
{
    private readonly IDbConnectionString _dbConnectionString;
    private readonly ILog _log;

    public GetNewBranchListHandler(IDbConnectionString dbConnectionString, ILog log)
    {
        _dbConnectionString = dbConnectionString;
        _log = log;
    }

    public async Task<CommandResult> Handle(GetNewBranchListQuery request, CancellationToken cancellationToken)
    {
        try
        {
            using (var connection = _dbConnectionString.GetConnection())
            {
                var newBranchObj = await connection.QueryMultipleAsync(SqlConstants.Branch.SP_NewBranchMaster, new
                {
                    mode = EnumHelper.GetEnumDescription(SqlMode.All),
                    request.ApprovalOfficerId,
                    request.AdminOfficerId,
                    id = request.BranchId
                }, commandType: CommandType.StoredProcedure);

                var newBranchList = newBranchObj.Read<dynamic>().ToList();

                if (newBranchList.Count() > 0)
                {
                    var newBranchEmployees = newBranchObj.Read<dynamic>().ToList();
                    var newBranchRequisition = new List<dynamic>();
                    var newBranchRequisitionItems = new List<dynamic>();
                    var newBranchGodownDetails = new List<dynamic>();
                    var newBranchGodownOwnerDetails = new List<dynamic>();

                    if (request.ApprovalOfficerId != 0)
                    {
                        newBranchRequisition = newBranchObj.Read<dynamic>().ToList();
                        newBranchRequisitionItems = newBranchObj.Read<dynamic>().ToList();
                        newBranchGodownDetails = newBranchObj.Read<dynamic>().ToList();
                        newBranchGodownOwnerDetails = newBranchObj.Read<dynamic>().ToList();
                    }
                    foreach (var branch in newBranchList)
                    {
                        branch.NewBranchContactModel = newBranchEmployees.Where(x => x.BranchId == branch.Id).ToList();
                        if (request.ApprovalOfficerId != 0)
                        {
                            branch.NewBranchRequsitionModel = newBranchRequisition.Where(x => x.BranchId == branch.Id).FirstOrDefault();
                            branch.NewBranchRequsitionModel.RequisitionItems = newBranchRequisitionItems.Where(x => x.RequisitionId == branch.NewBranchRequsitionModel?.Id).ToList();
                            if (newBranchGodownDetails != null && newBranchGodownDetails.Count > 0 && newBranchGodownDetails.Any(x => x.BranchId > 0))
                            {
                                branch.GodownDetailModel = newBranchGodownDetails.Where(x => x.BranchId == branch.Id).FirstOrDefault();
                                branch.GodownDetailModel.OwnerDetails = newBranchGodownOwnerDetails.Where(x => x.BranchId == branch.Id && x.GodownId == branch.GodownDetailModel.Id).ToList();
                            }
                        }
                    }
                }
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

