using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VeriErisimKatmanii;

namespace KatmanliMimari
{
    internal class Program
    {
        static void Main(string[] args)
        {
            İslemSinifi islem = new İslemSinifi();

            #region Kategorilistele

            List<Kategori> kategoriler = islem.KategoriListele();

            foreach (Kategori item in kategoriler)
            {
                if (item.id > 5)
                {
                    Console.WriteLine($"{item.id}) {item.isim}-{item.aciklama}");
                }

            }





            #endregion


            #region KategoriEkle
            Kategori kat = new Kategori();
            kat.isim = "Niğgaz petrol";
            kat.aciklama = "Arabistanın sıcak çöllerinden gelmiş siyah altın ve niğgaz kalitesi bir arada.";

            if (islem.Kategorikontrol(kat.isim))
            {
                if (islem.KategoriEkle(kat))
                {
                    Console.WriteLine("Ekleme başarılı");
                }
                else
                {
                    Console.WriteLine("Ekleme başarısız");
                }
            }
            else
            {
                Console.WriteLine("Bu kategori daha önce eklenmiş");
            }


            #endregion




        }
    }
}
