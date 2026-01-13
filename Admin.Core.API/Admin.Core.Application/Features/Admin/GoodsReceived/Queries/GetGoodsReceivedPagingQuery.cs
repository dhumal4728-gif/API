using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.GoodsReceivedRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Admin.Core.Infrastructure.Repositories.Admin;
using Dapper;
using MediatR;
using System;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.GoodsReceived.Queries
{
    public class GetGoodsReceivedPagingQuery : IRequest<CommandResult>
    {
        public Pagination Pagination { get; set; }
    }

    public class GetGoodsReceivedPagingHandler : IRequestHandler<GetGoodsReceivedPagingQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly IGoodsReceivedRepository _goodsReceivedRepository;
        private readonly ILog _log;

        public GetGoodsReceivedPagingHandler(IDbConnectionString dbConnectionString, IGoodsReceivedRepository goodsReceivedRepository,ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _goodsReceivedRepository = goodsReceivedRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetGoodsReceivedPagingQuery request, CancellationToken cancellationToken)
        {
            //try
            //{
            //    using (var connection = _dbConnectionString.GetConnection())
            //    {
            //        var mode = request.Pagination.LoginBranchId == 0 ? "paging" : "branchPaging";

            //        var goodsReceivedList = await connection.QueryAsync<dynamic>(SqlConstants.GoodReceived.SP_MaterialReceivedMaster,
            //                        new
            //                        {
            //                            mode,
            //                            request.Pagination.PageNumber,
            //                            request.Pagination.RowsPerPage,
            //                            request.Pagination.SearchText,
            //                            request.Pagination.SortDirection,
            //                            request.Pagination.SortProperty,
            //                            request.Pagination.FinancialYear,
            //                            BranchId = request.Pagination.LoginBranchId,
            //                            request.Pagination.CreatedBy
            //                        }, commandType: CommandType.StoredProcedure);
            //        return CommandResult.SuccessWithOutput(goodsReceivedList);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    _log.LogException(ex);
            //}
            //return CommandResult.SuccessWithOutput(Enumerable.Empty<CommandResult>());
            var mode = request.Pagination.LoginBranchId == 0 && request.Pagination.IsPOPaging
                       ? "POPaging"
                       : (request.Pagination.LoginBranchId == 0 ? "paging" : "branchPaging");

            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await _goodsReceivedRepository.GetPagedGoodsReceivedList(mode,request.Pagination.SearchText, request.Pagination.SortDirection,
                                                                     request.Pagination.SortProperty, request.Pagination.LoginBranchId,request.Pagination.FinancialYear, request.Pagination.CreatedBy,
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
