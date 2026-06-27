using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.DTOs
{

    // POST /api/todos
    public class CreateTodoRequest
    {
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = null!;

        [MaxLength(500)]
        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }



    }
}
