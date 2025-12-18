using backend.Interfaces;
using backend.Models;
using backend.Repositories;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace backend.Controllers;

[ApiController]
[Route("api/todos")]
public class TodoControllers : ControllerBase
{
    private ITodoRepository _repo;

    public TodoControllers(ITodoRepository todoRepository)
    {
        _repo = todoRepository;
    }


    [Authorize]
    [HttpPost("create")]
    public IActionResult CreateTodo(CreateTodoRequestDTO dto)
    {
        Todo todo = new Todo
        {
            TodoId = UUID.GenerateUUID(),
            UserId = User.FindFirstValue("userId")!,
            TodoContent = dto.TodoContent
        };

        _repo.Create(todo);

        return Created(
            $"/todos/{todo.TodoId}",
             new
             {
                 message = "todo created",
                 todoContent = todo.TodoContent
             }
        );
    }


    [Authorize]
    [HttpGet()]
    public IActionResult GetTodos()
    {
        List<Todo> todos;
        todos = _repo.GetWithUserId(User.FindFirstValue("userId")!);

        return Ok(new
        {
            message = "todos found",
            todos
        });
    }

    [Authorize]
    [HttpPatch("toggle/{id}")]
    public IActionResult ToggleTodo(string id)
    {
        Todo foundTodo = _repo.GetWithTodoId(id)!;
        if (!foundTodo.UserId.Equals(User.FindFirstValue("userId")))
        {
            return Unauthorized(new
            {
                message = "unauthorized"
            });
        }
        _repo.ToggleStatus(id);
        return Ok(new
        {
            message = "todo updated"
        });
    }

    [Authorize]
    [HttpDelete("delete/{id}")]
    public IActionResult DeleteTodo(string id)
    {
        _repo.Delete(id);
        return Ok(new
        {
            message = "todo deleted"
        });
    }

}