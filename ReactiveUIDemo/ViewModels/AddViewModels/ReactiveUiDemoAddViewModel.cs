using System.Reactive;
using ReactiveUI;
using ReactiveUIDemo.Models;
using ReactiveUIDemo.Services.Abstractions;

namespace ReactiveUIDemo.ViewModels.AddViewModels
{
    public class ReactiveUiDemoAddViewModel : ReactiveObject
    {
        public ArticlesModel Article { get; set; }
    
        public ReactiveCommand<Unit, ArticlesModel> SaveCommand { get; set; }
        public ReactiveCommand<Unit, ArticlesModel> CancelCommand { get; set; }
    
        private IReactiveUiDemoService Service { get; set; }

        public ReactiveUiDemoAddViewModel(IReactiveUiDemoService service)
        {
            Service = service;

            SaveCommand = ReactiveCommand.Create<Unit, ArticlesModel>(_ =>
            {
                Service.addArticleModel(Article);
                return Article;
            }
            );

            CancelCommand = ReactiveCommand.Create<Unit, ArticlesModel>(_ => null);
        }
    }
}