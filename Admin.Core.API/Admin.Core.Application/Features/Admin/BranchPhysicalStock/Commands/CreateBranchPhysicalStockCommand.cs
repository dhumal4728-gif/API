using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.BranchPhysicalStock;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.BranchPhysicalStock.Commands
{
    public class CreateBranchPhysicalStockCommand : IRequest<CommandResult>
    {
        public List<CreateBranchPhysicalStockModel> Model { get; set; }
    }

    public class CreateBranchPhysicalStockHandler : IRequestHandler<CreateBranchPhysicalStockCommand, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public CreateBranchPhysicalStockHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateBranchPhysicalStockCommand request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    foreach (var item in request.Model)
                    {
                        var dbParams = new DynamicParameters();
                        dbParams.Add("BranchId", item.BranchId);
                        dbParams.Add("CategoryId", item.CategoryId);
                        dbParams.Add("SubCategoryId", item.SubCategoryId);
                        dbParams.Add("ItemId", item.ItemId);
                        dbParams.Add("BranchStock", item.BranchStock);
                        dbParams.Add("PhysicalStock", item.PhysicalStock);
                        dbParams.Add("Difference", item.Difference);
                        dbParams.Add("StockMonth", item.StockMonth);
                        dbParams.Add("FinancialYear", item.FinancialYear);
                        dbParams.Add("IsActive", item.IsActive);
                        dbParams.Add("CreatedBy", item.CreatedBy);
                        dbParams.Add("mode", EnumHelper.GetEnumDescription(SqlMode.Insert));

                        await connection.ExecuteAsync(SqlConstants.Branch.SP_BranchPhysicalStockMaster, dbParams, commandType: CommandType.StoredProcedure);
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
