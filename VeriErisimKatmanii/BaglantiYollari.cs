using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeriErisimKatmanii
{
    internal class BaglantiYollari
    {
        //static proje build edildiğinde sunucu rami üzerinde otomatik olarak olşur
        //Kullanılması için nesne oluşturmak gerekmez

        public static string LocalYol = @"Data Source=DESKTOP-5I8MNM9\SQLEXPRESS; Initial Catalog = NORTHWND; Integrated Security = True";

        public static string Canlisunucu = @"Data Source=örneksunucuismi; Initial Catalog = NORTHWND; Integrated Security = True";
    }
}
