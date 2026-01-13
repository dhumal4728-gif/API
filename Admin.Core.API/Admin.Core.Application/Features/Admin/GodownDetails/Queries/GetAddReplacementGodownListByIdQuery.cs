using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Model.Admin.GodownDetailRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Logging;

namespace Admin.Core.Application.Features.Admin.GodownDetails.Queries
{

    public class GetAddReplacementGodownListByIdQuery : IRequest<CommandResult>
    {
        public int BranchId { get; set; }
        public int GodownId { get; set; }
    }

    public class GetAddReplacementGodownListByIdHandler : ExceptionParam, IRequestHandler<GetAddReplacementGodownListByIdQuery, CommandResult>
    {
        private readonly IGodownDetailRepository _godownDetailRepository;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly ILog _log;

        public GetAddReplacementGodownListByIdHandler(IGodownDetailRepository godownDetailRepository, IMapper mapper, IMediator mediator, ILog log)
        {
            _godownDetailRepository = godownDetailRepository;
            _mediator = mediator;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetAddReplacementGodownListByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _godownDetailRepository.GetAddReplacementGodownListById(request.BranchId, request.GodownId);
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
