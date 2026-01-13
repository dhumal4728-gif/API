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
    public class UpdateQuotationCommand : IRequest<CommandResult>
    {
        public UpdateQuotationModel Model { get; set; }
    }

    public class UpdateQuotationHandler : IRequestHandler<UpdateQuotationCommand, CommandResult>
    {
        private readonly IQuotationRepository _quotationRepository;
        private readonly ILog _log;
        private readonly IMapper _mapper;

        public UpdateQuotationHandler(ILog log, IMapper mapper, IQuotationRepository quotationRepository)
        {
            _quotationRepository = quotationRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(UpdateQuotationCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<QuotationAggregate>(request.Model);
                await _quotationRepository.UpdateQuotation(model);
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
