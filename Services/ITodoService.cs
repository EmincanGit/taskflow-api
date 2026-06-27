using TaskFlow.Api.DTOs;

namespace TaskFlow.Api.Services
{
    public interface ITodoService
    {
        Task<List<TodoResponse>> GetAllAsync();

        Task<TodoResponse?> GetByIdAsync(int id);

        Task<TodoResponse> CreateAsync(CreateTodoRequest request);

        Task<bool> UpdateAsync(int id, UpdateTodoRequest request);

        Task<bool> DeleteAsync(int id);
    }
}