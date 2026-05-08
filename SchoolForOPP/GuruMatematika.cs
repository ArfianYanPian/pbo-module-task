using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolForOPP
{
    class GuruMatematika : Guru
    {
        public GuruMatematika(string nama, int umur) : base(nama, umur, "Matematika")
        {
        }

        public void MengajarHitung()
        {
            Console.WriteLine($"Yang terhormat bpk/ibu {Nama} sedang mengajar cara menghitung pitagoras.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"Yang terhormat bpk/ibu {Nama} Sedang ngopi di kantor");
        }
    }
}
