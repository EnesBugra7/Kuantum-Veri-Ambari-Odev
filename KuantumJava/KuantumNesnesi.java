public abstract class KuantumNesnesi {
    // Özellikler
    private String id;
    private double stabilite;
    private int tehlikeSeviyesi;

    // Constructor
    public KuantumNesnesi(String id, int tehlike) {
        this.id = id;
        this.stabilite = 100; // Başlangıç full
        this.tehlikeSeviyesi = tehlike;
    }

    public String getID() { return id; }
    public int getTehlikeSeviyesi() { return tehlikeSeviyesi; }

    public double getStabilite() { return stabilite; }
/*                                                                                                   */
    public void setStabilite(double value) throws KuantumCokusuException {
        if (value <= 0) {
            this.stabilite = 0;
            // Hatayı fırlatıyoruz
            throw new KuantumCokusuException(id);
        } else if (value > 100) {
            this.stabilite = 100;
        } else {
            this.stabilite = value;
        }
    }

    
    public abstract void AnalizEt() throws KuantumCokusuException;

    
    public String DurumBilgisi() {
     
        return String.format("ID: %s | Stabilite: %% %.2f | Tehlike: %d/10 | Tür: %s", 
            id, stabilite, tehlikeSeviyesi, this.getClass().getSimpleName());
    }
}