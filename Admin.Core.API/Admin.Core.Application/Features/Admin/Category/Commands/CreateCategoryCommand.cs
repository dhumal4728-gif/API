using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.Category;
using Admin.Core.Domain.Model.Admin.CategoryRepository;
using Admin.Core.Infrastructure.Common;
using Admin.Core.Infrastructure.Constants;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Category.Commands
{
    public class CreateCategoryCommand : IRequest<CommandResult>
    {
        public CreateCategoryModel Model { get; set; }
    }

    public class CreateCategoryHandler : IRequestHandler<CreateCategoryCommand, CommandResult>
    {
        private readonly ICategorySubCategoryRepository _categoryRepository;
        private readonly IExecutionContext _executionContext;
        private readonly IMapper _mapper;

        public CreateCategoryHandler(ICategorySubCategoryRepository categoryRepository, IExecutionContext executionContext, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _executionContext = executionContext;
            _mapper = mapper;
        }

        public async Task<CommandResult> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<CategoryAggregate>(request.Model);
                result.CreatedBy = _executionContext?.User?.Claims?.FirstOrDefault(x => x?.Type == ClaimTypes.EmployeeCode)?.Value;
                await _categoryRepository.Add(result);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
