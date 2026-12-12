// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Windows.Controls;
using MahApps.Metro.Controls;

namespace MahApps.Metro.Gallery.Pages
{
    /// <summary>
    /// Interaction logic for MetroHeaderPage.xaml
    /// </summary>
    public partial class MetroHeaderPage : UserControl
    {
        public MetroHeaderPage()
        {
            this.InitializeComponent();

            this.AboveExample.Watch(this.Above,
                                    MetroHeader.HeaderProperty,
                                    MetroHeader.OrientationProperty,
                                    IsEnabledProperty);
            this.AboveExample.Watch("Header",
                                    this.Above,
                                    HeaderedControlHelper.HeaderMarginProperty,
                                    HeaderedControlHelper.HeaderHorizontalContentAlignmentProperty,
                                    HeaderedControlHelper.HeaderVerticalContentAlignmentProperty,
                                    HeaderedControlHelper.HeaderBackgroundProperty,
                                    HeaderedControlHelper.HeaderForegroundProperty);
            this.AboveExample.Watch("Header font",
                                    this.Above,
                                    HeaderedControlHelper.HeaderFontFamilyProperty,
                                    HeaderedControlHelper.HeaderFontSizeProperty,
                                    HeaderedControlHelper.HeaderFontWeightProperty,
                                    HeaderedControlHelper.HeaderFontStretchProperty);
            this.AboveExample.Watch("Layout", this.Above, WidthProperty);
        }
    }
}
