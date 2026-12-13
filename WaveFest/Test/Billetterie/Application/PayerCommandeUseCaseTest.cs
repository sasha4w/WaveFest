namespace WaveFest.Test.Billetterie.Application;

using WaveFest.Main.Billetterie.Application;
using WaveFest.Main.Billetterie.Application.Ports;
using WaveFest.Main.Billetterie.Domaine.Commande;
using WaveFest.Main.Billetterie.Domaine.Commun;
using WaveFest.Main.Billetterie.Domaine.Offre;
using WaveFest.Main.Billetterie.Infrastructure.Evenements;
using WaveFest.Main.Billetterie.Infrastructure.Persistance;
using WaveFest.Test.Support;
using static WaveFest.Test.Support.Fixtures;

/// <summary>Tests d'application : de vrais objets du domaine, des adapters en mémoire, un faux PSP.</summary>
public class PayerCommandeUseCaseTest
{
    private readonly HorlogeFixe _horloge = new(Fixtures.Maintenant);
    private readonly CommandesEnMemoire _commandes = new();
    private readonly BilletsEnMemoire _billets = new();
    private readonly GrillesTarifairesEnMemoire _grilles = new(Fixtures.GrilleStandard());
    private readonly PublicateurEvenementsEnMemoire _publicateur = new();
    private readonly PspQuiAccepte _pspQuiAccepte = new();

    private readonly AcheterPassUseCase _acheter;
    private readonly PayerCommandeUseCase _payer;

    public PayerCommandeUseCaseTest()
    {
        _acheter = new AcheterPassUseCase(_commandes, _grilles, _horloge);
        _payer = new PayerCommandeUseCase(_commandes, _billets, _pspQuiAccepte, _publicateur, _horloge);
    }

    private sealed class PspQuiAccepte : PortPaiement
    {
        public int AppelsPsp { get; private set; }

        public ResultatPaiement Payer(CommandeId commande, Montant montant)
        {
            AppelsPsp++;
            return new ResultatPaiement.PaiementConfirme(commande, "ref-test");
        }
    }

    private CommandeId AliceAchete(Formule formule, int quantite)
    {
        return _acheter.Executer(new AcheterPass(FestivalierId.Nouveau(), EmailAlice, Alice, formule, Quantite.De(quantite)));
    }

    [Fact(Skip = "TP3 : en attente de PayerCommandeUseCase.Executer()")]
    public void Payer_emet_un_billet_par_place_et_publie_CommandePayee()
    {
        CommandeId id = AliceAchete(Formule.TroisJours(), 3);

        ResultatPaiement resultat = _payer.Executer(id);

        Assert.IsType<ResultatPaiement.PaiementConfirme>(resultat);
        Assert.Equal(3, _billets.DeLaCommande(id).Count);
        Assert.Equal(StatutCommande.PAYEE, _commandes.ParId(id)!.Statut);
        CommandePayee evenement = Assert.Single(_publicateur.Publies.OfType<CommandePayee>());
        Assert.Equal(id, evenement.CommandeId);
        Assert.Equal(3, evenement.Billets.Count);
    }

    [Fact(Skip = "TP3 R4 : en attente de PayerCommandeUseCase.Executer()")]
    public void R4_une_commande_expiree_n_est_jamais_envoyee_au_psp()
    {
        CommandeId id = AliceAchete(Formule.TroisJours(), 2);
        _horloge.Avancer(TimeSpan.FromMinutes(16));

        Assert.Throws<CommandeExpireeException>(() => _payer.Executer(id));
        Assert.Equal(0, _pspQuiAccepte.AppelsPsp);
        Assert.Equal(0, _billets.Nombre());
    }
}
