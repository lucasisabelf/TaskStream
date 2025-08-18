using TaskStream.Contract.Model.DTO;
using Microsoft.AspNetCore.Mvc;
using TaskStream.Contract.Service;
using TaskStream.Contract.Models;

namespace backend.Controllers.Columns
{
    [ApiController]
    [Route("/{roomName}/[controller]")]
    public class ColumnControllers : ControllerBase
    {
        private readonly IService<ColumnsDataDTO> _columnDataService;

        public ColumnControllers(IService<ColumnsDataDTO> columnDataService)
        {
            _columnDataService = columnDataService;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ColumnsDataDTO>> DeleteAsync(int id)
        {
            try
            {
                var result = await _columnDataService.DeleteAsync(id);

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
        public async Task<ActionResult<List<ColumnsDataDTO>>> GetAll()
        {
            try
            {
                var result = await _columnDataService.GetAll();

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
        public async Task<ActionResult<ColumnsDataDTO>> GetByIdAsync(int id)
        {
            try
            {
                var result = await _columnDataService.GetByIdAsync(id);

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
        public async Task<ActionResult<ColumnsDataDTO>> PostAsync(ColumnsDataDTO objectToPost)
        {
            try
            {
                var result = await _columnDataService.PostAsync(objectToPost);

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
        public async Task<ActionResult<ColumnsDataDTO>> PutAsync(ColumnsDataDTO objectToPut)
        {
            if (objectToPut == null)
            {
                return BadRequest(ErrorResponse.BadRequestNull(nameof(objectToPut)));
            }

            try
            {
                var result = await _columnDataService.PutAsync(objectToPut);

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
