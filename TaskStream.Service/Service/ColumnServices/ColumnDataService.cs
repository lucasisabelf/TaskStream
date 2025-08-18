using TaskStream.Contract.Model.DTO;
using TaskStream.Contract.Models;
using TaskStream.Contract.Repository;
using TaskStream.Contract.Service;

namespace TaskStream.Service.ColumnDataServices
{
    public class ColumnDataService : IService<ColumnsDataDTO>
    {
        private readonly IRepository<ColumnsDataDTO> _repository;

        public ColumnDataService(IRepository<ColumnsDataDTO> columnRepository)
        {
            _repository = columnRepository;
        }

        public async Task<ApiResult<ColumnsDataDTO>> GetByIdAsync(int id)
        {
            try
            {
                var column = await _repository.GetByIdAsync(id);
                if (column == null)
                {
                    return ApiResult<ColumnsDataDTO>.NotOk(
                        ErrorResponse.NotFound($"Não foi possível encontrar coluna com Id {id}"));
                }
                return ApiResult<ColumnsDataDTO>.Ok(column);
            }
            catch (Exception ex)
            {
                return ApiResult<ColumnsDataDTO>.NotOk(
                    ErrorResponse.InternalError($"Erro ao buscar coluna: {ex.Message}"));
            }
        }

        public async Task<ApiResult<List<ColumnsDataDTO>>> GetAll()
        {
            try
            {
                var list = await _repository.GetAll();
                return ApiResult<List<ColumnsDataDTO>>.Ok(list);
            }
            catch (Exception ex)
            {
                return ApiResult<List<ColumnsDataDTO>>.NotOk(
                    ErrorResponse.InternalError($"Erro ao listar colunas: {ex.Message}"));
            }
        }

        public async Task<ApiResult<ColumnsDataDTO>> PostAsync(ColumnsDataDTO objectToPost)
        {
            if (objectToPost == null)
            {
                return ApiResult<ColumnsDataDTO>.NotOk(
                    ErrorResponse.BadRequestNull(nameof(objectToPost)));
            }
            try
            {
                var result = await _repository.PostAsync(objectToPost);
                return ApiResult<ColumnsDataDTO>.Ok(result);
            }
            catch (Exception ex)
            {
                return ApiResult<ColumnsDataDTO>.NotOk(
                    ErrorResponse.InternalError($"Erro ao criar coluna: {ex.Message}"));
            }
        }

        public async Task<ApiResult<ColumnsDataDTO>> PutAsync(ColumnsDataDTO objectToPut)
        {
            if (objectToPut == null)
            {
                return ApiResult<ColumnsDataDTO>.NotOk(
                    ErrorResponse.BadRequestNull(nameof(objectToPut)));
            }
            try
            {
                var result = await _repository.PutAsync(objectToPut);
                return ApiResult<ColumnsDataDTO>.Ok(result);
            }
            catch (Exception ex)
            {
                return ApiResult<ColumnsDataDTO>.NotOk(
                    ErrorResponse.InternalError($"Erro ao atualizar coluna: {ex.Message}"));
            }
        }

        public async Task<ApiResult<ColumnsDataDTO>> DeleteAsync(int id)
        {
            try
            {
                var result = await _repository.DeleteAsync(id);
                if (result == null)
                {
                    return ApiResult<ColumnsDataDTO>.NotOk(
                        ErrorResponse.NotFound($"Não foi possível encontrar coluna com Id {id} para deletar"));
                }
                return ApiResult<ColumnsDataDTO>.Ok(result);
            }
            catch (Exception ex)
            {
                return ApiResult<ColumnsDataDTO>.NotOk(
                    ErrorResponse.InternalError($"Erro ao deletar coluna: {ex.Message}"));
            }
        }
    }
}
