using System;
using System.Collections.Generic;
using System.Text;

namespace Tugas_PBO_Sekolah
{
    public class GuruBahasa : Guru
    {
        public GuruBahasa(string nama, int umur, string mataPelajaran) : base(nama, umur, mataPelajaran)
        {
        }

        public override void Aktivitas()
        {
            Console.WriteLine("Suatu hari, " + Nama + " sedang menyusun bahan bacaan dan tata bahasa.");
        }

        public void MengajarBahasa()
        {
            Console.WriteLine("Suatu hari, " + Nama + " sedang mengajarkan tata bahasa dan sastra.");
        }
    }
}
