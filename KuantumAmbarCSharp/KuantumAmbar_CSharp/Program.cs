using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumAmbar_CSharp
{
    internal class Program
    {
        //  Generic List kullanımı
        static List<KuantumNesnesi> envanter = new List<KuantumNesnesi>();
        static Random rnd = new Random();

        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("OMEGA SEKTÖRÜ - KUANTUM VERİ AMBARI ");
            Console.WriteLine("========================================");

            //  Oynanış Döngüsü
            while (true)
            {
                try
                {
                    Console.WriteLine("\n--- KONTROL PANELİ ---");
                    Console.WriteLine("1. Yeni Nesne Ekle (Rastgele)");
                    Console.WriteLine("2. Tüm Envanteri Listele");
                    Console.WriteLine("3. Nesneyi Analiz Et");
                    Console.WriteLine("4. Acil Durum Soğutması Yap");
                    Console.WriteLine("5. Çıkış");
                    Console.Write("Seçiminiz: ");
                    string secim = Console.ReadLine();

                    switch (secim)
                    {
                        case "1":
                            NesneUret();
                            break;
                        case "2":
                            Listele();
                            break;
                        case "3":
                            AnalizIslemi();
                            break;
                        case "4":
                            SogutmaIslemi();
                            break;
                        case "5":
                            Console.WriteLine("Sistem kapatılıyor...");
                            return;
                        default:
                            Console.WriteLine("Geçersiz işlem!");
                            break;
                    }
                }
                catch (KuantumCokusuException ex)
                {
                    //  Game Over Senaryosu 
                    Console.Clear();
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("\n************************************************");
                    Console.WriteLine(" SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
                    Console.WriteLine("************************************************");
                    Console.WriteLine($"SEBEP: {ex.Message}");
                    Console.ResetColor();
                    Console.WriteLine("\nSimülasyon Bitti. Çıkmak için bir tuşa basın.");
                    Console.ReadKey();
                    return; 
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Beklenmedik bir hata: " + ex.Message);
                }
            }
        }

        static void NesneUret()
        {
            int zar = rnd.Next(1, 4); // 1-3 arası sayı
            string yeniID = "N-" + rnd.Next(100, 999);
            KuantumNesnesi yeniNesne = null;

            if (zar == 1) yeniNesne = new VeriPaketi(yeniID);
            else if (zar == 2) yeniNesne = new KaranlikMadde(yeniID);
            else yeniNesne = new AntiMadde(yeniID);

            envanter.Add(yeniNesne);
            Console.WriteLine($"{yeniNesne.GetType().Name} ambar'a kabul edildi. ID: {yeniID}");
        }

        static void Listele()
        {
            if (envanter.Count == 0)
            {
                Console.WriteLine("Ambar boş.");
                return;
            }

            Console.WriteLine("\n--- GÜNCEL DURUM RAPORU ---");
            foreach (var nesne in envanter)
            {
                // 2. Polimorfizm: Her nesne kendi DurumBilgisi metodunu çağırır
                Console.WriteLine(nesne.DurumBilgisi());
            }
        }

        static void AnalizIslemi()
        {
            Listele();
            Console.Write("Analiz edilecek ID: ");
            string id = Console.ReadLine();

            // ID ile nesneyi bulma
            KuantumNesnesi nesne = envanter.Find(x => x.ID == id);

            if (nesne != null)
            {
                // BURADA PATLAMA RİSKİ VAR! Abstract metod çağrılıyor.
                // Eğer stabilite 0 altına düşerse, setter içinden Exception fırlayacak
                // ve Main'deki catch bloğuna düşecek.
                nesne.AnalizEt();
            }
            else
            {
                Console.WriteLine("Nesne bulunamadı!");
            }
        }

        static void SogutmaIslemi()
        {
            Listele();
            Console.Write("Soğutulacak ID: ");
            string id = Console.ReadLine();

            KuantumNesnesi nesne = envanter.Find(x => x.ID == id);

            if (nesne != null)
            {
                //  Type Checking (is kontrolü)
                if (nesne is IKritik kritikNesne)
                {
                    // Eğer IKritik ise soğutma yap
                    kritikNesne.AcilDurumSogutmasi();
                }
                else
                {
                    Console.WriteLine("HATA: Bu nesne (VeriPaketi) soğutulamaz! Sadece Kritik nesneler soğutulabilir.");
                }
            }
            else
            {
                Console.WriteLine("Nesne bulunamadı!");
            }
        }
    }
}
