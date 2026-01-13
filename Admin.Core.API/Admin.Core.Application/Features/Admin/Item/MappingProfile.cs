using Admin.Core.Application.Models.Admin.Item;
using Admin.Core.Domain.Model.Admin.ItemRepository;
using AutoMapper;

namespace Admin.Core.Application.Features.Admin.Item
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateItemModel, ItemAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<UpdateItemModel, ItemAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            //CreateMap<CreateDesignationRoleItemModel, DesignationRoleItemAggregate>()
            //    .ForMember(x => x.CreatedOn, opt => opt.Ignore())
            //    .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            //CreateMap<UpdateDesignationRoleItemModel, DesignationRoleItemAggregate>()
            //    .ForMember(x => x.CreatedOn, opt => opt.Ignore())
            //    .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<CreateItemModel, ItemAggregate>();
            CreateMap<ItemAggregate, CreateItemModel>();

            CreateMap<DesignationRoleItemModel, DesignationRoleItemAggregate>();
            CreateMap<DesignationRoleItemAggregate, DesignationRoleItemModel>();
        }
    }
}
