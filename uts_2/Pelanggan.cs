namespace UTS_PBO
{
    public class Pelanggan
    {
        public string nama;
        public string noPelanggan;
        public string golongan;

        public Pelanggan(string nama, string noPelanggan, string golongan)
        {
            this.nama = nama;
            this.noPelanggan = noPelanggan;
            this.golongan = golongan;
        }

        public string GetInfo()
        {
            return nama + " - " + noPelanggan + " (" + golongan + ")";
        }
    }
}
