using ShoeStoreManagement.Models;

namespace ShoeStoreManagement.Utilities
{
    public static class Session
    {
        public static User CurrentUser { get; set; }
        public static bool IsLoggedIn => CurrentUser != null;

        public static void Logout()
        {
            CurrentUser = null;
        }

        public static bool IsAdmin => IsLoggedIn && CurrentUser.RoleID == 1;
        public static bool IsManager => IsLoggedIn && (CurrentUser.RoleID == 1 || CurrentUser.RoleID == 2);
        public static bool IsClient => IsLoggedIn && CurrentUser.RoleID == 3;
        public static bool IsGuest => !IsLoggedIn || CurrentUser.RoleID == 4;
    }
}