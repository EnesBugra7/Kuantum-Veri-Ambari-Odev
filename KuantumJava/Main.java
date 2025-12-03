import java.util.ArrayList;
import java.util.Random;
import java.util.Scanner;// Kullanıcıdan veri almak için

public class Main {
    //liste oluşturma kısmı
    static ArrayList<KuantumNesnesi> envanter = new ArrayList<>();
    static Random rnd = new Random();
    static Scanner scanner = new Scanner(System.in);

    public static void main(String[] args) {
        System.out.println("========================================");
        System.out.println("OMEGA SEKTÖRÜ - KUANTUM VERİ AMBARI (JAVA)");
        System.out.println("========================================");

        while (true) {
            try {
                System.out.println("\n--- KONTROL PANELİ ---");
                System.out.println("1. Yeni Nesne Ekle");
                System.out.println("2. Listele");
                System.out.println("3. Analiz Et");
                System.out.println("4. Soğutma Yap");
                System.out.println("5. Çıkış");
                System.out.print("Seçiminiz: ");
                
                String secim = scanner.nextLine();

                switch (secim) {
                    case "1": NesneUret(); break;
                    case "2": Listele(); break;
                    case "3": AnalizIslemi(); break;
                    case "4": SogutmaIslemi(); break;
                    case "5": 
                        System.out.println("Çıkılıyor..."); 
                        return;
                    default: System.out.println("Geçersiz işlem.");
                }
            } catch (KuantumCokusuException ex) {
                // HATA YAKALAMA (Game Over)
                System.out.println("\n************************************************");
                System.out.println(" SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
                System.out.println("************************************************");
                System.out.println("SEBEP: " + ex.getMessage());
                return; // Programı bitir
            } catch (Exception ex) {
                System.out.println("Hata: " + ex.getMessage());
            }
        }
    }

            static void NesneUret() {
                int zar = rnd.nextInt(3) + 1; 
                String yeniID = "N-" + (rnd.nextInt(899) + 100);
                KuantumNesnesi yeniNesne = null;

                if (zar == 1) yeniNesne = new VeriPaketi(yeniID);
                else if (zar == 2) yeniNesne = new KaranlikMadde(yeniID);
                else yeniNesne = new AntiMadde(yeniID);

                envanter.add(yeniNesne);
                System.out.println(yeniNesne.getClass().getSimpleName() + " üretildi. ID: " + yeniID);
            }

            static void Listele() {
                if (envanter.isEmpty()) {
                    System.out.println("Ambar boş.");
                    return;
                }
                for (KuantumNesnesi nesne : envanter) {
                    System.out.println(nesne.DurumBilgisi());
                }
            }

    static void AnalizIslemi() throws KuantumCokusuException {
        Listele();
        System.out.print("ID giriniz: ");
        String id = scanner.nextLine();
        
        for (KuantumNesnesi nesne : envanter) {
            if (nesne.getID().equals(id)) { 
                nesne.AnalizEt();
                return;
            }
        }
        System.out.println("Nesne bulunamadı!");
    }

    static void SogutmaIslemi() {
        Listele();
        System.out.print("ID giriniz: ");
        String id = scanner.nextLine();

        for (KuantumNesnesi nesne : envanter) {
            if (nesne.getID().equals(id)) {
                
                if (nesne instanceof IKritik) {
                    ((IKritik) nesne).AcilDurumSogutmasi();
                } else {
                    System.out.println("Bu nesne soğutulamaz!");
                }
                return;
            }
        }
        System.out.println("Nesne bulunamadı!");
    }
}