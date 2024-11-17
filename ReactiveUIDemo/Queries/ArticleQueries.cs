using System.Data;
using Dapper;
using ReactiveUIDemo.Models;
using ReactiveUIDemo.Queries.Abstractions;

namespace ReactiveUIDemo.Queries;

public class ArticleQueries : IArticleQueries
{
    public List<ArticlesModel> GetAllArticles(IDbConnection connection, IDbTransaction transaction = null)
    {
        return connection.Query<ArticlesModel>(
            """
            SELECT
                id as Id, 
                reference as Reference,
                designation as Designation,
                poids as Poids,
                quantité as Quantite
            FROM main.article
            """, transaction: transaction).ToList();
    }
    public ArticlesModel GetArticle(IDbConnection connection, int lastInsertedId, IDbTransaction transaction = null)
    {
        return connection.QuerySingle<ArticlesModel>(
            """
            SELECT
                id as Id, 
                reference as Reference,
                designation as Designation,
                poids as Poids,
                quantité as Quantite
            FROM main.article
            WHERE id = @Id
            """, param: new { Id = lastInsertedId }, transaction: transaction
            );
    }
    public void UpdateArticle(IDbConnection connection, ArticlesModel article, IDbTransaction transaction = null)
    {
        connection.Execute(
            """
            UPDATE
                main.article
            SET
                reference = @Reference,
                designation = @Designation,
                poids = @Poids,
                quantité = @Quantite
            WHERE id = @Id
            """, param: article, transaction: transaction);
    }

    public void DeleteArticle(IDbConnection connection, int id, IDbTransaction transaction = null)
    {
        connection.Execute("DELETE FROM main.article WHERE id = @Id", param: new { Id = id }, transaction: transaction);
    }

    public int InsertArticle(IDbConnection connection, ArticlesModel article, IDbTransaction transaction = null)
    {
        return connection.QuerySingle<int>(
            """
            INSERT INTO
                main.article (reference, designation, poids, quantité)
            VALUES(@Reference, @Designation, @Poids, @Quantite);
            SELECT last_insert_rowid();
            """, param: article, transaction: transaction);

    }
}