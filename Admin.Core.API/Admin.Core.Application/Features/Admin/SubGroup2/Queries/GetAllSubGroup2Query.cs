using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.SubGroupRepository;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.SubGroup2.Queries
{
    public class GetAllSubGroup2Query : IRequest<CommandResult> { }

    public class GetAllSubGroup2Handler : IRequestHandler<GetAllSubGroup2Query, CommandResult>
    {
        private readonly ISubGroupRepository _subGroupRepository;
        private readonly ILog _log;

        public GetAllSubGroup2Handler(ISubGroupRepository subGroupRepository, ILog log)
        {
            _subGroupRepository = subGroupRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetAllSubGroup2Query request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _subGroupRepository.GetAll(nameof(SubGroup2Aggregate));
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
