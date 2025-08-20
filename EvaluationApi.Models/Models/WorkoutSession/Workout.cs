using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EvaluationApi.Models.Models.WorkoutSession;

[Table("WorkoutSession")]
public partial class Workout
{
    [Key]
    [Column("WorkoutSessionID")]
    public int WorkoutSessionId { get; set; }

    [Column("WorkoutSessionSID")]
    [StringLength(50)]
    public string WorkoutSessionSid { get; set; } = null!;

    [Column("UserID")]
    public int UserId { get; set; }

    [StringLength(30)]
    public string WorkoutType { get; set; } = null!;

    public int? Duration { get; set; }

    public int? CaloriesBurned { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ModifiedAt { get; set; }

    public int Status { get; set; }
}
