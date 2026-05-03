using EAD_Smester_Project.Models;

namespace EAD_Smester_Project.Services;

public interface IUserService
{
    IReadOnlyList<User> GetAllUsers();
    User AddUser(string username, string password, int roleId);
    User UpdateUser(int userId, string username, int roleId, bool isActive, string? password = null);
    void DeleteUser(int userId);
    IReadOnlyList<Role> GetAllRoles();
    bool UsernameExists(string username, int? excludeUserId = null);
}
