// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Windows;
using System.Windows.Controls;
using ControlzEx;

namespace MahApps.Metro.Gallery.Pages
{
    /// <summary>
    /// Interaction logic for BadgedPage.xaml
    /// </summary>
    public partial class BadgedPage : UserControl
    {
        private int count = 3;

        public BadgedPage()
        {
            this.InitializeComponent();

            // the markup hands over the text "3", the buttons count with a number
            this.Count.Badge = this.count;

            this.BadgeExample.Watch(this.Badge,
                                    BadgedEx.BadgeProperty,
                                    BadgedEx.BadgePlacementModeProperty,
                                    BadgedEx.BadgeStringFormatProperty,
                                    IsEnabledProperty);
            this.BadgeExample.Watch("Look",
                                    this.Badge,
                                    BadgedEx.BadgeBackgroundProperty,
                                    BadgedEx.BadgeForegroundProperty,
                                    BadgedEx.BadgeBorderBrushProperty,
                                    BadgedEx.BadgeBorderThicknessProperty,
                                    BadgedEx.BadgeFontSizeProperty);
            this.BadgeExample.Watch("Layout", this.Badge, BadgedEx.BadgeMarginProperty);
        }

        private void OnAddOne(object sender, RoutedEventArgs e)
        {
            // a badge taken away counts as nought, so the next click starts the count again
            this.count = this.Count.Badge is int ? this.count + 1 : 1;
            this.Count.Badge = this.count;
        }

        private void OnClear(object sender, RoutedEventArgs e)
        {
            this.Count.ClearValue(BadgedEx.BadgeProperty);
        }
    }
}
