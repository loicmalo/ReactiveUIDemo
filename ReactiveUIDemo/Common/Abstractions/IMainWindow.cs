using System;
using System.ComponentModel;
using System.Drawing;
using System.Reactive.Disposables;

namespace ReactiveUIDemo.Common.Abstractions
{
    /// <summary>
    /// Interface use by a service dependency resolver to retreive and pilot a main window.
    /// </summary>
    public interface IMainWindow : IWindow
    {
        /// <summary>
        /// The handler for this main window
        /// </summary>
        IMainWindowHandler MainWindowHandler { get; }
    }

    /// <summary>
    /// This interface is used to pilot a IMainWindow
    /// </summary>
    public interface IMainWindowHandler : IDisposable
    {
        #region Factory

        /// <summary>
        /// Initialize the implementation of IMainWindoHandler
        /// </summary>
        /// <param name="application">The application for this window</param>
        /// <param name="role">The role for this window</param>
        void Initialize(string application, string role);

        #endregion factory

        #region Commands

        /// <summary>
        /// Call this method to open the window
        /// </summary>
        void Open();

        /// <summary>
        /// Call this method to open the window with the specified position and dimensions
        /// </summary>
        /// <param name="position">The position of the window</param>
        /// <param name="dimensions">The size of the window</param>
        void Open(Point position, Size dimensions);

        /// <summary>
        /// Call this method to close the window
        /// </summary>
        void Close();

        /// <summary>
        /// Call this method to close the window with a DialogResult
        /// </summary>
        void Close(bool dialogResult);

        /// <summary>
        /// Call this method to activate the window
        /// </summary>
        void Activate();

        #endregion Commands

        #region Observable Events

        /// <summary>
        /// Subscribe to this observable to be notified when the main window is closed
        /// </summary>
        IObservable<EventArgs> Closed { get; }

        /// <summary>
        /// Subscribe to this observable to be notified when the main window is closing
        /// </summary>
        IObservable<CancelEventArgs> Closing { get; }

        /// <summary>
        /// Subscribe to this observable to be notified when the main window is activated
        /// </summary>
        IObservable<EventArgs> Activated { get; }

        /// <summary>
        /// Subscribe to this observable to be notified when the main window is deactivated
        /// </summary>
        IObservable<EventArgs> Deactivated { get; }

        #endregion Observable Events

        #region Properties

        /// <summary>
        /// The compoosit disposable object to use when subscribing to events
        /// </summary>
        CompositeDisposable Disposables { get; }

        /// <summary>
        /// The Application owning this window 
        /// </summary>
        string Application { get; }

        /// <summary>
        /// The Role of this window
        /// </summary>
        string Role { get; }

        /// <summary>
        /// The position of the window in the desktop
        /// </summary>
        Point Position { get; }

        /// <summary>
        /// The dimensions of the window
        /// </summary>
        Size Dimensions { get; }

        /// <summary>
        /// The handle of the window
        /// </summary>
        IntPtr Handle { get; }

        #endregion Properties
    }
}
