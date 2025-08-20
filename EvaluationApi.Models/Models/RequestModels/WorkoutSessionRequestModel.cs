using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvaluationApi.Models.Models.RequestModels
{
    public class WorkoutSessionRequestModel
    {
    }

    public class WorkoutSessionUpsertRequest
    {
        [Required]
        //[MaxLength(3)]
        public int UserId { get; set; }
        [Required]
        //[MaxLength(100)]
        public string WorkoutType { get; set; }
        [Required]
        //[MaxLength(3)]
        public int? Duration { get; set; }
        [Required]
        [Range(0,2000)]
        public int? CaloriesBurned { get; set; }
    }

    //public class WorkoutSessionFilterModel
    //{
    //    public int? page { get; set; } = 0;
    //    public int? pageSize { get; set; } = 0;
    //    public string? searchText { get; set; }
    //}
}
