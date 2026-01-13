using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.Requisition.Commands;
using Admin.Core.Application.Services;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.RequisitionRepository;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Requisition.Queries
{
    public class GetRequisitionByIdQuery : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class GetRequisitionByIdHandler : IRequestHandler<GetRequisitionByIdQuery, CommandResult>
    {
        private readonly IRequisitionRepository _requisitionRepository;
        private readonly ILog _log;
        private readonly string _otherUploadPath;
        private readonly FileService _fileService;
        private readonly IConfiguration _configuration;


        public GetRequisitionByIdHandler(IRequisitionRepository requisitionRepository, IConfiguration configuration, ILog log, FileService fileService)
        {
            _requisitionRepository = requisitionRepository;
            _log = log;
            _otherUploadPath = configuration["ApplicationVariables:OtherFileUploadPath"];
            _fileService = fileService;
        }

        public async Task<CommandResult> Handle(GetRequisitionByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _requisitionRepository.GetRequisition(request.Id);
                var filepath = result.ImagePath;
                var id = result.Id.ToString();

                if (!string.IsNullOrEmpty(result.ImagePath))
                {
                    var folderPath = $"{_otherUploadPath}{"adminReplacementMaterial"}";
                    result.FileList = _fileService.GetFilesFromDirectory(filepath, id, folderPath);
                }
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
