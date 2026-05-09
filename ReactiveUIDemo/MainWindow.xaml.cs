using System.IO;
using System.Windows;
using Microsoft.Data.Sqlite;
using ReactiveUIDemo.Common.Abstractions;
using ReactiveUIDemo.Common.Database;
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