using System;
using System.Collections.Generic;
using System.Text;

namespace Tugas_Pbo_Pk.PBO.TOKO.PK
{
    class ProdukElektronik : Produk
    {
        public int garansi;
        public ProdukElektronik(string nama, int harga, int garansi) : base(nama, harga)
        {
            this.garansi = garansi;
        }
        public void CekGaransi()
        {

            Console.WriteLine($"Garansi Produk:" + garansi + " tahun");
        }

        public override void InfoProduk()
        {
            base.InfoProduk();

        }
        public override string kategori()
        {
            return "Elektronik";
        }
    }
}

