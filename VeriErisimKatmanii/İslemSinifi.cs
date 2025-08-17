using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeriErisimKatmanii
{
    public class İslemSinifi
    {
        SqlConnection con; SqlCommand cmd;


        public İslemSinifi()
        {
            //con = new SqlConnection(@"Data Source=DESKTOP-5I8MNM9\SQLEXPRESS; Initial Catalog=NORTHWND; Integrated Security=True");
            con = new SqlConnection(BaglantiYollari.LocalYol);
            cmd = con.CreateCommand();
        }





        #region Kategori Metotları
        //KategoriListeleme


        public bool KategoriEkle(Kategori kat)
        {
            try
            {
                cmd.CommandText = "Insert into Categories(CategoryName, Description) values(@i,@a)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@a", kat.aciklama);
                cmd.Parameters.AddWithValue("@i", kat.isim);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                con.Close();
            }
        }

        public List<Kategori> KategoriListele()
        {
            List<Kategori> kategoriler = new List<Kategori>();
            try
            {
                cmd.CommandText = "Select CategoryID, CategoryName, Description from Categories";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Kategori kat = new Kategori();
                    kat.id = reader.GetInt32(0);
                    kat.isim = reader.GetString(1);
                    if (reader.IsDBNull(2))//gelen veri null değil ise
                    {
                        kat.aciklama = reader.GetString(2);
                    }
                    else
                    {
                        kat.aciklama = "**Kategori açıklaması girilmemiş";
                    }
                        kategoriler.Add(kat);
                }
                return kategoriler;
            }
            catch {
                return null; 
            }
            finally
            {
                con.Close();
            }
        }

        public void sil(int katid)
        {
            try
            {
                cmd.CommandText = "delete Categories where CategoryID=@cid";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@cid", katid);
                con.Open();
                cmd.ExecuteReader();
            }
            finally
            {
                con.Close() ;
            }
        }


        public bool KategoriDuzenle(Kategori kat)
        {
            try
            {
                cmd.CommandText = "update Categories set CategoryName=@cn, Description=@ds where CategoryID=@cid";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@cid", kat.id);
                cmd.Parameters.AddWithValue("@cn", kat.isim);
                cmd.Parameters.AddWithValue("@ds", kat.aciklama);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;

            }
            catch
            {
                return false;
            }
            finally
            {
                con.Close( );
            }
        }


        public bool Kategorikontrol(string isim)
        {
            try
            {
                cmd.CommandText = "Select count(*) from Categories where CategoryName = @cn";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@cn", isim);
                con.Open( );

                int sayi = Convert.ToInt32(cmd.ExecuteScalar());
                if (sayi == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            finally
            {
                con.Close();
            }
        }



        #endregion


        #region Ürün Metotları



        #endregion


        #region Tedarikci metotları


        #endregion
    }
}
