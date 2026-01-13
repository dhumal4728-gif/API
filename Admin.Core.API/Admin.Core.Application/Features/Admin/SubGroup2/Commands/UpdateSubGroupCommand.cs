using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.SubGroup;
using Admin.Core.Domain.Model.Admin.SubGroupRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Common;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Admin.Core.Infrastructure.Constants;

namespace Admin.Core.Application.Features.Admin.SubGroup2.Commands
{
    public class UpdateSubGroup2Command : IRequest<CommandResult>
    {
        public UpdateSubGroup2Model Model { get; set; }
    }

    public class UpdateSubGroupHandler : IRequestHandler<UpdateSubGroup2Command, CommandResult>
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

        public async Task<CommandResult> Handle(UpdateSubGroup2Command request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<SubGroup2Aggregate>(request.Model);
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
