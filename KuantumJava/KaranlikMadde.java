public class KaranlikMadde extends KuantumNesnesi implements IKritik {
    public KaranlikMadde(String id) {
        super(id, 5);
    }

    @Override
    public void AnalizEt() throws KuantumCokusuException {
        setStabilite(getStabilite() - 15);
        System.out.println("[UYARI] " + getID() + ": Karanlık madde analizi yapıldı. Stabilite -15");
    }

    @Override
    public void AcilDurumSogutmasi() {
        try {
            setStabilite(getStabilite() + 50);
            System.out.println("[SOĞUTMA] " + getID() + ": Sıvı nitrojen basıldı! Stabilite +50.");
        } catch (KuantumCokusuException e) {
            // bu kısım java kuralı gereği zorunlu 
        }
    }
}