using System;

namespace UTS_PBO
{
    public class Reservasi
    {
        private static int counter = 0;

        public int idReservasi;
        public Kamar kamar;
        public int jumlahMalam;

        public Reservasi(Kamar kamar, int jumlahMalam)
        {
            idReservasi = ++counter;
            this.kamar = kamar;
            this.jumlahMalam = jumlahMalam;
        }

        public Reservasi(Kamar kamar)
            : this(kamar, 1)
        {
        }

        public double HitungTotal()
        {
            return kamar.hargaPerMalam * jumlahMalam;
        }

        public double HitungDiskon()
        {
            double total = HitungTotal();

            if (total > 3000000)
                return total * 10 / 100;

            if (total > 1000000)
                return total * 5 / 100;

            return 0;
        }

        public double HitungDiskon(double persen)
        {
            return HitungTotal() * persen / 100;
        }

        public void TampilkanReservasi()
        {
            double total = HitungTotal();
            double diskon = HitungDiskon();
            double totalBayar = total - diskon;

            Console.WriteLine("=== DETAIL RESERVASI ===");
            Console.WriteLine("ID Reservasi: " + idReservasi);
            Console.WriteLine(kamar.GetInfo());
            Console.WriteLine("Jumlah Malam: " + jumlahMalam);
            Console.WriteLine("Total Sebelum Diskon: " + Convert.ToString(total));
            Console.WriteLine("Diskon: " + Convert.ToString(diskon));
            Console.WriteLine("Total Bayar: " + Convert.ToString(totalBayar));
        }
    }
}
