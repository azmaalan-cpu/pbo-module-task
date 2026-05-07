using System;
using System.Collections.Generic;
using System.Text;

namespace Tugas_Pbo_Pk.PBO.TOKO.PK
{
    class Makanan : Produk
    {
        public string tanggalKadaluarsa;
        public Makanan(string nama, int harga, string tanggalKadaluarsa) : base(nama, harga)
        {
            this.tanggalKadaluarsa = tanggalKadaluarsa;
        }
        public void CekTanggalKadaluarsa()
        {

            Console.WriteLine($"Tanggal Kadaluarsa Produk:" + tanggalKadaluarsa);
        }

        public override string kategori()
        {
            return "Makanan";
        }

    }
}
