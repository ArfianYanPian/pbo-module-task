using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolForOPP
{
    class Orang
    {
        public string Nama { get; set; }
        public int Umur { get; set; }

        public Orang(string nama, int umur)
        {
            Nama = nama;
            Umur = umur;
        }

        public virtual void Aktivitas() // Wajib di override oleh kelas turunan
        {
            Console.WriteLine($"Si {Nama} sedang asik sibuk melakukan aktivitasnya sendiri.");
        }

        public virtual void InfoOrang()
        {
            Console.WriteLine($"Nama: {Nama}, Umur: {Umur}");
        }
    }
}
