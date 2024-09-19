using System.Data.SqlClient;
using Caudalie.Core.Database;
using Caudalie.Core.Database.Abstractions;
using Caudalie.Core.RxUI.Abstractions;
using Caudalie.Core.RxUI.Wpf.Helpers;
using ReactiveUIDemo.Queries;
using ReactiveUIDemo.Services;
using ReactiveUIDemo.ViewModels;
using Splat;

namespace ReactiveUIDemo;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : IMainWindow
{
    public MainWindow()
    {
        InitializeComponent();
    
        var service = new ReactiveUiDemoService(
            new DbConnectionFactory(_ => new SqlConnection("data source=logistique-sql1.lab.caudalie.lan; initial catalog=Logistique; integrated security=True; MultipleActiveResultSets=True; App={AppName}")),
            new LogistiqueQueries());
        ReactiveUiDemoView.ViewModel = new ReactiveUiDemoViewModel(service);
    }

    public IMainWindowHandler MainWindowHandler { get; }
}