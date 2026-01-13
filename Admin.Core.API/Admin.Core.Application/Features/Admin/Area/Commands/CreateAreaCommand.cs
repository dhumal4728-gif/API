using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.Area;
using Admin.Core.Domain.Model.Admin.AreaRepository;
using Admin.Core.Infrastructure.Common;
using Admin.Core.Infrastructure.Constants;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Area.Commands
{
    public class CreateAreaCommand : IRequest<CommandResult>
    {
        public CreateAreaModel Model { get; set; }
    }

    public class CreateAreaHandler : IRequestHandler<CreateAreaCommand, CommandResult>
    {
        private readonly IAreaRepository _areaRepository;
        private readonly IExecutionContext _executionContext;
        private readonly IMapper _mapper;

        public CreateAreaHandler(IAreaRepository areaRepository, IExecutionContext executionContext, IMapper mapper)
        {
            _areaRepository = areaRepository;
            _executionContext = executionContext;
            _mapper = mapper;
        }

        public async Task<CommandResult> Handle(CreateAreaCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<AreaAggregate>(request.Model);
                result.CreatedBy = _executionContext?.User?.Claims?.FirstOrDefault(x => x?.Type == ClaimTypes.EmployeeCode)?.Value;
                await _areaRepository.Add(result);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
