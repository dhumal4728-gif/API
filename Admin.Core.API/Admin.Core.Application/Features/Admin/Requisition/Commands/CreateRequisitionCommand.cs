using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.Requisition.Queries;
using Admin.Core.Application.Models.Admin.Requisition;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.RequisitionRepository;
using Admin.Core.Infrastructure.Common;
using Admin.Core.Infrastructure.Constants;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Requisition.Commands
{
    public class CreateRequisitionCommand : IRequest<CommandResult>
    {
        public CreateRequisitionModel Model { get; set; }
    }

    public class CreateRequisitionHandler : IRequestHandler<CreateRequisitionCommand, CommandResult>
    {
        private readonly IRequisitionRepository _requisitionRepository;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly ILog _log;
        private readonly IExecutionContext _executionContext;

        public CreateRequisitionHandler(IRequisitionRepository requisitionRepository, IMediator mediator, IMapper mapper, ILog log, IExecutionContext executionContext)
        {
            _requisitionRepository = requisitionRepository;
            _mediator = mediator;
            _mapper = mapper;
            _log = log;
            _executionContext = executionContext;
        }

        public async Task<CommandResult> Handle(CreateRequisitionCommand request, CancellationToken cancellationToken)
        {
            try
            {

                var returnedMessage = await _mediator.Send(new GetRequisitionStatusQuery
                {
                    CategoryId = request.Model.RequisitionItems.Select(x => x.CategoryId).FirstOrDefault(),
                    BranchId = request.Model.BranchId,
                    FinancialYear = request.Model.FinancialYear,
                    CreatedBy = request.Model.CreatedBy,
                    RequestType = request.Model.RequestType
                });

                if (returnedMessage.IsSuccess)
                {
                    if (!string.IsNullOrEmpty((string)returnedMessage.Output))
                    {
                        return CommandResult.Fail((string)returnedMessage.Output);
                    }
                    else
                    {
                        var categoryId = request.Model.RequisitionItems.Select(x => x.CategoryId).FirstOrDefault();
                        var subCategoryId = request.Model.RequisitionItems.Select(x => x.SubCategoryId).FirstOrDefault();
                        if (categoryId == 10 && subCategoryId == 10)
                        {
                            var checkRequisitionExists = await _mediator.Send(new CheckRequisitionExistsQuery
                            {
                                CategoryId = categoryId,
                                SubCategoryId = subCategoryId,
                                CreatedBy = request.Model.CreatedBy
                            });

                            if (checkRequisitionExists)
                            {
                                return CommandResult.Fail(Convert.ToString(checkRequisitionExists));
                            }
                            else
                            {

                                var result = _mapper.Map<RequisitionAggregate>(request.Model);
                                 var requisitionNumber = await _requisitionRepository.AddRequisition(result, 0, 0); //Added 0 here to notify that the request is generated from requisition form                
                                return CommandResult.SuccessWithOutput(requisitionNumber);
                            }
                        }
                        else
                        {
                            var result = _mapper.Map<RequisitionAggregate>(request.Model);
                             var requisitionNumber = await _requisitionRepository.AddRequisition(result, 0, 0); //Added 0 here to notify that the request is generated from requisition form                
                            return CommandResult.SuccessWithOutput(requisitionNumber);
                        }
                    }
                }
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
