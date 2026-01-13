using Admin.Core.Application.Models.Transaction.TDSPayment;
using Admin.Core.Domain.Model.Transaction.TDSRepository;
using AutoMapper; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Application.Features.Transaction.TDSPayment
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //Get
            CreateMap<TDSPaymentAggregate, TDSPaymentModel>();
            //Add
            CreateMap<TDSPaymentModel, TDSPaymentAggregate>()
            .ForMember(x => x.CreatedOn, opt => opt.Ignore())
            .ForMember(x => x.ModifiedOn, opt => opt.Ignore());


        }
    }
}
