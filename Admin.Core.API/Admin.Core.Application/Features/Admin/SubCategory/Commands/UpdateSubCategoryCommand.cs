using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.SubCategory;
using Admin.Core.Domain.Model.Admin.CategoryRepository;
using Admin.Core.Domain.Model.Admin.SubCategoryRepository;
using Admin.Core.Infrastructure.Common;
using Admin.Core.Infrastructure.Constants;
using AutoMapper;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.SubCategory.Commands
{
    public class UpdateSubCategoryCommand : IRequest<CommandResult>
    {
        public UpdateSubCategoryModel Model { get; set; }
    }

    public class UpdateCategoryHandler : IRequestHandler<UpdateSubCategoryCommand, CommandResult>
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

        public async Task<CommandResult> Handle(UpdateSubCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<SubCategoryAggregate>(request.Model);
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
