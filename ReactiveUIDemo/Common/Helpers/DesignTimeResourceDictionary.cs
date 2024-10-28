using System.ComponentModel;
using System.Windows;
using JetBrains.Annotations;

namespace ReactiveUIDemo.Common.Helpers
{
    /// <summary>
    /// Use this type of ResourceDictionary to load resources missing while in the designer.
    /// Typicaly used for the Application's resources or resources defined in a parent component defined in another xaml file.
    /// The dictionary is empty at runtime.
    /// </summary>
    // ReSharper disable once UnusedType.Global
    public class DesignTimeResourceDictionary : ResourceDictionary
    {
        /// <summary>
        /// The Uri of the design time resource dictionary
        /// </summary>
        private Uri _designTimeSource;

        /// <summary>
        /// Gets or sets the Uri of the design time resource dictionary.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        // ReSharper disable once UnusedMember.Global
        [CanBeNull] public Uri DesignTimeSource
        {
            get => _designTimeSource;
            set
            {
                _designTimeSource = new Uri(value.OriginalString);

                // The source Uri is only set when executing in the designer
                // workaround for rider to test if we are in the design mode
                if (Application.Current is not WpfApplication /* DesignerProperties.GetIsInDesignMode(new DependencyObject())*/)
                    base.Source = _designTimeSource;
            }
        }

        /// <summary>
        /// Gets or sets the uniform resource identifier (URI) to load resources from.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        // ReSharper disable once UnusedMember.Global
        [CanBeNull] public new Uri Source
        {
            get => base.Source;
            set => throw new InvalidOperationException("DesignTimeResourceDictionary : Use DesignTimeSource instead of Source property");
        }
    }
}