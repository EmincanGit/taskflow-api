using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        private readonly AppDbContext _context;
        public TodoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TodoItem>> GetAllAsync()
        {
            return await _context.Todos.ToListAsync();
        }

        public async Task<TodoItem?> GetByIdAsync(int id)
        {
            return await _context.Todos.FirstOrDefaultAsync(todo=> todo.Id == id);
        }

        public async Task<TodoItem> AddAsync(TodoItem todo)
        {
            await _context.AddAsync(todo);
            await _context.SaveChangesAsync();

            return todo;

        }

        public async Task UpdateAsync(TodoItem todo)
        {
            _context.Todos.Update(todo);
            await _context.SaveChangesAsync();

        }

        public async Task DeleteAsync(TodoItem todo)
        {
            _context.Todos.Remove(todo);
            await _context.SaveChangesAsync();

        }





    }
}
