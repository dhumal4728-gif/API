using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.GoodsReceived;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.GoodsReceivedRepository;
using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.GoodsReceived.Commands
{
    public class CreateGoodsReceivedCommand : IRequest<CommandResult>
    {
        public CreateGoodsReceivedModel Model { get; set; }
    }

    public class CreateGoodsReceivedHandler : IRequestHandler<CreateGoodsReceivedCommand, CommandResult>
    {
        private readonly IGoodsReceivedRepository _goodsReceivedRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public CreateGoodsReceivedHandler(IGoodsReceivedRepository goodsReceivedRepository, IMapper mapper, ILog log)
        {
            _goodsReceivedRepository = goodsReceivedRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateGoodsReceivedCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var mappedModel = _mapper.Map<GoodsReceivedAggregate>(request.Model);
                await _goodsReceivedRepository.Add(mappedModel);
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
