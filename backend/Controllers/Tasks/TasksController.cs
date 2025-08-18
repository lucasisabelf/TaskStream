using TaskStream.Contract.Model.DTO;
using Microsoft.AspNetCore.Mvc;
using TaskStream.Contract.Service;
using TaskStream.Contract.Models;

namespace backend.Controllers.Tasks
{
    [ApiController]
    [Route("/{roomName}/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly IService<TaskDTO> _taskService;

        public TasksController(IService<TaskDTO> taskService)
        {
            _taskService = taskService;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<TaskDTO>> DeleteAsync(int id)
        {
            try
            {
                ApiResult<TaskDTO> result = await _taskService.DeleteAsync(id);

                if (!result.Sucess)
                    return StatusCode(result.Error?.Status ?? 400, result.Error);

                return Ok(result.Value);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ErrorResponse.UnexpectedError());
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<TaskDTO>>> GetAll()
        {
            try
            {
                ApiResult<List<TaskDTO>> result = await _taskService.GetAll();
                if (!result.Sucess)
                    return StatusCode(result.Error?.Status ?? 400, result.Error);

                return Ok(result.Value);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ErrorResponse.UnexpectedError());
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskDTO>> GetByIdAsync(int id)
        {
            try
            {
                ApiResult<TaskDTO> result = await _taskService.GetByIdAsync(id);

                if (!result.Sucess)
                    return StatusCode(result.Error?.Status ?? 400, result.Error);

                return Ok(result.Value);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ErrorResponse.UnexpectedError());
            }
        }

        [HttpPost]
        public async Task<ActionResult<TaskDTO>> PostAsync(TaskDTO objectToPost)
        {
            try
            {
                ApiResult<TaskDTO> result = await _taskService.PostAsync(objectToPost);

                if (!result.Sucess)
                    return StatusCode(result.Error?.Status ?? 400, result.Error);

                return Ok(result.Value);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ErrorResponse.UnexpectedError());
            }
        }

        [HttpPut]
        public async Task<ActionResult<TaskDTO>> PutAsync(TaskDTO objectToPut)
        {
            if (objectToPut == null)
            {
                return BadRequest(ErrorResponse.BadRequestNull(nameof(objectToPut)));
            }

            try
            {
                ApiResult<TaskDTO> result = await _taskService.PutAsync(objectToPut);

                if (!result.Sucess)
                    return StatusCode(result.Error?.Status ?? 400, result.Error);

                return Ok(result.Value);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ErrorResponse.UnexpectedError());
            }
        }
    }
}
