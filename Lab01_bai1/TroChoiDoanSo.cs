using System;
using System.Collections.Generic;
using System.Text;

namespace lab01_bai1
{
    class TroChoiDoanSo
    {
        private string _secret;
        private int _solandoan;
        public const int solantoida = 7;

        public string secret { get { return _secret; } }
        public int solandoan { get { return _solandoan; } }

        public TroChoiDoanSo()
        {
            Random rd = new Random();
            _secret = rd.Next(100, 1000).ToString();
            _solandoan = 0;
        }
        public bool hople(string guess)
        {
            int so;
            if (!int.TryParse(guess, out so)) return false;
            return guess.Length == 3 && so >= 100 && so <= 999;
        }
        public string Doan(string guess)
        {
            _solandoan++;
            string kq = "";
            for (int i = 0; i < 3; i++)
            {
                if (guess[i] == secret[i])
                    kq += "+ ";
                else if (secret.Contains(guess[i]))
                    kq += "? ";
                else
                    kq += "  ";
            }
            return kq;
        }

        public bool DoanDung(string guess)
        {
            return guess == secret;
        }

        public bool HetLuot()
        {
            return solandoan >= solantoida;
        }
    }
}

