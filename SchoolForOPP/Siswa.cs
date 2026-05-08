using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolForOPP
{
    class Siswa : Orang
    {
        public string Kelas { get; set; }

        public Siswa(string nama, int umur, string kelas) : base(nama, umur)
        {
            Kelas = kelas;
        }

        public void Belajar()
        {
            Console.WriteLine($"Si {Nama} sedang belajar di kelas {Kelas}.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"Si {Nama} setelah belajar di kelas {Kelas} pergi ke Tomoro membeli tumbler frieren");
        }

        public override void InfoOrang()
        {
            base.InfoOrang();
            Console.WriteLine($"Kelas: {Kelas}");
        }
    }
}
