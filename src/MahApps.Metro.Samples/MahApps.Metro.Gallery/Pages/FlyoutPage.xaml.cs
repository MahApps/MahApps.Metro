// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Windows;
using System.Windows.Controls;
using MahApps.Metro.Controls;
using ShowMeTheXAML;
using MahApps.Metro.Gallery.Core;

namespace MahApps.Metro.Gallery.Pages
{
    /// <summary>
    /// Interaction logic for FlyoutPage.xaml
    /// </summary>
    public partial class FlyoutPage : UserControl
    {
        private Flyout? flyout;

        public FlyoutPage()
        {
            this.InitializeComponent();

            this.Loaded += this.OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (this.flyout is not null)
            {
                return;
            }

            // a flyout only works inside a window that has somewhere to put it, and the gallery
            // keeps a FlyoutsControl for exactly this
            if (Window.GetWindow(this) is not MetroWindow window || window.Flyouts is null)
            {
                return;
            }

            var display = (XamlDisplay)this.FindResource("SideFlyout");
            this.flyout = (Flyout)display.Content;

            // the display has done its job by then: the build has written the markup down and
            // the card looks it up by its key, so the flyout can be a child of the window instead
            display.Content = null;
            window.Flyouts.Items.Add(this.flyout);

            this.FlyoutExample.Watch(this.flyout,
                                     Flyout.IsOpenProperty,
                                     Flyout.HeaderProperty,
                                     Flyout.PositionProperty,
                                     Flyout.ThemeProperty,
                                     Flyout.IsPinnedProperty,
                                     Flyout.IsModalProperty,
                                     Flyout.IsAutoCloseEnabledProperty,
                                     Flyout.AutoCloseIntervalProperty);
            this.FlyoutExample.Watch("Close button",
                                     this.flyout,
                                     Flyout.CloseButtonVisibilityProperty,
                                     Flyout.CloseButtonIsCancelProperty,
                                     Flyout.ExternalCloseButtonProperty,
                                     Flyout.TitleVisibilityProperty);
            this.FlyoutExample.Watch("Animation",
                                     this.flyout,
                                     Flyout.AreAnimationsEnabledProperty,
                                     Flyout.AnimateOpacityProperty,
                                     Flyout.AnimateOnPositionChangeProperty);
            this.FlyoutExample.Watch("Layout", this.flyout, WidthProperty, HeightProperty);
        }

        private void OnShow(object sender, RoutedEventArgs e)
        {
            if (this.flyout is not null)
            {
                // the window it hangs in wears the set of the gallery, and the flyout is a sample
                StyleSets.Apply(this.flyout, this.FlyoutExample.StyleSet);
                this.flyout.SetCurrentValue(Flyout.IsOpenProperty, true);
            }
        }
    }
}
