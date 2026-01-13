using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.ItemRepository;
using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Item.Commands
{
    public class RemoveItemCommand : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class RemoveItemHandler : IRequestHandler<RemoveItemCommand, CommandResult>
    {
        private readonly IItemRepository _itemRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public RemoveItemHandler(IItemRepository itemRepository, IMapper mapper, ILog log)
        {
            _itemRepository = itemRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(RemoveItemCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _itemRepository.Remove(request.Id);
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
