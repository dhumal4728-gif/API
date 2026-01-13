using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.ItemRepository;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Item.Queries
{
    public class GetItemByIdQuery : IRequest<CommandResult> 
    {
        public int Id { get; set; }
    }

    public class GetItemByIdHandler : IRequestHandler<GetItemByIdQuery, CommandResult>
    {
        private readonly IItemRepository _itemRepository;
        private readonly ILog _log;

        public GetItemByIdHandler(IItemRepository itemRepository, ILog log)
        {
            _itemRepository = itemRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetItemByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _itemRepository.Get(request.Id);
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
