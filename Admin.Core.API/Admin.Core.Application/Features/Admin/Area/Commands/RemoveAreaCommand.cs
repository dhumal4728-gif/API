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
    public class RemoveAreaCommand : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class RemoveAreaHandler : IRequestHandler<RemoveAreaCommand, CommandResult>
    {
        private readonly IAreaRepository _areaRepository;
        private readonly IExecutionContext _executionContext;

        public RemoveAreaHandler(IAreaRepository areaRepository, IExecutionContext executionContext)
        {
            _areaRepository = areaRepository;
            _executionContext = executionContext;
        }

        public async Task<CommandResult> Handle(RemoveAreaCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _areaRepository.Remove
                    (request.Id,
                    _executionContext?.User?.Claims?.FirstOrDefault(x => x?.Type == ClaimTypes.EmployeeCode)?.Value
                    );
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
