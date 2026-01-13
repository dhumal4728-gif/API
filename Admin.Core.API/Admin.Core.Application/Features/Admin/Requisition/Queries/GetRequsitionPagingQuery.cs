using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.RequisitionRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Admin.Core.Infrastructure.Repositories.Admin;
using Dapper;
using ExcelDataReader.Log;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Requisition.Queries
{
    public class GetRequisitionPagingQuery : IRequest<CommandResult>
    {
        public Pagination Pagination { get; set; }
    }

    internal class GetRequisitionPagingHandler : IRequestHandler<GetRequisitionPagingQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly IRequisitionRepository _requisitionRepository;
       // private readonly ILog _log;

        public GetRequisitionPagingHandler(IDbConnectionString dbConnectionString, IRequisitionRepository requisitionRepository)
        {
            _dbConnectionString = dbConnectionString;
            _requisitionRepository = requisitionRepository;
            //_log = log;
        }

        public async Task<CommandResult> Handle(GetRequisitionPagingQuery request, CancellationToken cancellationToken)
        {
            //try
            //{
            //    using (var connection = _dbConnectionString.GetConnection())
            //    {
            //        var goodsReceivedList = await connection.QueryAsync<dynamic>(SqlConstants.Requisition.SP_RequisitionMaster, new
            //        {
            //            mode = nameof(SqlMode.Paging),
            //            request.Pagination.PageNumber,
            //            request.Pagination.RowsPerPage,
            //            request.Pagination.SearchText,
            //            request.Pagination.SortDirection,
            //            request.Pagination.SortProperty,
            //            BranchId = request.Pagination.LoginBranchId
            //        }, commandType: CommandType.StoredProcedure);
            //        return CommandResult.SuccessWithOutput(goodsReceivedList);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    _log.LogException(ex);
            //}
            //return CommandResult.SuccessWithOutput(Enumerable.Empty<CommandResult>());
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await _requisitionRepository.GetPagedRequisitionList( request.Pagination.SearchText, request.Pagination.SortDirection,
                                                                     request.Pagination.SortProperty, request.Pagination.FinancialYear, request.Pagination.LoginBranchId,
                                                                     request.Pagination.CurrentPage, request.Pagination.PerPage);
                    return CommandResult.SuccessWithOutput(result);
                }
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message); 

                throw;
            }
        }
    }
}
