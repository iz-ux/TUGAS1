// See https://aka.ms/new-console-template for more information

using System;

class Program
{
    static void Main()
    {
        // Input identitas
        Console.Write("Masukkan Nama: ");
        string nama = Console.ReadLine();

        Console.Write("Masukkan Program Studi: ");
        string prodi = Console.ReadLine();

        Console.Write("Masukkan Nama Kampus: ");
        string kampus = Console.ReadLine();

        Console.Write("Masukkan Hobi: ");
        string hobi = Console.ReadLine();

        // Tampilkan hasil identitas
        Console.WriteLine("\n--- Data Diri ---");
        Console.WriteLine($"Halo, nama saya adalah Muhammad Izzul Mubarrok");
        Console.WriteLine($"Saya kuliah pada jurusan Teknik Informatika di Universitas Pelita Bangsa");
        Console.WriteLine($"Saya memiliki hobi Bermain Sepak Bola");

        // Input 2 bilangan
        Console.Write("\nMasukkan bilangan pertama: ");
        int a = Convert.ToInt32(Console.ReadLine());

        Console.Write("Masukkan bilangan kedua: ");
        int b = Convert.ToInt32(Console.ReadLine());

        // Operasi aritmatika dengan hasil selalu positif
        int tambah = Math.Abs(a + b);
        int kali = Math.Abs(a * b);
        int bagi = (b != 0) ? Math.Abs(a / b) : 0;  // hindari pembagian nol
        int mod = (b != 0) ? Math.Abs(a % b) : 0;

        // Tampilkan hasil operasi
        Console.WriteLine("\n--- Hasil Operasi ---");
        Console.WriteLine($"{a} + {b} = {tambah}");
        Console.WriteLine($"{a} * {b} = {kali}");
        if (b != 0)
        {
            Console.WriteLine($"{a} / {b} = {bagi}");
            Console.WriteLine($"{a} % {b} = {mod}");
        }
        else
        {
            Console.WriteLine("Pembagian dan modulus tidak bisa dilakukan karena bilangan kedua = 0");
        }

        Console.WriteLine("\nProgram selesai. Tekan tombol apapun untuk keluar...");
        Console.ReadKey();
    }
}
