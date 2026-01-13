using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.QuotationRepository;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Quotation.Queries
{
    public class GetAllQuotationQuery : IRequest<CommandResult>
    {
        public string FinancialYear { get; set; }
    }

    public class GetAllQuotationHandler : IRequestHandler<GetAllQuotationQuery, CommandResult>
    {
        private readonly IQuotationRepository _quotationRepository;
        private readonly ILog _log;

        public GetAllQuotationHandler(IQuotationRepository quotationRepository, ILog log)
        {
            _quotationRepository = quotationRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetAllQuotationQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _quotationRepository.GetAllQuotation(request.FinancialYear);
                return CommandResult.SuccessWithOutput(model);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
