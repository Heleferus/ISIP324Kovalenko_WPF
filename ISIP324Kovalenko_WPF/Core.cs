using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324Kovalenko_WPF
{
    internal class Core
    {
        public static pr13Entities Context = new pr13Entities();

        public static User CurrentUser { get; set; }

        public static bool IsAdmin()
        {
            return CurrentUser != null && CurrentUser.RoleId == 4 && !CurrentUser.IsFrozen;
        }

        public static bool IsLastAdmin(User user)
        {
            if (user.RoleId != 4 || user.IsFrozen)
                return false;

            return !Context.User.Any(u => u.Id != user.Id && u.RoleId == 4 && !u.IsFrozen);
        }
    }
}
