using System;
using System.Collections.Generic;
using System.Text;

namespace Tugas_Pbo_Pk.PBO.TOKO.PK
{
    class Snack : Makanan
    {
        public string rasa;
        public Snack(string nama, int harga, string tanggalKadaluarsa, string rasa) : base(nama, harga, tanggalKadaluarsa)
        {
            this.rasa = rasa;
        }
        public void Makan()
        {
            Console.WriteLine($"Produk Snack dengan rasa:" + rasa + " sedang dimakan");
        }
        public override string kategori()
        {
            return "Snack";
        }
    }
}
