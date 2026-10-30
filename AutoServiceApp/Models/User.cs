namespace AutoServiceApp.Models
{
    /// <summary>Роли пользователей. Значения совпадают с RoleID в таблице Roles.</summary>
    public enum UserRole
    {
        Guest = 0,
        Admin = 1,
        Manager = 2,
        Client = 3
    }

    public class Role
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; }
    }

    public class User
    {
        public int UserID { get; set; }
        public string Login { get; set; }
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public int? ClientID { get; set; }
        public string ClientName { get; set; }
        public bool IsActive { get; set; }

        public UserRole Role
        {
            get { return (UserRole)RoleID; }
        }
    }
}
