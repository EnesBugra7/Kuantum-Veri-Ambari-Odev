using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumAmbar_CSharp
{
    // A. Temel Yapı (Abstract Class)
    public abstract class KuantumNesnesi
    {
        public string ID { get; set; }

        private double _stabilite;
        public double Stabilite
        {
            get { return _stabilite; }
            set
            {
                
                if (value <= 0)
                {
                    _stabilite = 0;
                    
                    throw new KuantumCokusuException(ID);
                }
                else if (value > 100)
                {
                    _stabilite = 100;
                }
                else
                {
                    _stabilite = value;
                }
            }
        }

        public int TehlikeSeviyesi { get; set; }

        public KuantumNesnesi(string id, int tehlike)
        {
            ID = id;
            Stabilite = 100; // Başlangıçta her şey tam stabil
            TehlikeSeviyesi = tehlike;
        }

        // Abstract Metot: Alt sınıflar bunu doldurmak zorunda
        public abstract void AnalizEt();

        public virtual string DurumBilgisi()
        {
            return $"ID: {ID} | Stabilite: %{Stabilite:F2} | Tehlike: {TehlikeSeviyesi}/10 | Tür: {this.GetType().Name}";
        }
    }
}
