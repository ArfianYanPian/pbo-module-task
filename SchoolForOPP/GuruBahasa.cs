using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolForOPP
{
    class GuruBahasa : Guru
    {
        public GuruBahasa(string nama, int umur) : base(nama, umur, "Bahasa")
        {
        }

        public void MengajarBahasa()
        {
            Console.WriteLine($"Yang terhormat bpk/ibu {Nama} sedang mengajar Bahasa Jawa kepada Ejak.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"Yang terhormat bpk/ibu {Nama} Sedang marah ke Reihan Sandy");
        }
    }
}
