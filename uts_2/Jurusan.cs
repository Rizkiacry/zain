namespace UTS_PBO
{
    public class Jurusan
    {
        public string namaJurusan;
        public string fakultas;

        public Jurusan(string namaJurusan, string fakultas)
        {
            this.namaJurusan = namaJurusan;
            this.fakultas = fakultas;
        }

        public string GetInfo()
        {
            return namaJurusan + " - " + fakultas;
        }
    }
}
