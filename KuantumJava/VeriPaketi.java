public class VeriPaketi extends KuantumNesnesi {
    public VeriPaketi(String id) {
        super(id, 1); 
    }

    @Override
    public void AnalizEt() throws KuantumCokusuException {

        double yeniDeger = getStabilite() - 5;
        setStabilite(yeniDeger);
        System.out.println("[ANALİZ] " + getID() + ": Veri içeriği okundu. Stabilite -5");
    }
}