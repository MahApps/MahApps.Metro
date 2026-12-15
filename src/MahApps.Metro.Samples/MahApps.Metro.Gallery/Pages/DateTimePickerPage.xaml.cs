// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Windows.Controls;
using MahApps.Metro.Controls;

namespace MahApps.Metro.Gallery.Pages
{
    /// <summary>
    /// Interaction logic for DateTimePickerPage.xaml
    /// </summary>
    public partial class DateTimePickerPage : UserControl
    {
        public DateTimePickerPage()
        {
            this.InitializeComponent();

            this.PickerExample.Watch(this.Picker,
                                     TimePickerBase.SelectedDateTimeProperty,
                                     TimePickerBase.IsReadOnlyProperty,
                                     TimePickerBase.CultureProperty,
                                     IsEnabledProperty);
            this.PickerExample.Watch("Formats",
                                     this.Picker,
                                     DateTimePicker.SelectedDateFormatProperty,
                                     TimePickerBase.SelectedTimeFormatProperty,
                                     TimePickerBase.SelectedDateTimeFormatProperty,
                                     TimePickerBase.HoursItemStringFormatProperty,
                                     TimePickerBase.MinutesItemStringFormatProperty,
                                     TimePickerBase.SecondsItemStringFormatProperty);
            this.PickerExample.Watch("Calendar",
                                     this.Picker,
                                     DateTimePicker.OrientationProperty,
                                     DateTimePicker.DisplayDateProperty,
                                     DateTimePicker.DisplayDateStartProperty,
                                     DateTimePicker.DisplayDateEndProperty,
                                     DateTimePicker.FirstDayOfWeekProperty,
                                     DateTimePicker.IsTodayHighlightedProperty);
            this.PickerExample.Watch("Time",
                                     this.Picker,
                                     TimePickerBase.PickerVisibilityProperty,
                                     TimePickerBase.IsClockVisibleProperty,
                                     TimePickerBase.HandVisibilityProperty,
                                     TimePickerBase.ClockSizeProperty,
                                     TimePickerBase.IsNowButtonVisibleProperty,
                                     TimePickerBase.NowButtonContentProperty);
            this.PickerExample.Watch("Attached",
                                     this.Picker,
                                     TextBoxHelper.WatermarkProperty,
                                     TextBoxHelper.UseFloatingWatermarkProperty,
                                     TextBoxHelper.ClearTextButtonProperty,
                                     ControlsHelper.CornerRadiusProperty);
            this.PickerExample.Watch("Layout", this.Picker, WidthProperty);
        }
    }
}
