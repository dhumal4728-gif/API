using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.SubGroupRepository;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.SubGroup1.Queries
{
    public class GetAllSubGroup1Query : IRequest<CommandResult> { }

    public class GetAllSubGroup1Handler : IRequestHandler<GetAllSubGroup1Query, CommandResult>
    {
        private readonly ISubGroupRepository _subGroupRepository;
        private readonly ILog _log;

        public GetAllSubGroup1Handler(ISubGroupRepository subGroupRepository, ILog log)
        {
            _subGroupRepository = subGroupRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetAllSubGroup1Query request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _subGroupRepository.GetAll(nameof(SubGroup1Aggregate));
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
