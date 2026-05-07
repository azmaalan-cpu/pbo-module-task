using System;
using System.Collections.Generic;
using System.Text;

namespace Tugas_Pbo_Pk.PBO.TOKO.PK
{
    class Produk
    {
        public string nama;
        public int harga;

        public Produk(string nama, int harga)
        {
            this.nama = nama;
            this.harga = harga;
        }

        public void TampilankanProduk()
        {
            Console.WriteLine($"Nama Produk:" + nama);
            Console.WriteLine($"Harga Produk:" + harga);
        }
        public virtual void InfoProduk()
        {
            TampilankanProduk();
        }
        public virtual string kategori()
        {
            return "Produk";
        }


    }
}
