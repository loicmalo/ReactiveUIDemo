using Caudalie.Core.Database.Abstractions;
using ReactiveUIDemo.Models;
using ReactiveUIDemo.Queries.Abstractions;
using ReactiveUIDemo.Services.Abstractions;

namespace ReactiveUIDemo.Services;

public class ReactiveUiDemoService : IReactiveUiDemoService
{
    private IDbConnectionFactory ArticleDbConnectionFactory { get; set; }

    private readonly IArticleQueries _articleQueries;

    public ReactiveUiDemoService(IDbConnectionFactory articleDbConnectionFactory, IArticleQueries articleQueries)
    {
        ArticleDbConnectionFactory = articleDbConnectionFactory;
        _articleQueries = articleQueries;
    }

    public List<ArticlesModel> GetArticles()
    {
        using var conn = ArticleDbConnectionFactory.CreateConnection();
        SQLitePCL.raw.SetProvider(new SQLitePCL.SQLite3Provider_e_sqlite3());

        return _articleQueries.GetAllArticles(conn);
    }

    public void SaveArticleModel(ArticlesModel article)
    {
        using var conn = ArticleDbConnectionFactory.CreateConnection();
        SQLitePCL.raw.SetProvider(new SQLitePCL.SQLite3Provider_e_sqlite3());
        conn.Open();
        using var transaction = conn.BeginTransaction();

        _articleQueries.UpdateArticle(conn, article, transaction);
        
        transaction.Commit();
    }

    public void DeleteArticles(IEnumerable<int> select)
    {
        using var conn = ArticleDbConnectionFactory.CreateConnection();
        SQLitePCL.raw.SetProvider(new SQLitePCL.SQLite3Provider_e_sqlite3());
        conn.Open();
        using var transaction = conn.BeginTransaction();

        foreach (var id in select)
        {
            _articleQueries.DeleteArticle(conn, id, transaction);
        }
        
        transaction.Commit();
    }
}