using System;
using System.Collections.Generic;
using System.Text;

namespace Tugas_Pbo_Pk.PBO.TOKO.PK
{
    class Minuman : Makanan
    {
        public string rasa;
        public Minuman(string nama, int harga, string tanggalKadaluarsa, string rasa) : base(nama, harga, tanggalKadaluarsa)
        {

            this.rasa = rasa;
        }
        public void Dinginkan()
        {

            Console.WriteLine($"Minuman " + nama + "  dengan rasa " + rasa + " sedang di dinginkan");
        }

        public override string kategori()
        {
            return "Minuman";

        }
    }
}

