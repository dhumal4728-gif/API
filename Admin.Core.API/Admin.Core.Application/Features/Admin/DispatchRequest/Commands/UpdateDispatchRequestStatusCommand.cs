using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.DispatchRequest;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.DispatchRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using AutoMapper;
using Dapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.DispatchRequest.Commands
{
    public class UpdateDispatchRequestStatusCommand : IRequest<CommandResult>
    {
        public List<UpdateDispatchRequestStatusModel> Model { get; set; }
        public bool IsMultipleBranchDispatch { get; set; }
    }

    public class UpdateDispatchRequestStatusHandler : IRequestHandler<UpdateDispatchRequestStatusCommand, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public UpdateDispatchRequestStatusHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(UpdateDispatchRequestStatusCommand request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    foreach (var dispatchItem in request.Model)
                    {
                        var dispatchItemParams = new DynamicParameters();
                        dispatchItemParams.Add("DispatchRequestId", dispatchItem.DispatchRequestId);
                        dispatchItemParams.Add("CategoryId", dispatchItem.CategoryId);
                        dispatchItemParams.Add("SubCategoryId", dispatchItem.SubCategoryId);
                        dispatchItemParams.Add("ItemId", dispatchItem.ItemId);
                        dispatchItemParams.Add("RequisitionId", dispatchItem.RequisitionId);
                        dispatchItemParams.Add("StatusId", dispatchItem.StatusId);
                        dispatchItemParams.Add("BranchId", dispatchItem.BranchId);
                        dispatchItemParams.Add("DispatchQuantity", dispatchItem.DispatchQuantity);
                        dispatchItemParams.Add("DocketGcNumber", dispatchItem.DocketGcNumber);
                        dispatchItemParams.Add("PurchaseType", dispatchItem.PurchaseType);
                        dispatchItemParams.Add("ModifiedBy", dispatchItem.ModifiedBy);

                        dispatchItemParams.Add("IsMultiplBranchDispatch", request.IsMultipleBranchDispatch);
                        dispatchItemParams.Add("mode", EnumHelper.GetEnumDescription(SqlMode.Update));

                        await connection.ExecuteAsync(SqlConstants.DispatchRequest.SP_UpdateDispatchRequestStatus, dispatchItemParams, commandType: CommandType.StoredProcedure);
                    }

                    await connection.ExecuteAsync(SqlConstants.DispatchRequest.SP_UpdateDispatchRequestStatus, new
                    {
                        mode = "statusUpdate",
                        RequisitionId = request.Model.Select(x => x.RequisitionId).FirstOrDefault(),
                        DispatchRequestId = request.Model.Select(x => x.DispatchRequestId).FirstOrDefault(),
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
