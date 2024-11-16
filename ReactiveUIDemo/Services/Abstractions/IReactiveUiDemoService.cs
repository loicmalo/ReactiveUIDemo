using ReactiveUIDemo.Models;

namespace ReactiveUIDemo.Services.Abstractions;

public interface IReactiveUiDemoService
{
    List<ArticlesModel> GetArticles();
    void SaveArticleModel(ArticlesModel article);
    void AddArticleModel(ArticlesModel article);
    void DeleteArticles(IEnumerable<int> select);
}