using System;

namespace lab01_bai1
{
    class Program
    {
        static void Main(string[] args)
        {
            TroChoiDoanSo game = new TroChoiDoanSo();
            bool thang = false;

            Console.WriteLine("May tinh da phat sinh mot so co 3 chu so (100-999).");
            Console.WriteLine("Ban co toi da " + TroChoiDoanSo.solantoida + " lan doan.");
            Console.WriteLine("'+' : dung chu so, dung vi tri | '?' : dung chu so, sai vi tri\n");

            while (!game.HetLuot())
            {
                Console.Write("Lan doan " + (game.solandoan + 1) + "/" +
                              TroChoiDoanSo.solantoida + ": ");
                string guess = Console.ReadLine();

                if (!game.hople(guess))
                {
                    Console.WriteLine("Vui long nhap so co 3 chu so (100-999)!");
                    continue;
                }

                string phanHoi = game.Doan(guess);

                if (game.DoanDung(guess))
                {
                    thang = true;
                    break;
                }

                Console.WriteLine("Phan hoi: " + phanHoi);
            }

            Console.WriteLine();
            if (thang)
                Console.WriteLine("CHIEN THANG! Ban doan dung sau " + game.solandoan + " lan.");
            else
                Console.WriteLine("THAT BAI! Ban da het " + TroChoiDoanSo.solantoida +
                                  " lan doan. So can tim la: " + game.secret);

            Console.ReadKey();
        }
    }
}