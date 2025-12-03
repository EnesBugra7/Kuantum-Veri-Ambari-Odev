public class KuantumCokusuException extends Exception {
    public KuantumCokusuException(String nesneID) {
        
        super("KRİTİK HATA! " + nesneID + " ID'li nesne kararsızlaştı! Çöküş başladı!");
    }
}