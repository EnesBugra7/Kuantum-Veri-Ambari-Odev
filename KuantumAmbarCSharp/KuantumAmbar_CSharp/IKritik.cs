using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumAmbar_CSharp
{
    // B. Arayüz (Interface Segregation)
    public interface IKritik
    {
        // Sadece gövdesiz imza tanımlanır.
        void AcilDurumSogutmasi();
    }
}
