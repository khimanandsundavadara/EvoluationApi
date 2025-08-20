using EvaluationApi.Models.Models.CommonModel;
using EvaluationApi.Models.Models.RequestModels;
using EvaluationApi.Models.Models.ResponseModels;
using EvaluationApi.Service.Repository.Implementations;
using EvaluationApi.Service.Repository.Interfaces;
using EvaluationApi.Service.RepositoryFactory;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Serilog;

namespace EvaluationApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkoutSessionController : BaseController
    {
        private readonly IWorkoutSessionRepository _spRepository;
        public WorkoutSessionController(IWorkoutSessionRepository spRepository)
        {
            _spRepository = spRepository;
        }

        [HttpGet()]
        public async Task<ActionResult<IEnumerable<WorkoutSessionResponseModel>>> GetAllUsers([FromQuery] SearchRequestModel model)
        {
            Log.Information("GetAllUsers API hit");
            var parameters = FillParamesFromModel(model);

            var response = await _spRepository.List(parameters);
            List<WorkoutSessionResponseModel> result = JsonConvert.DeserializeObject<List<WorkoutSessionResponseModel>>(response.Result?.ToString() ?? "[]") ?? [];
            response.Result = result;

            if (response == null)
            {
                return NotFound();
            }
            return Ok(BindSearchResult(response,model,"result"));
        }

        [HttpPost("update/{sessionSid}")]
        public async Task<IActionResult> UpdateWorkoutSession([FromRoute] string sessionSid, [FromBody] WorkoutSessionUpsertRequest sessionRequest)
        {
            Log.Information("UpdateWorkoutSession API hit");
            var response = await _spRepository.updateWorkoutSession(sessionSid, sessionRequest);

            if (!response)
            {
                return NotFound();
            }
            return Ok();
        }

        [HttpDelete("{sessionSid}")]
        public async Task<IActionResult> DeleteWorkoutSession([FromRoute] string sessionSid)
        {
            Log.Information("DeleteWorkoutSession API hit");
            var response = await _spRepository.deleteWorkoutSession(sessionSid);

            if(!response) return
                    NotFound();

            return Ok();
        }

        [HttpGet("{sessionSid}")]
        public async Task<ActionResult<WorkoutSessionResponseModel>> getSessionByID([FromRoute] string sessionSid)
        {
            Log.Information("getSessionByID API hit");
            var response = await _spRepository.GetSessionBySid(sessionSid);

            if(response == null) return NotFound();

            return Ok(response);
        }

        [HttpPost("insert")]
        public async Task<ActionResult<List<WorkoutSessionResponseModel>>> InsertSessions(
            [FromBody] List<WorkoutSessionUpsertRequest> sessionRequests)
        {
            Log.Information("Insert Sessions API hit");

            var response = await _spRepository.insertWorkOutSession(sessionRequests);

            if (response == null)
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = "Insertion failed"
                });
            }

            return StatusCode(StatusCodes.Status201Created, new
            {
                StatusCode = 201,
                Message = "Inserted successfully",
                Data = response
            });
        }

    }
}
