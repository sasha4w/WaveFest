namespace WaveFest.Main.Billetterie.Application;

using WaveFest.Main.Billetterie.Application.Ports;
using WaveFest.Main.Billetterie.Domaine.Commande;
using WaveFest.Main.Billetterie.Domaine.Commun;
using WaveFest.Main.Billetterie.Domaine.Offre;

/// <summary>
/// R4 : exécuté périodiquement (toutes les minutes en production).
/// Fait expirer les commandes non payées sous 15 minutes et rend leurs places aux quotas.
/// </summary>
public class ExpirerCommandesUseCase
{
    private readonly Commandes _commandes;
    private readonly GrillesTarifaires _grilles;
    private readonly PublicateurEvenements _publicateur;
    private readonly Horloge _horloge;

    public ExpirerCommandesUseCase(Commandes commandes, GrillesTarifaires grilles,
                                   PublicateurEvenements publicateur, Horloge horloge)
    {
        _commandes = commandes;
        _grilles = grilles;
        _publicateur = publicateur;
        _horloge = horloge;
    }

    /// <returns>le nombre de commandes expirées.</returns>
    public int Executer()
    {
        // TODO TP3 R4 : faire expirer les commandes concernées et libérer leurs places
        DateTimeOffset maintenant = _horloge.Maintenant();
        IReadOnlyList<Commande> aExpirer = _.commandes.EnCoursOuvertesAvant(maintenant - Commande.DelaiDePaiement);

        if (aExpirer.Count == 0)
        {
            return 0
        }

        GrilleTarifaire grille = _grilles.Courante();
        var evenements = new List<DomainEvent>();

        foreach (Commande commande in aExpirer)
        {
            commande.Expirer(maintenant);

            foreach (LigneCommande ligne in commande.Lignes)
            {
                grille.Liberer(ligne.Vague, ligne.Quantite);
            }

            _commandes.Enregistrer(commande);
            evenements.AddRange(commande.ExtraireEvenements());

        }

        _.grilles.Enregistrer(grille);
        _.publicateur.Publier(evenements);

        return aExpirer.Count

    }
}
