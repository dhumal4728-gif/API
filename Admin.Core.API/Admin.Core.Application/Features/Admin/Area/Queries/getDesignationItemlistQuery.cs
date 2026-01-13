using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Model.Admin.AreaRepository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Area.Queries
{
    public class getDesignationItemlistQuery
    {
        public class GetDesignationItemlistQuery : IRequest<CommandResult>
        {
        }

        public class GetAllAreaHandler : IRequestHandler<GetDesignationItemlistQuery, CommandResult>
        {
            private readonly IAreaRepository _areaRepository;

            public GetAllAreaHandler(IAreaRepository areaRepository)
            {
                _areaRepository = areaRepository;
            }

            public async Task<CommandResult> Handle(GetDesignationItemlistQuery request, CancellationToken cancellationToken)
            {
                try
                {
                    var result = await _areaRepository.GetDesignationItemlist(cancellationToken);
                    return CommandResult.SuccessWithOutput(result);
                }
                catch (Exception ex)
                {
                    return CommandResult.Fail(ex.Message);
                }
            }
        }
    }
}
