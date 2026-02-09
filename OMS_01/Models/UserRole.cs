namespace OMS_01.Models
{
    public class UserRole
    {
        public long UserRoleId { get; set; }
        public long UserId { get; set; }
        public int RoleId { get; set; }
        public DateTime AssignedDate { get; set; }
    }
}
