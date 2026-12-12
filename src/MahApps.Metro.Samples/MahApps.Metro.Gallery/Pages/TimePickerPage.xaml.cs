// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Windows.Controls;
using MahApps.Metro.Controls;

namespace MahApps.Metro.Gallery.Pages
{
    /// <summary>
    /// Interaction logic for TimePickerPage.xaml
    /// </summary>
    public partial class TimePickerPage : UserControl
    {
        public TimePickerPage()
        {
            this.InitializeComponent();

            this.TimeExample.Watch(this.Time,
                                   TimePickerBase.SelectedDateTimeProperty,
                                   TimePickerBase.IsReadOnlyProperty,
                                   TimePickerBase.CultureProperty,
                                   IsEnabledProperty);
            this.TimeExample.Watch("Formats",
                                   this.Time,
                                   TimePickerBase.SelectedTimeFormatProperty,
                                   TimePickerBase.HoursItemStringFormatProperty,
                                   TimePickerBase.MinutesItemStringFormatProperty,
                                   TimePickerBase.SecondsItemStringFormatProperty);
            this.TimeExample.Watch("Time",
                                   this.Time,
                                   TimePickerBase.PickerVisibilityProperty,
                                   TimePickerBase.IsClockVisibleProperty,
                                   TimePickerBase.HandVisibilityProperty,
                                   TimePickerBase.ClockSizeProperty,
                                   TimePickerBase.IsNowButtonVisibleProperty,
                                   TimePickerBase.NowButtonContentProperty);
            this.TimeExample.Watch("Attached",
                                   this.Time,
                                   TextBoxHelper.WatermarkProperty,
                                   TextBoxHelper.UseFloatingWatermarkProperty,
                                   TextBoxHelper.ClearTextButtonProperty,
                                   ControlsHelper.CornerRadiusProperty);
            this.TimeExample.Watch("Layout", this.Time, WidthProperty);
        }
    }
}
