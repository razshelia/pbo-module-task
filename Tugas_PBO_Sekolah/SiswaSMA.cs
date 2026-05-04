using System;
using System.Collections.Generic;
using System.Text;

namespace Tugas_PBO_Sekolah
{
    public class SiswaSMA : Siswa
    {
        public SiswaSMA(string nama, int umur, string kelas) : base(nama, umur, kelas)
        {
        }

        public override void Aktivitas()
        {
            Console.WriteLine("Suatu hari, si " + Nama + " sedang melakukan aktivitas siswa SMA yang sangat padat.");
        }

        public void UjianNasional()
        {
            Console.WriteLine("Suatu hari, si " + Nama + " sedang mengerjakan Ujian Nasional SMA dengan fokus.");
        }
    }
}
