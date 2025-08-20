//using EvaluationApi.Models.Models.School;
using AutoMapper;
using EvaluationApi.Models.Models.RequestModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvaluationApi.Models.Models.ResponseModels
{
    //public class WorkoutSessionProfile : Profile
    //{
    //    public WorkoutSessionProfile()
    //    {
    //        CreateMap<WorkoutSession, WorkoutSessionResponseModel>();

    //        CreateMap<WorkoutSessionRequestModel, WorkoutSession>();
    //    }
    //}

    public class WorkoutSessionResponseModel
    {
        public string WorkoutSessionSid {  get; set; }
        public int UserId { get; set; }
        public string WorkoutType { get; set; }
        public int? Duration { get; set; }
        public int? CaloriesBurned { get; set; }
        public int Status { get; set; }

    }

    public class StudentUpsertResponse
    {
        public string Message { get; set; }

        public int StatusCode { get; set; }
        public WorkoutSessionResponseModel? StudentResponseModel { get; set; }
    }
}
