using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LatihanMemberClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PlaneTicket p1 = new PlaneTicket();
            p1.Asal = "kalimantan";
            p1.Tujuan = "bali";
            p1.Harga = 100;
            p1.Matauang = "USD";


            PlaneTicket p2 = new PlaneTicket();
            p2.Asal = "semarang";
            p2.Tujuan = "jogja";
            p2.Harga = 750000;
            p2.Matauang = "IDR";

            p1.CetakRingkasan();
            p2.CetakRingkasan();
        }
    }
}
