using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Model.Admin;
using Admin.Core.Application.Models.Transaction.BillBooking;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.AcessClassRepository;
using Admin.Core.Domain.Model.Transaction.BillBookingRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using static Admin.Core.Infrastructure.Constants.SqlConstants;

namespace Admin.Core.Application.Features.Admin.AcessClass.Commands
{
    public class CreateAccessClassCommand : IRequest<CommandResult>
    {
        public AcessClassModel Model { get; set; }
        public string AccessClass  {get; set;}
    }

    public class CreateAccessClassHandler : IRequestHandler<CreateAccessClassCommand, CommandResult>
    {
        private readonly IAcessClassRepositroy _accessClassRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;
        public CreateAccessClassHandler(IAcessClassRepositroy acessClassRepositroy, IMapper mapper, ILog log)
        {
            _accessClassRepository = acessClassRepositroy;
            _mapper = mapper;
            _log = log;
        }
        public async Task<CommandResult> Handle(CreateAccessClassCommand request, CancellationToken cancellationToken)
        {
            try
            {   string accessType = request.AccessClass;
                var result = _mapper.Map<AcessClassAggregate>(request.Model);
                 _accessClassRepository.Add(result, accessType);
               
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
