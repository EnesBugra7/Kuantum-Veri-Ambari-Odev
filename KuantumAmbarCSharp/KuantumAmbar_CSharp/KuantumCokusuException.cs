using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumAmbar_CSharp
{
    //  Özel Hata Yönetimi
    public class KuantumCokusuException : Exception
    {
        // Hata fırlatıldığında patlayan nesnenin ID'sini de mesaj olarak yazdırırız
        public KuantumCokusuException(string nesneID)
            : base($"KRİTİK HATA! {nesneID} ID'li nesne kararsızlaştı! Çöküş başladı!")
        {
        }
    }
}
