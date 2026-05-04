using System;
using System.Collections.Generic;
using System.Text;

namespace Tugas_PBO_Sekolah
{
    using System;

    public class Guru : Orang
    {
        private string mataPelajaran;

        public string MataPelajaran
        {
            get { return mataPelajaran; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    mataPelajaran = value;
                }
            }
        }

        public Guru(string nama, int umur, string mataPelajaran) : base(nama, umur)
        {
            this.MataPelajaran = mataPelajaran;
        }

        public override void Aktivitas()
        {
            Console.WriteLine("Suatu hari, " + Nama + " sedang melakukan aktivitasnya sebagai guru.");
        }

        public void Mengajar()
        {
            Console.WriteLine("Suatu hari, " + Nama + " sedang mengajar mata pelajaran " + MataPelajaran);
        }
    }
}
