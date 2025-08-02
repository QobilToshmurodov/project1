namespace Project1.Models
{
    public class UserWithRoles
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string PasswordHash { get; set; }
        public string RoleName { get; set; }

    }
}
