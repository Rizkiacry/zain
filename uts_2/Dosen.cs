namespace UTS_PBO
{
    public class Dosen
    {
        public string nama;
        public string nidn;

        public Dosen(string nama, string nidn)
        {
            this.nama = nama;
            this.nidn = nidn;
        }

        public string GetInfo()
        {
            return nama + " (NIDN: " + nidn + ")";
        }
    }
}
