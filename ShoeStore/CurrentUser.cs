using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoeStore
{
    public static class CurrentUser
    {
        public static int UserID { get; set; } = 0;
        public static string FIO { get; set; } = "Гость";
        public static int RoleID { get; set; } = 0; // 0 — гость, 1 — админ, 2 — менеджер, 3 — клиент

        public static bool IsAdmin => RoleID == 1;
        public static bool IsManager => RoleID == 2;
        public static bool IsManagerOrAdmin => RoleID == 1 || RoleID == 2;
        public static bool IsGuest => RoleID == 0;
    }
}