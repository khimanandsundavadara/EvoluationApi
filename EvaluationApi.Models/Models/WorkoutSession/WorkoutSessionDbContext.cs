using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EvaluationApi.Models.Models.WorkoutSession;

public partial class WorkoutSessionDbContext : DbContext
{
    public WorkoutSessionDbContext(DbContextOptions<WorkoutSessionDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Workout> WorkoutSessions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Workout>(entity =>
        {
            entity.Property(e => e.WorkoutSessionSid).IsFixedLength();
            entity.Property(e => e.WorkoutType).IsFixedLength();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
