namespace RESTSQLAPIVsCode.Models
{
    public class RESTSQLAPIVsCodeItem
    {
        public int Id { get; set; }          // Primary key
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}