using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolForOPP
{
    class SiswaSMA : Siswa
    {
        public SiswaSMA(string nama, int umur, string kelas) : base(nama, umur, kelas)
        {
        }

        public void Main()
        {
            Console.WriteLine($"Si {Nama} dari SMA Itulah sedang main kartu dengan subar.");
        }

        public void UjianNasional()
        {
            Console.WriteLine($"Si {Nama} sedang mengikuti UN biar bisa lulus dan masuk PTN.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"Si {Nama} setelah mengikuti Ujian Nasional pergi ke rumah untuk tidur.");
        }
    }
}
