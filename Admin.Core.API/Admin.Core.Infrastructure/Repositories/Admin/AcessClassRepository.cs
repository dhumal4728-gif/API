using Dapper;
using Admin.Core.Domain.Model.Admin.AcessClassRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Dynamic;

namespace Admin.Core.Infrastructure.Repositories.Admin
{
    public class AcessClassRepository : IAcessClassRepositroy
    {
        private readonly IDbConnectionString _dbConnectionString;

        public AcessClassRepository(IDbConnectionString dbConnectionString) => _dbConnectionString = dbConnectionString;

        public void Add(AcessClassAggregate acessClass, string acessType)
        {
            try
            {
                var dynamicsParams = new DynamicParameters();
                if (acessType == "accessClass")
                {
                    dynamicsParams.Add("AcessClassName", acessClass.AcessClassName);
                    dynamicsParams.Add("Description", acessClass.Description);
                    dynamicsParams.Add("CreatedBy", acessClass.CreatedBy);
                    dynamicsParams.Add("IsForAdmin", acessClass.IsForAdmin);
                    dynamicsParams.Add("IsForHR", acessClass.IsForHR);
                    dynamicsParams.Add("IsForDvr", acessClass.IsForDvr);
                    dynamicsParams.Add("IsForContainer", acessClass.IsForContainer);
                    dynamicsParams.Add("IsForTruck", acessClass.IsForTruck);
                }
                else if (acessType == "userwiseAcess")
                {
                    dynamicsParams.Add("LogintId", acessClass.LogintId);
                    dynamicsParams.Add("AcessClassId", acessClass.AcessClassId);
                    dynamicsParams.Add("CreatedBy", acessClass.CreatedBy);
                }
                else
                {
                    dynamicsParams.Add("LogintId", acessClass.LogintId);
                    dynamicsParams.Add("BranchId", acessClass.BranchId);
                    dynamicsParams.Add("BranchCode", acessClass.BranchCode);
                    dynamicsParams.Add("CreatedBy", acessClass.CreatedBy);
                }

                dynamicsParams.Add("IsActive", acessClass.IsActive);
                dynamicsParams.Add("mode", EnumHelper.GetEnumDescription(SqlMode.Insert));

                using (var connection = _dbConnectionString.GetConnection())
                {
                    connection.Execute(GetSPNameByAccessClass(acessType), dynamicsParams, commandType: CommandType.StoredProcedure);
                    if (acessType == "userwiseAcess")
                    {
                        connection.Execute(SqlConstants.AcessClass.SP_AddUpdateMenuToUser, new { AccessClassId = acessClass.AcessClassId, Isactive = acessClass.IsActive, LoginId = acessClass.LogintId, acessClass.CreatedBy }, commandType: CommandType.StoredProcedure);
                    }
                }

            }
            catch (Exception)
            {

                throw;
            }
        }

        public AcessClassAggregate Get(int id, string acessType)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var acessClasse = connection.Query<AcessClassAggregate>(GetSPNameByAccessClass(acessType),
                                    new
                                    {

                                        mode = EnumHelper.GetEnumDescription(SqlMode.Select),
                                        Id = id
                                    }, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    return acessClasse;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }


        public async Task<IEnumerable<AcessClassAggregate>> GetAllAsync(string accessType)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var acessClasses = await connection.QueryAsync<AcessClassAggregate>(
                        GetSPNameByAccessClass(accessType),
                        new
                        {
                            mode = EnumHelper.GetEnumDescription(SqlMode.All)
                        },
                        commandType: CommandType.StoredProcedure
                    );
                    return acessClasses;
                }
            }
            catch (SqlException sqlEx)
            {

                throw new Exception($"Error executing stored procedure: {sqlEx.Message}", sqlEx);
            }
            catch (Exception ex)
            {

                throw new Exception($"An error occurred: {ex.Message}", ex);
            }
        }


        //public async Task<IEnumerable<dynamic>> GetUserWiseAccessPaging(int displayStart, int displayLength, int sortCol, string sortDir, string search)
        //{
        //    using (var connection = _dbConnectionString.GetAdminConnection())
        //    {
        //        var acessClasses = await connection.QueryAsync<dynamic>(SqlConstants.AcessClass.SP_UserLoginBranchAcess,
        //                        new
        //                        {
        //                            mode = "paging",
        //                            DisplayLength = displayLength,
        //                            DisplayStart = displayStart,
        //                            SortCol = sortCol,
        //                            SortDir = sortDir,
        //                            Search = search,
        //                        }, commandType: CommandType.StoredProcedure);
        //        return acessClasses.AsEnumerable();
        //    }
        //}
        public async Task<dynamic> GetUserBranchwiseAccessPaging(string searchText, string sortDirection, string sortProperty, int currentPage, int perPage, string accessType)//, string search, string sortDir, string sortPro, string financialYear, string createdBy
        {
            try
            {
                dynamic accessClassModel = new ExpandoObject();
                using (var connection = _dbConnectionString.GetConnection())
                {


                    var userBranchwise = await connection.QueryMultipleAsync(GetSPNameByAccessClass(accessType),
                                    new
                                    {


                                        SearchText = searchText,
                                        SortDirection = sortDirection,
                                        SortProperty = sortProperty,
                                        CurrentPage = currentPage,
                                        PerPage = perPage,
                                        mode = "paging",

                                    }, commandType: CommandType.StoredProcedure);
                    accessClassModel.meta = userBranchwise.ReadFirstOrDefault<dynamic>();

                    accessClassModel.data = userBranchwise.Read<dynamic>().ToList();
                }
                return accessClassModel;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void Remove(int id, string accessType)
        {
            try
            {
                using (var connection = _dbConnectionString.GetAdminConnection())
                {
                    connection.Execute(GetSPNameByAccessClass(accessType), new { mode = EnumHelper.GetEnumDescription(SqlMode.Delete), Id = id }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Update(AcessClassAggregate acessClass, string acessType)
        {
            try
            {
                var dynamicsParams = new DynamicParameters();
                string SP_Name = string.Empty;
                if (acessType == "accessClass")
                {
                    dynamicsParams.Add("AcessClassName", acessClass.AcessClassName);
                    dynamicsParams.Add("Description", acessClass.Description);
                    dynamicsParams.Add("ModifiedBy", acessClass.CreatedBy);
                    dynamicsParams.Add("IsForAdmin", acessClass.IsForAdmin);
                    dynamicsParams.Add("IsForHR", acessClass.IsForHR);
                    dynamicsParams.Add("IsForDvr", acessClass.IsForDvr);
                    dynamicsParams.Add("IsForContainer", acessClass.IsForContainer);
                    dynamicsParams.Add("IsForTruck", acessClass.IsForTruck);
                }
                else if (acessType == "userwiseAcess")
                {
                    dynamicsParams.Add("LogintId", acessClass.LogintId);
                    dynamicsParams.Add("AcessClassId", acessClass.AcessClassId);
                    dynamicsParams.Add("ModifiedBy", acessClass.CreatedBy);
                }
                else
                {
                    dynamicsParams.Add("LogintId", acessClass.LogintId);
                    dynamicsParams.Add("BranchId", acessClass.BranchId);
                    dynamicsParams.Add("BranchCode", acessClass.BranchCode);
                    dynamicsParams.Add("ModifiedBy", acessClass.CreatedBy);
                }
                dynamicsParams.Add("IsActive", acessClass.IsActive);
                dynamicsParams.Add("Id", acessClass.Id);
                dynamicsParams.Add("mode", EnumHelper.GetEnumDescription(SqlMode.Update));

                using (var connection = _dbConnectionString.GetConnection())
                {
                    connection.Execute(GetSPNameByAccessClass(acessType), dynamicsParams, commandType: CommandType.StoredProcedure);
                    if (acessType == "userwiseAcess")
                    {
                        connection.Execute(SqlConstants.AcessClass.SP_AddUpdateMenuToUser, new
                        {
                            AccessClassId = acessClass.AcessClassId,
                            LoginId = acessClass.LogintId,
                            CreatedBy = acessClass.CreatedBy,
                            IsActive = acessClass.IsActive                           
                        }, commandType: CommandType.StoredProcedure);
                    }
                }

            }
            catch (Exception)
            {

                throw;
            }
        }

        private string GetSPNameByAccessClass(string accessType)
        {
            var SpName = string.Empty;
            switch (accessType)
            {
                case "accessClass":
                    SpName = SqlConstants.AcessClass.SP_AcessClassMaster;
                    break;
                case "userwiseAcess":
                    SpName = SqlConstants.AcessClass.SP_UserwsieAcessClassMaster;
                    break;
                default:
                    SpName = SqlConstants.AcessClass.SP_UserLoginBranchAcess;
                    break;
            }
            return SpName;
        }


        public IEnumerable<AcessClassAggregate> GetAccessClassDetails(int id)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var accessClass = connection.Query<AcessClassAggregate>(SqlConstants.AcessClass.SP_AccessClasswiseDetails,
                                    new
                                    {
                                        mode = EnumHelper.GetEnumDescription(SqlMode.Select),
                                        AccessClassId = id
                                    }, commandType: CommandType.StoredProcedure);
                    return accessClass;
                }

            }
            catch (Exception)
            {
                throw;
            }
        }

        //public async Task AddMenu(List<AcessClassAggregate> accessClassWiseDetails)
        //{
        //    if (accessClassWiseDetails == null || accessClassWiseDetails.Count == 0)
        //    {
        //        throw new ArgumentException("No access class details provided.");
        //    }

        //    try
        //    {
        //        using (var connection = _dbConnectionString.GetConnection())
        //        {
        //            // Assuming all items share the same AccessClassId and CreatedBy
        //            var accessClassId = accessClassWiseDetails.FirstOrDefault()?.AcessClassId;
        //            var createdBy = accessClassWiseDetails.FirstOrDefault()?.CreatedBy;

        //            if (accessClassId == null || createdBy == null)
        //            {
        //                throw new InvalidOperationException("AccessClassId or CreatedBy cannot be null.");
        //            }

        //            // Remove existing menu assignments before adding new ones
        //            await connection.ExecuteAsync(SqlConstants.AcessClass.SP_RemoveMenuAssignAccessClass,
        //                new { AccessClassId = accessClassId },
        //                commandType: CommandType.StoredProcedure,
        //                commandTimeout: 900);

        //            // Loop through each AcessClassAggregate and insert them
        //            foreach (var acessClass in accessClassWiseDetails)
        //            {
        //                if (!string.IsNullOrEmpty(acessClass.AcessClassName))
        //                {
        //                    var acessClassParams = new DynamicParameters();
        //                    acessClassParams.Add("AccessClassId", acessClass.AcessClassId);
        //                    acessClassParams.Add("AccessClassName", acessClass.AcessClassName);
        //                    acessClassParams.Add("MenuId", acessClass.MenuId);
        //                    acessClassParams.Add("MenuName", acessClass.MenuName);
        //                    acessClassParams.Add("CreatedBy", acessClass.CreatedBy);
        //                    acessClassParams.Add("mode", EnumHelper.GetEnumDescription(SqlMode.Insert));

        //                    await connection.ExecuteAsync(SqlConstants.AcessClass.SP_AccessClasswiseDetails,
        //                        acessClassParams,
        //                        commandType: CommandType.StoredProcedure,
        //                        commandTimeout: 900);
        //                }
        //            }

        //            // Insert the final menu details
        //            var menuDetailsParams = new DynamicParameters();
        //            menuDetailsParams.Add("mode", "insertMenuDetails");
        //            menuDetailsParams.Add("AccessClassId", accessClassId);
        //            menuDetailsParams.Add("CreatedBy", createdBy);

        //            await connection.ExecuteAsync(SqlConstants.AcessClass.SP_AccessClasswiseDetails,
        //                menuDetailsParams,
        //                commandType: CommandType.StoredProcedure,
        //                commandTimeout: 900);
        //        }
        //    }
        //    catch (SqlException sqlEx)
        //    {
        //        // Log the SQL exception with detailed information
        //        // _log.LogError($"SQL Exception occurred: {sqlEx.Message}", sqlEx);
        //        throw;  // Rethrow or handle as needed
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the general exception
        //        // _log.LogError($"An error occurred while adding access class menu: {ex.Message}", ex);
        //        throw;  // Rethrow or handle as needed
        //    }
        //}

        public async Task AddMenu(List<AcessClassAggregate> accessClassWiseDetails)
        {
            if (accessClassWiseDetails == null || accessClassWiseDetails.Count == 0)
                throw new ArgumentException("No access class details provided.");

            var accessClassId = accessClassWiseDetails.FirstOrDefault()?.AcessClassId;
            var createdBy = accessClassWiseDetails.FirstOrDefault()?.CreatedBy;

            if (accessClassId == null || createdBy == null)
                throw new InvalidOperationException("AccessClassId or CreatedBy cannot be null.");

            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {                    
                    // Step 2: Create DataTable to pass as TVP
                    var accessClassWiseTableDetails = new DataTable();
                    accessClassWiseTableDetails.Columns.Add("AccessClassId", typeof(int));
                    accessClassWiseTableDetails.Columns.Add("AccessClassName", typeof(string));
                    accessClassWiseTableDetails.Columns.Add("MenuId", typeof(int));
                    accessClassWiseTableDetails.Columns.Add("MenuName", typeof(string));
                    accessClassWiseTableDetails.Columns.Add("CreatedBy", typeof(string));

                    foreach (var item in accessClassWiseDetails)
                    {
                        if (!string.IsNullOrEmpty(item.AcessClassName))
                        {
                            accessClassWiseTableDetails.Rows.Add(item.AcessClassId, item.AcessClassName, item.MenuId, item.MenuName, item.CreatedBy);
                        }
                    }

                    // Step 3: Call existing SP with TVP and mode = Insert
                    var parameters = new DynamicParameters();
                    parameters.Add("accessClassWiseTableDetails", accessClassWiseTableDetails.AsTableValuedParameter("dbo.tblAccessClassMenuTVP")); // your SQL-defined TVP
                    parameters.Add("mode", EnumHelper.GetEnumDescription(SqlMode.Insert)); // "Insert"

                    await connection.ExecuteAsync(SqlConstants.AcessClass.SP_AccessClasswiseDetails,
                        parameters,
                        commandType: CommandType.StoredProcedure,
                        commandTimeout: 900);

                    // Step 4: Final menu details insert
                    var menuDetailsParams = new DynamicParameters();
                    menuDetailsParams.Add("mode", "insertMenuDetails");
                    menuDetailsParams.Add("AccessClassId", accessClassId);
                    menuDetailsParams.Add("CreatedBy", createdBy);

                    await connection.ExecuteAsync(SqlConstants.AcessClass.SP_AccessClasswiseDetails,
                        menuDetailsParams,
                        commandType: CommandType.StoredProcedure,
                        commandTimeout: 900);
                }
            }
            catch (SqlException)
            {
                throw; // Add logging if needed
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<IEnumerable<dynamic>> GetActiveSearched(string searchTerm)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var acessClasses = await connection.QueryAsync<dynamic>(
                        SqlConstants.AcessClass.SP_GetSearchedActiveContactList,
                        new {
                        SearchTerm = searchTerm
                        },
                        commandType: CommandType.StoredProcedure
                    );
                    return acessClasses;
                }
            }
            catch (SqlException sqlEx)
            {

                throw new Exception($"Error executing stored procedure: {sqlEx.Message}", sqlEx);
            }
            catch (Exception ex)
            {

                throw new Exception($"An error occurred: {ex.Message}", ex);
            }
        }
    }

}
