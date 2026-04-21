using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LatihanMemberClass
{
    internal class PlaneTicket
    {
        private string _asal;
        private string _tujuan;
        private int _harga;
        private string matauang;

        public string Asal
        {
            get { return _asal; }
            set { _asal = value; }
        }
        public string Tujuan
        {
            get { return _tujuan; }
            set { _tujuan = value; }
        }
        public int Harga
        {
            get { return _harga; }
            set { _harga = value; }
        }
        public string Matauang
        {
            get { return matauang; }
            set { matauang = value; }
        }

        public void CetakRingkasan()
        {
            Console.WriteLine("Asal: " + _asal);
            Console.WriteLine("Tujuan: " + _tujuan);
            Console.WriteLine("Harga: " + _harga);
            Console.WriteLine("Mata Uang: " + _harga + "(" + matauang + ")");

            if (matauang == "USD")
            {
                int rupiah = Harga * 15000;

                Console.WriteLine("Konversi ke Rupiah: " + rupiah);
            }
            else if (matauang == "IDR")
            {
                int dolar = Harga / 15000;

                Console.WriteLine("Konversikan ke Dolar: " + dolar);
            }
            Console.WriteLine();
        }
    }
}
