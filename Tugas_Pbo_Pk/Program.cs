using System;
using System.Reflection;
using Tugas_Pbo_Pk.PBO.TOKO.PK;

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

class Laptop : ProdukElektronik
{
    public string merk;
    public Laptop(string nama, int harga, int garansi, string merk) : base(nama, harga, garansi)
    {
        this.merk = merk;
    }

    public void installsoftware()
    {
        
        Console.WriteLine(" laptop dengan merk " + merk +" Software berhasil terinstal");
    }
    public override string kategori()
    {
            return "Laptop";
    }
}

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
class Minuman : Makanan
{
    public string rasa;
    public Minuman(string nama, int harga, string tanggalKadaluarsa, string rasa) : base(nama, harga, tanggalKadaluarsa)
    {
 
        this.rasa = rasa;
    }
    public void Dinginkan()
    {
        
        Console.WriteLine($"Minuman "+  nama + "  dengan rasa " + rasa + " sedang di dinginkan");
    }

    public override string kategori()
    {
        return "Minuman";
    }
}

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


            Console.WriteLine("\n=== UJI SOAL === ");

            //// nomer 1
            Console.WriteLine("Kategori Laptop : " + laptop.kategori());
            Console.WriteLine("Kategori Snack : " + snack.kategori());

            Console.WriteLine();

            ////nomer 2
            ((Laptop)laptop).TampilankanProduk();
            laptop.CekGaransi();
            ((Laptop)laptop).installsoftware();

            Console.WriteLine();

            ////nomer 3
            
            ((Laptop)laptop).InfoProduk();
            ((Laptop)laptop).CekGaransi();

            Console.WriteLine();

            ////nomer 4
            ((Minuman)minuman).TampilankanProduk();
            ((Minuman)minuman).CekTanggalKadaluarsa();
            ((Minuman)minuman).Dinginkan();

            Console.WriteLine();

            ////nomer 5
            Produk produk = hp;
            Console.WriteLine("\nKategori Produk: " + produk.kategori());


            ///nomer 6
            //Pada program ini, konsep OOP di C# seperti inheritance, polymorphism, dan overriding method sudah berhasil diterapkan
            //Class Produk digunakan sebagai class induk yang diturunkan menjadi beberapa subclass seperti ProdukElektronik, Makanan, Laptop, Hp, Snack, dan Minuman
            //Setiap class memiliki atribut dan method khusus sesuai jenis produknya.
            //Selain itu, method kategori() dioverride agar setiap objek dapat menampilkan kategori yang berbeda.Program juga berhasil menampilkan daftar produk dan menjalankan fitur khusus dari masing - masing produk dengan baik.
            //Dari program ini dapat dipahami bahwa OOP membantu membuat kode menjadi lebih rapi, terstruktur, dan mudah dikembangkan.


        }
    }
}









