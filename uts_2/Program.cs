// NIM   : 202531091
// Nama  : ZAIN AKBAR RIZKIA
// Kelas : E

using System;

namespace UTS_PBO
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length > 0)
            {
                switch (args[0])
                {
                    case "1":
                        Soal1();
                        return;
                    case "2":
                        Soal2();
                        return;
                    case "3":
                        Soal3();
                        return;
                }
            }

            bool jalan = true;

            while (jalan)
            {
                Console.WriteLine("==============================================");
                Console.WriteLine(" UTS PBO - 202531091 - ZAIN AKBAR RIZKIA");
                Console.WriteLine("==============================================");
                Console.WriteLine("1. Soal 1 - Data Mahasiswa");
                Console.WriteLine("2. Soal 2 - Tagihan Listrik");
                Console.WriteLine("3. Soal 3 - Reservasi Hotel");
                Console.WriteLine("0. Keluar");
                Console.Write("Pilih menu: ");

                string pilihan = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (pilihan)
                {
                    case "1":
                        Soal1();
                        break;
                    case "2":
                        Soal2();
                        break;
                    case "3":
                        Soal3();
                        break;
                    case "0":
                        jalan = false;
                        break;
                    default:
                        Console.WriteLine("Pilihan tidak valid.");
                        break;
                }

                Console.WriteLine();
            }
        }

        static void Soal1()
        {
            Console.Write("Masukkan Nama Mahasiswa: ");
            string nama = Console.ReadLine() ?? "";

            Console.Write("Masukkan NIM: ");
            string nim = Console.ReadLine() ?? "";

            Console.Write("Masukkan Nama Jurusan: ");
            string namaJurusan = Console.ReadLine() ?? "";

            Console.Write("Masukkan Fakultas: ");
            string fakultas = Console.ReadLine() ?? "";

            Console.Write("Masukkan Nama Dosen PA: ");
            string namaDosen = Console.ReadLine() ?? "";

            Console.Write("Masukkan NIDN: ");
            string nidn = Console.ReadLine() ?? "";

            Jurusan jurusan = new Jurusan(namaJurusan, fakultas);
            Dosen dosen = new Dosen(namaDosen, nidn);
            Mahasiswa mahasiswa = new Mahasiswa(nama, nim, jurusan, dosen);

            Console.WriteLine();
            mahasiswa.TampilkanInfo();
        }

        static void Soal2()
        {
            Console.Write("Nama Pelanggan: ");
            string nama = Console.ReadLine() ?? "";

            Console.Write("No Pelanggan: ");
            string noPelanggan = Console.ReadLine() ?? "";

            Console.Write("Golongan: ");
            string golongan = Console.ReadLine() ?? "";

            Console.Write("Pemakaian (kWh): ");
            double pemakaianKwh = Convert.ToInt16(Console.ReadLine() ?? "0");

            Console.Write("Tarif per kWh: ");
            double tarifPerKwh = Convert.ToInt16(Console.ReadLine() ?? "0");

            Pelanggan pelanggan = new Pelanggan(nama, noPelanggan, golongan);
            Tagihan tagihan = new Tagihan(pelanggan, pemakaianKwh, tarifPerKwh);

            Console.WriteLine();
            tagihan.TampilkanStruk();
        }

        static void Soal3()
        {
            Console.WriteLine("=== INPUT DATA KAMAR ===");

            Console.Write("Masukkan Nomor Kamar: ");
            int nomorKamar = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Masukkan Tipe Kamar: ");
            string tipeKamar = Console.ReadLine() ?? "";

            Console.Write("Masukkan Harga per Malam (misal: Rp500.000): ");
            double hargaPerMalam = Convert.ToInt32(Console.ReadLine() ?? "0");

            Console.Write("Masukkan Jumlah Malam: ");
            int jumlahMalam = int.Parse(Console.ReadLine() ?? "0");

            Kamar kamar = new Kamar(nomorKamar, tipeKamar, hargaPerMalam);

            Reservasi reservasi1 = new Reservasi(kamar, jumlahMalam);

            Console.WriteLine();
            reservasi1.TampilkanReservasi();

            Console.WriteLine();
            Console.WriteLine("=== RESERVASI KEDUA (JUMLAH MALAM DEFAULT 1) ===");
            Reservasi reservasi2 = new Reservasi(kamar);
            reservasi2.TampilkanReservasi();

            Console.WriteLine();
            Console.WriteLine("=== OVERLOADING METHOD ===");
            Console.WriteLine("Diskon manual 15% (reservasi 1): " + Convert.ToString(reservasi1.HitungDiskon(15)));
        }
    }
}
