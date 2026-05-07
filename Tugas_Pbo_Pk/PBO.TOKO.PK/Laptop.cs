using System;
using System.Collections.Generic;
using System.Text;

namespace Tugas_Pbo_Pk.PBO.TOKO.PK
{
    class Laptop : ProdukElektronik
    {
        public string merk;
        public Laptop(string nama, int harga, int garansi, string merk) : base(nama, harga, garansi)
        {
            this.merk = merk;
        }

        public void installsoftware()
        {

            Console.WriteLine(" laptop dengan merk " + merk + " Software berhasil terinstal");
        }
        public override string kategori()
        {
            return "Laptop";
        }

    }
}
