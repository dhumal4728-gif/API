using Admin.Core.Domain.Core;
using Admin.Core.Domain.Model.Admin.VendorRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Admin
{
    public class VendorRepository : IVendorRepository
    {

        private readonly IDbConnectionString _dbConnectionString;

        public VendorRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task<int> Add(VendorAggregate vendor)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("Name", vendor.Name);
                    dynamicParams.Add("VendorTypeId", vendor.VendorTypeId);
                    dynamicParams.Add("Address", vendor.Address);
                    dynamicParams.Add("Pan", vendor.Pan);
                    dynamicParams.Add("Contact", vendor.Contact);
                    dynamicParams.Add("Mobile", vendor.Mobile);
                    dynamicParams.Add("Email", vendor.Email);
                    dynamicParams.Add("VendorGstNo", vendor.VendorGstNo);
                    dynamicParams.Add("CreditPeriod", vendor.CreditPeriod);
                    dynamicParams.Add("VendorBankName", vendor.VendorBankName);
                    dynamicParams.Add("VendorAccountNumber", vendor.VendorAccountNumber);
                    dynamicParams.Add("BankIfscCode", vendor.BankIfscCode);
                    dynamicParams.Add("LinkLedger", vendor.LinkLedger);
                    dynamicParams.Add("CreatedBy", vendor.CreatedBy);
                    dynamicParams.Add("AadharCardNo", vendor.AadharCardNo);
                    dynamicParams.Add("IsTDSRequired", vendor.IsTDSRequired);
                    dynamicParams.Add("IsActive", vendor.IsActive);
                    dynamicParams.Add("Ptec", vendor.Ptec);
                    dynamicParams.Add("Msme", vendor.Msme);
                    dynamicParams.Add("ContactPerson", vendor.ContactPerson);
                    dynamicParams.Add("Remarks", vendor.Remarks);
                    dynamicParams.Add("TermsCondition", vendor.TermsCondition);
                    dynamicParams.Add("mode", nameof(SqlMode.Insert));
                    string? AttachmentPath = ProcessAttachmentPath(vendor.FilePath);
                    dynamicParams.Add("FilePath", AttachmentPath);
                    dynamicParams.Add("VendorId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                    await connection.ExecuteAsync(SqlConstants.Vendor.SP_VendorMaster, dynamicParams, commandType: CommandType.StoredProcedure);

                    var VendorId = dynamicParams.Get<int>("VendorId");
                    return VendorId;

                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public string AadharCardNo { get; set; }
        public bool IsTDSRequired { get; set; }

        public async Task AddAttachments(VendorAttachmentAggregate[] vendorAttachment)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    foreach (var attachment in vendorAttachment) 
                    {
                        var dynamicParams = new DynamicParameters();
                        dynamicParams.Add("VendorId", attachment.VendorId);
                        dynamicParams.Add("VendorFileEncodeUrl", attachment.VendorFileEncodeUrl);
                        dynamicParams.Add("VendorFileName", attachment.VendorFileName);
                        dynamicParams.Add("FileDate", DateTime.Now.ToString("yyMMdd"));
                        dynamicParams.Add("Size", attachment.Size);
  
                        await connection.ExecuteAsync(SqlConstants.Vendor.SP_VendorAttachmentMaster, dynamicParams, commandType: CommandType.StoredProcedure);

                    }


                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task Delete(int id)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.ExecuteAsync(SqlConstants.Vendor.SP_VendorMaster, new
                    {
                        mode = nameof(SqlMode.Delete),
                        Id = id
                    }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> Get(int id)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var vendors = await connection.QueryAsync<dynamic>(SqlConstants.Vendor.SP_GetVendorById,
                                    new
                                    { 
                                        Id = id
                                    }, commandType: CommandType.StoredProcedure);

                    return vendors.FirstOrDefault();
                }

            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> GetVendorWithAttachments(int id)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var vendors = await connection.QueryMultipleAsync(SqlConstants.Vendor.SP_Get_Vendor_Attachment,
                                    new
                                    {
                                         Id = id
                                    }, commandType: CommandType.StoredProcedure);   

                    var VendorDetails = vendors.Read<dynamic>().FirstOrDefault();
                    var VendorAttachmentDetails = vendors.Read<dynamic>().ToList();



                    return new
                    {
                        VendorDetails,
                        VendorAttachmentDetails
                    };
                }

            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IEnumerable<dynamic>> GetAll()
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var vendors = await connection.QueryAsync<VendorAggregate>(SqlConstants.Vendor.SP_VendorMaster,
                                    new
                                    {
                                        mode = nameof(SqlMode.All)
                                    }, commandType: CommandType.StoredProcedure);

                    return vendors.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IEnumerable<dynamic>> GetPagedVendorList(int displayStart, int displayLength, int sortCol, string sortDir, string search)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var vendorList = await connection.QueryAsync<VendorAggregate>(SqlConstants.Vendor.SP_VendorMaster, new
                    {
                        mode = "paging",
                        DisplayLength = displayLength,
                        DisplayStart = displayStart,
                        SortCol = sortCol,
                        SortDir = sortDir,
                        Search = search

                    }, commandType: CommandType.StoredProcedure);

                    return vendorList;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task Update(VendorAggregate vendor)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("Name", vendor.Name);
                    dynamicParams.Add("VendorTypeId", vendor.VendorTypeId);
                    dynamicParams.Add("Address", vendor.Address);
                    dynamicParams.Add("Contact", vendor.Contact);
                    dynamicParams.Add("Mobile", vendor.Mobile);
                    dynamicParams.Add("Email", vendor.Email);
                    dynamicParams.Add("VendorGstNo", vendor.VendorGstNo);
                    dynamicParams.Add("CreditPeriod", vendor.CreditPeriod);
                    dynamicParams.Add("VendorBankName", vendor.VendorBankName);
                    dynamicParams.Add("VendorAccountNumber", vendor.VendorAccountNumber);
                    dynamicParams.Add("BankIfscCode", vendor.BankIfscCode);
                    dynamicParams.Add("LinkLedger", vendor.LinkLedger);
                    dynamicParams.Add("AadharCardNo", vendor.AadharCardNo);
                    dynamicParams.Add("IsTDSRequired", vendor.IsTDSRequired);
                    dynamicParams.Add("ModifiedBy", vendor.ModifiedBy);
                    dynamicParams.Add("IsActive", vendor.IsActive);
                    dynamicParams.Add("ContactPerson", vendor.ContactPerson);
                    dynamicParams.Add("Remarks", vendor.Remarks);
                    dynamicParams.Add("TermsCondition", vendor.TermsCondition);
                    dynamicParams.Add("Pan", vendor.Pan);
                    dynamicParams.Add("Ptec", vendor.Ptec);
                    dynamicParams.Add("Msme", vendor.Msme);
                    string? AttachmentPath = ProcessAttachmentPath(vendor.FilePath);
                    dynamicParams.Add("FilePath", AttachmentPath);
                    dynamicParams.Add("mode", nameof(SqlMode.Update));
                    dynamicParams.Add("Id", vendor.Id);
                    
                    await connection.ExecuteAsync(SqlConstants.Vendor.SP_VendorMaster, dynamicParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private string ProcessAttachmentPath(string? attachmentPath)
        {
            var files = GetFilesArray(attachmentPath).Where(x => !string.IsNullOrWhiteSpace(x));
            string updatedAttachmentPath = "";
            foreach (var file in files)
            {
                updatedAttachmentPath += !file.Contains('/') ? $"{DateTime.Now.ToString("yyMMdd")}/{file}," : $"{file},";
            }
            return updatedAttachmentPath.TrimEnd(',');
        }
        private string[] GetFilesArray(string? fileNames)
        {
            if (string.IsNullOrEmpty(fileNames))
            {
                return new string[] { };
            }
            return fileNames.Contains(',') ? fileNames.Split(',') : new string[] { fileNames };
        }

        public async Task<dynamic> PagingVendor(Pagination pagination)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {

                    var quotation = await connection.QueryMultipleAsync(SqlConstants.Vendor.SP_VendorMaster,
                                    new
                                    {
                                        FinancialYear = pagination.FinancialYear,
                                        //BranchId = pagination.LoginBranchId,
                                        SearchText = pagination.SearchText,
                                        SortDirection = pagination.SortDirection,
                                        SortProperty = pagination.SortProperty,
                                        CurrentPage = pagination.CurrentPage,
                                        PerPage = pagination.PerPage,
                                        Mode = "paging",
                                        CreatedBy = pagination.CreatedBy

                                    }, commandType: CommandType.StoredProcedure);

                    var first = quotation.ReadFirstOrDefault<dynamic>();
                    var total = first.Read();
                    var data = quotation.Read<dynamic>().ToList();

                    return data;

                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
