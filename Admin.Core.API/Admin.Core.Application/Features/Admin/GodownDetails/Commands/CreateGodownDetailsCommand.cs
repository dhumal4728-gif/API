using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.GodownDetails.Queries;
using Admin.Core.Application.Models.Admin.GodownDetails;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.GodownDetailRepository;
using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.GodownDetails.Commands
{
    public class CreateGodownDetailsCommand : IRequest<CommandResult>
    {
        public CreateGodownDetailsModel Model { get; set; }
        public string GodownTransactionType { get; set; }
    }

    public class CreateGodownDetailsHandler : IRequestHandler<CreateGodownDetailsCommand, CommandResult>
    {
        private readonly IGodownDetailRepository _godownDetailRepository;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly ILog _log;

        public CreateGodownDetailsHandler(IGodownDetailRepository godownDetailRepository, IMapper mapper, IMediator mediator, ILog log)
        {
            _godownDetailRepository = godownDetailRepository;
            _mediator = mediator;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateGodownDetailsCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var isRequestPresent = await _mediator.Send(new CheckIfGodownRequestExistsQuery
                {
                    BranchId = request.Model.BranchId,
                    RoomTypeId = request.Model.RoomType,
                    ReplacementGodownId = request.Model.replaceGodown
                });
                if (isRequestPresent.IsSuccess)
                {
                    var result = _mapper.Map<GodownDetailAggregate>(request.Model);
                    await _godownDetailRepository.AddGodownDetails(result, request.GodownTransactionType);
                    return CommandResult.Success;
                }
                return CommandResult.Fail(isRequestPresent.FailureReason);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
