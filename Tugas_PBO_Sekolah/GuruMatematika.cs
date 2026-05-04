using System;
using System.Collections.Generic;
using System.Text;

namespace Tugas_PBO_Sekolah
{
    public class GuruMatematika : Guru
    {
        public GuruMatematika(string nama, int umur, string mataPelajaran) : base(nama, umur, mataPelajaran)
        {
        }

        public override void Aktivitas()
        {
            Console.WriteLine("Suatu hari, " + Nama + " sedang menyusun rumus dan materi matematika.");
        }

        public void MengajarHitung()
        {
            Console.WriteLine("Suatu hari, " + Nama + " sedang mengajarkan cara berhitung cepat dan logika.");
        }
    }
}
