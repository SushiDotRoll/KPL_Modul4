using System;
using System.Collections.Generic;
using System.Text;

namespace modul4_103082400030
{
    public class KodeBuah
    {
        public enum NamaBuah
        {
            Apel,
            Aprikot,
            Alpukat,
            Pisang,
            Paprika,
            Blackberry,
            Ceri,
            Kelapa,
            Jagung,
            Kurma,
            Durian,
            Anggur,
            Melon,
            Semangka
        }
        public static string getKodeBuah(NamaBuah buah, int tabel)
        {
            Dictionary<NamaBuah, string> data;

            if (tabel == 1)
            {
                data = new Dictionary<NamaBuah, string>
            {
                { NamaBuah.Apel, "A00" },
                { NamaBuah.Aprikot, "B00" },
                { NamaBuah.Alpukat, "C00" },
                { NamaBuah.Pisang, "D00" },
                { NamaBuah.Paprika, "E00" },
                { NamaBuah.Blackberry, "F00" },
                { NamaBuah.Ceri, "H00" },
                { NamaBuah.Kelapa, "I00" },
                { NamaBuah.Jagung, "J00" }
            };
            }
            else
            {
                data = new Dictionary<NamaBuah, string>
            {
                { NamaBuah.Apel, "A00" },
                { NamaBuah.Aprikot, "B00" },
                { NamaBuah.Alpukat, "C00" },
                { NamaBuah.Pisang, "D00" },
                { NamaBuah.Paprika, "E00" },
                { NamaBuah.Kurma, "K00" },
                { NamaBuah.Durian, "L00" },
                { NamaBuah.Anggur, "M00" },
                { NamaBuah.Melon, "N00" },
                { NamaBuah.Semangka, "O00" }
            };
            }

            return data.ContainsKey(buah) ? data[buah] : "-";
        }

        public static void PrintTabel(int tabel)
        {
            Console.WriteLine($"\n=== TABEL {tabel} ===");

            foreach (NamaBuah buah in Enum.GetValues(typeof(NamaBuah)))
            {
                string kode = getKodeBuah(buah, tabel);

                if (kode != "-")
                {
                    Console.WriteLine($"{buah} -> {kode}");
                }
            }
        }
    }
}
