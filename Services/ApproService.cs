public class ApproService
{
    private List<Approvisionnement> _liste = new();
    private int _nextId = 1;

    public List<Approvisionnement> GetAll() => _liste;

    public void Add(Approvisionnement appro)
    {
        appro.Id = _nextId++;
        appro.Reference = $"APP-{DateTime.Now:yyyy}-{_liste.Count(x => x.Date.Year == DateTime.Now.Year) + 1:D3}";
        _liste.Add(appro);
    }

    public void Delete(int id)
    {
        var item = _liste.FirstOrDefault(x => x.Id == id);
        if (item != null) _liste.Remove(item);
    }
}

public class Approvisionnement
{
    public int Id { get; set; }
    public string Reference { get; set; } = "";
    public DateTime Date { get; set; } = DateTime.Today;
    public string Fournisseur { get; set; } = "";
    public string Observations { get; set; } = "";
    public string Statut { get; set; } = "En attente";
    public List<LigneArticle> Articles { get; set; } = new();
    public decimal MontantTotal => Articles.Sum(x => x.Montant);
}

public class LigneArticle
{
    public string Nom { get; set; } = "";
    public int Quantite { get; set; }
    public decimal PrixUnitaire { get; set; }
    public decimal Montant => Quantite * PrixUnitaire;
}