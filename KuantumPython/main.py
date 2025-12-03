from abc import ABC, abstractmethod
import random
import time

# ÖZEL HATA SINIFI (Custom Exception)

class KuantumCokusuException(Exception):
    def __init__(self, nesne_id):
        self.message = f"KRİTİK HATA! {nesne_id} ID'li nesne kararsızlaştı! Çöküş başladı!"
        super().__init__(self.message)


# ARAYÜZ (Interface Simülasyonu)
class IKritik(ABC):
    @abstractmethod
    def acil_durum_sogutmasi(self):
        pass


#  ANA SINIF (Abstract Class)
class KuantumNesnesi(ABC):
    def __init__(self, id, tehlike):
        self.id = id
        self._stabilite = 100.0 # Private
        self.tehlike_seviyesi = tehlike

    @property
    def stabilite(self):
        return self._stabilite

    @stabilite.setter
    def stabilite(self, value):
        if value <= 0:
            self._stabilite = 0
            raise KuantumCokusuException(self.id)
        elif value > 100:
            self._stabilite = 100
        else:
            self._stabilite = value

    @abstractmethod
    def analiz_et(self):
        pass

    def durum_bilgisi(self):
        return f"ID: {self.id} | Stabilite: %{self.stabilite:.2f} | Tehlike: {self.tehlike_seviyesi}/10 | Tür: {self.__class__.__name__}"


# ALT SINIFLAR
class VeriPaketi(KuantumNesnesi):
    def __init__(self, id):
        super().__init__(id, 1)

    def analiz_et(self):
        self.stabilite -= 5
        print(f"[ANALİZ] {self.id}: Veri içeriği okundu. Stabilite -5")

class KaranlikMadde(KuantumNesnesi, IKritik):
    def __init__(self, id):
        super().__init__(id, 5)

    def analiz_et(self):
        self.stabilite -= 15
        print(f"[UYARI] {self.id}: Karanlık madde analizi yapıldı. Stabilite -15")

    def acil_durum_sogutmasi(self):
        try:
            self.stabilite += 50
            print(f"[SOĞUTMA] {self.id}: Sıvı nitrojen basıldı! Stabilite +50.")
        except KuantumCokusuException:
            pass

class AntiMadde(KuantumNesnesi, IKritik):
    def __init__(self, id):
        super().__init__(id, 10)

    def analiz_et(self):
        self.stabilite -= 25
        print(f"[TEHLİKE] {self.id}: Evrenin dokusu titriyor... Stabilite -25")

    def acil_durum_sogutmasi(self):
        try:
            self.stabilite += 50
            print(f"[SOĞUTMA] {self.id}: Manyetik alanlar güçlendirildi! Stabilite +50.")
        except KuantumCokusuException:
            pass


#  MAIN
def main():
    envanter = []
    print("="*40)
    print("OMEGA SEKTÖRÜ - KUANTUM VERİ AMBARI (PYTHON)")
    print("="*40)

    while True:
        try:
            print("\n--- KONTROL PANELİ ---")
            print("1. Yeni Nesne Ekle")
            print("2. Listele")
            print("3. Analiz Et")
            print("4. Soğutma Yap")
            print("5. Çıkış")
            secim = input("Seçiminiz: ")

            if secim == "1":
                zar = random.randint(1, 3)
                yeni_id = f"N-{random.randint(100, 999)}"
                yeni_nesne = None
                if zar == 1: yeni_nesne = VeriPaketi(yeni_id)
                elif zar == 2: yeni_nesne = KaranlikMadde(yeni_id)
                else: yeni_nesne = AntiMadde(yeni_id)
                envanter.append(yeni_nesne)
                print(f"{type(yeni_nesne).__name__} üretildi. ID: {yeni_id}")

            elif secim == "2":
                for nesne in envanter: print(nesne.durum_bilgisi())

            elif secim == "3":
                hedef_id = input("ID giriniz: ")
                for nesne in envanter:
                    if nesne.id == hedef_id:
                        nesne.analiz_et()
                        break

            elif secim == "4":
                hedef_id = input("ID giriniz: ")
                for nesne in envanter:
                    if nesne.id == hedef_id:
                        if isinstance(nesne, IKritik): nesne.acil_durum_sogutmasi()
                        else: print("Bu nesne soğutulamaz!")
                        break

            elif secim == "5": break

        except KuantumCokusuException as ex:
            print(f"\nSİSTEM ÇÖKTÜ! SEBEP: {ex}")
            break
        except Exception as ex:
            print(f"Hata: {ex}")

if __name__ == "__main__":
    main()