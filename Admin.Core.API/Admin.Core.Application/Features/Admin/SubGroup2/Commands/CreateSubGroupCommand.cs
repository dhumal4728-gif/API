using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.SubGroup;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.SubGroupRepository;
using Admin.Core.Infrastructure.Common;
using Admin.Core.Infrastructure.Constants;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.SubGroup2.Commands
{
    public class CreateSubGroup2Command : IRequest<CommandResult>
    {
        public CreateSubGroup2Model Model { get; set; }
    }

    public class CreateSubGroupHandler : IRequestHandler<CreateSubGroup2Command, CommandResult>
    {
        private readonly ISubGroupRepository _subGroupRepository;
        private readonly IExecutionContext _executionContext;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public CreateSubGroupHandler(ISubGroupRepository subGroupRepository, IExecutionContext executionContext, IMapper mapper, ILog log)
        {
            _subGroupRepository = subGroupRepository;
            _executionContext = executionContext;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateSubGroup2Command request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<SubGroup2Aggregate>(request.Model);
                model.CreatedBy = _executionContext?.User?.Claims?.FirstOrDefault(x => x?.Type == ClaimTypes.EmployeeCode)?.Value;
                await _subGroupRepository.Add(model);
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
