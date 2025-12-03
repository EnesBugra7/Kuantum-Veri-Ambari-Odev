public class AntiMadde extends KuantumNesnesi implements IKritik {
    public AntiMadde(String id) {
        super(id, 10);
    }

    @Override
    public void AnalizEt() throws KuantumCokusuException {
        setStabilite(getStabilite() - 25);
        System.out.println("[TEHLİKE] " + getID() + ": Evrenin dokusu titriyor... Stabilite -25");
    }

    @Override
    public void AcilDurumSogutmasi() {
        try {
            setStabilite(getStabilite() + 50);
            System.out.println("[SOĞUTMA] " + getID() + ": Manyetik alanlar güçlendirildi! Stabilite +50.");
        } catch (KuantumCokusuException e) {
        }
    }
}