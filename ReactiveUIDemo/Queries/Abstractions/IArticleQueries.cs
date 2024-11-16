using System.Data;
using ReactiveUIDemo.Models;

namespace ReactiveUIDemo.Queries.Abstractions;

public interface IArticleQueries
{
    public List<ArticlesModel> GetAllArticles(IDbConnection connection, IDbTransaction transaction = null);
    void UpdateArticle(IDbConnection connection, ArticlesModel article, IDbTransaction transaction = null);
    void InsertArticle(IDbConnection connection, ArticlesModel article, IDbTransaction transaction = null);
    void DeleteArticle(IDbConnection connection, int id, IDbTransaction transaction = null);
}