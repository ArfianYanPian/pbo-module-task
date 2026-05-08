using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolForOPP
{
    class SiswaSD : Siswa
    {
        public SiswaSD(string nama, int umur, string kelas) : base(nama, umur, kelas)
        {
        }

        public void Main()
        {
            Console.WriteLine($"Si {Nama} sedang mengikuti upacara bendera di sekolahnya.");
        }

        public void UjianNasional()
        {
            Console.WriteLine($"Si {Nama} sedang mengikuti UN biar bisa lulus terus masuk Pondok.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"Si {Nama} setelah mengikuti upacara bendera pergi ke kantin untuk membeli tahu kocel Bu Firda.");
        }
    }
}
