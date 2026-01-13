using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.Menu;
using Admin.Core.Domain.Model.Admin.PageInsertRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Logging;

namespace Admin.Core.Application.Features.Admin.Menu.Commands
{
    public class UpdateMenuCommand : IRequest<CommandResult>
    {
        public UpdateMenuModel Model { get; set; }
    }

    public class UpdateMenuHandler : IRequestHandler<UpdateMenuCommand, CommandResult>
    {
        private readonly IPageInsertRepository _pageInsertRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public UpdateMenuHandler(IPageInsertRepository pageInsertRepository, IMapper mapper, ILog log)
        {
            _pageInsertRepository = pageInsertRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(UpdateMenuCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<PageInsertAggregate>(request.Model);
                await _pageInsertRepository.Update(result);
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
