using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Model.Admin;
using Admin.Core.Application.Models.Transaction.BillBooking;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.AcessClassRepository;
using Admin.Core.Domain.Model.Transaction.BillBookingRepository;
using Admin.Core.Infrastructure.Repositories.Admin;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using static Admin.Core.Infrastructure.Constants.SqlConstants;

namespace Admin.Core.Application.Features.Admin.AcessClass.Commands
{
    public class CreateAccessClassMenuCommand : IRequest<CommandResult>
    {
        public List<AcessClassModel> Model { get; set; }
    }

    public class CreateAccessClassMenuHandler : IRequestHandler<CreateAccessClassMenuCommand, CommandResult>
    {
        private readonly IAcessClassRepositroy _accessClassRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public CreateAccessClassMenuHandler(IAcessClassRepositroy accessClassRepository, IMapper mapper, ILog log)
        {
            _accessClassRepository = accessClassRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateAccessClassMenuCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Map AcessClassModel list to AcessClassAggregate list
                var aggregates = _mapper.Map<List<AcessClassAggregate>>(request.Model);

                // Call the repository to add the menu details
                await _accessClassRepository.AddMenu(aggregates);

                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                _log.LogException(ex); // Log the exception
                return CommandResult.Fail(ex.Message); // Return failure message
            }
        }
    }
}


//namespace Admin.Core.Application.Features.Admin.AcessClass.Commands
//{
//    public class CreateAccessClassMenuCommand : IRequest<CommandResult>
//    {
//        public List<AcessClassModel> Model { get; set; }
//    }

//    public class CreateAccessClassMenuHandler : IRequestHandler<CreateAccessClassMenuCommand, CommandResult>
//    {
//        private readonly IAcessClassRepositroy _accessClassRepository;
//        private readonly IMapper _mapper;
//        private readonly ILog _log;

//        public CreateAccessClassMenuHandler(IAcessClassRepositroy accessClassRepository, IMapper mapper, ILog log)
//        {
//            _accessClassRepository = accessClassRepository;
//            _mapper = mapper;
//            _log = log;
//        }

//        public async Task<CommandResult> Handle(CreateAccessClassMenuCommand request, CancellationToken cancellationToken)
//        {
//            try
//            {
//                // Assuming that AcessClassAggregate is a collection of AcessClassModel
//                var aggregates = _mapper.Map<List<AcessClassAggregate>>(request.Model);

//                // Loop through the aggregates and add each one individually
//                foreach (var aggregate in aggregates)
//                {
//                    await _accessClassRepository.AddMenu(aggregate);
//                }

//                return CommandResult.Success;
//            }
//            catch (Exception ex)
//            {
//                // Log the exception
//                _log.LogException(ex);
//                return CommandResult.Fail(ex.Message);
//            }
//        }
//    }
//}

