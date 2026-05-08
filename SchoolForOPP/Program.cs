using System;
using System.Collections.Generic;

namespace SchoolForOPP
{
    class Program
    {
        static void Main(string[] args)
        {

           
            Sekolah sekolah = new Sekolah();

            SiswaSD siswaSD = new SiswaSD("Budi", 12, "6A");
            SiswaSMA siswaSMA = new SiswaSMA("Ejak", 17, "12 IPA 1");

            GuruMatematika guruMat = new GuruMatematika("Pak Budi", 45);
            GuruBahasa guruBhs = new GuruBahasa("Bu Sinta", 38);

            sekolah.TambahOrang(siswaSD);
            sekolah.TambahOrang(siswaSMA);
            sekolah.TambahOrang(guruMat);
            sekolah.TambahOrang(guruBhs);

            Console.WriteLine("\n===== DAFTAR SEMUA ORANG =====");
            sekolah.DaftarOrang();

            // SOAL 1
            Console.WriteLine("SOAL 1");

            Guru guru1 = new GuruMatematika("Pak Andi", 40);
            Siswa siswa1 = new SiswaSMA("Reihan", 17, "12 IPA 2");

            guru1.Aktivitas();
            siswa1.Aktivitas();

            // SOAL 2
            Console.WriteLine("SOAL 2");

            guruMat.MengajarHitung();

            // SOAL 3
            Console.WriteLine("SOAL 3");

            guruMat.InfoOrang();

            // SOAL 4
            Console.WriteLine("SOAL 4");

            siswaSMA.UjianNasional();

            // SOAL 5
            Console.WriteLine("SOAL 5");
            Orang orang1 = new SiswaSD("Subar", 11, "5B");

            orang1.Aktivitas();

            List<Orang> semuaOrang = new List<Orang>()
            {
                siswaSD,
                siswaSMA,
                guruMat,
                guruBhs
            };

            foreach (Orang org in semuaOrang)
            {
                org.Aktivitas();
            }

            Console.WriteLine("METHOD KHUSUS");
            siswaSD.Main();
            siswaSMA.UjianNasional();
            guruMat.MengajarHitung();
            guruBhs.MengajarBahasa();
        }
    }
}