using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Transaction.CaseIdRepository;
using Admin.Core.Infrastructure.Connection;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Transaction.CaseId.Queries
{
    public class GetCaseIdPagingQuery : IRequest<CommandResult>
    {
        public Pagination Pagination { get; set; }
    }

    public class GetCaseIdPagingHandler : IRequestHandler<GetCaseIdPagingQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;
        private readonly ICaseIdRepository _caseIdRepository;

        public GetCaseIdPagingHandler(IDbConnectionString dbConnectionString, ILog log, ICaseIdRepository caseIdRepository)
        {
            _dbConnectionString = dbConnectionString;
            _caseIdRepository = caseIdRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetCaseIdPagingQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
 
                    var caseIdList = await _caseIdRepository.GetPagedCaseIdList(request.Pagination.SearchText, request.Pagination.SortDirection,
                                                                   request.Pagination.SortProperty, request.Pagination.FinancialYear,
                                                                   request.Pagination.CurrentPage, request.Pagination.PerPage, 
                                                                   request.Pagination.CaseIdType, request.Pagination.StatusId);
                    return CommandResult.SuccessWithOutput(caseIdList);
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
