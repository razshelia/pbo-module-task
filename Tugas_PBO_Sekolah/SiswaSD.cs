using System;
using System.Collections.Generic;
using System.Text;

namespace Tugas_PBO_Sekolah
{
    public class SiswaSD : Siswa
    {
        public SiswaSD(string nama, int umur, string kelas) : base(nama, umur, kelas)
        {
        }

        public override void Aktivitas()
        {
            Console.WriteLine("Suatu hari, si " + Nama + " sedang melakukan aktivitas yaitu belajar dan bermain.");
        }

        public void Main()
        {
            Console.WriteLine("Suatu hari, si " + Nama + " sedang bermain bersama teman-teman nya.");
        }
    }
}
