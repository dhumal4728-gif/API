using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.MainGroup;
using Admin.Core.Domain.Model.Admin.MainGroupRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Logging;

namespace Admin.Core.Application.Features.Admin.MainGroup.Commands
{
    public class RemoveMainGroupCommand : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class RemoveMainGroupHandler : IRequestHandler<RemoveMainGroupCommand, CommandResult>
    {
        private readonly IMainGroupRepository _mainGroupRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public RemoveMainGroupHandler(IMainGroupRepository mainGroupRepository, IMapper mapper, ILog log)
        {
            _mainGroupRepository = mainGroupRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(RemoveMainGroupCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _mainGroupRepository.Remove(request.Id);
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
