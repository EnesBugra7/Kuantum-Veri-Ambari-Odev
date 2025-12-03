using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumAmbar_CSharp
{
    public class AntiMadde : KuantumNesnesi, IKritik
    {
        public AntiMadde(string id) : base(id, 10) // Tehlike maksimum (10)
        {
        }

        public override void AnalizEt()
        {
            Stabilite -= 25;
            Console.WriteLine($"[TEHLİKE] {ID}: Evrenin dokusu titriyor... Stabilite -25");
        }

        public void AcilDurumSogutmasi()
        {
            Stabilite += 50;
            Console.WriteLine($"[SOĞUTMA] {ID}: Manyetik alanlar güçlendirildi! Stabilite +50. Güncel: {Stabilite}");
        }
    }
}
