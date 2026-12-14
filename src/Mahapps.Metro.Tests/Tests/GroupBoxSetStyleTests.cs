// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using MahApps.Metro.Controls;
using MahApps.Metro.Tests.TestHelpers;
using NUnit.Framework;

namespace MahApps.Metro.Tests.Tests
{
    /// <summary>
    /// The two Windows group boxes. Neither UWP nor WinUI has the control, so both are drawn after a
    /// section of the Windows settings: a header in strong text over what belongs to it, with no
    /// band of the accent. Windows 10 keeps the group in a thin frame, WinUI puts it on a card.
    /// </summary>
    [TestFixture]
    public class GroupBoxSetStyleTests : WindowTestFixture<TestWindow>
    {
        [TestCase("Win10")]
        [TestCase("WinUI")]
        [Description("A set hands its own group box over, the way it does for every other control.")]
        public void EachSetHandsOverItsGroupBox(string set)
        {
            var dictionary = new ResourceDictionary { Source = new Uri($"pack://application:,,,/MahApps.Metro;component/Styles/{set}/Controls.xaml") };

            var style = dictionary[typeof(GroupBox)] as Style;
            var expected = dictionary[$"MahApps.Styles.GroupBox.{set}"] as Style;

            Assert.That(expected, Is.Not.Null, $"the set should know MahApps.Styles.GroupBox.{set}");
            Assert.That(Chain(style), Does.Contain(expected));
        }

        [TestCase("Win10")]
        [TestCase("WinUI")]
        [Description("The header is strong text at 14 with no band behind it.")]
        public void TheHeaderIsStrongTextWithoutABand(string set)
        {
            var box = this.Show(set);
            var header = box.FindChild<ContentControlEx>("HeaderContent");

            Assert.Multiple(() =>
                {
                    Assert.That(header, Is.Not.Null);
                    Assert.That(header!.FontSize, Is.EqualTo(14d));
                    Assert.That(header.FontWeight, Is.EqualTo(FontWeights.SemiBold));
                    Assert.That(box.FindChild<Border>("HeaderSite")?.Background, Is.Null);
                });
        }

        [Test]
        [Description("The WinUI group sits on a card: the card fill, the card line and the corners of a control.")]
        public void TheWinUIGroupSitsOnACard()
        {
            var box = this.Show("WinUI");
            var site = box.FindChild<Border>("ContentSite");

            Assert.Multiple(() =>
                {
                    Assert.That(site, Is.Not.Null);
                    Assert.That(site!.Background, Is.SameAs(box.FindResource("MahApps.Brushes.WinUI.CardBackgroundFillDefault")));
                    Assert.That(site.BorderBrush, Is.SameAs(box.FindResource("MahApps.Brushes.WinUI.CardStrokeDefault")));
                    Assert.That(site.BorderThickness, Is.EqualTo(new Thickness(1)));
                    Assert.That(site.CornerRadius, Is.EqualTo(new CornerRadius(4)));
                });
        }

        [Test]
        [Description("The Windows 10 group keeps a thin frame round what belongs to it, in the line colour of that set.")]
        public void TheWindows10GroupHasAThinFrame()
        {
            var box = this.Show("Win10");
            var site = box.FindChild<Border>("ContentSite");

            Assert.Multiple(() =>
                {
                    Assert.That(site, Is.Not.Null);
                    Assert.That(site!.BorderBrush, Is.SameAs(box.FindResource("MahApps.Brushes.SystemControlForegroundBaseLow")));
                    Assert.That(site.BorderThickness, Is.EqualTo(new Thickness(1)));
                    Assert.That(site.CornerRadius, Is.EqualTo(new CornerRadius(0)));
                });
        }

        private static List<Style> Chain(Style? style)
        {
            var chain = new List<Style>();
            for (var current = style; current is not null; current = current.BasedOn)
            {
                chain.Add(current);
            }

            return chain;
        }

        private GroupBox Show(string set)
        {
            var box = new GroupBox { Width = 320, Header = "What belongs together", Content = new TextBlock { Text = "42" } };
            var host = new Border { Child = box };
            host.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri($"pack://application:,,,/MahApps.Metro;component/Styles/{set}/Controls.xaml") });
            this.window!.Content = host;
            this.window.Settle();
            return box;
        }
    }
}
