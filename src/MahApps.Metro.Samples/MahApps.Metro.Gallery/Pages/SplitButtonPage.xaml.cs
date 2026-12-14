// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using MahApps.Metro.Controls;

namespace MahApps.Metro.Gallery.Pages
{
    /// <summary>
    /// Interaction logic for SplitButtonPage.xaml
    /// </summary>
    public partial class SplitButtonPage : UserControl
    {
        public SplitButtonPage()
        {
            this.InitializeComponent();

            this.SplitExample.Watch(this.Split,
                                    Selector.SelectedIndexProperty,
                                    SplitButton.OrientationProperty,
                                    ComboBox.IsDropDownOpenProperty,
                                    IsEnabledProperty);
            this.SplitExample.Watch("Arrow",
                                    this.Split,
                                    SplitButton.ArrowBrushProperty,
                                    SplitButton.ArrowMouseOverBrushProperty,
                                    SplitButton.ArrowPressedBrushProperty);
            this.SplitExample.Watch("Attached", this.Split, ControlsHelper.CornerRadiusProperty);
            this.SplitExample.Watch("Layout", this.Split, WidthProperty);
            this.SplitExample.Watch("Bound", this.SplitBound, Selector.SelectedIndexProperty, IsEnabledProperty);
        }
    }
}
