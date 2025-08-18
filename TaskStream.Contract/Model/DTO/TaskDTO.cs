namespace TaskStream.Contract.Model.DTO
{
    public class TaskDTO : BaseIdentifiableClass
    {
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public int? ColumnId { get; set; }
    }
}
