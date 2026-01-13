using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.Vendor.Queries;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.VendorRepository;
using Admin.Core.Domain.Model.Transaction.ChargeHeadRepository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Transaction.ChargeHead.Query
{
    public class GetChargeHeadByIdQuery : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class GetChargeHeadByIdQueryHandler : IRequestHandler<GetChargeHeadByIdQuery, CommandResult>
    {
        private readonly IChargeHeadRepository _chargeHeadRepository;
        private readonly ILog _log;


        public GetChargeHeadByIdQueryHandler(IChargeHeadRepository chargeHeadRepository, ILog log)
        {
            _chargeHeadRepository = chargeHeadRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetChargeHeadByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _chargeHeadRepository.Get(request.Id);
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}