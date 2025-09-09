using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using ReactiveUIDemo.Common;
using ReactiveUIDemo.Common.Exceptions;
using ReactiveUIDemo.Models;
using ReactiveUIDemo.Services.Abstractions;
using ReactiveUIDemo.ViewModels.EditViewModels;
using Serilog;

namespace ReactiveUIDemo.ViewModels;

public class ReactiveUiDemoViewModel: ReactiveObject
{
    private readonly SourceCache<ArticlesModel, Guid> _articlesSourceCache = new(i => i.UniqueId);
    private readonly ReadOnlyObservableCollection<ArticlesModel> _articles;
    public ReadOnlyObservableCollection<ArticlesModel> Articles => _articles;

    private string _searchTerm;
    public string SearchTerm
    {
        get => _searchTerm;
        set => this.RaiseAndSetIfChanged(ref _searchTerm, value);
    }

    public ObservableCollection<object> SelectedItems { get; set; } = new();
    
    public ReactiveCommand<Unit, Unit> DeleteCommand { get; set; }
    public ReactiveCommand<Unit, Unit> EditCommand { get; set; }
    public ReactiveCommand<Unit, Unit> AddCommand { get; set; }
    public ReactiveCommand<ArticlesModel, ArticlesModel> OpenDrawerCommand { get; set; }
    
    public Interaction<ReactiveUiDemoEditViewModel, ArticlesModel> EditArticleInteraction { get; set; }

    private IReactiveUiDemoService Service { get; set; }
    
    // Exception levée lors de l'enregistrement, elle sera affichée dans le CallOut associé au lien "Détails"   
    [ObservableAsProperty] public ExceptionWithTimeStampModel RecordingException { get; set; }
    // Provoque l'affichage de l'indicateur d'erreur "Une erreur est survenue lors de l'enregistrement"
    [Reactive] public bool ShowErrorStatus { get; set; }
    
    public ReactiveUiDemoViewModel(IReactiveUiDemoService service)
    {
        var filter = this.WhenValueChanged(t => t.SearchTerm)
        .Throttle(TimeSpan.FromMilliseconds(250))
        .Select(BuildFilter);

        Service = service;
            
        _articlesSourceCache
            .Connect()
            .ObserveOn(RxApp.TaskpoolScheduler)
            .AutoRefresh()
            .SortBy(x => x.Quantite)
            .Filter(filter)
            .ObserveOn(RxApp.MainThreadScheduler)
            .Bind(out _articles)
            .Subscribe();

        EditArticleInteraction = new Interaction<ReactiveUiDemoEditViewModel, ArticlesModel>();
        

        OpenDrawerCommand = ReactiveCommand.CreateFromObservable<ArticlesModel, ArticlesModel>(article =>
        {
            var vm = new ReactiveUiDemoEditViewModel(Service, article);
            return EditArticleInteraction.Handle(vm);
        });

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
            OpenDrawerCommand.Execute(new ArticlesModel()).Subscribe();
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

    private Func<ArticlesModel, bool> BuildFilter(string searchText)
    {
        if (string.IsNullOrEmpty(searchText)) return articleModel => true;

        return am => am.Reference.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    am.Designation.Contains(searchText, StringComparison.OrdinalIgnoreCase);
    }

}