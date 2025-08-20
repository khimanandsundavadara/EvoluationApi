
using EvaluationApi.Helper;
using EvaluationApi.Models.Models.SpDbContext;
using EvaluationApi.Models.Models.WorkoutSession;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using EvaluationApi.Service.Repository.Interfaces;
using EvaluationApi.Service.Repository.Implementations;
using Serilog;

namespace EvaluationApi
{
    public class Program
    {
        public readonly IConfiguration Configuration;
        public Program(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        public static void Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateLogger();
            Log.Information("Application Starts");

            try
            {
                var builder = WebApplication.CreateBuilder(args);

                var connectionString = builder.Configuration.GetConnectionString("DBConnection");

                builder.Services.AddDbContext<WorkoutSessionDbContext>(options =>
                {
                    options.UseSqlServer(connectionString, sqlServerOptionsAction: sqlOptions =>
                    {

                    });
                    options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
                    options.EnableSensitiveDataLogging(true);
                }, ServiceLifetime.Transient);
                Log.Information("DB context added succesfully!");

                builder.Services.AddDbContext<WorkoutSessionSpContext>(options =>
                {
                    options.UseSqlServer(connectionString, sqlServerOptionsAction: sqlOptions =>
                    {

                        sqlOptions.EnableRetryOnFailure();

                    });
                    options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
                    options.EnableSensitiveDataLogging(true);
                }, ServiceLifetime.Transient);
                Log.Information("sp context added succesfully!");
                // Register the UserService
                UnitOfWorkServiceCollectionExtentions.AddUnitOfWork<WorkoutSessionDbContext>(builder.Services);
                Log.Information("unitofwork added successfully!");

                builder.Services.AddDbContext<WorkoutSessionDbContext>(options =>
                    options.UseSqlServer(connectionString));

                builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly(), Assembly.Load("EvaluationApi.Models"));
                // Add services to the container.

                builder.Services.AddScoped<IWorkoutSessionRepository, WorkoutSessionRepository>();


                builder.Services.AddControllers();
                // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
                builder.Services.AddEndpointsApiExplorer();
                builder.Services.AddSwaggerGen();

                var app = builder.Build();

                app.UseMiddleware<ExceptionMiddleware>();

                // Configure the HTTP request pipeline.
                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI();
                }

                app.UseHttpsRedirection();

                app.UseAuthorization();


                app.MapControllers();

                app.Run();
            }
            catch (Exception ex) 
            {
                Log.Warning("error ocuured", ex.Message); 
            }
            finally
            {
                Log.Information("This is Finally");
                Log.CloseAndFlush();
            }
        }
    }
}
