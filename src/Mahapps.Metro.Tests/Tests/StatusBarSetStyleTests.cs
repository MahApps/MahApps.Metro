// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using MahApps.Metro.Controls;
using MahApps.Metro.Tests.TestHelpers;
using NUnit.Framework;

namespace MahApps.Metro.Tests.Tests
{
    /// <summary>
    /// The two Windows status bars. Neither UWP nor WinUI has the control, so both are drawn after
    /// the strip at the bottom of Notepad and the Explorer: a neutral band with a line along its top,
    /// small text and thin dividers, rather than a second title bar in the accent.
    /// </summary>
    [TestFixture]
    public class StatusBarSetStyleTests : WindowTestFixture<TestWindow>
    {
        [TestCase("Win10")]
        [TestCase("WinUI")]
        [Description("A set hands over its status bar, its items and the separator a status bar asks for under its own key.")]
        public void EachSetHandsOverItsStatusBar(string set)
        {
            var dictionary = Set(set);

            Assert.Multiple(() =>
                {
                    Assert.That(Chain(dictionary[typeof(StatusBar)] as Style), Does.Contain(dictionary[$"MahApps.Styles.StatusBar.{set}"]));
                    Assert.That(Chain(dictionary[typeof(StatusBarItem)] as Style), Does.Contain(dictionary[$"MahApps.Styles.StatusBarItem.{set}"]));
                    Assert.That(Chain(dictionary[StatusBar.SeparatorStyleKey] as Style), Does.Contain(dictionary[$"MahApps.Styles.Separator.StatusBar.{set}"]));
                });
        }

        [Test]
        [Description("The default set hands its separator over under the key a status bar asks for as well, so the bar does not fall back to the one of WPF.")]
        public void TheDefaultSetHandsOverItsSeparator()
        {
            var dictionary = new ResourceDictionary { Source = new Uri("pack://application:,,,/MahApps.Metro;component/Styles/Controls.xaml") };

            Assert.That(Chain(dictionary[StatusBar.SeparatorStyleKey] as Style), Does.Contain(dictionary["MahApps.Styles.Separator.StatusBar"]));
        }

        [TestCase("Win10", "MahApps.Brushes.SystemControlBackgroundChromeMediumLow", "MahApps.Brushes.SystemControlForegroundBaseLow")]
        [TestCase("WinUI", "MahApps.Brushes.WinUI.LayerOnMicaBaseAltFillDefault", "MahApps.Brushes.WinUI.DividerStrokeDefault")]
        [Description("The bar is a neutral band with a line along its top, even in a MetroWindow, whose title brush the Metro bar takes.")]
        public void TheBarIsANeutralBandWithALineOnTop(string set, string background, string line)
        {
            var bar = this.Show(set);
            var border = bar.FindChild<Border>("Border");

            Assert.Multiple(() =>
                {
                    Assert.That(border, Is.Not.Null);
                    Assert.That(border!.Background, Is.SameAs(bar.FindResource(background)));
                    Assert.That(border.BorderBrush, Is.SameAs(bar.FindResource(line)));
                    Assert.That(border.BorderThickness, Is.EqualTo(new Thickness(0, 1, 0, 0)));
                });
        }

        [TestCase("Win10", "MahApps.Brushes.SystemControlForegroundBaseHigh")]
        [TestCase("WinUI", "MahApps.Brushes.WinUI.TextSecondary")]
        [Description("The text is the caption of the set, 12 units, in the text colour of the set.")]
        public void TheTextIsTheCaptionOfTheSet(string set, string foreground)
        {
            var bar = this.Show(set);

            Assert.Multiple(() =>
                {
                    Assert.That(bar.FontSize, Is.EqualTo(12d));
                    Assert.That(bar.Foreground, Is.SameAs(bar.FindResource(foreground)));
                });
        }

        [TestCase("Win10", "MahApps.Brushes.SystemControlForegroundBaseLow")]
        [TestCase("WinUI", "MahApps.Brushes.WinUI.DividerStrokeDefault")]
        [Description("A separator in the bar is a thin upright line in the divider colour of the set.")]
        public void ASeparatorIsAThinLine(string set, string line)
        {
            var bar = this.Show(set);
            var separator = (Separator)bar.Items[1];

            Assert.Multiple(() =>
                {
                    Assert.That(separator.Background, Is.SameAs(bar.FindResource(line)));
                    Assert.That(separator.ActualWidth, Is.EqualTo(1d).Within(0.5));
                    Assert.That(separator.Opacity, Is.EqualTo(1d));
                });
        }

        private static ResourceDictionary Set(string set)
            => new() { Source = new Uri($"pack://application:,,,/MahApps.Metro;component/Styles/{set}/Controls.xaml") };

        private static List<Style> Chain(Style? style)
        {
            var chain = new List<Style>();
            for (var current = style; current is not null; current = current.BasedOn)
            {
                chain.Add(current);
            }

            return chain;
        }

        private StatusBar Show(string set)
        {
            var bar = new StatusBar { Width = 320 };
            bar.Items.Add(new StatusBarItem { Content = "Ready" });
            bar.Items.Add(new Separator());
            bar.Items.Add(new StatusBarItem { Content = "Ln 42" });
            var host = new Border { Child = bar };
            host.Resources.MergedDictionaries.Add(Set(set));
            this.window!.Content = host;
            this.window.Settle();
            return bar;
        }
    }
}
