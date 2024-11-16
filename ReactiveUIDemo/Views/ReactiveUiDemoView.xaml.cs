using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Windows;
using System.Windows.Input;
using ReactiveUIDemo.Common.Extensions;
using ReactiveUI;
using ReactiveUIDemo.Views.EditViews;

namespace ReactiveUIDemo.Views;

public partial class ReactiveUiDemoView
{
    public ReactiveUiDemoView()
    {
        InitializeComponent();
        
        InitDrawer(OverlayGrid, EditPlaceHolderGrid);

        this.WhenActivated(disposables =>
        {
            this.WhenAnyValue(v => v.ViewModel)
                .Where(viewModel => viewModel != null)
                .Subscribe(viewModel =>
                {
                    DataContext = viewModel;

                    this.Bind(ViewModel, vm => vm.Articles, v => v.ArticlesGridView.ItemsSource).DisposeWith(disposables);
                    this.Bind(ViewModel, vm => vm.SelectedItems, v => v.ArticlesGridView.SelectedItems).DisposeWith(disposables);

                    this.BindCommand(ViewModel, vm => vm.EditCommand, v => v.EditButton).DisposeWith(disposables);
                    this.BindCommand(ViewModel, vm => vm.AddCommand, v => v.AddButton).DisposeWith(disposables);
                    this.BindCommand(ViewModel, vm => vm.DeleteCommand, v => v.DeleteButton).DisposeWith(disposables);

                    this.OneWayBind(ViewModel, vm => vm.ShowErrorStatus, v => v.ErrorStatusView.Visibility, selector: x => x ? Visibility.Visible : Visibility.Collapsed)
                        .DisposeWith(disposables);
                    this.OneWayBind(ViewModel, vm => vm.RecordingException, v => v.ErrorStatusView.ExceptionDetails)
                        .DisposeWith(disposables);

                    this.BindInteraction(ViewModel, vm => vm.EditArticleInteraction, context =>
                    {
                        var view = new ReactiveUiDemoEditView
                        {
                            ViewModel = context.Input,
                            EditDrawerHandler = EditDrawerHandler
                        };

                        EditDrawerHandler.OpenEditDrawerCommand.Execute(view).SubscribeSafe();

                        return view.ViewModel.SaveCommand
                            .Merge(view.ViewModel.CancelCommand)
                            .Do(_ =>
                            {
                                EditDrawerHandler.CloseEditDrawerCommand.Execute().Subscribe();
                            })
                            .Do(context.SetOutput);
                    }).DisposeWith(disposables);
                    this.BindInteraction(ViewModel, vm => vm.EditArticleInteraction, context =>
                    {
                        var view = new ReactiveUiDemoEditView
                        {
                            ViewModel = context.Input,
                            EditDrawerHandler = EditDrawerHandler
                        };

                        EditDrawerHandler.OpenEditDrawerCommand.Execute(view).SubscribeSafe();

                        return view.ViewModel.SaveCommand
                            .Merge(view.ViewModel.CancelCommand)
                            .Do(_ =>
                            {
                                EditDrawerHandler.CloseEditDrawerCommand.Execute().Subscribe();
                            })
                            .Do(context.SetOutput);
                    }).DisposeWith(disposables);
                });
        });
    }

    private void ArticlesGridView_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        ViewModel!.EditCommand.Execute().Subscribe();
    }
}