using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.GoodsReceived;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.UniqueAssetCode.Commands
{
    public class CreateUniqueAssetCodeCommand : IRequest<CommandResult>
    {
        public CreateUniqueAssetCodeModel Model { get; set; }
    }

    public class CreateUniqueAssetCodeHandler : IRequestHandler<CreateUniqueAssetCodeCommand, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public CreateUniqueAssetCodeHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateUniqueAssetCodeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    for (int itemCountIndex = 0; itemCountIndex < request.Model.ItemCount; itemCountIndex++)
                    {
                        var dynamicParams = new DynamicParameters();
                        dynamicParams.Add("CategoryId", request.Model.CategoryId);
                        dynamicParams.Add("SubCategoryId", request.Model.SubCategoryId);
                        dynamicParams.Add("ItemId", request.Model.ItemId);
                        dynamicParams.Add("TotalQuantity", request.Model.ItemCount);
                        dynamicParams.Add("ReceivedQuantity", request.Model.ItemCount);
                        dynamicParams.Add("DamagedQuantity", 0);
                        dynamicParams.Add("ShortQuantity", 0);
                        dynamicParams.Add("ItemCode", request.Model.ItemCode);
                        dynamicParams.Add("SerialNo", string.Empty);
                        dynamicParams.Add("IsUnderWarranty", string.Empty);
                        dynamicParams.Add("WarrantyFromDate", string.Empty);
                        dynamicParams.Add("WarrantyToDate", string.Empty);
                        dynamicParams.Add("FinancialYear", request.Model.FinancialYear);
                        dynamicParams.Add("OrderNumber", string.Empty);
                        dynamicParams.Add("CreatedBy", request.Model.CreatedBy);
                        await connection.ExecuteAsync(SqlConstants.GoodReceived.SP_GenerateUniqueAssetCode, dynamicParams, commandType: CommandType.StoredProcedure);
                    }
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
