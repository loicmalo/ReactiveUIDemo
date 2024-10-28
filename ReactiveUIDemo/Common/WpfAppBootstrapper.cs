using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using ReactiveUIDemo.Common.Abstractions;
using ReactiveUIDemo.Common.Helpers;
using Serilog;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.SplashScreen;


namespace ReactiveUIDemo.Common
{
    public class WpfApplication : Application { }
    
    /// <summary>
    /// Generic bootstrapper for all WPF applications who are used (or will be)
    /// inside the Bureau app
    /// Configures globals for :
    ///     * the theme
    ///     * the visual style
    /// </summary>
    public static class WpfAppBootstrapper
    {
        /// <summary>
        /// Initialize a new instance of a WPF application
        /// </summary>
        public static void Initialize()
        {
            if (Application.Current != null) throw new InvalidOperationException("The application is already initialized.");

            var application = new WpfApplication
            {
                // When initialized from a non WPF application, avoid a shutdown when the first opened window is closed
                // Evite l'erreur : https://stackoverflow.com/questions/28723685/application-object-is-being-shut-down-exception
                ShutdownMode = ShutdownMode.OnExplicitShutdown,
            };

            // Global Theme
            application.Resources.MergedDictionaries.Add(new SharedResourceDictionary("pack://application:,,,/Caudalie.Core.RxUI.Wpf;Component/Resources/ApplicationResourceDictionary.xaml"));

                // Ensure the current culture passed into bindings is the OS culture.
            // Problème d'affichage des dates dans les grilles
            // cf https://stackoverflow.com/questions/520115/stringformat-localization-issues-in-wpf/520334#520334
            FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement), new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)));
        }

        /// <summary>
        /// Run the application with the main window
        /// </summary>
        /// <returns>The exit code</returns>
        public static int Run<TWindow>() where TWindow : Window, new()
        {
            var application = Application.Current;
            if (application == null) throw new InvalidOperationException("The application is not initialized, call WpfAppBootstrapper.Initialize() first.");

            application.DispatcherUnhandledException += (sender, args) =>
            {
                HideSplashScreen();

                var exception = args.Exception;

                const string logTemplate = "WPF Application DispatcherUnhandledException {DispatcherUnhandledException}. Sender {Sender}";
                Log.Logger.Error(exception, logTemplate, exception, sender);

                var context = $"{exception.GetType().Name} : {exception.Message}\r\n StackTrace:{exception.StackTrace}";
                var header = $"Erreur";
                var message = $"Une erreur est survenue.\r\nSi le problème persiste, veuillez svp contacter le support technique.\r\n\r\n{context}";
                Alert(header, message);

                args.Handled = true;
            };

            application.ShutdownMode = ShutdownMode.OnMainWindowClose;

            var mainWindow = new TWindow();

            mainWindow.Loaded += (_, _) => HideSplashScreen();

            // Run the dispatcher for this application and open the startup uri
            return application.Run(mainWindow);
        }

        public static void Alert(string header, string content)
        {
            RadWindow.Alert(new DialogParameters()
            {
                Theme = new FluentTheme(),
                Header = header,
                Content = content,
            });
        }

        /// <summary>
        /// Prompt the user for validation
        /// </summary>
        /// <param name="header">The header of the prompt window</param>
        /// <param name="content">The content of the prompt window</param>
        /// <param name="okCaption">The caption of the ok button</param>
        /// <param name="cancelCaption">The caption of the cancel button</param>
        /// <param name="defaultAction">The action focussed by default</param>
        /// <returns>True if the OkButton is pressed, otherwise false if the CancelButton is pressed or if the window is closed</returns>
        public static bool Confirm(string header, string content, string okCaption, string cancelCaption, bool defaultAction = true)
        {
            bool result = true;

            RadWindow.Confirm(new DialogParameters()
            {
                Theme = new FluentTheme(),
                Header = header,
                Content = content,
                OkButtonContent = okCaption,
                CancelButtonContent = cancelCaption,
                DefaultFocusedButton = defaultAction ? ResponseButton.Accept : ResponseButton.Cancel,
                // ReSharper disable once PossibleNullReferenceException (never null, always a RadWindow)
                Opened = (sender, _) => ((RadWindow) sender).IsTopmost = true,
                Closed = (_, windowClosedEventArgs) => result = windowClosedEventArgs.DialogResult.GetValueOrDefault(defaultAction),
            });

            return result;
        }

        /// <summary>
        /// Activate the main window
        /// </summary>
        public static void Activate()
        {
            // ReSharper disable once SuspiciousTypeConversion.Global
            if (Application.Current?.MainWindow is IActivatableWindow mainWindow)
                mainWindow.BringToForeground();
        }

        /// <summary>
        /// Show the splash screen
        /// </summary>
        public static void ShowSplashScreen(string content)
        {
            RadSplashScreenManager.Reset();
            var splashScreenDataContext = (SplashScreenDataContext) RadSplashScreenManager.SplashScreenDataContext;
            splashScreenDataContext.ImageHeight = 300.0;
            splashScreenDataContext.ImageStretch = Stretch.Uniform;
            splashScreenDataContext.ImagePath = "/Caudalie.Core.Images;component/Resources/Caudalie_LogoLockup_Prune_NEW_300p.png";
            splashScreenDataContext.IsIndeterminate = true;
            splashScreenDataContext.Content = content;
            splashScreenDataContext.Footer = "Copyright © 2022, Caudalie";
            splashScreenDataContext.HorizontalContentAlignment = HorizontalAlignment.Left;
            splashScreenDataContext.HorizontalFooterAlignment = HorizontalAlignment.Right;
            RadSplashScreenManager.Show();
        }

        public static void HideSplashScreen()
        {
            if (RadSplashScreenManager.IsSplashScreenActive)
                RadSplashScreenManager.Close();
        }
    }
}