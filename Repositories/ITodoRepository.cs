using TaskFlow.Api.Entities;

namespace TaskFlow.Api.Repositories
{
    public interface ITodoRepository
    {
        Task<List<TodoItem>> GetAllAsync();

        Task<TodoItem?> GetByIdAsync(int id);   

        Task<TodoItem> AddAsync(TodoItem todo);

        Task UpdateAsync(TodoItem todo);

        Task DeleteAsync(TodoItem todo);

    }
}
