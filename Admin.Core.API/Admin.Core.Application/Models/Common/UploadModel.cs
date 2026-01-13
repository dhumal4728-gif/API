using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace Admin.Core.Application.Models.Common
{
    public class DownloadModel
    {
        public int EntityId { get; set; }

        public string ModuleName { get; set; }
        public string FileName { get; set; } 
    }

    public class UploadModel : DownloadModel
    {
        public List<IFormFile> Files { get; set; }
    }
}
