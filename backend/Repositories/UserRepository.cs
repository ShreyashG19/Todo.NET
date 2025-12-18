using System.IO.Pipelines;
using backend.Data;
using backend.Interfaces;
using backend.Models;
using Microsoft.Data.SqlClient;

namespace backend.Repositories;

public class UserRepository : IUserRepository
{
    private DbConnectionFactory _factory;

    public UserRepository(DbConnectionFactory factory)
    {
        _factory = factory;
    }

    public void Create(User user)
    {
        using var conn = _factory.CreateConnection();
        conn.Open();

        var cmd = new SqlCommand(
            "INSERT INTO Users(user_id, username, password) VALUES (@UserId, @Username, @Password)",
            conn
        );


        cmd.Parameters.AddWithValue("@UserId", user.UserId);
        cmd.Parameters.AddWithValue("@Username", user.Username);
        cmd.Parameters.AddWithValue("@Password", user.Password);

        cmd.ExecuteNonQuery();
    }

    public User? GetUserWithUserId(string userId)
    {
        using var conn = _factory.CreateConnection();
        conn.Open();

        var cmd = new SqlCommand(
            "SELECT user_id, username, password FROM Users WHERE user_id=@userId",
            conn
        );

        cmd.Parameters.AddWithValue("@userId", userId);

        var reader = cmd.ExecuteReader();
        return reader.Read() ?
             new User
             {
                 UserId = reader.GetString(0),
                 Username = reader.GetString(1),
                 Password = reader.GetString(2)
             }
        : null;
    }

    public User? GetUserWithUsername(string username)
    {
        using var conn = _factory.CreateConnection();
        conn.Open();

        var cmd = new SqlCommand(
            "SELECT user_id, username, password FROM Users WHERE username=@Username",
            conn
        );

        cmd.Parameters.AddWithValue("@Username", username);

        var reader = cmd.ExecuteReader();
        return reader.Read() ?
             new User
             {
                 UserId = reader.GetString(0),
                 Username = reader.GetString(1),
                 Password = reader.GetString(2)
             }
        : null;
    }
}