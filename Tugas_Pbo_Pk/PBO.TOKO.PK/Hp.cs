using System;
using System.Collections.Generic;
using System.Text;

namespace Tugas_Pbo_Pk.PBO.TOKO.PK
{
    class Hp : ProdukElektronik
    {
        public string merk;
        public Hp(string nama, int harga, int garansi, string merk) : base(nama, harga, garansi)
        {
            this.merk = merk;
        }

        public void Telepon()
        {

            Console.WriteLine($" sedang melakukan panggilan");
        }
        public override string kategori()
        {
            return "Hp";
        }
    }
}

