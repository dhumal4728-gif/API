using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.MainGroup;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.MainGroupRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.MainGroup.Commands
{
    public class CreateMainGroupCommand : IRequest<CommandResult>
    {
        public CreateMainGroupModel Model { get; set; }
    }

    public class CreateMainGroupHandler : IRequestHandler<CreateMainGroupCommand, CommandResult>
    {
        private readonly IMainGroupRepository _mainGroupRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public CreateMainGroupHandler(IMainGroupRepository mainGroupRepository, IMapper mapper, ILog log)
        {
            _mainGroupRepository = mainGroupRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateMainGroupCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<MainGroupAggregate>(request.Model);
                await _mainGroupRepository.Add(result);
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
