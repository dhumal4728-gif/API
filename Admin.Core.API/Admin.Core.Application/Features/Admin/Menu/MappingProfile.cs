using Admin.Core.Application.Models.Admin.Menu;
using Admin.Core.Domain.Model.Admin.PageInsertRepository;
using AutoMapper;

namespace Admin.Core.Application.Features.Admin.Menu
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateMenuModel, PageInsertAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<UpdateMenuModel, PageInsertAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<CreateMenuModel, PageInsertAggregate>();
            CreateMap<PageInsertAggregate, CreateMenuModel>();

            CreateMap<UpdateMenuModel, PageInsertAggregate>();
            CreateMap<PageInsertAggregate, UpdateMenuModel>();
        }
    }
}
