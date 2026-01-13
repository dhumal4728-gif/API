using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.Menu;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.PageInsertRepository;
using Admin.Core.Infrastructure.Connection;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Menu.Commands
{
    public class CreateMenuCommand : IRequest<CommandResult>
    {
        public CreateMenuModel Model { get; set; }
    }

    public class CreateMenuHandler : IRequestHandler<CreateMenuCommand, CommandResult>
    {
        private readonly IPageInsertRepository _pageInsertRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public CreateMenuHandler(IPageInsertRepository pageInsertRepository, IMapper mapper, ILog log)
        {
            _pageInsertRepository = pageInsertRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateMenuCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<PageInsertAggregate>(request.Model);
                await _pageInsertRepository.Add(result);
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