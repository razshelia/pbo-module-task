using System;
using Tugas_PBO_Sekolah;

public class Program
{
    public static void Main(string[] args)
    {
        Sekolah sekolahBangPink = new Sekolah();

        SiswaSD siswaSD = new SiswaSD("Lisa", 11, "5B");
        SiswaSMA siswaSMA = new SiswaSMA("Namjoon", 17, "12 IPA 2");
        GuruMatematika guruMTK = new GuruMatematika("Pak Evan", 43, "Matematika Wajib");
        GuruBahasa guruBhs = new GuruBahasa("Bu Gaeul", 38, "Bahasa Korea");

        sekolahBangPink.TambahOrang(siswaSD);
        sekolahBangPink.TambahOrang(siswaSMA);
        sekolahBangPink.TambahOrang(guruMTK);
        sekolahBangPink.TambahOrang(guruBhs);

        Console.WriteLine("ISI SEKOLAH BANGPINK");
        sekolahBangPink.DaftarOrang();

        //Menjawab Soal No 1 - 5

        Console.WriteLine("Nyoba Soal No 1");
        guruMTK.Aktivitas();
        siswaSMA.Aktivitas();

        Console.WriteLine("Nyoba Soal No 2");
        guruMTK.MengajarHitung();

        Console.WriteLine("Nyoba Soal No 3");
        guruMTK.InfoOrang();
        Console.WriteLine("Mata Pelajaran: " + guruMTK.MataPelajaran);

        Console.WriteLine("Nyoba Soal No 4");
        siswaSMA.UjianNasional();

        Console.WriteLine("Nyoba Soal No 5");
        Orang orangSiswaSD = new SiswaSD("Rei", 9, "3D");
        orangSiswaSD.Aktivitas();
    }
}