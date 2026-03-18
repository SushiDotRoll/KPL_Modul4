using modul4_103082400030;
using System;
class Program
{
    static void Main()
    {
        KodeBuah.PrintTabel(1);
        KodeBuah.PrintTabel(2);

        Console.WriteLine("");

        PosisiKarakterGame karakter = new PosisiKarakterGame();
        karakter.TombolS();
        karakter.TombolS();
        karakter.TombolW();
        karakter.TombolW();
        karakter.TombolW();
        karakter.TombolS();
        karakter.TombolW();
        karakter.TombolX();
    }
}