using System;

namespace UTS_PBO
{
    public class Tagihan
    {
        public Pelanggan pelanggan;
        public double pemakaianKwh;
        public double tarifPerKwh;

        public Tagihan(Pelanggan pelanggan, double pemakaianKwh, double tarifPerKwh)
        {
            this.pelanggan = pelanggan;
            this.pemakaianKwh = pemakaianKwh;
            this.tarifPerKwh = tarifPerKwh;
        }

        public double HitungTotalTagihan()
        {
            return pemakaianKwh * tarifPerKwh;
        }

        public void TampilkanStruk()
        {
            double total = HitungTotalTagihan();

            Console.WriteLine("=== STRUK TAGIHAN LISTRIK ===");
            Console.WriteLine("Nama: " + pelanggan.nama);
            Console.WriteLine("No Pelanggan: " + pelanggan.noPelanggan);
            Console.WriteLine("Golongan: " + pelanggan.golongan);
            Console.WriteLine("Pemakaian: " + Convert.ToString(pemakaianKwh) + " kWh");
            Console.WriteLine("Tarif per kWh: " + Convert.ToString(tarifPerKwh));
            Console.WriteLine("Total Tagihan: " + Convert.ToString(total));

            if (total > 500000)
            {
                Console.WriteLine("Status: Pemakaian Boros");
            }
        }
    }
}
