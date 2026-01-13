using Admin.Core.Domain.Core;
using Admin.Core.Domain.Model.Admin.ContactRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Admin
{
    public class ContactRepository : IContactRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public ContactRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task Add(ContactAggregate contact)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("Title", contact.Title);
                    dynamicParams.Add("FirstName", contact.FirstName);
                    dynamicParams.Add("MiddleName", contact.MiddleName);
                    dynamicParams.Add("LastName", contact.LastName);
                    dynamicParams.Add("LoginId", contact.LoginId);
                    dynamicParams.Add("Password", contact.Password);
                    dynamicParams.Add("UserSecurityQuestionId", contact.UserSecurityQuestionId);
                    dynamicParams.Add("SecurityAnswer", contact.SecurityAnswer);
                    dynamicParams.Add("Designation", contact.Designation);
                    dynamicParams.Add("BranchId", contact.BranchId);
                    dynamicParams.Add("AreaId", contact.AreaId);
                    dynamicParams.Add("StateId", contact.StateId);
                    dynamicParams.Add("DistrictId", contact.DistrictId);
                    dynamicParams.Add("ReportingAuthorityId", contact.ReportingAuthorityId);
                    dynamicParams.Add("IsActive", contact.IsActive);
                    dynamicParams.Add("PhoneNo", contact.PhoneNo);
                    dynamicParams.Add("EmailId", contact.EmailId);
                    dynamicParams.Add("Mobile", contact.Mobile);
                    dynamicParams.Add("DateOfBirth", DateTime.Now);
                    dynamicParams.Add("PrimaryAddress", contact.PrimaryAddress);
                    dynamicParams.Add("Role", contact.Role);
                    dynamicParams.Add("JoiningDate", DateTime.Now);
                    dynamicParams.Add("LicenceType", contact.LicenceType);
                    dynamicParams.Add("Pan", contact.Pan);
                    dynamicParams.Add("Access", contact.Access);
                    dynamicParams.Add("OperatingBranch", contact.OperatingBranch);
                    dynamicParams.Add("OperatingBranchCode", contact.OperatingBranchCode);
                    dynamicParams.Add("CreatedBy", contact.CreatedBy);
                    dynamicParams.Add("MaritalStatus", contact.MaritalStatus);
                    dynamicParams.Add("ConfirmDate", DateTime.Now);
                    dynamicParams.Add("Aadhar", contact.Aadhar);
                    dynamicParams.Add("ESINo", contact.ESINo);
                    dynamicParams.Add("PFNo", contact.PFNo);
                    dynamicParams.Add("UAN", contact.UAN);
                    dynamicParams.Add("EmpCode", contact.EmpCode);
                    dynamicParams.Add("PunchingCode", contact.PunchingCode);
                    dynamicParams.Add("WorkLocation", contact.WorkLocation);
                    dynamicParams.Add("BankName", contact.BankName);
                    dynamicParams.Add("BankAccountNo", contact.BankAccountNo);
                    dynamicParams.Add("BankIFSCCode", contact.BankIFSCCode);
                    dynamicParams.Add("IsPermanent", contact.IsPermanent);
                    dynamicParams.Add("DesignationRoleId", contact.DesignationRoleId);
                    dynamicParams.Add("Gender", contact.Gender);
                    dynamicParams.Add("DocumentDateOfBirth", DateTime.Now);
                    dynamicParams.Add("Location", contact.Location);
                    dynamicParams.Add("FullName", contact.FullName);
                    dynamicParams.Add("OfficialEmailId", contact.OfficialEmailId);
                    dynamicParams.Add("Department", contact.Department);
                    dynamicParams.Add("CostCenterId", contact.CostCenterId);
                    dynamicParams.Add("mode", nameof(SqlMode.Insert));
                    dynamicParams.Add("ContactId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    
                    await connection.ExecuteAsync(SqlConstants.Contact.SP_ContactMaster, dynamicParams, commandType: CommandType.StoredProcedure);

                    var contactId = dynamicParams.Get<int>("ContactId");

                    if (contactId != 0)
                    {
                        foreach (var category in contact.EmployeeCategories)
                        {
                            var param = new DynamicParameters();
                            param.Add("ContactId", contactId);
                            param.Add("CategoryName", category.CategoryName);
                            param.Add("CategoryValue", category.CategoryValue);
                            param.Add("CategoryEffectiveFrom", category.CategoryEffectiveFrom);
                            param.Add("CreatedBy", contact.CreatedBy);
                            
                            await connection.ExecuteAsync(SqlConstants.Contact.SP_AddEmployeeCategory, param, commandType: CommandType.StoredProcedure);
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> Get(int id, int candidateId = 0)
        {
            try
            {
                dynamic contactAggregate = new ExpandoObject();

                using (var connection = _dbConnectionString.GetConnection())
                {
                    var contactModel = await connection.QueryMultipleAsync(SqlConstants.Contact.SP_ContactMaster,
                                            new
                                            {
                                                mode = nameof(SqlMode.Select),
                                                Id = id,
                                                candidateId
                                            }, commandType: CommandType.StoredProcedure);

                    contactAggregate = contactModel.ReadFirstOrDefault<dynamic>();

                    if (contactAggregate != null)
                    {
                        contactAggregate.EmployeeCategories = contactModel.Read<dynamic>().ToList();
                    }

                    return contactAggregate;

                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IEnumerable<dynamic>> GetAll(bool includeInActiveRecords = false)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var contact = await connection.QueryAsync<dynamic>(SqlConstants.Contact.SP_ContactMaster, new { mode = nameof(SqlMode.All),IncludeInActiveRecords = includeInActiveRecords }, commandType: CommandType.StoredProcedure);
                    return contact;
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
                    await connection.ExecuteAsync(SqlConstants.Contact.SP_ContactMaster, new { mode = nameof(SqlMode.Delete), Id = id }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task Update(ContactAggregate contact)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("Title", contact.Title);
                    dynamicParams.Add("FirstName", contact.FirstName);
                    dynamicParams.Add("MiddleName", contact.MiddleName);
                    dynamicParams.Add("LastName", contact.LastName);
                    dynamicParams.Add("UserSecurityQuestionId", contact.UserSecurityQuestionId);
                    dynamicParams.Add("SecurityAnswer", contact.SecurityAnswer);
                    dynamicParams.Add("Designation", contact.Designation);
                    dynamicParams.Add("BranchId", contact.BranchId);
                    dynamicParams.Add("AreaId", contact.AreaId);
                    dynamicParams.Add("StateId", contact.StateId);
                    dynamicParams.Add("DistrictId", contact.DistrictId);
                    dynamicParams.Add("ReportingAuthorityId", contact.ReportingAuthorityId);
                    dynamicParams.Add("IsActive", contact.IsActive);
                    dynamicParams.Add("PhoneNo", contact.PhoneNo);
                    dynamicParams.Add("EmailId", contact.EmailId);
                    dynamicParams.Add("Mobile", contact.Mobile);
                    dynamicParams.Add("DateOfBirth", contact.DateOfBirth);
                    dynamicParams.Add("PrimaryAddress", contact.PrimaryAddress);
                    dynamicParams.Add("Role", contact.Role);
                    dynamicParams.Add("JoiningDate", contact.JoiningDate);
                    dynamicParams.Add("LicenceType", contact.LicenceType);
                    dynamicParams.Add("Pan", contact.Pan);
                    dynamicParams.Add("Access", contact.Access);
                    dynamicParams.Add("OperatingBranch", contact.OperatingBranch);
                    dynamicParams.Add("OperatingBranchCode", contact.OperatingBranchCode);
                    dynamicParams.Add("ModifiedBy", contact.ModifiedBy);
                    dynamicParams.Add("MaritalStatus", contact.MaritalStatus);
                    dynamicParams.Add("ConfirmDate", contact.ConfirmDate);
                    dynamicParams.Add("Aadhar", contact.Aadhar);
                    dynamicParams.Add("ESINo", contact.ESINo);
                    dynamicParams.Add("PFNo", contact.PFNo);
                    dynamicParams.Add("UAN", contact.UAN);
                    dynamicParams.Add("EmpCode", contact.EmpCode);
                    dynamicParams.Add("PunchingCode", contact.PunchingCode);
                    dynamicParams.Add("WorkLocation", contact.WorkLocation);
                    dynamicParams.Add("BankName", contact.BankName);
                    dynamicParams.Add("BankAccountNo", contact.BankAccountNo);
                    dynamicParams.Add("BankIFSCCode", contact.BankIFSCCode);
                    dynamicParams.Add("IsPermanent", contact.IsPermanent);
                    dynamicParams.Add("DesignationRoleId", contact.DesignationRoleId);
                    dynamicParams.Add("FullName", contact.FullName);
                    dynamicParams.Add("OfficialEmailId", contact.OfficialEmailId);
                    dynamicParams.Add("Location", contact.Location);
                    dynamicParams.Add("Gender", contact.Gender);
                    dynamicParams.Add("DocumentDateOfBirth", contact.DocumentDateOfBirth);
                    dynamicParams.Add("Department", contact.Department);
                    dynamicParams.Add("CostCenterId", contact.CostCenterId);
                    dynamicParams.Add("Id", contact.Id);
                    dynamicParams.Add("mode", nameof(SqlMode.Update));
                    
                    await connection.ExecuteAsync(SqlConstants.Contact.SP_ContactMaster, dynamicParams, commandType: CommandType.StoredProcedure);

                    //SETTING PREVIOUS CATEGORIES TO INACTIVE SO THAT NEW CATEGORIES CAN BE INSERTED
                    await connection.ExecuteAsync(SqlConstants.Contact.SP_ContactMaster, new
                    {
                        mode = "inactiveCategories",
                        ContactId = contact.Id
                    }, commandType: CommandType.StoredProcedure);

                    foreach (var category in contact.EmployeeCategories)
                    {
                        var param = new DynamicParameters();
                        param.Add("ContactId", contact.Id);
                        param.Add("CategoryName", category.CategoryName);
                        param.Add("CategoryValue", category.CategoryValue);
                        param.Add("CategoryEffectiveFrom", category.CategoryEffectiveFrom);
                        param.Add("CreatedBy", contact.CreatedBy);
                        param.Add("Id", category.Id);
                        
                        await connection.ExecuteAsync(SqlConstants.Contact.SP_AddEmployeeCategory, param, commandType: CommandType.StoredProcedure);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> PagingContact(Pagination pagination)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {

                    var quotation = await connection.QueryMultipleAsync(SqlConstants.Contact.SP_ContactMaster,
                                    new
                                    {
                                        FinancialYear = pagination.FinancialYear,
                                        BranchId = pagination.LoginBranchId,
                                        SearchText = pagination.SearchText,
                                        SortDirection = pagination.SortDirection,
                                        SortProperty = pagination.SortProperty,
                                        CurrentPage = pagination.CurrentPage,
                                        PerPage = pagination.PerPage,
                                        Mode = "paging",
                                        CreatedBy = pagination.CreatedBy

                                    }, commandType: CommandType.StoredProcedure);

                    var first = quotation.ReadFirstOrDefault<dynamic>();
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
