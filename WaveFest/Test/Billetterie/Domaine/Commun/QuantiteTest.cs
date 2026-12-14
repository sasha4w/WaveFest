namespace WaveFest.Test.Billetterie.Domaine.Commun;

using WaveFest.Main.Billetterie.Domaine.Commun;

public class QuantiteTest
{
    [Fact]
    public void Une_quantite_est_strictement_positive()
    {
        Assert.Throws<ExceptionMetier>(() => Quantite.De(0));
        Assert.Throws<ExceptionMetier>(() => Quantite.De(-2));
        Assert.Equal(1, Quantite.De(1).Valeur);
    }
}
