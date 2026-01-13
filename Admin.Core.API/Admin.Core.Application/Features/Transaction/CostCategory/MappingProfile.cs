using Admin.Core.Application.Models.Transaction.CostCategory;
using Admin.Core.Domain.Model.Transaction.CostCategoryRepository;
using AutoMapper;

namespace Admin.Core.Application.Features.Transaction.CostCategory
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateCostCategoryModel, CostCategoryAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                                       .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
        }
    }
}