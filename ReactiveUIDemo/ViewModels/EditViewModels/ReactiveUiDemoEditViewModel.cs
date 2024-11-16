using System.Reactive;
using ReactiveUI;
using ReactiveUIDemo.Models;
using ReactiveUIDemo.Services.Abstractions;

namespace ReactiveUIDemo.ViewModels.EditViewModels;

public class ReactiveUiDemoEditViewModel : ReactiveObject
{
    public ArticlesModel Article { get; set; }
    
    public ReactiveCommand<Unit, ArticlesModel> SaveCommand { get; set; }
    public ReactiveCommand<Unit, ArticlesModel> CancelCommand { get; set; }
    
    private IReactiveUiDemoService Service { get; set; }
    
    public ReactiveUiDemoEditViewModel(IReactiveUiDemoService service, ArticlesModel article)
    {
        Service = service;

        Article = article;

        if (Article.Id == 0)
        {
            SaveCommand = ReactiveCommand.Create<Unit, ArticlesModel>(_ =>
            {
                Service.AddArticleModel(Article);
                return Article;
            });
        }
        else
        {
            SaveCommand = ReactiveCommand.Create<Unit, ArticlesModel>(_ =>
            {
                Service.SaveArticleModel(Article);
                return Article;
            });
        }

        CancelCommand = ReactiveCommand.Create<Unit, ArticlesModel>(_ => null);
    }
}