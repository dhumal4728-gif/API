using Admin.Core.Application.Models.Admin.BranchStock;
using Admin.Core.Domain.Model.Admin.BranchStockRepository;
using AutoMapper;

namespace Admin.Core.Application.Features.Admin.BranchStock
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateBranchStockModel, BranchStockAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<UpdateBranchStockModel, BranchStockAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
        }
    }
}
