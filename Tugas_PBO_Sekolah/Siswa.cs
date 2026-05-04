using System;
using System.Collections.Generic;
using System.Text;

namespace Tugas_PBO_Sekolah
{
    public class Siswa : Orang
    {
        private string kelas;

        public string Kelas
        {
            get { return kelas; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    kelas = value;
                }
            }
        }

        public Siswa(string nama, int umur, string kelas) : base(nama, umur)
        {
            this.Kelas = kelas;
        }

        public override void Aktivitas()
        {
            Console.WriteLine("Suatu hari, si " + Nama + " sedang melakukan aktivitasnya sebagai siswa di kelas " + Kelas + ".");
        }

        public void Belajar()
        {
            Console.WriteLine("Setiap hari, si " + Nama + " sedang belajar agar bisa menjadi pintar.");
        }
    }
}
