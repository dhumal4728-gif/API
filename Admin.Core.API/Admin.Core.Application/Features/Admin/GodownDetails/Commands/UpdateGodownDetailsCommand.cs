using Admin.Core.Application.Common.Core;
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
    public class UpdateGodownDetailsCommand : IRequest<CommandResult>
    {
        public UpdateGodownDetailsModel Model { get; set; }
    }

    public class UpdateGodownDetailsHandler : IRequestHandler<UpdateGodownDetailsCommand, CommandResult>
    {
        private readonly IGodownDetailRepository _godownDetailRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public UpdateGodownDetailsHandler(IGodownDetailRepository godownDetailRepository, IMapper mapper, ILog log)
        {
            _godownDetailRepository = godownDetailRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(UpdateGodownDetailsCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<GodownDetailAggregate>(request.Model);
                await _godownDetailRepository.UpdateGodownDetails(result);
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
