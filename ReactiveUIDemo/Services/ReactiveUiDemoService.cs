using System.Collections.Generic;
using Caudalie.Core.Database.Abstractions;
using JetBrains.Annotations;
using ReactiveUIDemo.Models;
using ReactiveUIDemo.Queries.Abstractions;
using ReactiveUIDemo.Services.Abstractions;

namespace ReactiveUIDemo.Services;

public class ReactiveUiDemoService : IReactiveUiDemoService
{
    [NotNull] private IDbConnectionFactory LogistiqueDbConnectionFactory { get; set; }

    [NotNull] private readonly ILogistiqueQueries _logistiqueQueries;

    public ReactiveUiDemoService([NotNull] IDbConnectionFactory logistiqueDbConnectionFactory, [NotNull] ILogistiqueQueries logistiqueQueries)
    {
        LogistiqueDbConnectionFactory = logistiqueDbConnectionFactory;
        _logistiqueQueries = logistiqueQueries;
    }

    public List<ArticlesModel> GetArticles()
    {
        using var conn = LogistiqueDbConnectionFactory.CreateConnection();
        
        return _logistiqueQueries.GetAllArticles(conn);
    }

    public void SaveArticleModel(ArticlesModel article)
    {
        using var conn = LogistiqueDbConnectionFactory.CreateConnection();
        conn.Open();
        using var transaction = conn.BeginTransaction();

        _logistiqueQueries.UpdateArticle(conn, article, transaction);
        
        transaction.Commit();
    }

    public void DeleteArticles(IEnumerable<int> select)
    {
        using var conn = LogistiqueDbConnectionFactory.CreateConnection();
        conn.Open();
        using var transaction = conn.BeginTransaction();

        foreach (var id in select)
        {
            _logistiqueQueries.DeleteArticle(conn, id, transaction);
        }
        
        transaction.Commit();
    }
}