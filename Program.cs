using System;

class Barang
{
    public string nama;
    public decimal harga;
    public int jumlah;

    public decimal HitungTotal()
    {
        return harga * jumlah;
    }
}

class Program
{
    static void Main()
    {
        Barang barang = new Barang();

        Console.WriteLine("==============================");
        Console.WriteLine("       kasir kanesa");
        Console.WriteLine("==============================");

        Console.WriteLine("1. ayam geprek - Rp20000");
        Console.WriteLine("2. es teh      - Rp5000");
        Console.WriteLine("3. ayam katsu  - Rp18000");
        Console.WriteLine("4. es jeruk    - Rp6000");

        Console.WriteLine();

       
        Console.Write("silahkan pillih menu di atas (1-4): ");
        int pilihan = Convert.ToInt32(Console.ReadLine());

       
        switch (pilihan)
        {
            case 1:
                barang.nama = "ayam geprek";
                barang.harga = 20000;
                break;

            case 2:
                barang.nama = "es teh";
                barang.harga = 5000;
                break;

            case 3:
                barang.nama = "ayam katsu";
                barang.harga = 18000;
                break;

            case 4:
                barang.nama = "es jeruk";
                barang.harga = 6000;
                break;

            default:
                Console.WriteLine("menu tidak ada!");
                return;
        }

        
        Console.Write("masukkan jumlah: ");
        barang.jumlah = Convert.ToInt32(Console.ReadLine());

        
        decimal total = barang.HitungTotal();

        Console.WriteLine();
        Console.WriteLine("==============================");
        Console.WriteLine("          struk");
        Console.WriteLine("==============================");
        Console.WriteLine("menu       : " + barang.nama);
        Console.WriteLine("harga      : Rp" + barang.harga);
        Console.WriteLine("jumlah     : " + barang.jumlah);
        Console.WriteLine("total      : Rp" + total);
        Console.WriteLine();
        Console.Write("uang bayar : Rp");
        decimal uangBayar = Convert.ToDecimal(Console.ReadLine());

        if (uangBayar >= total)
        {
            decimal kembalian = uangBayar - total;

            Console.WriteLine("kembalian  : Rp" + kembalian);
            Console.WriteLine();
            Console.WriteLine("terima kasih!");
        }
        else
        {
            decimal kurang = total - uangBayar;

            Console.WriteLine("uang kurang: Rp" + kurang);
            Console.WriteLine("uang anda tidak cukup");
        }

        Console.WriteLine("==============================");
        Console.ReadLine();
    }
}