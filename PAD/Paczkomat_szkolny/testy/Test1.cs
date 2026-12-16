using konsola;

namespace testy;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void PoprawneWymiary()
    {
        int masa = 1000, najdlozszyBok = 30;
        Paczka paczka = new(masa, najdlozszyBok);

        Assert.AreEqual("S", paczka.Gabaryt());   
        Assert.AreEqual(890, paczka.Koszt());   
    }

    [TestMethod]
    public void NiepoprawneWymiary()
    {
        int masa = 1000, najdlozszyBok = 30;
        Paczka paczka = new(masa, najdlozszyBok);

        Assert.IsInstanceOfType(paczka, typeof (Paczka));
    }
}
