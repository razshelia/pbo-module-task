using System;
using System.Collections.Generic;
using System.Text;

namespace Tugas_PBO_Sekolah
{
    public class Sekolah
    {
        private List<Orang> daftarOrang;

        public Sekolah()
        {
            daftarOrang = new List<Orang>();
        }

        public void TambahOrang(Orang orang)
        {
            if (orang != null)
            {
                daftarOrang.Add(orang);
            }
        }

        public void DaftarOrang()
        {
            Console.WriteLine("Daftar Orang di Sekolah");
            foreach (Orang o in daftarOrang)
            {
                Console.Write("-> ");
                o.InfoOrang();
            }
        }
    }
}
