using OMS_01.Models;

namespace OMS_01.Data.Interface
{
    public interface IUserRoleRepository
    {
        void AssignRoleToUser(long userId, int roleId);
        List<Role> GetUserRoles(long userId);
    }
}
