using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.GodownDetails.Queries;
using Admin.Core.Application.Models.Admin.GodownDetails;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.GodownDetailRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.GodownDetails.Commands
{
     public class GetAddReplaceGodownAdminApprovalCommand : IRequest<CommandResult>
    {
        public CreateGodownDetailsModel Model { get; set; }
    }

    public class GetAddReplaceGodownAdminApprovalHandler : IRequestHandler<GetAddReplaceGodownAdminApprovalCommand, CommandResult>
    {
        private readonly IGodownDetailRepository _godownDetailRepository;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly ILog _log;

        public GetAddReplaceGodownAdminApprovalHandler(IGodownDetailRepository godownDetailRepository, IMapper mapper, IMediator mediator, ILog log)
        {
            _godownDetailRepository = godownDetailRepository;
            _mediator = mediator;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetAddReplaceGodownAdminApprovalCommand request, CancellationToken cancellationToken)
        {
            try
            {
                    var result = _mapper.Map<GodownDetailAggregate>(request.Model);
                    await _godownDetailRepository.GetAddReplaceGodownAdminApprovale(result);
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
