using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumAmbar_CSharp
{
    // Bu sınıf hem KuantumNesnesi'dir hem de IKritik özellik taşır
    public class KaranlikMadde : KuantumNesnesi, IKritik
    {
        public KaranlikMadde(string id) : base(id, 5) // Tehlike orta 
        {
        }

        public override void AnalizEt()
        {
            Stabilite -= 15;
            Console.WriteLine($"[UYARI] {ID}: Karanlık madde analizi yapıldı. Stabilite -15");
        }

        public void AcilDurumSogutmasi()
        {
            Stabilite += 50;
            Console.WriteLine($"[SOĞUTMA] {ID}: Sıvı nitrojen basıldı! Stabilite +50. Güncel: {Stabilite}");
        }
    }
}
