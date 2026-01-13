using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.QuotationRepository;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Quotation.Commands
{
    public class RemoveQuotationCommand : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class RemoveQuotationHandler : IRequestHandler<RemoveQuotationCommand, CommandResult>
    {
        private readonly IQuotationRepository _quotationRepository;
        private readonly ILog _log;

        public RemoveQuotationHandler(ILog log, IQuotationRepository quotationRepository)
        {
            _quotationRepository = quotationRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(RemoveQuotationCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _quotationRepository.RemoveQuotation(request.Id);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
