namespace TaskStream.Contract.Model.DTO
{
    public class ColumnsDataDTO : BaseIdentifiableClass
    {
        public List<TaskDTO> Tasks { get; set; } = new List<TaskDTO>();
    }
}
