using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Linq;
using DynamicData;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using ReactiveUIDemo.Common;
using ReactiveUIDemo.Common.Exceptions;
using ReactiveUIDemo.Models;
using ReactiveUIDemo.Services.Abstractions;
using ReactiveUIDemo.ViewModels.EditViewModels;
using ReactiveUIDemo.ViewModels.AddViewModels;
using Serilog;

namespace ReactiveUIDemo.ViewModels;

public class ReactiveUiDemoViewModel: ReactiveObject
{
    private readonly SourceCache<ArticlesModel, Guid> _articlesSourceCache = new(i => i.UniqueId);
    private readonly ReadOnlyObservableCollection<ArticlesModel> _articles;
    public ReadOnlyObservableCollection<ArticlesModel> Articles => _articles;
    
    public ObservableCollection<object> SelectedItems { get; set; } = new();
    
    public ReactiveCommand<Unit, Unit> DeleteCommand { get; set; }
    public ReactiveCommand<Unit, Unit> EditCommand { get; set; }
    public ReactiveCommand<Unit, Unit> AddCommand { get; set; }
    public ReactiveCommand<ArticlesModel, ArticlesModel> OpenDrawerCommand { get; set; }
    public ReactiveCommand<ArticlesModel, ArticlesModel> OpenEmptyDrawerCommand { get; set; }
    
    public Interaction<ReactiveUiDemoEditViewModel, ArticlesModel> EditArticleInteraction { get; set; }
    public Interaction<ReactiveUiDemoAddViewModel, ArticlesModel> AddArticleInteraction { get; set; }

    private IReactiveUiDemoService Service { get; set; }
    
    // Exception levée lors de l'enregistrement, elle sera affichée dans le CallOut associé au lien "Détails"   
    [ObservableAsProperty] public ExceptionWithTimeStampModel RecordingException { get; set; }
    // Provoque l'affichage de l'indicateur d'erreur "Une erreur est survenue lors de l'enregistrement"
    [Reactive] public bool ShowErrorStatus { get; set; }
    
    public ReactiveUiDemoViewModel(IReactiveUiDemoService service)
    {
        Service = service;
            
        _articlesSourceCache
            .Connect()
            .ObserveOn(RxApp.TaskpoolScheduler)
            .AutoRefresh()
            .SortBy(x => x.Reference)
            .ObserveOn(RxApp.MainThreadScheduler)
            .Bind(out _articles)
            .Subscribe();

        EditArticleInteraction = new Interaction<ReactiveUiDemoEditViewModel, ArticlesModel>();
        AddArticleInteraction = new Interaction<ReactiveUiDemoAddViewModel, ArticlesModel>();
        

        OpenDrawerCommand = ReactiveCommand.CreateFromObservable<ArticlesModel, ArticlesModel>(article =>
        {
            var vm = new ReactiveUiDemoEditViewModel(Service, article);
            return EditArticleInteraction.Handle(vm);
        });

        OpenEmptyDrawerCommand = ReactiveCommand.CreateFromObservable<ArticlesModel, ArticlesModel>(_ =>
        {
            var vm = new ReactiveUiDemoAddViewModel(Service);
            return AddArticleInteraction.Handle(vm);
        }
        );

        EditCommand = ReactiveCommand.Create<Unit, Unit>(_ =>
        {
            OpenDrawerCommand.Execute(new ArticlesModel(SelectedItems[0] as ArticlesModel)).Subscribe();
            return Unit.Default;
        }, OnlyOneIsSelected());

        DeleteCommand = ReactiveCommand.Create<Unit, Unit>(_ =>
        {
            var toDelete = SelectedItems.Cast<ArticlesModel>().ToList();

            Service.DeleteArticles(toDelete.Select(x => x.Id));
            
            _articlesSourceCache.Remove(toDelete);
            return Unit.Default;
        }, AtLeastOneIsSelected());

        AddCommand = ReactiveCommand.Create<Unit, Unit>(_ =>
        {
            OpenEmptyDrawerCommand.Execute().Subscribe();
            return Unit.Default;
        });
        
        OpenDrawerCommand.Subscribe(result =>
        {
            if (result == null) return;
            
            _articlesSourceCache.AddOrUpdate(result);
            SelectedItems.Clear();
        });

        var thrownExceptions = DeleteCommand.ThrownExceptions.Merge(EditCommand.ThrownExceptions);
        
        thrownExceptions
            .Select(_ => true)
            .BindTo(this, vm => vm.ShowErrorStatus);

        thrownExceptions
            .Do(ex => Log
                    .ForContext("Articles", Articles, true)
                    .Error(ex, "An error occured during the execution."))
            .Select(ex => new ExceptionWithTimeStampModel(ex))
            .ToPropertyEx(this, vm => vm.RecordingException);

        Observable.Start(() => Service.GetArticles())
            .Subscribe(_articlesSourceCache.AddOrUpdate);
    }
    
    private IObservable<bool> OnlyOneIsSelected()
    {
        return this.WhenAnyValue(vm => vm.SelectedItems.Count).Select(x => x == 1);
    }
    
    private IObservable<bool> AtLeastOneIsSelected()
    {
        return this.WhenAnyValue(vm => vm.SelectedItems.Count).Select(x => x > 0);
    }
}