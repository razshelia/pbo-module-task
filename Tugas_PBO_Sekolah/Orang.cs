using System;
using System.Collections.Generic;
using System.Text;

namespace Tugas_PBO_Sekolah
{
    public class Orang
    {
        private string nama;
        private int umur;

        public string Nama
        {
            get { return nama; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    nama = value;
                }
            }
        }

        public int Umur
        {
            get { return umur; }
            set
            {
                if (value > 0)
                {
                    umur = value;
                }
            }
        }

        public Orang(string nama, int umur)
        {
            this.Nama = nama;
            this.Umur = umur;
        }

        public virtual void Aktivitas()
        {
            Console.WriteLine("Suatu hari, " + Nama + " sedang melakukan aktivitas manusia.");
        }

        public void InfoOrang()
        {
            Console.WriteLine("Nama: " + Nama + ", Umur: " + Umur);
        }
    }
}
