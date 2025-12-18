using backend.Models;

namespace backend.Interfaces;

public interface IUserRepository
{
    public void Create(User user);

    public User? GetUserWithUsername(string username);

    public User? GetUserWithUserId(string userId);
}