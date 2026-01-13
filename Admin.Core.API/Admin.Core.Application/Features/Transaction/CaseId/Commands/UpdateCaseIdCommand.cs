using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Transaction.AccountEffect;
using Admin.Core.Application.Models.Transaction.CaseId;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Transaction.CaseIdRepository;
using Admin.Core.Infrastructure.Constants;
using Admin.Core.Infrastructure.Repositories.Transaction;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Transaction.CaseId.Commands
{
    public class UpdateCaseIdCommand : IRequest<CommandResult>
    {
        public UpdateCaseIdModel Model { get; set; }
    }
    public class UpdateCaseIdHandler : IRequestHandler<UpdateCaseIdCommand, CommandResult>
    {
        private readonly ICaseIdRepository _caseIdRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;
        private readonly IAccountEffectService _accountEffectService;
        public UpdateCaseIdHandler(IAccountEffectService accountEffectService, ICaseIdRepository caseIdRepository, IMapper mapper, ILog log)
        {
            _caseIdRepository = caseIdRepository;
            _mapper = mapper;
            _log = log;
            _accountEffectService = accountEffectService;
        }
        public async Task<CommandResult> Handle(UpdateCaseIdCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<CaseIdAggregate>(request.Model);
                await _caseIdRepository.UpdateCaseIdDetails(result);
                if(result.StatusId == 4) {
                    await _accountEffectService.PushDataToWebtransAndAccountEffect(result.BillBookingId, SqlMode.Insert, DocumentType.BillBooking);
                }
                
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
