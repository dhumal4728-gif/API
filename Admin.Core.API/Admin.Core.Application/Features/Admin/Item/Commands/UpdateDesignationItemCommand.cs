using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.Item;
using Admin.Core.Domain.Model.Admin.ItemRepository;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Common;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Admin.Core.Domain.Core;


namespace Admin.Core.Application.Features.Admin.Item.Commands
{
    public class UpdateDesignationItemCommand : IRequest<CommandResult>
    {

        public DesignationRoleItemModel Model { get; set; }

    }

    public class DesignationItemsHandler : IRequestHandler<UpdateDesignationItemCommand, CommandResult>
    {
        private readonly IItemRepository _itemRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;
        private readonly IExecutionContext _executionContext;

        public DesignationItemsHandler(IItemRepository itemRepository, IMapper mapper, ILog log, IExecutionContext executionContext)
        {
            _itemRepository = itemRepository;
            _mapper = mapper;
            _log = log;
            _executionContext = executionContext;
        }

        public async Task<CommandResult> Handle(UpdateDesignationItemCommand request, CancellationToken cancellationToken)
        {
            try
            {

                var model = _mapper.Map<DesignationRoleItemAggregate>(request.Model);
                await _itemRepository.UpdateDesignationItemMapping(model);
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

