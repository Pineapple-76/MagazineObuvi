using System;

namespace ShoeStoreManagement.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Patronymic { get; set; }
        public int RoleID { get; set; }
        public string RoleName { get; set; }

        public string FullName => $"{LastName} {FirstName} {Patronymic}".Trim();
    }
}