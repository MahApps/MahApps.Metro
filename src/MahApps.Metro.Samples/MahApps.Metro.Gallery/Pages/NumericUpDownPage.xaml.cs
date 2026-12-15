// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Windows.Controls;
using MahApps.Metro.Controls;

namespace MahApps.Metro.Gallery.Pages
{
    /// <summary>
    /// Interaction logic for NumericUpDownPage.xaml
    /// </summary>
    public partial class NumericUpDownPage : UserControl
    {
        public NumericUpDownPage()
        {
            this.InitializeComponent();

            this.NumberExample.Watch(this.Number,
                                     NumericUpDown.ValueProperty,
                                     NumericUpDown.MinimumProperty,
                                     NumericUpDown.MaximumProperty,
                                     NumericUpDown.IntervalProperty,
                                     NumericUpDown.StringFormatProperty,
                                     NumericUpDown.SnapToMultipleOfIntervalProperty,
                                     NumericUpDown.NumericInputModeProperty,
                                     NumericUpDown.DecimalPointCorrectionProperty,
                                     IsEnabledProperty);
            this.NumberExample.Watch("Buttons",
                                     this.Number,
                                     NumericUpDown.HideUpDownButtonsProperty,
                                     NumericUpDown.ButtonsAlignmentProperty,
                                     NumericUpDown.SwitchUpDownButtonsProperty,
                                     NumericUpDown.UpDownButtonsWidthProperty,
                                     NumericUpDown.UpDownButtonsFocusableProperty);
            this.NumberExample.Watch("Input",
                                     this.Number,
                                     NumericUpDown.InterceptArrowKeysProperty,
                                     NumericUpDown.InterceptMouseWheelProperty,
                                     NumericUpDown.TrackMouseWheelWhenMouseOverProperty,
                                     NumericUpDown.InterceptManualEnterProperty,
                                     NumericUpDown.DelayProperty,
                                     NumericUpDown.SpeedupProperty);
            this.NumberExample.Watch("Attached", this.Number, TextBoxHelper.WatermarkProperty, TextBoxHelper.ClearTextButtonProperty);
            this.NumberExample.Watch("Layout", this.Number, WidthProperty);

            this.TimeSpanExample.Watch(this.Duration,
                                       TimeSpanUpDown.ValueProperty,
                                       TimeSpanUpDown.IntervalProperty,
                                       TimeSpanUpDown.MinimumProperty,
                                       TimeSpanUpDown.MaximumProperty,
                                       TimeSpanUpDown.HideUpDownButtonsProperty,
                                       IsEnabledProperty);
            this.TimeSpanExample.Watch("Attached", this.Duration, TextBoxHelper.ClearTextButtonProperty);
        }
    }
}
