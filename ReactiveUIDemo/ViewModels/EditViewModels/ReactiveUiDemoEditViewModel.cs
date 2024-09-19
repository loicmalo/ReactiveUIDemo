using System.Reactive;
using ReactiveUI;
using ReactiveUI.Validation.Helpers;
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
        
        SaveCommand = ReactiveCommand.Create<Unit, ArticlesModel>(_ =>
        {
            Service.SaveArticleModel(Article);
            return Article;
        });

        CancelCommand = ReactiveCommand.Create<Unit, ArticlesModel>(_ => null);
    }
}