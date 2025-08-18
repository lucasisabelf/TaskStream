using TaskStream.Contract.Model.DTO;
using TaskStream.Contract.Models;
using TaskStream.Contract.Repository;
using TaskStream.Contract.Service;

namespace TaskStream.Service.TaskService
{
    public class TaskService : IService<TaskDTO>
    {
        private readonly IRepository<TaskDTO> _repository;
        private readonly IService<ColumnsDataDTO> _columnService;

        public TaskService(IRepository<TaskDTO> taskRepository, IService<ColumnsDataDTO> columnService)
        {
            _repository = taskRepository;
            _columnService = columnService;
        }

        public async Task<ApiResult<TaskDTO>> DeleteAsync(int id)
        {
            try
            {
                var deleted = await _repository.DeleteAsync(id);
                if (deleted == null)
                    return ApiResult<TaskDTO>.NotOk(
                        ErrorResponse.NotFound($"Tarefa com Id {id} não encontrada para exclusão"));
                return ApiResult<TaskDTO>.Ok(deleted);
            }
            catch (Exception ex)
            {
                return ApiResult<TaskDTO>.NotOk(
                    ErrorResponse.InternalError($"Erro ao deletar tarefa: {ex.Message}"));
            }
        }

        public async Task<ApiResult<List<TaskDTO>>> GetAll()
        {
            try
            {
                var list = await _repository.GetAll();
                return ApiResult<List<TaskDTO>>.Ok(list);
            }
            catch (Exception ex)
            {
                return ApiResult<List<TaskDTO>>.NotOk(
                    ErrorResponse.InternalError($"Erro ao listar tarefas: {ex.Message}"));
            }
        }

        public async Task<ApiResult<TaskDTO>> GetByIdAsync(int id)
        {
            try
            {
                var task = await _repository.GetByIdAsync(id);
                if (task == null)
                    return ApiResult<TaskDTO>.NotOk(
                        ErrorResponse.NotFound($"Tarefa com Id {id} não encontrada"));
                return ApiResult<TaskDTO>.Ok(task);
            }
            catch (Exception ex)
            {
                return ApiResult<TaskDTO>.NotOk(
                    ErrorResponse.InternalError($"Erro ao buscar tarefa: {ex.Message}"));
            }
        }

        public async Task<ApiResult<TaskDTO>> PostAsync(TaskDTO objectToPost)
        {
            if (objectToPost == null)
                return ApiResult<TaskDTO>.NotOk(
                    ErrorResponse.BadRequestNull(nameof(objectToPost)));

            if (!objectToPost.ColumnId.HasValue)
                return ApiResult<TaskDTO>.NotOk(
                    ErrorResponse.BadRequestNull(nameof(objectToPost.ColumnId)));

            try
            {
                var columnResult = await _columnService.GetByIdAsync(objectToPost.ColumnId.Value);
                if (columnResult.Value == null)
                    return ApiResult<TaskDTO>.NotOk(
                        ErrorResponse.NotFound($"Coluna de Id {objectToPost.ColumnId} não existe, não foi possível inserir a tarefa"));

                var result = await _repository.PostAsync(objectToPost);
                return ApiResult<TaskDTO>.Ok(result);
            }
            catch (Exception ex)
            {
                return ApiResult<TaskDTO>.NotOk(
                    ErrorResponse.InternalError($"Erro ao inserir tarefa: {ex.Message}"));
            }
        }

        public async Task<ApiResult<TaskDTO>> PutAsync(TaskDTO objectToPut)
        {
            if (objectToPut == null)
                return ApiResult<TaskDTO>.NotOk(
                    ErrorResponse.BadRequestNull(nameof(objectToPut)));

            try
            {
                var result = await _repository.PutAsync(objectToPut);
                return ApiResult<TaskDTO>.Ok(result);
            }
            catch (Exception ex)
            {
                return ApiResult<TaskDTO>.NotOk(
                    ErrorResponse.InternalError($"Erro ao atualizar tarefa: {ex.Message}"));
            }
        }
    }
}
