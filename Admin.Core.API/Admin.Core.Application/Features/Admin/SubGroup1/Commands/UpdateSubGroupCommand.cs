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

namespace Admin.Core.Application.Features.Admin.SubGroup1.Commands
{
    public class UpdateSubGroup1Command : IRequest<CommandResult>
    {
        public UpdateSubGroup1Model Model { get; set; }
    }

    public class UpdateSubGroupHandler : IRequestHandler<UpdateSubGroup1Command, CommandResult>
    {
        private readonly ISubGroupRepository _subGroupRepository;
        private readonly IExecutionContext _executionContext;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public UpdateSubGroupHandler(ISubGroupRepository subGroupRepository, IExecutionContext executionContext, IMapper mapper, ILog log)
        {
            _subGroupRepository = subGroupRepository;
            _executionContext = executionContext;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(UpdateSubGroup1Command request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<SubGroup1Aggregate>(request.Model);
                model.ModifiedBy = _executionContext?.User?.Claims?.FirstOrDefault(x => x?.Type == ClaimTypes.EmployeeCode)?.Value;
                await _subGroupRepository.Update(model);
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
