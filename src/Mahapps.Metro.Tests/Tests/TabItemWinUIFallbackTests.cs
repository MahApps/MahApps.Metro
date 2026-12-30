// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using MahApps.Metro.Controls;
using MahApps.Metro.Tests.TestHelpers;
using NUnit.Framework;

namespace MahApps.Metro.Tests.Tests
{
    /// <summary>
    /// The WinUI tab takes the colours of its header from the tab control it stands in. A tab control
    /// of another set hands over none for the pointer and the selection, and a tab that keeps its WinUI
    /// style there, which a tab written into the markup does when the set around it changes, drew its
    /// header in no colour at all: the text vanished under the pointer.
    /// </summary>
    [TestFixture]
    public class TabItemWinUIFallbackTests : WindowTestFixture<TestWindow>
    {
        [Test]
        [Description("Under the pointer, a WinUI tab in a tab control that names no colour for that falls back on the WinUI one.")]
        public void AHoveredHeaderKeepsAColour()
        {
            var (_, other) = this.Show();

            // the pointer itself is no state a test can put anywhere, so the test reads what the template does with it
            var fallback = other.Template.Triggers.OfType<MultiTrigger>()
                                .SingleOrDefault(t => t.Conditions.Any(c => c.Property == UIElement.IsMouseOverProperty && Equals(c.Value, true))
                                                      && t.Conditions.Any(c => c.Property == HeaderedControlHelper.HeaderForegroundMouseOverProperty && c.Value is null));
            var setter = fallback?.Setters.OfType<Setter>().SingleOrDefault(s => s.TargetName == "ContentSite" && s.Property == TextElement.ForegroundProperty);

            Assert.Multiple(() =>
                {
                    Assert.That(HeaderedControlHelper.GetHeaderForegroundMouseOver(other), Is.Null, "the tab control of the default set names no colour for the pointer");
                    Assert.That(setter, Is.Not.Null, "so the template should fall back on a colour of its own for the header under the pointer");
                    Assert.That((setter?.Value as DynamicResourceExtension)?.ResourceKey, Is.EqualTo("MahApps.Brushes.TabItem.WinUI.HeaderForegroundPointerOver"), "and that colour should be the WinUI one");
                });
        }

        [Test]
        [Description("Selected, it falls back on the WinUI colour of a selected header.")]
        public void ASelectedHeaderKeepsAColour()
        {
            var (selected, _) = this.Show();

            Assert.That(ForegroundOf(selected), Is.SameAs(selected.FindResource("MahApps.Brushes.TabItem.WinUI.HeaderForegroundSelected")));
        }

        private static Brush? ForegroundOf(TabItem tab)
        {
            var site = tab.FindChild<FrameworkElement>("ContentSite");
            Assert.That(site, Is.Not.Null, "the header should have its content site");
            return (Brush?)site!.GetValue(TextElement.ForegroundProperty);
        }

        /// <summary>
        /// Two WinUI tabs in a tab control of the default set, the first one selected.
        /// </summary>
        private (TabItem Selected, TabItem Other) Show()
        {
            var style = (Style)Application.Current.FindResource("MahApps.Styles.TabItem.WinUI");
            var tabs = new TabControl { Style = (Style)Application.Current.FindResource("MahApps.Styles.TabControl"), Width = 420 };
            var selected = new TabItem { Header = "Inbox", Content = "42", Style = style };
            var other = new TabItem { Header = "Archive", Content = "nothing new", Style = style };
            tabs.Items.Add(selected);
            tabs.Items.Add(other);
            tabs.SelectedIndex = 0;

            this.window!.Content = tabs;
            this.window.Settle();

            return (selected, other);
        }
    }
}
