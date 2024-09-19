using System;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using ReactiveUI;

namespace ReactiveUIDemo.Views.EditViews;

public partial class ReactiveUiDemoEditView
{
    public ReactiveUiDemoEditView()
    {
        InitializeComponent();
        
        this.WhenActivated(disposables =>
        {
            this.WhenAnyValue(v => v.ViewModel)
                .Where(viewModel => viewModel != null)
                .Subscribe(viewModel =>
                {
                    DataContext = viewModel;

                    this.Bind(ViewModel, vm => vm.Article.Reference, v => v.RefTextBox.Text).DisposeWith(disposables);
                    this.Bind(ViewModel, vm => vm.Article.Designation, v => v.DesignationTextBox.Text).DisposeWith(disposables);
                    this.Bind(ViewModel, vm => vm.Article.Poids, v => v.PoidsNumericUpDown.Value).DisposeWith(disposables);
                    this.Bind(ViewModel, vm => vm.Article.Quantite, v => v.QuantiteNumericUpDown.Value).DisposeWith(disposables);

                    this.BindCommand(ViewModel, vm => vm.SaveCommand, v => v.SaveButton).DisposeWith(disposables);
                    this.BindCommand(ViewModel, vm => vm.CancelCommand, v => v.CancelButton).DisposeWith(disposables);
                });
        });
    }
}