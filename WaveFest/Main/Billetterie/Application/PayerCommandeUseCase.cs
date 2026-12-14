namespace WaveFest.Main.Billetterie.Application;

using WaveFest.Main.Billetterie.Application.Ports;
using WaveFest.Main.Billetterie.Domaine.Billet;
using WaveFest.Main.Billetterie.Domaine.Commande;
using WaveFest.Main.Billetterie.Domaine.Commun;

/// <summary>
/// Payer une commande :
///  1. charger la commande et vérifier qu'elle est payable (R4) AVANT d'appeler le PSP ;
///  2. payer via le PortPaiement ;
///  3. si le paiement est confirmé : confirmer, émettre un Billet par billet attribué,
///     enregistrer, puis publier les événements du domaine.
/// </summary>
public class PayerCommandeUseCase
{
    private readonly Commandes _commandes;
    private readonly Billets _billets;
    private readonly PortPaiement _paiement;
    private readonly PublicateurEvenements _publicateur;
    private readonly Horloge _horloge;

    public PayerCommandeUseCase(Commandes commandes, Billets billets, PortPaiement paiement,
                                PublicateurEvenements publicateur, Horloge horloge)
    {
        _commandes = commandes;
        _billets = billets;
        _paiement = paiement;
        _publicateur = publicateur;
        _horloge = horloge;
    }

    public ResultatPaiement Executer(CommandeId id)
    {
        // TODO TP3 : implémenter le cas d'utilisation (voir la documentation de la classe)
        Commande commande = _commandes.ParId(id) ?? throw new CommandeIntrouvableException(id);
        DateTimeOffset maintenant = _horloge.Maintenant();

        commande.VerifierPayableA(maintenant);
        ResultatPaiement resultat = _paiement.Payer(id, commande.Total());
        if (resultat is not ResultatPaiement.PaiementConfirme)
        {
            return resultat;
        }

        commande.ConfirmerPaiement(maintenant);
        foreach (BilletAttribue billetAttribue in commande.BilletsAttribues)
        {
            Billet billet = Billet.Emettre(
                billetAttribue.BilletId,
                id,
                billetAttribue.Formule,
                commande.Titulaire,
                billetAttribue.PrixPaye);
            _billets.Enregistrer(billet);
        }

        _commandes.Enregistrer(commande);
        _publicateur.Publier(commande.ExtraireEvenements());
        return resultat;
    }
}
