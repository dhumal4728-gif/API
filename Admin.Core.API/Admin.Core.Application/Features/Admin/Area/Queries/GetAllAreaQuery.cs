using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.Area.Commands;
using Admin.Core.Application.Models.Admin.Area;
using Admin.Core.Domain.Model.Admin.AreaRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace Admin.Core.Application.Features.Admin.Area.Queries
{
    public class GetAllAreaQuery : IRequest<CommandResult>
    {
    }

    public class GetAllAreaHandler : IRequestHandler<GetAllAreaQuery, CommandResult>
    {
        private readonly IAreaRepository _areaRepository;

        public GetAllAreaHandler(IAreaRepository areaRepository)
        {
            _areaRepository = areaRepository;
        }

        public async Task<CommandResult> Handle(GetAllAreaQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _areaRepository.GetAll(cancellationToken);
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
