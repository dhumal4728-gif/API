using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.Quotation;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.QuotationRepository;
using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Quotation.Commands
{
    public class CreateQuotationCommand : IRequest<CommandResult>
    {
        public CreateQuotationModel Model { get; set; }
    }

    public class CreateQuotationHandler : IRequestHandler<CreateQuotationCommand, CommandResult>
    {
        private readonly IQuotationRepository _quotationRepository;
        private readonly ILog _log;
        private readonly IMapper _mapper;

        public CreateQuotationHandler(ILog log, IMapper mapper, IQuotationRepository quotationRepository)
        {
            _quotationRepository = quotationRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateQuotationCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<QuotationAggregate>(request.Model);
                var quotationId = await _quotationRepository.AddQuotation(model);
                return CommandResult.SuccessWithOutput(quotationId);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
