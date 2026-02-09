using OMS_01.Models;

namespace OMS_01.Data.Interface
{
    public interface IUserRepository
    {
        void CreateUser(User user);
        User GetUserById(long userId); 
        User GetUserByUsername(string username);
        List<string> GetUserRoles(long userId);
    }
}
