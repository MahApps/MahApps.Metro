// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Windows;
using System.Windows.Controls;
using MahApps.Metro.Controls;
using MahApps.Metro.Tests.TestHelpers;
using NUnit.Framework;

namespace MahApps.Metro.Tests.Tests
{
    /// <summary>
    /// The search box of the two Windows sets. It is the text box of the set with the query button
    /// of the UWP AutoSuggestBox: the Find glyph of the symbol font, there all the time rather than
    /// only while something is written, with the search command of the library behind it.
    /// </summary>
    [TestFixture]
    public class TextBoxSearchSetTests : WindowTestFixture<TestWindow>
    {
        [TestCase("Win10")]
        [TestCase("WinUI")]
        [Description("An empty search box without the caret still shows its button, and the button is the Find glyph with the search command behind it.")]
        public void TheSearchBoxOfTheSetShowsItsQueryButton(string set)
        {
            var box = new TextBox { Width = 260 };
            var host = new Border { Child = box };
            host.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri($"pack://application:,,,/MahApps.Metro;component/Styles/{set}/Controls.xaml") });
            box.SetResourceReference(FrameworkElement.StyleProperty, "MahApps.Styles.TextBox.Search");

            this.window!.Content = host;
            this.window.Settle();

            var button = box.FindChild<Button>("PART_ClearText");

            Assert.That(button, Is.Not.Null);
            Assert.Multiple(() =>
                {
                    Assert.That(button!.Visibility, Is.EqualTo(Visibility.Visible));
                    Assert.That(button.Command, Is.SameAs(MahAppsCommands.SearchCommand));
                    Assert.That(button.Content, Is.EqualTo(""));
                    Assert.That(box.Background, Is.SameAs(host.FindResource(set == "Win10" ? "MahApps.Brushes.TextControl.Background" : "MahApps.Brushes.TextControl.WinUI.Background")), "the box is the text box of the set");
                });
        }
    }
}
