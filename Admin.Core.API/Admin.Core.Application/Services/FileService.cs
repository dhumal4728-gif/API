using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Admin.Core.Application.Services
{
    public class FileService
    {
        private readonly IConfiguration _configuration;     

        public FileService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        //public byte[] DownloadSingleFile(string moduleName, string entityId, string fileName)
        //{
        //    try
        //    {
        //        if (moduleName == "RaiseTicket")
        //        {
        //            string baseFolderPath = _configuration["UploadFolderPath"];
        //            return File.ReadAllBytes($"{baseFolderPath}/{moduleName}/{entityId}/{fileName}");
        //        }
        //        else if (moduleName == "AdminTicket")
        //        {
        //            string baseFolderPath = _configuration["UploadFolderPath"];
        //            return File.ReadAllBytes($"{baseFolderPath}/{moduleName}/{entityId}/{fileName}");
        //        }
        //        else
        //        {
        //            string baseFolderPath = _configuration["ActionPlanUploadFolderPath"];

        //            return File.ReadAllBytes($"{baseFolderPath}/{moduleName}/{entityId}/{fileName}");
        //        }
               
        //    }


        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        public List<FileList> GetFilesFromDirectory(string fileNames, string id, string folderPath)
        {
            var fileList = new List<FileList>();
            if (fileNames != null && fileNames.Length > 0)
            {
                try
                {
                    string[] fileArray = Directory.GetFiles($"{folderPath}/{id}");
                    var existingFiles = fileNames.Contains(',') ? fileNames.Split(',') : new string[] { fileNames };
                    for (int fileArrayIndex = 0; fileArrayIndex < fileArray.Length; fileArrayIndex++)
                    {
                        for (int existingFileIndex = 0; existingFileIndex < existingFiles.Length; existingFileIndex++)
                        {
                            if (existingFiles[existingFileIndex] == new System.IO.FileInfo(fileArray[fileArrayIndex]).Name)
                            {
                                fileList.Add(new FileList()
                                {
                                    File = File.ReadAllBytes(fileArray[fileArrayIndex]),
                                    FileName = new System.IO.FileInfo(fileArray[fileArrayIndex]).Name,
                                    SizeInMB = Math.Round(new System.IO.FileInfo(fileArray[fileArrayIndex]).Length / 1024f / 1024f, 2)
                                });
                            }
                        }
                    }
                }
                catch
                {
                    return fileList;
                }
                
            }
            return fileList;
        }
    }

    public class FileList
    {
        public byte[] File { get; set; }
        public string FileName { get; set; }
        public double SizeInMB { get; set; }
    }
}
