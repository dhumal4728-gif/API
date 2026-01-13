using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.Category;
using Admin.Core.Domain.Model.Admin.CategoryRepository;
using Admin.Core.Infrastructure.Common;
using Admin.Core.Infrastructure.Constants;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Linq;

namespace Admin.Core.Application.Features.Admin.Category.Commands
{
    public class UpdateCategoryCommand : IRequest<CommandResult>
    {
        public UpdateCategoryModel Model { get; set; }
    }

    public class UpdateCategoryHandler : IRequestHandler<UpdateCategoryCommand, CommandResult>
    {
        private readonly ICategorySubCategoryRepository _categoryRepository;
        private readonly IExecutionContext _executionContext;
        private readonly IMapper _mapper;

        public UpdateCategoryHandler(ICategorySubCategoryRepository categoryRepository, IExecutionContext executionContext, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _executionContext = executionContext;
            _mapper = mapper;
        }

        public async Task<CommandResult> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<CategoryAggregate>(request.Model);
                result.ModifiedBy = _executionContext?.User?.Claims?.FirstOrDefault(x => x?.Type == ClaimTypes.EmployeeCode)?.Value;
                await _categoryRepository.Update(result);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
