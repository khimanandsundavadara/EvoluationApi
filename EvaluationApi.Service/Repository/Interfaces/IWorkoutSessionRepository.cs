using EvaluationApi.Models.Models.CommonModel;
using EvaluationApi.Models.Models.RequestModels;
using EvaluationApi.Models.Models.ResponseModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvaluationApi.Service.Repository.Interfaces
{
    public interface IWorkoutSessionRepository
    {
        Task<Page> List(Dictionary<string, object> parameters);
        Task<WorkoutSessionResponseModel> GetSessionBySid(string sessionSid);
        Task<bool> updateWorkoutSession(string sessionSID, WorkoutSessionUpsertRequest sessionRequest);
        Task<bool> deleteWorkoutSession(string studentSid);
        Task<List<WorkoutSessionResponseModel>> insertWorkOutSession(List<WorkoutSessionUpsertRequest> sessions);
    }
}
