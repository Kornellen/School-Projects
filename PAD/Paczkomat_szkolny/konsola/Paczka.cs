namespace konsola;

public class Paczka
{
    private int masa, najdluzszyBok; // masa [g] ; najdluzszyBok [cm]

    public string GetGabaryt => Gabaryt();    
    public float GetKoszt => (float)Koszt() / 100;   
    public Paczka(int masa, int najdluzszyBok)
    {
        if (masa <= 0 || najdluzszyBok <= 0) throw new Exception();
        
        this.masa = masa;
        this.najdluzszyBok = najdluzszyBok;
    }

    public string Gabaryt()
    {
        if (masa <= 1000 && najdluzszyBok <= 30) return "S";

        if (masa <= 5000 && najdluzszyBok <= 60) return "M";

        return "XL";        
    }

    public int Koszt()
    {
        string gab = Gabaryt();

        if (gab == "S") return 890;

        if (gab == "M") return 1290;

        return 1890;
    }
}