using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolForOPP
{
    class Sekolah
    {
        private List<Orang> KoleksiOrang;

        public Sekolah()
        {
            KoleksiOrang = new List<Orang>();
        }

        public void TambahOrang(Orang orang)
        {
            KoleksiOrang.Add(orang);
            Console.WriteLine($"Orang dengan nama {orang.Nama} telah ditambahkan ke sekolah.");
        }

        public void DaftarOrang()
        {
            Console.WriteLine("Daftar Orang di Sekolah:");
            if (KoleksiOrang.Count == 0)
            {
                Console.WriteLine("Tidak ada orang nih.");
                return;
            }

            foreach (Orang org in KoleksiOrang)
            {
                org.InfoOrang();
                Console.WriteLine();
            }
        }
    }
}
