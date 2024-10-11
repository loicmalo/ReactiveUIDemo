using System.IO;
using Caudalie.Core.Database;
using Caudalie.Core.RxUI.Abstractions;
using Microsoft.Data.Sqlite;
using ReactiveUIDemo.Queries;
using ReactiveUIDemo.Services;
using ReactiveUIDemo.ViewModels;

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
            new DbConnectionFactory(_ => new SqliteConnection("Data Source = " + Directory.GetCurrentDirectory() + "\\Resources\\sqlLiteDemo.db")),
            new ArticleQueries());
        ReactiveUiDemoView.ViewModel = new ReactiveUiDemoViewModel(service);
    }

    public IMainWindowHandler MainWindowHandler { get; }
}