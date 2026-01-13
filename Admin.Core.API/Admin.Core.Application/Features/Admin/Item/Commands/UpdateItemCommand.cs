using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.Item;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.ItemRepository;
using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Item.Commands
{
    public class UpdateItemCommand : IRequest<CommandResult>
    {
        public UpdateItemModel Model { get; set; }
    }

    public class UpdateItemHandler : IRequestHandler<UpdateItemCommand, CommandResult>
    {
        private readonly IItemRepository _itemRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public UpdateItemHandler(IItemRepository itemRepository, IMapper mapper, ILog log)
        {
            _itemRepository = itemRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(UpdateItemCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<ItemAggregate>(request.Model);
                await _itemRepository.Update(model);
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
