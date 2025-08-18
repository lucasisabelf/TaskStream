namespace TaskStream.Contract.Repository
{
    public interface IRoomRepository
    {
        public Task<bool> ExistsAsync(string roomName);
    }
}
