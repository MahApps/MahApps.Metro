// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MahApps.Metro.Controls;
using MahApps.Metro.Tests.TestHelpers;
using NUnit.Framework;

namespace MahApps.Metro.Tests.Tests
{
    /// <summary>
    /// Merging another set of styles above a control, or taking it away again, gives the control
    /// a new template. What the old template leaves behind is out of every tree, and none of its
    /// bindings should fail there.
    /// </summary>
    [TestFixture]
    public class StyleSetSwitchTests : WindowTestFixture<TestWindow>
    {
        [TestCase("Win10")]
        [TestCase("WinUI")]
        [Description("A date time picker that is handed a set leaves no binding without its source.")]
        public void ASetLeavesNoBindingWithoutItsSource(string set)
        {
            var picker = new DateTimePicker { Width = 280, SelectedDateTime = new DateTime(2026, 12, 12, 18, 42, 0) };
            var host = new Border { Child = picker };
            this.window!.Content = host;
            this.window.Settle();

            // the drop down once open, so the calendar has its buttons when the set comes
            picker.IsDropDownOpen = true;
            this.window.Settle();
            picker.IsDropDownOpen = false;
            this.window.Settle();

            var errors = CollectBindingErrors(() =>
            {
                var dictionary = new ResourceDictionary { Source = new Uri($"pack://application:,,,/MahApps.Metro;component/Styles/{set}/Controls.xaml") };
                host.Resources.MergedDictionaries.Add(dictionary);
                this.window.Settle();
                picker.IsDropDownOpen = true;
                this.window.Settle();
                picker.IsDropDownOpen = false;
                this.window.Settle();

                // and back again
                host.Resources.MergedDictionaries.Remove(dictionary);
                this.window.Settle();
            });

            Assert.That(errors.Distinct(), Is.Empty);
        }

        [TestCase("DatePicker", "Win10")]
        [TestCase("DatePicker", "WinUI")]
        [TestCase("SearchBox", "Win10")]
        [TestCase("SearchBox", "WinUI")]
        [Description("A box with a drawn button that is handed a set and taken out of it again draws nothing from an empty value.")]
        public void ASetSwitchDrawsNoButtonFromNothing(string what, string set)
        {
            Control box = what == "DatePicker"
                ? new DatePicker { Width = 280 }
                : new TextBox { Width = 280, Style = (Style)Application.Current.FindResource("MahApps.Styles.TextBox.Search") };
            var host = new Border { Child = box };
            this.window!.Content = host;
            this.window.Settle();

            var errors = CollectBindingErrors(() =>
            {
                var dictionary = new ResourceDictionary { Source = new Uri($"pack://application:,,,/MahApps.Metro;component/Styles/{set}/Controls.xaml") };
                host.Resources.MergedDictionaries.Add(dictionary);
                this.window.Settle();
                host.Resources.MergedDictionaries.Remove(dictionary);
                this.window.Settle();
            });

            Assert.That(errors.Distinct(), Is.Empty);
        }

        [TestCase("Win10", false)]
        [TestCase("WinUI", false)]
        [TestCase("Win10", true)]
        [TestCase("WinUI", true)]
        [Description("A box that keeps several picks and is handed a set keeps them, and its new drop down lists every item and marks what was picked, whether the items were added or came from a source. The list of the old template empties as it goes and took the picks with it.")]
        public void AMultiSelectionBoxKeepsItsListThroughASwitch(string set, bool fromASource)
        {
            var names = new[] { "Ada Lovelace", "Grace Hopper", "Alan Turing" };
            var box = new MultiSelectionComboBox { Width = 280 };
            if (fromASource)
            {
                box.ItemsSource = names;
            }
            else
            {
                foreach (var name in names)
                {
                    box.Items.Add(name);
                }
            }

            var host = new Border { Child = box };
            this.window!.Content = host;
            this.window.Settle();
            box.SelectedItems!.Add(names[1]);
            this.window.Settle();

            host.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri($"pack://application:,,,/MahApps.Metro;component/Styles/{set}/Controls.xaml") });
            this.window.Settle();
            box.IsDropDownOpen = true;
            this.window.Settle();

            var list = box.Template.FindName("PART_PopupListBox", box) as ListBox;
            Assert.That(list, Is.Not.Null, "the new template should have a list in its drop down");
            Assert.That(list!.Items.Cast<object>(), Is.EqualTo(names), "the list should hold every item");
            Assert.That(list.SelectedItems.Cast<object>(), Is.EqualTo(new[] { names[1] }), "the list should mark the pick");
            Assert.That(box.SelectedItems.Cast<object>(), Is.EqualTo(new[] { names[1] }), "the box should keep the pick");

            box.IsDropDownOpen = false;
            this.window.Settle();
        }

        [TestCase("Win10")]
        [TestCase("WinUI")]
        [Description("An expander that has opened and closed once and is then handed a set runs its storyboards on the content of its new template, not on the one the old template left behind.")]
        public void AnExpanderAnimatesTheContentOfItsNewTemplate(string set)
        {
            var expander = new Expander { Width = 320, Header = "What is in here", IsExpanded = true, Content = new TextBlock { Text = "42" } };
            var host = new Border { Child = expander };
            this.window!.Content = host;
            this.window.Settle();
            expander.IsExpanded = false;
            this.window.Settle();
            expander.IsExpanded = true;
            this.window.Settle();

            var failures = new List<string>();
            var listener = new MessageListener(failures);
            Trace.Listeners.Add(listener);
            try
            {
                host.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri($"pack://application:,,,/MahApps.Metro;component/Styles/{set}/Controls.xaml") });
                this.window.Settle();
                expander.IsExpanded = false;
                this.window.Settle();
                expander.IsExpanded = true;
                this.window.Settle();
            }
            finally
            {
                Trace.Listeners.Remove(listener);
            }

            Assert.That(failures.Where(message => message.Contains("could not be applied")), Is.Empty);
        }

        private sealed class MessageListener : TraceListener
        {
            private readonly List<string> messages;

            public MessageListener(List<string> messages)
            {
                this.messages = messages;
            }

            public override void Write(string? message)
            {
                this.messages.Add(message ?? string.Empty);
            }

            public override void WriteLine(string? message)
            {
                this.messages.Add(message ?? string.Empty);
            }
        }

        [TestCase("Win10")]
        [TestCase("WinUI")]
        [Description("A flip view with its index that is handed a set and taken out of it again leaves no binding failing on the way. The index cells of the old template may still warn that their flip view is gone, the way every binding with a fallback value does.")]
        public void AFlipViewLeavesNoBindingFailing(string set)
        {
            var flip = new FlipView { Width = 420, Height = 220, ShowIndex = true };
            for (var i = 0; i < 12; i++)
            {
                flip.Items.Add(new Grid());
            }

            var host = new Border { Child = flip };
            this.window!.Content = host;
            this.window.Settle();
            flip.SelectedIndex = 7;
            this.window.Settle();

            var errors = CollectBindingErrors(() =>
            {
                var dictionary = new ResourceDictionary { Source = new Uri($"pack://application:,,,/MahApps.Metro;component/Styles/{set}/Controls.xaml") };
                host.Resources.MergedDictionaries.Add(dictionary);
                this.window.Settle();
                flip.SelectedIndex = 2;
                this.window.Settle();
                host.Resources.MergedDictionaries.Remove(dictionary);
                this.window.Settle();
            });

            Assert.That(errors.Where(error => error.StartsWith("Error", StringComparison.Ordinal)).Distinct(), Is.Empty);
        }

        [TestCase("NumericUpDown", "WinUI")]
        [TestCase("ToggleSwitch", "WinUI")]
        [TestCase("Flyout", "WinUI")]
        [TestCase("NumericUpDown", "Win10")]
        [TestCase("ToggleSwitch", "Win10")]
        [TestCase("Flyout", "Win10")]
        [TestCase("HamburgerMenu", "WinUI")]
        [TestCase("MultiSelectionComboBox", "Win10")]
        [TestCase("MultiSelectionComboBox", "WinUI")]
        [Description("A control handed a set and taken out of it again leaves no binding failing in what its old template leaves behind: buttons that draw a path draw nothing from the empty value, and the pane of a menu, which reaches its menu through its templated parents, finds nothing quietly.")]
        public void AControlLeavesNoBindingFailing(string what, string set)
        {
            FrameworkElement element = what switch
            {
                "NumericUpDown" => new NumericUpDown { Value = 42 },
                "ToggleSwitch" => new ToggleSwitch { Header = "Something to turn" },
                "MultiSelectionComboBox" => new MultiSelectionComboBox { Width = 280, ItemsSource = new[] { "Ada Lovelace", "Grace Hopper" }, ItemContainerStyle = (Style)Application.Current.FindResource("MahApps.Styles.MultiSelectionComboBoxItem.CheckBox"), SelectedItemContainerStyle = (Style)Application.Current.FindResource("MahApps.Styles.MultiSelectionComboBoxSelectedItem.Removable") },
                "HamburgerMenu" => new HamburgerMenu
                                   {
                                       Width = 480,
                                       Height = 320,
                                       IsPaneOpen = true,
                                       ItemsSource = new HamburgerMenuItemCollection { new HamburgerMenuGlyphItem { Label = "Home", Glyph = "H" }, new HamburgerMenuSeparatorItem(), new HamburgerMenuGlyphItem { Label = "Mail", Glyph = "M" } },
                                       OptionsItemsSource = new HamburgerMenuItemCollection { new HamburgerMenuGlyphItem { Label = "Settings", Glyph = "S" } },
                                       SelectedIndex = 0
                                   },
                _ => new Flyout { Header = "Settings", Width = 280, IsOpen = true, Content = new TextBlock { Text = "42" } },
            };
            var host = new Border { Child = element };
            this.window!.Content = host;
            this.window.Settle();

            var errors = CollectBindingErrors(() =>
            {
                var dictionary = new ResourceDictionary { Source = new Uri($"pack://application:,,,/MahApps.Metro;component/Styles/{set}/Controls.xaml") };
                host.Resources.MergedDictionaries.Add(dictionary);
                this.window.Settle();
                host.Resources.MergedDictionaries.Remove(dictionary);
                this.window.Settle();
            });

            Assert.That(errors.Distinct(), Is.Empty);
        }

        [Test]
        [Description("A hamburger menu list that stands on its own, here in the template of an item the way the navigation of the gallery has one, is in no menu, and none of its bindings goes looking for one.")]
        public void AMenuListOnItsOwnLooksForNoMenu()
        {
            var factory = new FrameworkElementFactory(typeof(HamburgerMenuListBox));
            factory.SetValue(ItemsControl.ItemsSourceProperty, new[] { "Home", "Mail" });
            var host = new ContentControl { Content = "42", ContentTemplate = new DataTemplate { VisualTree = factory } };

            var errors = CollectBindingErrors(() =>
            {
                this.window!.Content = host;
                this.window.Settle();
            });

            Assert.That(errors.Distinct(), Is.Empty);
        }

        [TestCase("")]
        [TestCase("Win10")]
        [TestCase("WinUI")]
        [Description("The days and months of the calendar in a set are written in the font of that calendar.")]
        public void TheCalendarButtonsTakeTheFontOfTheCalendar(string set)
        {
            var calendar = new Calendar { FontFamily = new System.Windows.Media.FontFamily("Consolas"), FontSize = 17 };
            var host = new Border { Child = calendar };
            if (set.Length > 0)
            {
                host.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri($"pack://application:,,,/MahApps.Metro;component/Styles/{set}/Controls.xaml") });
            }

            this.window!.Content = host;
            this.window.Settle();

            var day = calendar.FindChildren<System.Windows.Controls.Primitives.CalendarDayButton>(true).First();
            Assert.That(day.FontFamily.Source, Is.EqualTo("Consolas"));
            Assert.That(day.FontSize, Is.EqualTo(17));

            calendar.DisplayMode = CalendarMode.Year;
            this.window.Settle();

            var month = calendar.FindChildren<System.Windows.Controls.Primitives.CalendarButton>(true).First();
            Assert.That(month.FontFamily.Source, Is.EqualTo("Consolas"));
            Assert.That(month.FontSize, Is.EqualTo(17));
        }

        private static List<string> CollectBindingErrors(Action action)
        {
            var listener = new BindingErrors();
            PresentationTraceSources.Refresh();
            PresentationTraceSources.DataBindingSource.Listeners.Add(listener);
            PresentationTraceSources.DataBindingSource.Switch.Level = SourceLevels.Warning;
            try
            {
                action();
            }
            finally
            {
                PresentationTraceSources.DataBindingSource.Listeners.Remove(listener);
            }

            return listener.Errors;
        }

        /// <summary>
        /// Keeps the bindings that found no source, each as the ancestor it looked for and the
        /// property it was meant to fill.
        /// </summary>
        private sealed class BindingErrors : TraceListener
        {
            private string pending = string.Empty;

            public List<string> Errors { get; } = new();

            private TraceEventType type;

            public override void TraceEvent(TraceEventCache? eventCache, string source, TraceEventType eventType, int id, string? format, params object?[]? args)
            {
                this.type = eventType;
                base.TraceEvent(eventCache, source, eventType, id, format, args);
            }

            public override void Write(string? message) => this.pending += message;

            public override void WriteLine(string? message)
            {
                var line = this.pending + message;
                this.pending = string.Empty;

                if (line.Contains("Cannot convert") || line.Contains("path error"))
                {
                    this.Errors.Add(this.type + " " + line.Substring(0, Math.Min(line.Length, 140)));
                    return;
                }

                var ancestor = line.IndexOf("AncestorType", StringComparison.Ordinal);
                var target = line.IndexOf("target element is", StringComparison.Ordinal);
                if (line.Contains("Cannot find source") && ancestor >= 0 && target >= 0)
                {
                    var expression = line.IndexOf("BindingExpression", ancestor, StringComparison.Ordinal);
                    this.Errors.Add(this.type + " " + line.Substring(ancestor, expression - ancestor) + line.Substring(target));
                }
            }
        }
    }
}
