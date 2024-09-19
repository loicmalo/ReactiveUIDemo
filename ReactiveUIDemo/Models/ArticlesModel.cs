using System;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace ReactiveUIDemo.Models;

public class ArticlesModel : ReactiveObject
{
    [Reactive] public Guid UniqueId { get; set; } = Guid.NewGuid(); 
    [Reactive] public int Id { get; set; }
    [Reactive] public string Reference { get; set; }
    [Reactive] public string Designation { get; set; }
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