using System;
using System.Collections.Generic;
using System.Text;

namespace Tugas_Pbo_Pk.PBO.TOKO.PK
{
    class Program
    {
        static void Main()
        {
            //buat objek toko
            Toko toko = new Toko();

            //buat beberapa objek produk
            ProdukElektronik laptop = new Laptop("ASUS ROG", 16000000, 5, "Asus");
            ProdukElektronik hp = new Hp("SamsungA15", 5000000, 3, "Hp");
            Makanan snack = new Snack("Cheetos", 20000, "2028-12-15", "Keju");
            Makanan minuman = new Minuman("Sprite", 15000, "2029-12-31", "Soda");

            //tampilakan semua produk
            toko.TambahProduk(laptop);
            toko.TambahProduk(hp);
            toko.TambahProduk(snack);
            toko.TambahProduk(minuman);
            toko.DaftarProduk();

            Console.WriteLine();

            //polymorphism
            Produk produk1 = new Laptop("Laptop Gaming", 2500000, 5, "Asus");
            Console.WriteLine("\n Kategori dari objek produk: " + produk1.kategori());

            Console.WriteLine();

            //// method khusus

            ((Hp)hp).TampilankanProduk();
            ((Hp)hp).CekGaransi();
            ((Hp)hp).Telepon();

            Console.WriteLine();

            ((Snack)snack).TampilankanProduk();
            ((Snack)snack).CekTanggalKadaluarsa();
            ((Snack)snack).Makan();

        }
    }
}

