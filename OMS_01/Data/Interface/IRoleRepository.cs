using OMS_01.Models;

namespace OMS_01.Data.Interface
{
    public interface IRoleRepository
    {

        void CreateRole(Role role); 
        List<Role> GetRoles();
    }
}
