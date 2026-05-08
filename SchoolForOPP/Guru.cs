using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolForOPP
{
    class Guru : Orang
    {
        public string MataPelajaran { get; set; }

        public Guru(string nama, int umur, string mataPelajaran) : base(nama, umur)
        {
            MataPelajaran = mataPelajaran;
        }

        public void Mengajar()
        {
            Console.WriteLine($"Yang terhormat bpk/ibu {Nama} sedang mengajar mata pelajaran {MataPelajaran}.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"Yang terhormat bpk/ibu {Nama} Setelah mengajar mata pelajaran {MataPelajaran} Beliau pergi ke Lun Alun Jember.");
        }

        public override void InfoOrang()
        {
            base.InfoOrang();
            Console.WriteLine($"Mata Pelajaran: {MataPelajaran}");
        }
    }
}
