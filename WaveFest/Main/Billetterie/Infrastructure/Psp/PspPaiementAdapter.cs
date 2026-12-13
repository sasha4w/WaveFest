namespace WaveFest.Main.Billetterie.Infrastructure.Psp;

using WaveFest.Main.Billetterie.Application.Ports;
using WaveFest.Main.Billetterie.Domaine.Commun;

/// <summary>
/// Anticorruption Layer : traduit le modèle du PSP vers notre langage.
/// Aucun « charge », « succeeded » ou centime ne doit sortir de cette classe.
/// </summary>
public class PspPaiementAdapter : PortPaiement
{
    private readonly ApiPspSimulee _psp;

    public PspPaiementAdapter(ApiPspSimulee psp)
    {
        _psp = psp;
    }

    public ResultatPaiement Payer(CommandeId commande, Montant montant)
    {
        var charge = _psp.CreateCharge(montant.EnCentimes(), montant.Devise, new Dictionary<string, string>
        {
            {"CommandId", commande.Valeur}
        });

        return charge.Status == "succeeded"
            ? new ResultatPaiement.PaiementConfirme(commande, charge.Id)
            : new ResultatPaiement.PaiementRefuse(commande, charge.Status);
    }
}
