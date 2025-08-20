using AutoMapper;
using EvaluationApi.Common;
using EvaluationApi.Models.Models.RequestModels;
using EvaluationApi.Models.Models.ResponseModels;
using EvaluationApi.Models.Models.SpDbContext;
using EvaluationApi.Models.Models.WorkoutSession;
using EvaluationApi.Service.Repository.Interfaces;
using EvaluationApi.Service.RepositoryFactory;
using EvaluationApi.Service.UnitOfWork;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Serilog;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EvaluationApi.Models.Models.CommonModel;

namespace EvaluationApi.Service.Repository.Implementations
{
    public class WorkoutSessionRepository : IWorkoutSessionRepository
    {
        private readonly WorkoutSessionSpContext _spContext;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public WorkoutSessionRepository(WorkoutSessionSpContext spContext, IUnitOfWork unitOfWork, IMapper mapper) 
        { 
            _spContext = spContext;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Models.Models.CommonModel.Page> List(Dictionary<string, object> parameters)
        {
            Log.Information("Entered into List repo");
            var sqlQuery = "sp_GetSessions {0}";
            var xmlParams = CommonHelper.DictionaryToXml(parameters,"Search");
            Log.Information("xmlParams --", xmlParams);
            object[] param = { xmlParams };
            var result = await _spContext.ExecutreStoreProcedureResultList(sqlQuery, param);
            
            Log.Information("response send successfully");
            return result;
        }

        public async Task<bool> updateWorkoutSession(string sessionSID, WorkoutSessionUpsertRequest sessionRequest)
        {
            var session = await _unitOfWork.GetRepository<Workout>().SingleOrDefaultAsync(x=>x.WorkoutSessionSid == sessionSID && x.Status == (int)SessionStatus.Active);
            Log.Information("session fetched succesfully", session);
            if (session == null) return false;

            session.WorkoutType = sessionRequest.WorkoutType;
            session.Duration = sessionRequest.Duration;
            session.CaloriesBurned = sessionRequest.CaloriesBurned;
            session.ModifiedAt = DateTime.UtcNow;

            _unitOfWork.GetRepository<Workout>().Update(session);
            await _unitOfWork.CommitAsync();
            Log.Information("response send successfully");
            return true;
        }

        public async Task<bool> deleteWorkoutSession(string sessionSid)
        {
            var session = await _unitOfWork.GetRepository<Workout>().SingleOrDefaultAsync(x => x.WorkoutSessionSid == sessionSid && x.Status == (int)SessionStatus.Active);
            Log.Information("session fetched succesfully", session);
            if (session == null) return false;

            session.Status = (int)SessionStatus.Delete;
            session.ModifiedAt = DateTime.UtcNow;

            _unitOfWork.GetRepository<Workout>().Update(session);
            await _unitOfWork.CommitAsync();
            Log.Information("response send successfully");
            return true;
        }

        public async Task<WorkoutSessionResponseModel?> GetSessionBySid(string sessionSid)
        {
            var sqlQuery = "sp_GetSessionByID {0}";
            object[] param = { sessionSid };
            var result = await _spContext.ExecuteStoreProcedure(sqlQuery, param);
            Log.Information("sp executed for get by sid");

            WorkoutSessionResponseModel res = JsonConvert.DeserializeObject<WorkoutSessionResponseModel>(result);
            Log.Information("response send successfully");
            return res;
        }

        
        public async Task<List<WorkoutSessionResponseModel>> insertWorkOutSession(List<WorkoutSessionUpsertRequest> sessions)
        {
            Log.Information("Entered int insert repo");
            List<Workout> insertList = new List<Workout>();
            try
            {
                foreach(WorkoutSessionUpsertRequest session in sessions)
                {
                    Log.Information("Inside for loop of insert repo");
                    var newsession = _mapper.Map<Workout>(session);
                    newsession.WorkoutSessionSid = "work" + Guid.NewGuid().ToString().Substring(0, 15);
                    newsession.Status = 1;
                    newsession.CreatedAt = DateTime.UtcNow;
                    newsession.ModifiedAt = DateTime.UtcNow;

                    insertList.Add(newsession);
                }

                await _unitOfWork.GetRepository<Workout>().InsertAsync(insertList);
                await _unitOfWork.CommitAsyncWithTransaction();

                if (_unitOfWork.dbContextTransaction != null)
                {
                    await _unitOfWork.dbContextTransaction.CommitAsync();
                }

                List<WorkoutSessionResponseModel> response = _mapper.Map<List<WorkoutSessionResponseModel>>(insertList);
                Log.Information("response ready", response);
                return response;
            }
            catch(Exception e)
            {
                if (_unitOfWork.dbContextTransaction != null)
                {
                    await _unitOfWork.dbContextTransaction.RollbackAsync();
                }
                return null;

            }
        }
    }
}
