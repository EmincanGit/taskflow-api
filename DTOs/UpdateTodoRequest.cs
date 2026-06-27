using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.DTOs
{
    //PUT /api/todos/{id} kayıt guncellemek 
    public class UpdateTodoRequest
    {
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = null!;

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsCompleted { get; set; }

        public DateTime? DueDate { get; set; }




    }
}
