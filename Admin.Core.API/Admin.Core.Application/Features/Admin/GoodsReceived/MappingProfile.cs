using Admin.Core.Application.Models.Admin.GoodsReceived;
using Admin.Core.Domain.Model.Admin.GoodsReceivedRepository;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Features.Admin.GoodsReceived
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateGoodsReceivedItemModel, GoodsReceivedItems>();

            CreateMap<CreateUniqueAssetCodeModel, UniqueAssetCodeAggregate>();

            CreateMap<CreateGoodsReceivedModel, GoodsReceivedAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
        }
    }
}
