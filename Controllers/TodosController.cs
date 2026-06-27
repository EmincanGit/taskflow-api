using Azure.Core;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc; // ControllerBase, ApiController, Route, HttpGet, HttpPost, IActionResult, Ok(), NotFound(), NoContent(), CreatedAtAction()
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Services;


namespace TaskFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : ControllerBase //Ok(), NotFound(), NoContent(), CreatedAtAction()
    {
      private readonly ITodoService _todoService; // .GetAllAsync() .GetByIdAsync(id), .CreateAsync(request), .UpdateAsync(id, request), _todoService.DeleteAsync(id)

        public TodosController (ITodoService todoService)
        {
            _todoService = todoService;

        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var todos = await _todoService.GetAllAsync();

            return Ok(todos);

        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var todo = await _todoService.GetByIdAsync(id);

            if(todo == null)
            {
                return NotFound();
            }

            return Ok(todo);

        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTodoRequest request)
        {
            var createdTodo = await _todoService.CreateAsync(request);

            return CreatedAtAction(nameof(GetById), new {id=createdTodo.Id},createdTodo);


        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTodoRequest request) {
            
            var updated = await _todoService.UpdateAsync(id, request);

            if (!updated)
            {
                return NotFound(); //HTTP 404
            }

            return NoContent(); //HTTP 204 no content
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _todoService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();


        }









    }
}
