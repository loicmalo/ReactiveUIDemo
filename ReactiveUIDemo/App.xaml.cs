using System;
using System.Configuration;
using System.Data;
using System.Windows;

namespace ReactiveUIDemo;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
        {
            var ex = args.ExceptionObject as Exception;
            Console.WriteLine($"Unhandled exception: {ex?.Message}");
            Console.WriteLine(ex?.StackTrace);
        };

        base.OnStartup(e);
    }
}