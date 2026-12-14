// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Windows.Controls;
using MahApps.Metro.Controls;

namespace MahApps.Metro.Gallery.Pages
{
    /// <summary>
    /// Interaction logic for DatePickerPage.xaml
    /// </summary>
    public partial class DatePickerPage : UserControl
    {
        public DatePickerPage()
        {
            this.InitializeComponent();

            // a date to clear, set from here rather than from the markup because a date written into a
            // page goes stale the day after it is written
            this.Pick.SelectedDate = DateTime.Today;

            this.PickExample.Watch(this.Pick,
                                   DatePicker.SelectedDateProperty,
                                   DatePicker.SelectedDateFormatProperty,
                                   DatePicker.FirstDayOfWeekProperty,
                                   DatePicker.IsTodayHighlightedProperty,
                                   DatePicker.DisplayDateStartProperty,
                                   DatePicker.DisplayDateEndProperty,
                                   DatePicker.IsDropDownOpenProperty,
                                   IsEnabledProperty);
            this.PickExample.Watch("Attached",
                                   this.Pick,
                                   TextBoxHelper.WatermarkProperty,
                                   TextBoxHelper.ClearTextButtonProperty,
                                   TextBoxHelper.UseFloatingWatermarkProperty,
                                   ControlsHelper.CornerRadiusProperty);
            this.PickExample.Watch("Layout", this.Pick, WidthProperty);
        }
    }
}
