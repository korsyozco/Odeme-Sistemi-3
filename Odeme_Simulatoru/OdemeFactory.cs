using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Odeme_Simulatoru
{
    public static class OdemeFactory //Factory sınıfı, ödeme türlerine göre nesne oluşturma işlemini merkezi bir yerde toplar.
                                     //Böylece Form1 gibi diğer sınıflar, hangi sınıfın örnekleneceğinden tamamen bağımsız hale gelir. Sadece Factory'ye "Bana bu türde bir ödeme nesnesi ver" deriz, o da bize verir.
    {
        public static Odeme Olustur(OdemeTuru tur) //Bu metot, verilen ödeme türüne göre uygun ödeme nesnesini oluşturur ve döndürür.
        {
            switch (tur) // switch ifadesi, ödeme türüne göre hangi sınıfın örnekleneceğini belirler. Yeni bir ödeme türü eklemek istediğinizde, sadece bu switch ifadesine yeni bir case eklemeniz yeterlidir.
            {
                case OdemeTuru.KrediKarti:
                    return new KrediKarti();

                case OdemeTuru.Nakit:
                    return new Nakit();

                case OdemeTuru.Havale:
                    return new Havale();



                default:
                    throw new NotSupportedException("Bu ödeme türü henüz eklenmedi.");
            }
        }
    }
}
