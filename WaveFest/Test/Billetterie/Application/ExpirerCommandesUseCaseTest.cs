namespace WaveFest.Test.Billetterie.Application;

using WaveFest.Main.Billetterie.Application;
using WaveFest.Main.Billetterie.Domaine.Commande;
using WaveFest.Main.Billetterie.Domaine.Commun;
using WaveFest.Main.Billetterie.Domaine.Offre;
using WaveFest.Main.Billetterie.Infrastructure.Evenements;
using WaveFest.Main.Billetterie.Infrastructure.Persistance;
using WaveFest.Test.Support;

public class ExpirerCommandesUseCaseTest
{
    private readonly HorlogeFixe _horloge;
    private readonly CommandesEnMemoire _commandes = new();
    private readonly GrillesTarifairesEnMemoire _grilles = new(Fixtures.GrilleStandard());
    private readonly AcheterPassUseCase _acheter;
    private readonly ExpirerCommandesUseCase _expirer;

    public ExpirerCommandesUseCaseTest()
    {
        _horloge = new HorlogeFixe(Fixtures.Maintenant);
        _acheter = new AcheterPassUseCase(_commandes, _grilles, _horloge);
        _expirer = new ExpirerCommandesUseCase(_commandes, _grilles, new PublicateurEvenementsEnMemoire(), _horloge);
    }

    [Fact(Skip = "TP3 R4 : en attente de ExpirerCommandesUseCase.Executer()")]
    public void R4_les_places_d_une_commande_expiree_sont_rendues_au_quota()
    {
        CommandeId id = _acheter.Executer(new AcheterPass(FestivalierId.Nouveau(), Fixtures.EmailAlice, Fixtures.Alice, Formule.TroisJours(), Quantite.De(4)));
        Assert.Equal(6, _grilles.Courante().Vague(CodeVague.EARLY).PlacesRestantes());

        _horloge.Avancer(TimeSpan.FromMinutes(15));
        int expirees = _expirer.Executer();

        Assert.Equal(1, expirees);
        Assert.Equal(StatutCommande.EXPIREE, _commandes.ParId(id)!.Statut);
        Assert.Equal(10, _grilles.Courante().Vague(CodeVague.EARLY).PlacesRestantes());
    }

    [Fact(Skip = "TP3 R4 : en attente de ExpirerCommandesUseCase.Executer()")]
    public void R4_une_commande_recente_n_expire_pas()
    {
        CommandeId id = _acheter.Executer(new AcheterPass(FestivalierId.Nouveau(), Fixtures.EmailAlice, Fixtures.Alice, Formule.TroisJours(), Quantite.De(4)));

        _horloge.Avancer(TimeSpan.FromMinutes(10));
        int expirees = _expirer.Executer();

        Assert.Equal(0, expirees);
        Assert.Equal(StatutCommande.EN_COURS, _commandes.ParId(id)!.Statut);
        Assert.Equal(6, _grilles.Courante().Vague(CodeVague.EARLY).PlacesRestantes());
    }
}
