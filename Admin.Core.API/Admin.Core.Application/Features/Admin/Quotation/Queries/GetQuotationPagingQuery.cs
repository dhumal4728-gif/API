using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.Quotation.Commands;
using Admin.Core.Application.Models.Admin.Quotation;
using Admin.Core.Domain.Model.Admin.QuotationRepository;
using AutoMapper;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using System;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Core;

namespace Admin.Core.Application.Features.Admin.Quotation.Queries
{
    public class GetQuotationPagingQuery : IRequest<CommandResult>
    {
        public Pagination Model { get; set; }
    }

    public class GetQuotationPagingQueryHandler : IRequestHandler<GetQuotationPagingQuery, CommandResult>
    {
        private readonly IQuotationRepository _quotationRepository;
        private readonly ILog _log;
        private readonly IMapper _mapper;

        public GetQuotationPagingQueryHandler(ILog log, IMapper mapper, IQuotationRepository quotationRepository)
        {
            _quotationRepository = quotationRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetQuotationPagingQuery request, CancellationToken cancellationToken)
        {
            try
            { 
                var data = await _quotationRepository.PagingQuotation(request.Model);
                return CommandResult.SuccessWithOutput(data);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}