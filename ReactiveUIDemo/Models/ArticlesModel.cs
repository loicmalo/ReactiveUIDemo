using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace ReactiveUIDemo.Models;

public class ArticlesModel : ReactiveObject
{
    [Reactive] public Guid UniqueId { get; init; } = Guid.NewGuid(); 
    [Reactive] public int Id { get; init; }
    [Reactive] public string Reference { get; set; } = null!;
    [Reactive] public string Designation { get; set; } = null!;
    [Reactive] public double? Poids { get; set; }
    [Reactive] public double? Quantite { get; set; }

    public ArticlesModel()
    {
        
    }
    
    public ArticlesModel(ArticlesModel article)
    {
        UniqueId = article.UniqueId;
        Id = article.Id;
        Reference = article.Reference;
        Designation = article.Designation;
        Poids = article.Poids;
        Quantite = article.Quantite;
    }
}