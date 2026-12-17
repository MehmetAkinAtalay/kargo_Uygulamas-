using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kargo_Uygulaması.sınıflar
{
    public class StandartKargo : Kargo
    {
        public StandartKargo(string AlıcıAdı, double AğırlıkKg) : base(AlıcıAdı, AğırlıkKg)
        {

        }
        public override double UcretHesapla()
        {
            return base.UcretHesapla()+15;
        }



    }
}
