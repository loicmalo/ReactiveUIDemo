using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReactiveUIDemo.Common.Abstractions
{
    public interface IActivatableWindow
    {
        /// <summary>
        /// Brings the window to foreground.
        /// </summary>
        void BringToForeground();
    }
}
