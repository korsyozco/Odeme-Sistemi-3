using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odeme_Simulatoru
{
    public sealed class Nakit : Odeme
    {
        public override string IslemiGerceklestir()
        {               
            return $"Kredi Kartı ile ödeme alındı. Tutar: {TutarYaz()}, Tahsil Edilen Tutar: { Tutar: 0.00}TL"; 
        }
    }
}
