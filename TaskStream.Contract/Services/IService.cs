using TaskStream.Contract.Models;

namespace TaskStream.Contract.Service
{
    public interface IService<T>
    {
        public Task<ApiResult<T>> GetByIdAsync(int id);
        public Task<ApiResult<List<T>>> GetAll();
        public Task<ApiResult<T>> PostAsync(T objectToPost);
        public Task<ApiResult<T>> PutAsync(T objectToPut);
        public Task<ApiResult<T>> DeleteAsync(int id);
    }
}
