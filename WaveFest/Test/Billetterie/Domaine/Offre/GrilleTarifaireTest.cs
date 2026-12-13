namespace WaveFest.Test.Billetterie.Domaine.Offre;

using WaveFest.Main.Billetterie.Domaine.Commun;
using WaveFest.Main.Billetterie.Domaine.Offre;
using WaveFest.Test.Support;
using static WaveFest.Test.Support.Fixtures;

public class GrilleTarifaireTest
{
    [Fact]
    public void R2_le_prix_est_celui_de_la_vague_active()
    {
        var prix = GrilleStandard().Vague(CodeVague.EARLY)?.Prix(TypePass.PASS_3_JOURS);
        
        Assert.Equal(Montant.Euros(149), prix);
    }

    [Fact]
    public void R2_apres_sa_date_de_fin_la_vague_suivante_s_applique()
    {
        var vagueFinEarly = GrilleStandard().VagueActive(FinEarly);
        Assert.Equal(CodeVague.EARLY, vagueFinEarly?.Code);
        
        var vagueRegular = GrilleStandard().VagueActive(FinEarly.AddDays(1));
        Assert.Equal(CodeVague.REGULAR, vagueRegular?.Code);
    }

    [Fact]
    public void R3_quota_epuise_la_vente_bascule_sur_la_vague_suivante()
    {
        // TODO TP3 R3 : EARLY a 10 places ; on en vend 8 puis on en demande 4 : 2 en EARLY + 2 en REGULAR
        var grille = GrilleStandard();
        grille.Reserver(TypePass.PASS_1_JOUR, new Quantite(8), FinEarly);
        
        Assert.Equal(2, grille.Vague(CodeVague.EARLY).PlacesRestantes()); // 8 places vendues

        grille.Reserver(TypePass.PASS_1_JOUR, new Quantite(4), FinEarly);
        
        Assert.Equal(0, grille.Vague(CodeVague.EARLY).PlacesRestantes()); // 10 places vendues
        Assert.Equal(18, grille.Vague(CodeVague.REGULAR).PlacesRestantes()); // 2 places vendues
    }

    [Fact]
    public void R3_sans_assez_de_places_rien_n_est_reserve()
    {
        var grille = GrilleStandard();
        
        Assert.ThrowsAny<PlusDePlacesException>(() => grille.Reserver(TypePass.PASS_1_JOUR, new Quantite(1001), FinLastMinute));
        Assert.Equal(1000, grille.Vague(CodeVague.LAST_MINUTE)!.PlacesRestantes());
    }
}
