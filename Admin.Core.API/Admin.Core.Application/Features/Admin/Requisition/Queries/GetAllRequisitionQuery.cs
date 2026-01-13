using Admin.Core.Application.Common.Core;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Logging;
using AutoMapper;
using Admin.Core.Domain.Model.Admin.RequisitionRepository;

namespace Admin.Core.Application.Features.Admin.Requisition.Queries
{
    public class GetAllRequisitionQuery : IRequest<CommandResult>
    {
        public string FinancialYear { get; set; }
    }

    public class GetAllRequisitionHandler : IRequestHandler<GetAllRequisitionQuery, CommandResult>
    {
        private readonly IRequisitionRepository _requisitionRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public GetAllRequisitionHandler(IRequisitionRepository requisitionRepository, IMapper mapper, ILog log)
        {
            _requisitionRepository = requisitionRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetAllRequisitionQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _requisitionRepository.GetAllRequisition(request.FinancialYear);
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
