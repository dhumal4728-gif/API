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
    public class UpdateAccessClassCommand : IRequest<CommandResult>
    {
        public AcessClassModel Model { get; set; }
        public string AccessClass  {get; set;}
    }

    public class UpdateAccessClassHandler : IRequestHandler<UpdateAccessClassCommand, CommandResult>
    {
        private readonly IAcessClassRepositroy _accessClassRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;
        public UpdateAccessClassHandler(IAcessClassRepositroy acessClassRepositroy, IMapper mapper, ILog log)
        {
            _accessClassRepository = acessClassRepositroy;
            _mapper = mapper;
            _log = log;
        }
        public async Task<CommandResult> Handle(UpdateAccessClassCommand request, CancellationToken cancellationToken)
        {
            try
            {   string accessType = request.AccessClass;
                var model = _mapper.Map<AcessClassAggregate>(request.Model);
                 _accessClassRepository.Update(model, accessType);
               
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
