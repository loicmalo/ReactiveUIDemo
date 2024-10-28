using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Windows;
using JetBrains.Annotations;

namespace ReactiveUIDemo.Common.Helpers
{
    /// <summary>
    /// Use this type of ResourceDictionary to load the source once and shared the instance between many components.
    /// If a source is in the cache, its ResourceDictionnary is then merged into the current one; if not in the cache, the source is loaded and the current ResourceDictionnary is added to the cache.
    /// The key used to cache instances of a SharedResourceDictionary is the OriginalString of its source Uri. 
    /// There is no caching at design time to avoid refresh problems when modifying the resources of a SharedResourceDictionnary.
    /// </summary>
    public class SharedResourceDictionary : ResourceDictionary
    {
        // ReSharper disable once UnusedMember.Global : Necessary for XAML use
        public SharedResourceDictionary() {}

        public SharedResourceDictionary([NotNull] string absoluteUriSource)
        {
            Source = new Uri(absoluteUriSource, UriKind.Absolute);
        }

        /// <summary>
        /// Internal cache of loaded resource dictionaries
        /// </summary>
        [NotNull] private static readonly ConcurrentDictionary<string, ResourceDictionary> SharedDictionaries = new();

        /// <summary>
        /// local member of the source dictionary
        /// </summary>
        [CanBeNull] private Uri _sourceUri;

        // ReSharper disable once MemberCanBePrivate.Global
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [CanBeNull] public new Uri Source
        {
            get => _sourceUri;
            set
            {
                if (value is null)
                    throw new InvalidOperationException("The source Uri is missing");

                if (!value.IsAbsoluteUri)
                    throw new InvalidOperationException("The source Uri should be absolute and using the PackUri format because the Uri's OriginalString is used as key in the cache");

                _sourceUri = new Uri(value.OriginalString);

                // Shared instance only at runtime
                if (Application.Current is WpfApplication /*!DesignerProperties.GetIsInDesignMode(new DependencyObject())*/)
                {
                    // If the dictionary is already loaded, get it from the cache or add this one to the cache
                    var rd = SharedDictionaries.GetOrAdd(value.OriginalString, this);
                    if (rd != this)
                    {
                        // Using a cached resource dictionary by merging it in the current one
                        MergedDictionaries.Add(rd);
                        // By returning without setting the base.Source Uri, we avoid loading the resources already loaded in MergedDictionnaries
                        return;
                    }
                }

                // If the Source Uri is not in the cache (or at design time), load the resources into the current instance by setting the source of the base class
                base.Source = _sourceUri;
            }
        }
    }
}
