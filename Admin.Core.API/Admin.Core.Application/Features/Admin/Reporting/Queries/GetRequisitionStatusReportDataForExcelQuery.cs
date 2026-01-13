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
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Reporting.Queries
{
    public class GetRequisitionStatusReportDataForExcelQuery : IRequest<CommandResult>
    {
        public int AdminId { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public int isForStore { get; set; }

    }

    internal class GetRequisitionStatusReportDataForExcelQueryHandler : IRequestHandler<GetRequisitionStatusReportDataForExcelQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly IExecutionContext _executionContext;
        private readonly ILog _log;

        public GetRequisitionStatusReportDataForExcelQueryHandler(IDbConnectionString dbConnectionString, IExecutionContext executionContext, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _executionContext = executionContext;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetRequisitionStatusReportDataForExcelQuery request, CancellationToken cancellationToken)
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
                        IsForStore = request.isForStore,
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
                    data = GenerateRequisitionStatusReport(dispatchModel);

                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
            return CommandResult.SuccessWithOutput(data);
        }

        public class DispatchRequestModel
        {
            public int Id { get; set; }
            public string PurchaseType { get; set; }
            public int RequisitionId { get; set; }
            public string RequisitionNumber { get; set; }
            public int BranchId { get; set; }
            public int LoginBranchId { get; set; }
            public string DocketGcNumber { get; set; }
            public double TotalItemAmt { get; set; }
            public int ApprovedBy { get; set; }
            public int StatusId { get; set; }
            public string Remarks { get; set; }
            public string CreatedBy { get; set; }
            public string CreatedOn { get; set; }
            public string ModifiedBy { get; set; }
            public string ModifiedOn { get; set; }
            public string FinancialYear { get; set; }
            public int TotalCount { get; set; }
            public int TotalRecords { get; set; }
            public string Department { get; set; }
            public bool IsMultipleBranchDispatch { get; set; }
            public int RequisitionStatus { get; set; }
            public string ChallanNumber { get; set; }
            public List<DispatchRequestItemModel> DispatchRequestItems { get; set; }

            //Properties used for Dispatch Details
            public string RequisitionDate { get; set; }
            public string RequisitionName { get; set; }
            public string RequisitionDesignation { get; set; }
            public string BranchName { get; set; }
            public string BranchArea { get; set; }
            public string BranchAddress { get; set; }
            public string BranchType { get; set; }
            public string BranchContact { get; set; }
            public string BranchEmail { get; set; }
            public string FullName { get; set; }
            public string StatusDescription { get; set; }
            public string PendingApprovalAt { get; set; }
            public string DispatchedOn { get; set; }
            public string RequisitionApprovedOn { get; set; }
            public string RequisitionApprovedBy { get; set; }
            public bool IsVisitingCardRequest { get; set; }
            public int ContactId { get; set; }
            public string MRNCompletedOn { get; set; }
        }

        public class DispatchRequestItemModel
        {
            public int Id { get; set; }
            public int DispatchRequestId { get; set; }
            public string AssetCode { get; set; }
            public string UniqueAssetCode { get; set; }
            public int CategoryId { get; set; }
            public int ItemId { get; set; }
            public int StatusId { get; set; }
            public int OrderQuantity { get; set; }
            public int GMQuantity { get; set; }
            public int DispatchQuantity { get; set; }
            public string Remarks { get; set; }
            public int RequestType { get; set; }
            public string ChallanNumber { get; set; }
            public bool IsChallanPrinted { get; set; }
            public string CreatedBy { get; set; }
            public string CreatedOn { get; set; }
            public string ModifiedBy { get; set; }
            public string ModifiedOn { get; set; }

            //Properties used for Dispatch Details
            public int BranchId { get; set; }
            public int SubCategoryId { get; set; }
            public int BranchOpeningStock { get; set; }
            public string CategoryName { get; set; }
            public string SubCategoryName { get; set; }
            public string ItemName { get; set; }
            public long ItemStock { get; set; }
            public int AdminId { get; set; }
            public int ApprovalOfficerId { get; set; }
            public string DocketGcNumber { get; set; }
            public int RequisitionId { get; set; }
            public string PurchaseType { get; set; }
            public string RequisitionRemarks { get; set; }
            public string Status { get; set; }
            public float PerUnitPrice { get; set; } 
            public float DispatchValue { get; set; }
            public string DocketGCDate { get; set; }


        }


        public dynamic GenerateRequisitionStatusReport(List<DispatchRequestModel> requisitionModel)
        {
            var dispatchItems = new List<DispatchRequestItemModel>();

            // Collect DispatchItems
            foreach (var requisitionItem in requisitionModel)
            {
                var dispatchDetailsRow = requisitionItem.DispatchRequestItems
                    .Where(x => x.RequisitionId == requisitionItem.RequisitionId && x.DispatchRequestId != 0)
                    .ToList();

                if (dispatchDetailsRow.Count == 0)
                {
                    dispatchDetailsRow = requisitionItem.DispatchRequestItems
                        .Where(x => x.RequisitionId == requisitionItem.RequisitionId && x.DispatchRequestId == 0)
                        .ToList();
                }

                dispatchDetailsRow.ForEach(x => dispatchItems.Add(x));
            }
                
            // Combine Requisition and Dispatch data
            var combinedResults = (from requisition in requisitionModel
                                   join dispatch in dispatchItems on requisition.RequisitionId equals dispatch.RequisitionId
                                   select new
                                   {
                                       requisition.RequisitionNumber,
                                       requisition.RequisitionName,
                                       requisition.RequisitionApprovedOn,
                                       requisition.MRNCompletedOn,
                                       requisition.BranchName,
                                       requisition.PendingApprovalAt,
                                       dispatch.CategoryName,
                                       dispatch.SubCategoryName,
                                       dispatch.ItemName,
                                       dispatch.OrderQuantity,
                                       dispatch.DispatchQuantity,
                                       requisition.DocketGcNumber,
                                       dispatch.IsChallanPrinted,
                                       dispatch.ChallanNumber,
                                       RequisitionStatus = requisition.StatusDescription,
                                       DispatchStatus = dispatch.Status,
                                       dispatch.Remarks,
                                       DispatchedOn = dispatch.CreatedOn,
                                       requisition.CreatedBy,
                                       RequisitionOn = requisition.CreatedOn,
                                       PerUnitPrice = dispatch.PerUnitPrice,
                                       DispatchValue = dispatch.DispatchValue,
                                       DocketGCDate = (requisition.DocketGcNumber != null && requisition.DocketGcNumber != "") ? dispatch.DocketGCDate : ""

                                   }).ToList();
            
            return combinedResults;




        }

        }

    }
