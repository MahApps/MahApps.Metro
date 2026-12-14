// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Windows;
using NUnit.Framework;

namespace MahApps.Metro.Tests.Tests
{
    /// <summary>
    /// A style that is picked by its key rather than by type has to come in the look of the set
    /// it is asked for in, or a box of the WinUI set with tick boxes in its list shows the Metro
    /// rows. A set hands its own over under the plain key, the way it does with the line between
    /// two groups of a menu.
    /// </summary>
    [TestFixture]
    public class StyleSetKeyTests
    {
        [Test]
        [TestCase("Win10", "MahApps.Styles.MultiSelectionComboBox.Horizontal", "MahApps.Styles.MultiSelectionComboBox.Win10")]
        [TestCase("WinUI", "MahApps.Styles.MultiSelectionComboBox.Horizontal", "MahApps.Styles.MultiSelectionComboBox.WinUI")]
        [TestCase("Win10", "MahApps.Styles.MultiSelectionComboBoxItem.CheckBox", "MahApps.Styles.MultiSelectionComboBoxItem.CheckBox.Win10")]
        [TestCase("WinUI", "MahApps.Styles.MultiSelectionComboBoxItem.CheckBox", "MahApps.Styles.MultiSelectionComboBoxItem.CheckBox.WinUI")]
        [TestCase("Win10", "MahApps.Styles.MultiSelectionComboBoxSelectedItem.Removable", "MahApps.Styles.MultiSelectionComboBoxSelectedItem.Removable.Win10")]
        [TestCase("WinUI", "MahApps.Styles.MultiSelectionComboBoxSelectedItem.Removable", "MahApps.Styles.MultiSelectionComboBoxSelectedItem.Removable.WinUI")]
        [TestCase("Win10", "MahApps.Styles.Button.Accent", "MahApps.Styles.Button.Accent.Win10")]
        [TestCase("WinUI", "MahApps.Styles.Button.Accent", "MahApps.Styles.Button.Accent.WinUI")]
        [TestCase("", "MahApps.Styles.Button.Accent", "MahApps.Styles.Button.Square.Accent")]
        [TestCase("Win10", "MahApps.Styles.ComboBox.Virtualized", "MahApps.Styles.ComboBox.Win10")]
        [TestCase("WinUI", "MahApps.Styles.ComboBox.Virtualized", "MahApps.Styles.ComboBox.WinUI")]
        [TestCase("Win10", "MahApps.Styles.ListBox.Virtualized", "MahApps.Styles.ListBox.Win10")]
        [TestCase("WinUI", "MahApps.Styles.ListBox.Virtualized", "MahApps.Styles.ListBox.WinUI")]
        [TestCase("Win10", "MahApps.Styles.ListView.Virtualized", "MahApps.Styles.ListView.Win10")]
        [TestCase("WinUI", "MahApps.Styles.ListView.Virtualized", "MahApps.Styles.ListView.WinUI")]
        [TestCase("Win10", "MahApps.Styles.PasswordBox.Revealed", "MahApps.Styles.PasswordBox.Win10")]
        [TestCase("WinUI", "MahApps.Styles.PasswordBox.Revealed", "MahApps.Styles.PasswordBox.WinUI")]
        [TestCase("Win10", "MahApps.Styles.TabControl.Animated", "MahApps.Styles.TabControl.Animated.Win10")]
        [TestCase("WinUI", "MahApps.Styles.TabControl.Animated", "MahApps.Styles.TabControl.Animated.WinUI")]
        [TestCase("Win10", "MahApps.Styles.TabControl.AnimatedSingleRow", "MahApps.Styles.TabControl.AnimatedSingleRow.Win10")]
        [TestCase("WinUI", "MahApps.Styles.TabControl.AnimatedSingleRow", "MahApps.Styles.TabControl.AnimatedSingleRow.WinUI")]
        [TestCase("Win10", "MahApps.Styles.TextBox.Search", "MahApps.Styles.TextBox.Search.Win10")]
        [TestCase("WinUI", "MahApps.Styles.TextBox.Search", "MahApps.Styles.TextBox.Search.WinUI")]
        [TestCase("Win10", "MahApps.Styles.TreeView.Virtualized", "MahApps.Styles.TreeView.Win10")]
        [TestCase("WinUI", "MahApps.Styles.TreeView.Virtualized", "MahApps.Styles.TreeView.WinUI")]
        [Description("Asked for by its plain key inside a set, a style comes in the look of that set.")]
        public void APlainKeyGivesTheStyleOfTheSet(string set, string key, string ofTheSet)
        {
            // the default set is the one at the root of the styles
            var path = set.Length == 0 ? "Styles/Controls.xaml" : $"Styles/{set}/Controls.xaml";
            var dictionary = new ResourceDictionary { Source = new Uri($"pack://application:,,,/MahApps.Metro;component/{path}") };

            var style = dictionary[key] as Style;
            var expected = dictionary[ofTheSet] as Style;

            Assume.That(expected, Is.Not.Null, $"the set should know {ofTheSet}");
            Assert.That(Chain(style), Does.Contain(expected), $"{key} should stand on {ofTheSet} in the {set} set");
        }

        private static System.Collections.Generic.List<Style> Chain(Style? style)
        {
            var chain = new System.Collections.Generic.List<Style>();
            for (var current = style; current is not null; current = current.BasedOn)
            {
                chain.Add(current);
            }

            return chain;
        }
    }
}
