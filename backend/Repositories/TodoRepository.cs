using backend.Data;
using backend.Interfaces;
using backend.Models;
using Microsoft.Data.SqlClient;

namespace backend.Repositories;

public class TodoRepository : ITodoRepository
{
    private DbConnectionFactory _factory;

    public TodoRepository(DbConnectionFactory factory)
    {
        _factory = factory;
    }


    public void Create(Todo todo)
    {
        using var conn = _factory.CreateConnection();
        conn.Open();

        var cmd = new SqlCommand(
            "INSERT INTO Todos(todo_id, user_id, todo_content) VALUES (@TodoId, @UserId, @TodoContent)",
            conn
        );

        cmd.Parameters.AddWithValue("@UserId", todo.UserId);
        cmd.Parameters.AddWithValue("@TodoContent", todo.TodoContent);
        cmd.Parameters.AddWithValue("@TodoId", todo.TodoId);

        cmd.ExecuteNonQuery();
    }

    public void Delete(string todoId)
    {
        using var conn = _factory.CreateConnection();
        conn.Open();

        var cmd = new SqlCommand(
            "DELETE FROM Todos WHERE todo_id=@TodoId",
            conn
        );

        cmd.Parameters.AddWithValue("@TodoId", todoId);

        cmd.ExecuteNonQuery();
    }

    public Todo? GetWithTodoId(string todoId)
    {
        using var conn = _factory.CreateConnection();
        conn.Open();

        var cmd = new SqlCommand(
            "SELECT todo_id, user_id, todo_content, completed FROM Todos WHERE todo_id=@TodoId",
            conn
        );

        cmd.Parameters.AddWithValue("@TodoId", todoId);

        var reader = cmd.ExecuteReader();
        return reader.Read() ?
             new Todo
             {
                 TodoId = reader.GetString(0),
                 UserId = reader.GetString(1),
                 TodoContent = reader.GetString(2),
                 Completed = reader.GetBoolean(3)
             }
        : null;
    }

    public List<Todo> GetWithUserId(string userId)
    {
        using var conn = _factory.CreateConnection();
        conn.Open();

        var cmd = new SqlCommand(
            "SELECT todo_id, user_id, todo_content, completed FROM Todos WHERE user_id=@UserId",
            conn
        );

        cmd.Parameters.AddWithValue("@UserId", userId);
        using var reader = cmd.ExecuteReader();

        List<Todo> todos = new List<Todo>();
        while (reader.Read())
        {
            todos.Add(new Todo
            {
                TodoId = reader.GetString(0),
                UserId = reader.GetString(1),
                TodoContent = reader.GetString(2),
                Completed = reader.GetBoolean(3)
            });
        }

        return todos;
    }

    // public List<Todo> GetWithUserName(string username)
    // {
    //     using var conn = _factory.CreateConnection();
    //     conn.Open();

    //     var cmd = new SqlCommand(
    //         "SELECT todo_id, user_id, todo_content, status FROM Todos WHERE username=@Username",
    //         conn
    //     );

    //     cmd.Parameters.AddWithValue("@Username", username);
    //     using var reader = cmd.ExecuteReader();

    //     List<Todo> todos = new List<Todo>();
    //     while (reader.Read())
    //     {
    //         todos.Add(new Todo
    //         {
    //             TodoId = reader.GetString(0),
    //             UserId = reader.GetString(1),
    //             TodoContent = reader.GetString(2),
    //             Completed = reader.GetBoolean(3)
    //         });
    //     }

    //     return todos;
    // }

    public void ToggleStatus(string todoId)
    {
        using var conn = _factory.CreateConnection();
        conn.Open();

        var cmd = new SqlCommand(
            "UPDATE Todos SET completed=~completed WHERE todo_id=@Id",
            conn
        );
        cmd.Parameters.AddWithValue("@Id", todoId);

        cmd.ExecuteNonQuery();
    }

}