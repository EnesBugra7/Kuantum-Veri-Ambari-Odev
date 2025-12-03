using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumAmbar_CSharp
{
    public class VeriPaketi : KuantumNesnesi
    {
        public VeriPaketi(string id) : base(id, 1) // Tehlikesi az 
        {
        }

        public override void AnalizEt()
        {
            Stabilite -= 5;
            Console.WriteLine($"[ANALİZ] {ID}: Veri içeriği okundu. Stabilite -5");
        }
    }
}
