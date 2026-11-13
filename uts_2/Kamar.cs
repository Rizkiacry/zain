using System;

namespace UTS_PBO
{
    public class Kamar
    {
        public int nomorKamar;
        public string tipeKamar;
        public double hargaPerMalam;

        public Kamar(int nomorKamar, string tipeKamar, double hargaPerMalam)
        {
            this.nomorKamar = nomorKamar;
            this.tipeKamar = tipeKamar;
            this.hargaPerMalam = hargaPerMalam;
        }

        public string GetInfo()
        {
            return "Nomor Kamar: " + nomorKamar + Environment.NewLine +
                   "Tipe Kamar: " + tipeKamar + Environment.NewLine +
                   "Harga per Malam: " + Convert.ToString(hargaPerMalam);
        }
    }
}
