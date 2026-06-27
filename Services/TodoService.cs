using TaskFlow.Api.DTOs;
using TaskFlow.Api.Entities;
using TaskFlow.Api.Repositories;



namespace TaskFlow.Api.Services

{
    public class TodoService : ITodoService
    {
        private readonly ITodoRepository _todoRepository;

            public TodoService(ITodoRepository todoRepository)
        {
            _todoRepository = todoRepository;

        }
        public async Task<List<TodoResponse>> GetAllAsync()
        {
            // todos = List<TodoItem>
            var todos = await _todoRepository.GetAllAsync();

                //entity >>>> dto
            return todos.Select(todo => MapToResponse(todo)).ToList();

        }


        public async Task<TodoResponse?> GetByIdAsync(int id)
        {
            var todo = await _todoRepository.GetByIdAsync(id);
                if (todo == null)
            {
                return null;
            }

            return MapToResponse(todo);
        }

        public async Task<TodoResponse> CreateAsync(CreateTodoRequest request)
        {
            var todo = new TodoItem
            {
                Title = request.Title,
                Description = request.Description,
                IsCompleted = false,
                CreatedAt = DateTime.Now,
                DueDate = request.DueDate
            };

            var createdTodo = await _todoRepository.AddAsync(todo);

            return MapToResponse(createdTodo);

        }

        public async Task<bool> UpdateAsync(int id, UpdateTodoRequest request)
        {
            var todo = await _todoRepository.GetByIdAsync(id);

            if (todo == null)
            {
                return false;
            }

            todo.Title = request.Title;
            todo.Description = request.Description;
            todo.IsCompleted = request.IsCompleted;
            todo.UpdatedAt = DateTime.Now;
            todo.DueDate = request.DueDate;

            await _todoRepository.UpdateAsync(todo);

            return true;



        }
        public async Task<bool> DeleteAsync(int id)
        {
            var todo = await _todoRepository.GetByIdAsync(id);

            if (todo == null)
            {
                return false;
            }

            await _todoRepository.DeleteAsync(todo);

            return true;
        }




        private static TodoResponse MapToResponse(TodoItem todo)
        {
            return new TodoResponse
            {
                Id = todo.Id,
                Title = todo.Title,
                Description = todo.Description,
                IsCompleted = todo.IsCompleted,
                DueDate = todo.DueDate,
                CreatedAt = todo.CreatedAt,
                UpdatedAt = todo.UpdatedAt



            };



        }



    }
}
