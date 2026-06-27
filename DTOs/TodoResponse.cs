namespace TaskFlow.Api.DTOs
{
    public class TodoResponse
    {
        public int       Id { get; set; }

        public string    Title { get; set; } = null!;

        public string?   Description { get; set; }

        public bool      IsCompleted { get; set; }
        
        public DateTime? DueDate { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }


    }
}
