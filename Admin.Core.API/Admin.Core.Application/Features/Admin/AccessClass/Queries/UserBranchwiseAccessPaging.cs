using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.DispatchRequest.Queries;
using Admin.Core.Domain.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.AcessClassRepository;
using Admin.Core.Domain.Model.Admin.DispatchRepository;
using Admin.Core.Domain.Model.Transaction.BillBookingRepository;
using Admin.Core.Infrastructure.Connection;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Transaction.BillBooking.Queries
{
    public class UserBranchwiseAccessPagingQuery : IRequest<CommandResult>
    {
        public Pagination Pagination { get; set; }
        public string AccessType { get; set; }
    }

    public class GetAccessClassHandler : IRequestHandler<UserBranchwiseAccessPagingQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;
        private readonly IAcessClassRepositroy _accessClassRepository;

        public GetAccessClassHandler(IDbConnectionString dbConnectionString, ILog log, IAcessClassRepositroy acessClassRepositroy)
        {
            _dbConnectionString = dbConnectionString;
            _accessClassRepository = acessClassRepositroy;
            _log = log;
        }

        public async Task<CommandResult> Handle(UserBranchwiseAccessPagingQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {

                    var userBranchwiseAccessList = await _accessClassRepository.GetUserBranchwiseAccessPaging(request.Pagination.SearchText, request.Pagination.SortDirection,
                                                                   request.Pagination.SortProperty,
                                                                   request.Pagination.CurrentPage, request.Pagination.PerPage,request.AccessType);
                    return CommandResult.SuccessWithOutput(userBranchwiseAccessList);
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
