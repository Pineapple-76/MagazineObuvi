namespace ShoeStoreManagement.Utilities
{
    public static class Constants
    {
        // Цвета из руководства по стилю
        public static class Colors
        {
            public static System.Drawing.Color PrimaryBackground => System.Drawing.Color.White;
            public static System.Drawing.Color SecondaryBackground => System.Drawing.Color.FromArgb(127, 255, 0); // #7FFF00
            public static System.Drawing.Color Accent => System.Drawing.Color.FromArgb(0, 250, 154); // #00FA9A
            public static System.Drawing.Color HighDiscount => System.Drawing.Color.FromArgb(46, 139, 87); // #2E8B57
            public static System.Drawing.Color OutOfStock => System.Drawing.Color.LightCyan;
        }

        // Роли пользователей
        public static class Roles
        {
            public const int Admin = 1;
            public const int Manager = 2;
            public const int Client = 3;
            public const int Guest = 4;
        }

        // Пути
        public static class Paths
        {
            public const string ProductImages = @"ProductImages\";
            public const string DefaultProductImage = @"Resources\picture.png";
        }
    }
}