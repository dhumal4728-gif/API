using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.DispatchRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.DispatchRequest.Queries
{
    public class GetDispatchRequestPagingQuery : IRequest<CommandResult>
    {
        public Pagination Pagination { get; set; }
        //public int AdminId { get; set; }
    }

    public class GetDispatchRequestPagingHandler : IRequestHandler<GetDispatchRequestPagingQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;
        private readonly IDispatchRequestRepository _dispatchRequestRepository;

        public GetDispatchRequestPagingHandler(IDbConnectionString dbConnectionString, ILog log , IDispatchRequestRepository dispatchRequestRepository )
        {
            _dbConnectionString = dbConnectionString;
            _dispatchRequestRepository = dispatchRequestRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetDispatchRequestPagingQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    //var dispatchList = await connection.QueryAsync<dynamic>(SqlConstants.DispatchRequest.SP_DispatchRequestMaster, new
                    //{
                    //    mode = "paging",
                    //    request.Pagination.PageNumber,
                    //    request.Pagination.RowsPerPage,
                    //    request.Pagination.SearchText,
                    //    request.Pagination.SortDirection,
                    //    request.Pagination.SortProperty,
                    //    request.Pagination.FinancialYear,
                    //    request.Pagination.
                    //}, commandType: CommandType.StoredProcedure);
                    //
                    var dispatchList = await _dispatchRequestRepository.GetPagedDispatchRequestList(request.Pagination.SearchText, request.Pagination.SortDirection,
                                                                   request.Pagination.SortProperty, request.Pagination.FinancialYear, request.Pagination.userRoleIds,
                                                                   request.Pagination.CurrentPage, request.Pagination.PerPage);
                    return CommandResult.SuccessWithOutput(dispatchList);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
            }
            return null;
        }
    }
}
