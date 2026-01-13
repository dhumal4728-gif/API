using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Common;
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
using static Admin.Core.Application.Features.Admin.Reporting.Queries.GetRequisitionStatusReportDataForExcelQueryHandler;

namespace Admin.Core.Application.Features.Admin.Reporting.Queries
{
    public class GetRequisitionStatusListQuery : IRequest<CommandResult>
    {
        public int AdminId { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string SearchText { get; set; }
        public int isForStore { get; set; }


    }

    internal class GetRequisitionStatusListHandler : IRequestHandler<GetRequisitionStatusListQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly IExecutionContext _executionContext;
        private readonly ILog _log;

        public GetRequisitionStatusListHandler(IDbConnectionString dbConnectionString, IExecutionContext executionContext, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _executionContext = executionContext;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetRequisitionStatusListQuery request, CancellationToken cancellationToken)
        {
            var dispatchModel = new List<DispatchRequestModel>();
            dynamic data;
            try
            {

                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dispatchListModel = await connection.QueryMultipleAsync(SqlConstants.Requisition.SP_RequisitionMaster, new
                    {
                        mode = "adminUserRequisitionStatusList",
                        request.FromDate,
                        request.ToDate,
                        request.AdminId,
                        searchText = request.SearchText,
                        isForStore = request.isForStore,
                        CreatedBy = _executionContext?.User?.Claims?.FirstOrDefault(x => x?.Type == ClaimTypes.EmployeeCode)?.Value
                    }, commandType: CommandType.StoredProcedure);

 
                    dispatchModel = dispatchListModel.Read<DispatchRequestModel>().ToList();

                    if (dispatchModel != null && dispatchModel.Count > 0)
                    {
                        var dispatchRequestItemModel = dispatchListModel.Read<DispatchRequestItemModel>().ToList();

                        if (dispatchRequestItemModel != null && dispatchRequestItemModel.Count > 0)
                        {
                            for (int i = 0; i < dispatchModel.Count; i++)
                            {
                                dispatchModel[i].DispatchRequestItems = dispatchRequestItemModel.Where(x => x.RequisitionId == dispatchModel[i].RequisitionId).ToList();
                            }
                        }
                    }

                    //if (!string.IsNullOrEmpty(request.SearchText))
                    //{
                    //    dispatchModel = dispatchModel
                    //        .Where(x => x.RequisitionNumber.ToString().Contains(request.SearchText) || 
                    //                    x.BranchName.ToString().Contains(request.SearchText) ||
                    //                     x.RequisitionName.ToString().Contains(request.SearchText) ||
                    //                     x.DocketGcNumber.ToString().Contains(request.SearchText) ||
                    //                     x.CreatedBy.ToString().Contains(request.SearchText) ||
                    //                     x.CreatedOn.ToString().Contains(request.SearchText)  
                                      
                    //                    ).ToList();
                    //}

                    return CommandResult.SuccessWithOutput(dispatchModel);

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

