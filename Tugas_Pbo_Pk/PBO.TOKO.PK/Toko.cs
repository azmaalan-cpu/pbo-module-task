using System;
using System.Collections.Generic;
using System.Text;

namespace Tugas_Pbo_Pk.PBO.TOKO.PK
{
    class Toko
    {
        private List<Produk> daftarProduk = new List<Produk>();
        public void TambahProduk(Produk produk)
        {
            daftarProduk.Add(produk);
        }

        public void DaftarProduk()
        {
            foreach (var produk in daftarProduk)
            {
                produk.InfoProduk();
                Console.WriteLine("Kategori: " + produk.kategori());
                Console.WriteLine("------------------------------");
            }
        }

    }
}
