using Admin.Core.Application.Models.Admin.PurchaseOrder;
using Admin.Core.Domain.Model.Admin.PurchaseOrder;
using AutoMapper;

namespace Admin.Core.Application.Features.Admin.PurchaseOrder
{
    internal class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreatePurchaseOrderModel, PurchaseOrderAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore());

            CreateMap<CreatePurchaseOrderItemModel, PurchaseOrderItems>()
               .ForMember(x => x.CreatedOn, opt => opt.Ignore());

            CreateMap<UpdatePurchaseOrderModel, PurchaseOrderAggregate>()
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<UpdatePurchaseOrderItemModel, PurchaseOrderItems>()
               .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
        }
    }
}