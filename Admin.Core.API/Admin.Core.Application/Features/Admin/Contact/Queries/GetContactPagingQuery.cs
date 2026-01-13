using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Core;
using Admin.Core.Domain.Model.Admin.ContactRepository;
using Admin.Core.Domain.Model.Admin.QuotationRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Contact.Queries
{
    public class GetContactPagingQuery: IRequest<CommandResult>
    {
        public Pagination Pagination { get; set; }
    }

    public class GetContactPagingHandler : IRequestHandler<GetContactPagingQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly IContactRepository _contactRepository;

        public GetContactPagingHandler(IContactRepository contactRepository, IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
            _contactRepository = contactRepository;
        }

        public async Task<CommandResult> Handle(GetContactPagingQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _contactRepository.PagingContact(request.Pagination);
                return CommandResult.SuccessWithOutput(data);
            }
            catch (Exception ex)
            {
                 return CommandResult.Fail(ex.Message);
            }
        }
    }
}
