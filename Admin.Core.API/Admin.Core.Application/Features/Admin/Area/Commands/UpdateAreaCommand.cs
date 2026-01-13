using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.Area;
using Admin.Core.Domain.Model.Admin.AreaRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Infrastructure.Common;
using System.Linq;
using Admin.Core.Infrastructure.Constants;

namespace Admin.Core.Application.Features.Admin.Area.Commands
{
    public class UpdateAreaCommand : IRequest<CommandResult>
    {
        public UpdateAreaModel Model { get; set; }
    }

    public class UpdateAreaHandler : IRequestHandler<UpdateAreaCommand, CommandResult>
    {
        private readonly IAreaRepository _areaRepository;
        private readonly IExecutionContext _executionContext;
        private readonly IMapper _mapper;

        public UpdateAreaHandler(IAreaRepository areaRepository, IExecutionContext executionContext, IMapper mapper)
        {
            _areaRepository = areaRepository;
            _executionContext = executionContext;
            _mapper = mapper;
        }

        public async Task<CommandResult> Handle(UpdateAreaCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<AreaAggregate>(request.Model);
                result.ModifiedBy = _executionContext?.User?.Claims?.FirstOrDefault(x => x?.Type == ClaimTypes.EmployeeCode)?.Value;
                await _areaRepository.Update(result);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
