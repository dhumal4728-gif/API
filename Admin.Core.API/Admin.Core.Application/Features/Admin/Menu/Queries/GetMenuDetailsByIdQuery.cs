using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.Menu.Commands;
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

namespace Admin.Core.Application.Features.Admin.Menu.Queries
{
    public class GetMenuDetailsByIdQuery : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class GetMenuDetailsByIdHandler : IRequestHandler<GetMenuDetailsByIdQuery, CommandResult>
    {
        private readonly IPageInsertRepository _pageInsertRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public GetMenuDetailsByIdHandler(IPageInsertRepository pageInsertRepository, IMapper mapper, ILog log)
        {
            _pageInsertRepository = pageInsertRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetMenuDetailsByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _pageInsertRepository.Get(request.Id);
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
