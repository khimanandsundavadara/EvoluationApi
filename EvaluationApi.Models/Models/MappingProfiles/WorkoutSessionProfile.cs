using AutoMapper;
//using EvaluationApi.Models.Models.School;
using EvaluationApi.Models.Models.ResponseModels;
using EvaluationApi.Models.Models.RequestModels;
using EvaluationApi.Models.Models.WorkoutSession;

namespace EvaluationApi.Models.Models.MappingProfiles
{
    public class WorkoutSessionProfile : Profile
    {
        public WorkoutSessionProfile()
        {
            CreateMap<Workout, WorkoutSessionResponseModel>();

            CreateMap<WorkoutSessionUpsertRequest, Workout>();
        }
    }
}
