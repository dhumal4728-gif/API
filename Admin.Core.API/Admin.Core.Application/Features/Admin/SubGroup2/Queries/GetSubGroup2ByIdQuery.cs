using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.SubGroupRepository;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.SubGroup2.Queries
{
    public class GetSubGroup2ByIdQuery : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class GetSubGroup2ByIdHandler : IRequestHandler<GetSubGroup2ByIdQuery, CommandResult>
    {
        private readonly ISubGroupRepository _subGroupRepository;
        private readonly ILog _log;

        public GetSubGroup2ByIdHandler(ISubGroupRepository subGroupRepository, ILog log)
        {
            _subGroupRepository = subGroupRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetSubGroup2ByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _subGroupRepository.Get(request.Id, nameof(SubGroup2Aggregate));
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
