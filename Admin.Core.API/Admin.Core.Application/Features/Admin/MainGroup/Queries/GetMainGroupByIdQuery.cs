using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.MainGroup.Commands;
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

namespace Admin.Core.Application.Features.Admin.MainGroup.Queries
{
    public class GetMainGroupByIdQuery : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class GetMainGroupByIdHandler : IRequestHandler<GetMainGroupByIdQuery, CommandResult>
    {
        private readonly IMainGroupRepository _mainGroupRepository;
        private readonly ILog _log;

        public GetMainGroupByIdHandler(IMainGroupRepository mainGroupRepository, ILog log)
        {
            _mainGroupRepository = mainGroupRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetMainGroupByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _mainGroupRepository.Get(request.Id);
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
