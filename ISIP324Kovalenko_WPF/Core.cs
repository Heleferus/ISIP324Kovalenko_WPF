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
    }
}
