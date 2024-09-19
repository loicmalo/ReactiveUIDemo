using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using ReactiveUIDemo.Models;
using ReactiveUIDemo.Queries.Abstractions;

namespace ReactiveUIDemo.Queries;

public class LogistiqueQueries : ILogistiqueQueries
{
    public List<ArticlesModel> GetAllArticles(IDbConnection connection, IDbTransaction transaction = null)
    {
        return connection.Query<ArticlesModel>(
            """
            SELECT
                narticle as Id, 
                reference as Reference,
                designation as Designation,
                poids as Poids,
                quantité as Quantite
            FROM dbo.article
            """, transaction: transaction).ToList();
    }

    public void UpdateArticle(IDbConnection connection, ArticlesModel article, IDbTransaction transaction = null)
    {
        connection.Execute(
            """
            UPDATE
                dbo.article
            SET
                reference = @Reference,
                designation = @Designation,
                poids = @Poids,
                quantité = @Quantite
            WHERE narticle = @Id
            """, param: article, transaction: transaction);
    }

    public void DeleteArticle(IDbConnection connection, int id, IDbTransaction transaction = null)
    {
        connection.Execute("DELETE FROM dbo.article WHERE narticle = @Id", param: new { Id = id }, transaction: transaction);
    }
}