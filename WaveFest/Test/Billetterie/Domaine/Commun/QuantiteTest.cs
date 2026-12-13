namespace WaveFest.Test.Billetterie.Domaine.Commun;

using WaveFest.Main.Billetterie.Domaine.Commun;

public class QuantiteTest
{
    [Fact(Skip = "TP3 : à activer une fois Quantite implémentée")]
    public void Une_quantite_est_strictement_positive()
    {
        // TODO TP3 : vérifier que Quantite.De(0) et Quantite.De(-2) sont refusés
        Assert.Throws<ExceptionMetier>(() => Quantite.De(0));
        Assert.Throws<ExceptionMetier>(() => Quantite.De(-2));
        Assert.Equal(1, Quantite.De(1).Valeur);
    }
}
