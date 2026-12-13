namespace WaveFest.Main.Billetterie.Domaine.Offre;

using WaveFest.Main.Billetterie.Domaine.Commun;

/// <summary>
/// Agrégat : les vagues de vente du festival et leurs quotas.
/// R2 : le prix dépend de la vague active.
/// R3 : quand le quota d'une vague est épuisé, la vente bascule sur la vague suivante.
/// </summary>
public class GrilleTarifaire
{
    private readonly List<Vague> _vagues;

    public GrilleTarifaire(IReadOnlyList<Vague> vagues)
    {
        if (vagues.Count == 0)
        {
            throw new ExceptionMetier("Une grille tarifaire contient au moins une vague");
        }
        _vagues = vagues.OrderBy(v => v.Code).ToList();
    }

    /// <summary>La première vague ouverte à cet instant, s'il y en a une.</summary>
    public Vague? VagueActive(DateTimeOffset maintenant)
    {
        return _vagues.FirstOrDefault(v => v.EstOuverteA(maintenant));
    }

    private Vague? NextVague(CodeVague code)
    {
        var vague = code switch
        {
            CodeVague.EARLY => Vague(CodeVague.REGULAR),
            CodeVague.REGULAR => Vague(CodeVague.LAST_MINUTE),
            _ => null
        };

        return vague;
    }

    /// <summary>
    /// Réserve des places et renvoie les tranches tarifaires correspondantes.
    /// Si la vague active n'a plus assez de places, le reste bascule sur la vague suivante (R3).
    /// Tout ou rien : si le festival n'a pas assez de places, rien n'est réservé.
    /// </summary>
    public IReadOnlyList<Tranche> Reserver(TypePass type, Quantite quantite, DateTimeOffset maintenant)
    {
        var tranches = new List<Tranche>();
        var vague = VagueActive(maintenant);
        
        // TODO: Repasser dessus parce que en sah c'est moche
        try
        {
            for (var i = 0; i < quantite.Valeur; i++)
            {
                if (vague == null)
                {
                    throw new ExceptionMetier("Pas de vague active à cette date");
                }
                
                if (vague.PlacesRestantes() == 0)
                {
                    vague = NextVague(vague.Code);

                    if (vague == null)
                    {
                        throw new PlusDePlacesException(quantite.Valeur, 0);
                    }
                }
                
                vague.Vendre(1);
                tranches.Add(new Tranche(vague.Code, quantite, vague.Prix(type)));
            }
        }
        catch (ExceptionMetier)
        {
            Liberer(tranches);
            throw;
        }
        
        return tranches;
    }

    /// <summary>Remet des places dans le quota de leur vague (commande expirée, annulation...).</summary>
    public void Liberer(IReadOnlyList<Tranche> tranches)
    {
        foreach (Tranche t in tranches)
        {
            Vague(t.Vague).Liberer(t.Quantite.Valeur);
        }
    }

    public void Liberer(CodeVague code, Quantite quantite)
    {
        Vague(code).Liberer(quantite.Valeur);
    }

    public Vague Vague(CodeVague code)
    {
        return _vagues.FirstOrDefault(v => v.Code == code)
               ?? throw new ExceptionMetier("Vague inconnue : " + code);
    }

    public IReadOnlyList<Vague> Vagues => [.. _vagues];
}
