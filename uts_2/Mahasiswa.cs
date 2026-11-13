using System;

namespace UTS_PBO
{
    public class Mahasiswa
    {
        public string nama;
        public string nim;
        public Jurusan jurusan;
        public Dosen dosenPA;

        public Mahasiswa(string nama, string nim, Jurusan jurusan, Dosen dosenPA)
        {
            this.nama = nama;
            this.nim = nim;
            this.jurusan = jurusan;
            this.dosenPA = dosenPA;
        }

        public void TampilkanInfo()
        {
            Console.WriteLine("=== DATA MAHASISWA ===");
            Console.WriteLine("Nama: " + nama);
            Console.WriteLine("NIM: " + nim);
            Console.WriteLine("Jurusan: " + jurusan.namaJurusan);
            Console.WriteLine("Fakultas: " + jurusan.fakultas);
            Console.WriteLine("Dosen PA: " + dosenPA.nama);
            Console.WriteLine("NIDN: " + dosenPA.nidn);
        }
    }
}
