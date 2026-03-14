using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odeme_Simulatoru
{
    public sealed class Havale : Odeme
    {
        public override string IslemiGerceklestir()
        {
            decimal sonTutar = Tutar - (Tutar * 0.05m);

            return $"Kredi Kartı ile ödeme alındı. Tutar: {TutarYaz()}, Tahsil Edilen Tutar: {sonTutar: 0.00}TL";
        }
    }
}
