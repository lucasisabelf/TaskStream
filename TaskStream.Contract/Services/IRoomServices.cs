namespace TaskStream.Contract.Service.RoomsServices;

public interface IRoomServices
{
    public Task<bool> ExistsAsync(string roomName);
}
