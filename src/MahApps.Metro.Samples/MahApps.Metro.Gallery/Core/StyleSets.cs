// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace MahApps.Metro.Gallery.Core
{
    /// <summary>
    /// The sets of styles the library comes with, and the WinUI one in its compact density.
    /// </summary>
    public enum GalleryStyleSet
    {
        /// <summary>The default set, Styles/Controls.xaml.</summary>
        Metro,

        /// <summary>The set of Windows 10, Styles/Win10/Controls.xaml.</summary>
        Win10,

        /// <summary>The set of WinUI, Styles/WinUI/Controls.xaml.</summary>
        WinUI,

        /// <summary>The set of WinUI with Styles/WinUI/Compact.xaml merged after it.</summary>
        WinUICompact
    }

    /// <summary>
    /// Puts a sample into one of the sets, so that a card can show the same markup in each of them.
    /// Like <see cref="DefaultStyleSet"/> every set is loaded once and shared by all the samples in it.
    /// </summary>
    public static class StyleSets
    {
        private static ResourceDictionary? win10;
        private static ResourceDictionary? winUI;
        private static ResourceDictionary? winUICompact;

        /// <summary>Identifies the StyleSet attached property.</summary>
        public static readonly DependencyProperty StyleSetProperty
            = DependencyProperty.RegisterAttached("StyleSet",
                                                  typeof(GalleryStyleSet),
                                                  typeof(StyleSets),
                                                  new FrameworkPropertyMetadata(GalleryStyleSet.Metro, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the set the samples under the given element stand in. It is inherited, so a page sets it
        /// once and every card on it follows.
        /// </summary>
        public static GalleryStyleSet GetStyleSet(DependencyObject element)
        {
            return (GalleryStyleSet)element.GetValue(StyleSetProperty);
        }

        /// <summary>
        /// Sets the set the samples under the given element stand in.
        /// </summary>
        public static void SetStyleSet(DependencyObject element, GalleryStyleSet value)
        {
            element.SetValue(StyleSetProperty, value);
        }

        private static ResourceDictionary Win10
            => win10 ??= new ResourceDictionary { Source = new Uri("pack://application:,,,/MahApps.Metro;component/Styles/Win10/Controls.xaml", UriKind.Absolute) };

        private static ResourceDictionary WinUI
            => winUI ??= new ResourceDictionary { Source = new Uri("pack://application:,,,/MahApps.Metro;component/Styles/WinUI/Controls.xaml", UriKind.Absolute) };

        private static ResourceDictionary WinUICompact
            => winUICompact ??= CreateWinUICompact();

        /// <summary>
        /// The dictionary of the given set.
        /// </summary>
        public static ResourceDictionary Get(GalleryStyleSet set)
        {
            return set switch
            {
                GalleryStyleSet.Win10 => Win10,
                GalleryStyleSet.WinUI => WinUI,
                GalleryStyleSet.WinUICompact => WinUICompact,
                _ => DefaultStyleSet.Dictionary
            };
        }

        /// <summary>
        /// The name a reader knows the set by.
        /// </summary>
        public static string NameOf(GalleryStyleSet set)
        {
            return set switch
            {
                GalleryStyleSet.Win10 => "Windows 10",
                GalleryStyleSet.WinUI => "WinUI",
                GalleryStyleSet.WinUICompact => "WinUI Compact",
                _ => "Metro"
            };
        }

        /// <summary>
        /// Hands every item that is its own container back to the implicit style of whatever set
        /// comes next. A tab written into the markup takes the ItemContainerStyle of its tab control
        /// as a local value, and WPF leaves it there when the tab control turns into one of a set
        /// without such a style, so the tab would stay in the look of the set before.
        /// </summary>
        private static void ReleaseContainerStyles(DependencyObject root)
        {
            foreach (var child in LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>())
            {
                if (child is ItemsControl itemsControl && itemsControl.ItemContainerStyle is { } containerStyle)
                {
                    foreach (var item in itemsControl.Items.OfType<FrameworkElement>())
                    {
                        if (ReferenceEquals(item.Style, containerStyle))
                        {
                            item.ClearValue(FrameworkElement.StyleProperty);
                        }
                    }
                }

                ReleaseContainerStyles(child);
            }
        }

        /// <summary>
        /// The WinUI set with its compact density after it, the way an application merges the two.
        /// The set itself is the shared one, so switching between the two loads nothing twice.
        /// </summary>
        private static ResourceDictionary CreateWinUICompact()
        {
            var dictionary = new ResourceDictionary();
            dictionary.MergedDictionaries.Add(WinUI);
            dictionary.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("pack://application:,,,/MahApps.Metro;component/Styles/WinUI/Compact.xaml", UriKind.Absolute) });
            return dictionary;
        }

        /// <summary>
        /// Puts the given element and everything under it into the given set, in place of any other
        /// set it was in. Its own resources stay in front, as with <see cref="DefaultStyleSet.Apply"/>.
        /// </summary>
        public static void Apply(FrameworkElement element, GalleryStyleSet set)
        {
            var merged = element.Resources.MergedDictionaries;
            var wanted = Get(set);

            ReleaseContainerStyles(element);

            // only the sets already loaded can be in there, so asking for the others would load them for nothing
            foreach (var other in new[] { DefaultStyleSet.Dictionary, win10, winUI, winUICompact })
            {
                if (other is not null && !ReferenceEquals(other, wanted))
                {
                    merged.Remove(other);
                }
            }

            if (!merged.Contains(wanted))
            {
                merged.Insert(0, wanted);
            }
        }
    }
}
