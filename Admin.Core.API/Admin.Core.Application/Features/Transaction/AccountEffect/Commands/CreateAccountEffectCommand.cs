using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Transaction.AccountEffect;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Transaction.AccountEffectRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Transaction.AccountEffect.Commands
{
    public class CreateAccountEffectCommand : IRequest<CommandResult>
    {
        public List<CreateAccountEffectModel> Model { get; set; }
    }

    public class CreateAccountEffectHandler : IRequestHandler<CreateAccountEffectCommand, CommandResult>
    {
        private readonly IAccountEffectRepository _accountEffectRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public CreateAccountEffectHandler(IAccountEffectRepository accountEffectRepository, IMapper mapper, ILog log)
        {
            _accountEffectRepository = accountEffectRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateAccountEffectCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<List<AccountEffectAggregate>>(request.Model);
                await _accountEffectRepository.AddAccountEffect(result);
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
