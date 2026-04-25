using EAD_Smester_Project.Models;

namespace EAD_Smester_Project.Services;

public interface IAuthService
{
    bool TryLogin(string username, string password, out User? user, out string validationMessage);
}
