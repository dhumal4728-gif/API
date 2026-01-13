using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.RequisitionRepository;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Requisition.Commands
{
    public class RemoveRequisitionCommand : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class RemoveRequisitionHandler : IRequestHandler<RemoveRequisitionCommand, CommandResult>
    {
        private readonly IRequisitionRepository _requisitionRepository;
        private readonly ILog _log;

        public RemoveRequisitionHandler(IRequisitionRepository requisitionRepository, ILog log)
        {
            _requisitionRepository = requisitionRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(RemoveRequisitionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _requisitionRepository.RemoveRequisition(request.Id);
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
