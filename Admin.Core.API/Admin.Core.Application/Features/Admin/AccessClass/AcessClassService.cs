using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Dapper;
using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Model.Admin;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.AcessClassRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Admin.Core.Infrastructure.Repositories.Admin;

namespace Admin.Core.Application.Features.Admin.AcessClass
{
    public class AcessClassService : IAcessClassService
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly IAcessClassRepositroy _acessClassRepository;
        private readonly ILog _log;
        private readonly IMapper _mapper;

        public AcessClassService(IDbConnectionString dbConnectionString, ILog log, IMapper mapper, AcessClassRepository acessClassRepository)
        {
            _dbConnectionString = dbConnectionString;
            _acessClassRepository = acessClassRepository;
            _log = log;
            _mapper = mapper;
        }

        /// <summary>
        /// Function used to Add Access Class
        /// </summary>
        /// <param name="acessClass"></param>
        /// <param name="acessType"></param>
        /// <returns></returns>
        public CommandResult Add(AcessClassModel acessClass, string acessType)
        {
            try
            {
                var model = _mapper.Map<AcessClassAggregate>(acessClass);
                _acessClassRepository.Add(model, acessType);
                return CommandResult.Success;
            }
            catch (SqlException sqlEx)
            {
                ExceptionHelper.PopulateCustomDataExceptionObject(new { acessClass, acessType }, ref sqlEx);
                _log.LogDetailedException(sqlEx);
                return CommandResult.Fail(sqlEx.Message);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public CommandResult AddAccessClassMenuDetails(List<AcessClassModel> accessClassWiseDetails)
        {
            try
            {
                using (var connection = _dbConnectionString.GetAdminConnection())
                {
                    connection.Execute(SqlConstants.AcessClass.SP_RemoveMenuAssignAccessClass, param: new { AccessClassId = accessClassWiseDetails.Select(x => x.AcessClassId).FirstOrDefault() }, commandType: CommandType.StoredProcedure,
                        commandTimeout: 900);

                    foreach (var acessClassName in accessClassWiseDetails)
                    {
                        if (!string.IsNullOrEmpty(acessClassName.AcessClassName))
                        {
                            var acessClassParams = new DynamicParameters();
                            acessClassParams.Add("AccessClassId", acessClassName.AcessClassId);
                            acessClassParams.Add("AccessClassName", acessClassName.AcessClassName);
                            acessClassParams.Add("MenuId", acessClassName.MenuId);
                            acessClassParams.Add("MenuName", acessClassName.MenuName);
                            acessClassParams.Add("CreatedBy", acessClassName.CreatedBy);
                            acessClassParams.Add("mode", EnumHelper.GetEnumDescription(SqlMode.Insert));
                            connection.Execute(SqlConstants.AcessClass.SP_AccessClasswiseDetails, acessClassParams, commandType: CommandType.StoredProcedure, commandTimeout: 900);
                        }
                    }

                    var menuDetailsParams = new DynamicParameters();
                    menuDetailsParams.Add("mode", "insertMenuDetails");
                    menuDetailsParams.Add("AccessClassId", accessClassWiseDetails.Select(x => x.AcessClassId).FirstOrDefault());
                    menuDetailsParams.Add("CreatedBy", accessClassWiseDetails.Select(x => x.CreatedBy).FirstOrDefault());

                    connection.Execute(SqlConstants.AcessClass.SP_AccessClasswiseDetails, menuDetailsParams , commandType: CommandType.StoredProcedure, commandTimeout: 900);
                }
                return CommandResult.Success;
            }
            catch (SqlException sqlEx)
            {
                ExceptionHelper.PopulateCustomDataExceptionObject(accessClassWiseDetails, ref sqlEx);
                _log.LogDetailedException(sqlEx);
                return CommandResult.Fail(sqlEx.Message);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        /// <summary>
        /// Function Used To Get Access Class By Id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="acessType"></param>
        /// <returns></returns>
        public CommandResult Get(int id, string acessType)
        {
            try
            {
                var model = _acessClassRepository.Get(id, acessType);
                var result = _mapper.Map<AcessClassModel>(model);
                return CommandResult.SuccessWithOutput(result);
            }
            catch (SqlException sqlEx)
            {
                ExceptionHelper.PopulateCustomDataExceptionObject(new { id, acessType }, ref sqlEx);
                _log.LogDetailedException(sqlEx);
                return CommandResult.Fail(sqlEx.Message);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        /// <summary>
        /// Function Used To Get All Access Class
        /// </summary>
        /// <param name="acessType"></param>
        /// <returns></returns>
        public CommandResult GetAll(string acessType)
        {
            if (string.IsNullOrEmpty(acessType))
            {
                return CommandResult.Fail("Access type must be provided.");
            }

            try
            {
                var model = _acessClassRepository.GetAllAsync(acessType);
                var result = _mapper.Map<IEnumerable<AcessClassModel>>(model);
                return CommandResult.SuccessWithOutput(result);
            }
            catch (SqlException sqlEx)
            {
                ExceptionHelper.PopulateCustomDataExceptionObject(new { acessType }, ref sqlEx);
                _log.LogDetailedException(sqlEx);
                return CommandResult.Fail($"Database error: {sqlEx.Message}");
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail($"An error occurred: {ex.Message}");
            }
        }


        /// <summary>
        /// Function used to get paged list for user login branch access
        /// </summary>
        /// <param name="displayStart"></param>
        /// <param name="displayLength"></param>
        /// <param name="sortCol"></param>
        /// <param name="sortDir"></param>
        /// <param name="search"></param>
        //public async Task<IEnumerable<dynamic>> GetUserBranchwiseAccessPaging(string searchText, string sortDirection, string sortProperty, int currentPage, int perPage)
        //{
        //    try
        //    {
        //        var model = await _acessClassRepository.GetUserBranchwiseAccessPaging(searchText,  sortDirection,  sortProperty,  currentPage,  perPage);
        //        return model;
        //    }
        //    catch (Exception ex)
        //    {
        //        _log.LogException(ex);
        //    }
        //    return null;
        //}

        /// <summary>
        /// Function Used To Remove Access Class
        /// </summary>
        /// <param name="id"></param>
        /// <param name="acessType"></param>
        /// <returns></returns>
        public CommandResult Remove(int id, string acessType)
        {
            try
            {
                _acessClassRepository.Remove(id, acessType);
                return CommandResult.Success;
            }
            catch (SqlException sqlEx)
            {
                ExceptionHelper.PopulateCustomDataExceptionObject(new { id, acessType }, ref sqlEx);
                _log.LogDetailedException(sqlEx);
                return CommandResult.Fail(sqlEx.Message);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
        /// <summary>
        /// Function Used To Update Access Class
        /// </summary>
        /// <param name="acessClass"></param>
        /// <param name="acessType"></param>
        /// <returns></returns>
        public CommandResult Update(AcessClassModel acessClass, string acessType)
        {
            try
            {
                var model = _mapper.Map<AcessClassAggregate>(acessClass);
                _acessClassRepository.Update(model, acessType);
                return CommandResult.Success;
            }
            catch (SqlException sqlEx)
            {
                ExceptionHelper.PopulateCustomDataExceptionObject(new { acessClass, acessType }, ref sqlEx);
                _log.LogDetailedException(sqlEx);
                return CommandResult.Fail(sqlEx.Message);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        /// <summary>
        /// Function used to get branch list based on user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public CommandResult GetBranchAccessByUser(int userId)
        {
            try
            {
                using (var conn = _dbConnectionString.GetConnection())
                {
                    var userBranchList = conn.Query<AcessClassModel>(SqlConstants.AcessClass.SP_UserLoginBranchAcess,
                                         new
                                         {
                                             LogintId = userId,
                                             mode = "branchAccessByUser"
                                         }, commandType: System.Data.CommandType.StoredProcedure);

                    return CommandResult.SuccessWithOutput(userBranchList);
                }
            }
            catch (SqlException sqlEx)
            {
                ExceptionHelper.PopulateCustomDataExceptionObject(new { userId }, ref sqlEx);
                _log.LogDetailedException(sqlEx);
                return CommandResult.Fail(sqlEx.Message);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<dynamic> GetUserAccessByBranch(int branchId)
        {
            using (var connection = _dbConnectionString.GetAdminConnection())
            {
                return await connection.QueryAsync<dynamic>(SqlConstants.AcessClass.SP_UserLoginBranchAcess, new
                {
                    BranchId = branchId,
                    mode = "userAccessByBranch"
                }, commandType: CommandType.StoredProcedure);
            }
        }


        /// <summary>
        /// Function used to get Access Class By Id
        /// </summary>
        /// <param name="Accesss Class Id"></param>
        /// <returns></returns>

        public CommandResult GetAccessClassDetails(int id)
        {
            try
            {
                var result = _acessClassRepository.GetAccessClassDetails(id);
                return CommandResult.SuccessWithOutput(_mapper.Map<IEnumerable<AcessClassModel>>(result));
            }
            catch (SqlException sqlEx)
            {
                ExceptionHelper.PopulateCustomDataExceptionObject(id, ref sqlEx);
                _log.LogDetailedException(sqlEx);
                return CommandResult.Fail(sqlEx.Message);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }


    }
}
