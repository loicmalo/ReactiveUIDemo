using System.Reactive;
using System.Windows.Controls;
using ReactiveUI;

namespace ReactiveUIDemo.Common.Helpers
{
    public class EditDrawerHandler : ReactiveObject
    {
        public ReactiveCommand<UserControl, UserControl> OpenEditDrawerCommand {get;}
        
        public ReactiveCommand<Unit, Unit> CloseEditDrawerCommand {get;}
        
        public EditDrawerHandler()
        {
            OpenEditDrawerCommand = ReactiveCommand.Create<UserControl, UserControl>(_ => _);
            CloseEditDrawerCommand = ReactiveCommand.Create<Unit, Unit>(_ => _);
        }
    }
}