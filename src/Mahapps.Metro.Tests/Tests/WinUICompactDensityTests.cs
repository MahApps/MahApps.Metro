// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MahApps.Metro.Controls;
using MahApps.Metro.Tests.TestHelpers;
using NUnit.Framework;

namespace MahApps.Metro.Tests.Tests
{
    /// <summary>
    /// The compact dictionary of the WinUI set turns the dense controls lower wherever it is merged,
    /// and nowhere else. Every case puts one control into a panel that carries it and one into a
    /// panel beside it that does not, so the normal value is checked along with the compact one.
    /// </summary>
    [TestFixture]
    public class WinUICompactDensityTests : WindowTestFixture<TestWindow>
    {
        private const string CompactSource = "pack://application:,,,/MahApps.Metro;component/Styles/WinUI/Compact.xaml";

        [TestCase(typeof(TextBox), "MahApps.Styles.TextBox.WinUI")]
        [TestCase(typeof(PasswordBox), "MahApps.Styles.PasswordBox.WinUI")]
        [TestCase(typeof(RichTextBox), "MahApps.Styles.RichTextBox.WinUI")]
        [TestCase(typeof(NumericUpDown), "MahApps.Styles.NumericUpDown.WinUI")]
        [TestCase(typeof(HotKeyBox), "MahApps.Styles.HotKeyBox.WinUI")]
        [Description("A text control turns compact inside the panel that carries the dictionary, and stays as it was beside it.")]
        public void TextControlsTurnCompactInsideTheCompactPanelOnly(Type type, string key)
        {
            var (normal, compact) = this.ShowBoth(type, key);

            Assert.Multiple(() =>
                {
                    Assert.That(normal.MinHeight, Is.EqualTo(32), "normal height");
                    Assert.That(PaddingOf(normal), Is.EqualTo(new Thickness(10, 6, 6, 5)), "normal padding");
                    Assert.That(compact.MinHeight, Is.EqualTo(24), "compact height");
                    Assert.That(PaddingOf(compact).Top, Is.EqualTo(2), "compact padding above the text");
                    Assert.That(PaddingOf(compact).Right, Is.EqualTo(6), "compact padding right of the text");
                    Assert.That(PaddingOf(compact).Bottom, Is.EqualTo(0), "compact padding below the text");
                });
        }

        [TestCase(typeof(TextBox), "MahApps.Styles.TextBox.Win10")]
        [TestCase(typeof(NumericUpDown), "MahApps.Styles.NumericUpDown.Win10")]
        [Description("The Windows 10 set has no compact density, so the dictionary leaves it alone.")]
        public void TheWin10SetIgnoresCompact(Type type, string key)
        {
            var (normal, compact) = this.ShowBoth(type, key);

            Assert.Multiple(() =>
                {
                    Assert.That(normal.MinHeight, Is.EqualTo(32), "normal height");
                    Assert.That(compact.MinHeight, Is.EqualTo(32), "height inside the compact panel");
                });
        }

        [TestCase(typeof(ComboBox), "MahApps.Styles.ComboBox.WinUI", "10,6,6,5", "10,2,6,1")]
        [TestCase(typeof(AutoSuggestBox), "MahApps.Styles.AutoSuggestBox.WinUI", "10,6,6,5", "10,0,6,0")]
        [TestCase(typeof(MultiSelectionComboBox), "MahApps.Styles.MultiSelectionComboBox.WinUI", "10,4,6,3", "10,0,6,0")]
        [Description("The combo boxes go from 32 to 24, taking four off above and below the text the way Microsoft's does, and the suggestion box, which is always typed into, leaves nothing there at all.")]
        public void CombosTurnCompact(Type type, string key, string normalPadding, string compactPadding)
        {
            var (normal, compact) = this.ShowBoth(type, key);

            Assert.Multiple(() =>
                {
                    Assert.That(normal.MinHeight, Is.EqualTo(32), "normal height");
                    Assert.That(PaddingOf(normal), Is.EqualTo(Parse(normalPadding)), "normal padding");
                    Assert.That(compact.MinHeight, Is.EqualTo(24), "compact height");
                    Assert.That(PaddingOf(compact), Is.EqualTo(Parse(compactPadding)), "compact padding");
                });
        }

        [Test]
        [Description("A combo box that can be typed into comes out no higher than one that cannot.")]
        public void AnEditableCompactComboBoxIsNoHigherThan24()
        {
            var (_, compact) = this.ShowBoth(typeof(ComboBox), "MahApps.Styles.ComboBox.WinUI");
            var box = (ComboBox)compact;
            box.Items.Add("Warp nine");
            box.SelectedIndex = 0;
            box.IsEditable = true;
            this.window!.Settle();

            Assert.That(box.ActualHeight, Is.LessThanOrEqualTo(24));
        }

        [Test]
        [Description("The text of a compact combo box that can be typed into stands with no room above or below it, as ComboBoxEditableTextPadding has it, so that a line of text twenty units high at 96 dpi still fits in 24; the normal one keeps its padding.")]
        public void TheTextOfAnEditableCompactComboBoxTakesNoRoomAboveOrBelow()
        {
            var (normal, compact) = this.ShowBoth(typeof(ComboBox), "MahApps.Styles.ComboBox.WinUI");
            foreach (var box in new[] { (ComboBox)normal, (ComboBox)compact })
            {
                box.Items.Add("Warp nine");
                box.SelectedIndex = 0;
                box.IsEditable = true;
            }

            this.window!.Settle();

            var normalText = ((ComboBox)normal).FindChild<TextBox>("PART_EditableTextBox");
            var compactText = ((ComboBox)compact).FindChild<TextBox>("PART_EditableTextBox");

            Assert.Multiple(() =>
                {
                    Assert.That(normalText!.Padding, Is.EqualTo(new Thickness(10, 6, 6, 5)), "normal padding");
                    Assert.That(compactText!.Padding, Is.EqualTo(new Thickness(10, 0, 6, 0)), "compact padding");
                });
        }

        [TestCase(typeof(ListViewItem), "MahApps.Styles.ListViewItem.WinUI")]
        [TestCase(typeof(ListBoxItem), "MahApps.Styles.ListBoxItem.HamburgerMenuItem.WinUI")]
        [Description("A row of a list and an item of the hamburger menu go from 40 to 32, as Microsoft's list items and navigation items do.")]
        public void ListItemsTurnCompact(Type type, string key)
        {
            var (normal, compact) = this.ShowBoth(type, key);

            Assert.Multiple(() =>
                {
                    Assert.That(normal.MinHeight, Is.EqualTo(40), "normal height");
                    Assert.That(compact.MinHeight, Is.EqualTo(32), "compact height");
                });
        }

        [Test]
        [Description("The rows of the grid go from 40 to 32 like the rows of a list.")]
        public void DataGridRowsTurnCompact()
        {
            var (normal, compact) = this.ShowBoth(typeof(DataGrid), "MahApps.Styles.DataGrid.WinUI");

            Assert.Multiple(() =>
                {
                    Assert.That(((DataGrid)normal).MinRowHeight, Is.EqualTo(40), "normal row height");
                    Assert.That(((DataGrid)compact).MinRowHeight, Is.EqualTo(32), "compact row height");
                });
        }

        [Test]
        [Description("A cell being edited in a compact grid puts its text as far from the left edge of the cell as a cell of a normal grid does, so going compact does not make the value jump sideways.")]
        public void ACompactCellEditorStartsTheTextWhereANormalOneDoes()
        {
            var (normal, compact) = this.ShowBoth(typeof(DataGrid), "MahApps.Styles.DataGrid.WinUI");

            Assert.That(TextStartWhileEditing((DataGrid)compact), Is.EqualTo(TextStartWhileEditing((DataGrid)normal)).Within(0.01));
        }

        /// <summary>
        /// How far from the left edge of the cell the text of its editor begins.
        /// </summary>
        private double TextStartWhileEditing(DataGrid grid)
        {
            grid.ItemsSource = new List<Planet> { new() { Name = "Vulcan" } };
            this.window!.Settle();

            var item = grid.Items[0];
            var column = grid.Columns.Single();
            grid.CurrentCell = new DataGridCellInfo(item, column);
            grid.BeginEdit();
            this.window.UpdateLayout();

            try
            {
                var editor = column.GetCellContent(item) as TextBox;
                Assert.That(editor, Is.Not.Null, "the cell should be edited in a text box");

                var host = editor!.FindChild<ScrollViewer>("PART_ContentHost");
                var cell = editor.TryFindParent<DataGridCell>();
                Assert.That(host, Is.Not.Null, "the text box should have its content host");
                Assert.That(cell, Is.Not.Null, "and stand in a cell");

                return host!.TranslatePoint(new Point(host.Padding.Left, 0), cell!).X;
            }
            finally
            {
                grid.CancelEdit(DataGridEditingUnit.Row);
            }
        }

        [TestCase(typeof(DatePicker), "MahApps.Styles.DatePicker.WinUI")]
        [TestCase(typeof(TimePicker), "MahApps.Styles.TimePicker.WinUI")]
        [TestCase(typeof(DateTimePicker), "MahApps.Styles.DateTimePicker.WinUI")]
        [Description("The pickers go from 32 to 24, taking two off above and four below the text, as Microsoft's host padding does.")]
        public void PickersTurnCompact(Type type, string key)
        {
            var (normal, compact) = this.ShowBoth(type, key);

            Assert.Multiple(() =>
                {
                    Assert.That(normal.MinHeight, Is.EqualTo(32), "normal height");
                    Assert.That(PaddingOf(normal), Is.EqualTo(new Thickness(8, 4, 8, 4)), "normal padding");
                    Assert.That(compact.MinHeight, Is.EqualTo(24), "compact height");
                    Assert.That(PaddingOf(compact), Is.EqualTo(new Thickness(8, 2, 8, 0)), "compact padding");
                });
        }

        public class Planet
        {
            public string? Name { get; set; }
        }

        private static Thickness Parse(string thickness)
        {
            return (Thickness)new ThicknessConverter().ConvertFromInvariantString(thickness)!;
        }

        /// <summary>
        /// The padding of the control, whichever of the two places a control keeps it in.
        /// </summary>
        private static Thickness PaddingOf(FrameworkElement element)
        {
            return element is Control control ? control.Padding : throw new ArgumentException($"{element.GetType().Name} has no padding");
        }

        /// <summary>
        /// One control of the given type in the given style in a normal panel, and one in a panel
        /// that carries the compact dictionary, both in the window of the fixture.
        /// </summary>
        private (FrameworkElement Normal, FrameworkElement Compact) ShowBoth(Type type, string key)
        {
            Assert.That(this.window, Is.Not.Null);

            var style = (Style)Application.Current.FindResource(key);

            var normal = (FrameworkElement)Activator.CreateInstance(type)!;
            normal.Style = style;
            var compact = (FrameworkElement)Activator.CreateInstance(type)!;
            compact.Style = style;

            var normalPanel = new StackPanel();
            normalPanel.Children.Add(normal);

            var compactPanel = new StackPanel();
            compactPanel.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(CompactSource, UriKind.Absolute) });
            compactPanel.Children.Add(compact);

            var root = new StackPanel();
            root.Children.Add(normalPanel);
            root.Children.Add(compactPanel);

            this.window!.Content = root;
            this.window.Settle();

            return (normal, compact);
        }
    }
}
