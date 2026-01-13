using Admin.Core.Application.Common.Core;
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
    public class GetAreaByIdQuery : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class GetAreaByIdHandler : IRequestHandler<GetAreaByIdQuery, CommandResult>
    {
        private readonly IAreaRepository _areaRepository;
        private readonly IMapper _mapper;

        public GetAreaByIdHandler(IAreaRepository areaRepository, IMapper mapper)
        {
            _areaRepository = areaRepository;
            _mapper = mapper;
        }

        public async Task<CommandResult> Handle(GetAreaByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _areaRepository.Get(request.Id, cancellationToken);
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
