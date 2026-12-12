// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MahApps.Metro.Controls;
using MahApps.Metro.Tests.TestHelpers;
using NUnit.Framework;

namespace MahApps.Metro.Tests.Tests
{
    /// <summary>
    /// The icon on the drop down button of a picker took the width of that button for its size, which
    /// is 22 in the default look but 34 in the two Windows sets, so there the calendar and the clock
    /// filled the whole button. Windows draws that glyph at 12, whatever the button is.
    /// </summary>
    [TestFixture]
    public class PickerDropDownIconTests : WindowTestFixture<TestWindow>
    {
        [TestCase("DatePicker", "Win10")]
        [TestCase("DatePicker", "WinUI")]
        [TestCase("TimePicker", "Win10")]
        [TestCase("TimePicker", "WinUI")]
        [TestCase("DateTimePicker", "Win10")]
        [TestCase("DateTimePicker", "WinUI")]
        [Description("The drop down button of a Windows picker carries its glyph at 12, the size Windows gives it.")]
        public void TheWindowsPickersDrawTheirGlyphAtTwelve(string what, string set)
        {
            Control picker = what switch
            {
                "DatePicker" => new DatePicker { Width = 280 },
                "TimePicker" => new TimePicker { Width = 280 },
                _ => new DateTimePicker { Width = 280 }
            };

            var host = new Border { Child = picker };
            host.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri($"pack://application:,,,/MahApps.Metro;component/Styles/{set}/Controls.xaml") });
            this.window!.Content = host;
            this.window.Settle();

            var button = picker.FindChild<Button>("PART_Button");
            Assert.That(button, Is.Not.Null, "the picker should have its drop down button");

            var icon = button!.FindChildren<PathIcon>(true).FirstOrDefault();
            Assert.That(icon, Is.Not.Null, "the button should carry an icon");

            var glyph = icon!.ActualHeight - icon.Padding.Top - icon.Padding.Bottom;
            Assert.That(glyph, Is.EqualTo(12d).Within(0.5));
        }
    }
}
