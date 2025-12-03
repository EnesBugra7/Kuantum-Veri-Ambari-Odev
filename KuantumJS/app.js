const readline = require('node:readline/promises');
const { stdin: input, stdout: output } = require('node:process');


// ÖZEL HATA SINIFI

class KuantumCokusuException extends Error {
    constructor(nesneID) {
        super(`KRİTİK HATA! ${nesneID} ID'li nesne kararsızlaştı! Çöküş başladı!`);
        this.name = "KuantumCokusuException";
    }
}


// ANA SINIF

class KuantumNesnesi {
    constructor(id, tehlike) {
        // Abstract sınıf kontrolü
        if (this.constructor === KuantumNesnesi) {
            throw new Error("KuantumNesnesi soyut bir sınıftır, doğrudan üretilemez!");
        }

        this.id = id;
        this._stabilite = 100.0; 
        this.tehlikeSeviyesi = tehlike;
    }

    //Getter
    get stabilite() {
        return this._stabilite;
    }

    //Setter 
    set stabilite(value) {
        if (value <= 0) {
            this._stabilite = 0;
            throw new KuantumCokusuException(this.id);
        } else if (value > 100) {
            this._stabilite = 100;
        } else {
            this._stabilite = value;
        }
    }

    //abstract metod
    analizEt() {
        throw new Error("Bu metod alt sınıflar tarafından doldurulmalıdır!");
    }

    durumBilgisi() {
        return `ID: ${this.id} | Stabilite: %${this.stabilite.toFixed(2)} | Tehlike: ${this.tehlikeSeviyesi}/10 | Tür: ${this.constructor.name}`;
    }
}
// alt sınıf kodları
class VeriPaketi extends KuantumNesnesi {
    constructor(id) {
        super(id, 1);
    }

    analizEt() {
        this.stabilite -= 5;
        console.log(`[ANALİZ] ${this.id}: Veri içeriği okundu. Stabilite -5`);
    }
}

class KaranlikMadde extends KuantumNesnesi {
    constructor(id) {
        super(id, 5);
    }

    analizEt() {
        this.stabilite -= 15;
        console.log(`[UYARI] ${this.id}: Karanlık madde analizi yapıldı. Stabilite -15`);
    }


    acilDurumSogutmasi() {
        try {
            this.stabilite += 50;
            console.log(`[SOĞUTMA] ${this.id}: Sıvı nitrojen basıldı! Stabilite +50.`);
        } catch (e) {

        }
    }
}

class AntiMadde extends KuantumNesnesi {
    constructor(id) {
        super(id, 10);
    }

    analizEt() {
        this.stabilite -= 25;
        console.log(`[TEHLİKE] ${this.id}: Evrenin dokusu titriyor... Stabilite -25`);
    }


    acilDurumSogutmasi() {
        try {
            this.stabilite += 50;
            console.log(`[SOĞUTMA] ${this.id}: Manyetik alanlar güçlendirildi! Stabilite +50.`);
        } catch (e) {
        }
    }
}
//main
async function main() {
    const rl = readline.createInterface({ input, output });
    const envanter = [];

    console.log("=".repeat(40));
    console.log("OMEGA SEKTÖRÜ - KUANTUM VERİ AMBARI (NODE.JS)");
    console.log("=".repeat(40));

    try {
        while (true) {
            console.log("\n--- KONTROL PANELİ ---");
            console.log("1. Yeni Nesne Ekle");
            console.log("2. Listele");
            console.log("3. Analiz Et");
            console.log("4. Soğutma Yap");
            console.log("5. Çıkış");
            const secim = await rl.question('Seçiminiz: ');

            if (secim === "1") {
                const zar = Math.floor(Math.random() * 3) + 1;
                const yeniID = "N-" + Math.floor(Math.random() * 900 + 100);
                let yeniNesne;

                if (zar === 1) yeniNesne = new VeriPaketi(yeniID);
                else if (zar === 2) yeniNesne = new KaranlikMadde(yeniID);
                else yeniNesne = new AntiMadde(yeniID);

                envanter.push(yeniNesne);
                console.log(`${yeniNesne.constructor.name} üretildi. ID: ${yeniID}`);

            } else if (secim === "2") {
                if (envanter.length === 0) console.log("Ambar boş.");
                else envanter.forEach(n => console.log(n.durumBilgisi()));

            } else if (secim === "3") {
                envanter.forEach(n => console.log(n.durumBilgisi()));
                const id = await rl.question('ID giriniz: ');
                
                const nesne = envanter.find(n => n.id === id);
                if (nesne) {
                    nesne.analizEt(); 
                } else {
                    console.log("Nesne bulunamadı!");
                }

            } else if (secim === "4") {
                envanter.forEach(n => console.log(n.durumBilgisi()));
                const id = await rl.question('ID giriniz: ');

                const nesne = envanter.find(n => n.id === id);
                if (nesne) {
                    
                    if (typeof nesne.acilDurumSogutmasi === 'function') {
                        nesne.acilDurumSogutmasi();
                    } else {
                        console.log("Bu nesne soğutulamaz! (IKritik değil)");
                    }
                } else {
                    console.log("Nesne bulunamadı!");
                }

            } else if (secim === "5") {
                console.log("Çıkılıyor...");
                rl.close();
                break;
            } else {
                console.log("Geçersiz işlem.");
            }
        }
    } catch (error) {
        // hata yakalama
        if (error.name === "KuantumCokusuException") {
            console.log("\n" + "*".repeat(50));
            console.log(" SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
            console.log("*".repeat(50));
            console.log(`SEBEP: ${error.message}`);
        } else {
            console.log(`Beklenmedik Hata: ${error}`);
        }
        rl.close();
    }
}

main();