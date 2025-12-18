using backend.Models;

namespace backend.Interfaces;

public interface ITodoRepository
{
    public void Create(Todo todo);

    public void Delete(string todoId);

    // public List<Todo> GetWithUserName(string username);
    public List<Todo> GetWithUserId(string userId);

    public Todo? GetWithTodoId(string todoId);
    public void ToggleStatus(string todoId);
}