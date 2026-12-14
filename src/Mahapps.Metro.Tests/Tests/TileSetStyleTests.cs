// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MahApps.Metro.Controls;
using MahApps.Metro.Tests.TestHelpers;
using NUnit.Framework;

namespace MahApps.Metro.Tests.Tests
{
    /// <summary>
    /// The two Windows tiles. Windows 10 is the medium tile of its start menu, a square of the
    /// accent with the name small in its lower left corner. Windows 11 has no tiles any more, so
    /// the WinUI one is a card, the surface its settings and its gallery put a thing to click on.
    /// </summary>
    [TestFixture]
    public class TileSetStyleTests : WindowTestFixture<TestWindow>
    {
        [TestCase("Win10")]
        [TestCase("WinUI")]
        [Description("A set hands its own tile over, the way it does for every other control.")]
        public void EachSetHandsOverItsTile(string set)
        {
            var dictionary = new ResourceDictionary { Source = new Uri($"pack://application:,,,/MahApps.Metro;component/Styles/{set}/Controls.xaml") };

            var style = dictionary[typeof(Tile)] as Style;
            var expected = dictionary[$"MahApps.Styles.Tile.{set}"] as Style;

            Assert.That(expected, Is.Not.Null, $"the set should know MahApps.Styles.Tile.{set}");
            Assert.That(Chain(style), Does.Contain(expected));
        }

        [Test]
        [Description("The Windows 10 tile is the medium tile of the start menu, 150 square, with the name at 12 eight units in from its lower left corner.")]
        public void TheWindows10TileIsTheMediumStartTile()
        {
            var tile = this.Show("Win10");
            var title = TitleOf(tile);
            var corner = title.TranslatePoint(new Point(0, title.ActualHeight), tile);

            Assert.Multiple(() =>
                {
                    Assert.That(tile.Width, Is.EqualTo(150d));
                    Assert.That(tile.Height, Is.EqualTo(150d));
                    Assert.That(title.FontSize, Is.EqualTo(12d));
                    Assert.That(corner.X, Is.EqualTo(8d).Within(0.5));
                    Assert.That(tile.ActualHeight - corner.Y, Is.EqualTo(8d).Within(0.5));
                });
        }

        [Test]
        [Description("The WinUI tile is a card: its fill and its line, and the rounder corners of a surface rather than of a control.")]
        public void TheWinUITileIsACard()
        {
            var tile = this.Show("WinUI");
            var border = tile.FindChild<Border>("PART_Border");

            Assert.Multiple(() =>
                {
                    Assert.That(border, Is.Not.Null);
                    Assert.That(border!.CornerRadius, Is.EqualTo(new CornerRadius(8)));
                    Assert.That(border.BorderThickness, Is.EqualTo(new Thickness(1)));
                    Assert.That(tile.Background, Is.SameAs(tile.FindResource("MahApps.Brushes.WinUI.CardBackgroundFillDefault")));
                    Assert.That(tile.BorderBrush, Is.SameAs(tile.FindResource("MahApps.Brushes.WinUI.CardStrokeDefault")));
                    Assert.That(tile.Foreground, Is.SameAs(tile.FindResource("MahApps.Brushes.WinUI.TextPrimary")));
                });
        }

        [Test]
        [Description("A WinUI tile that is switched off says so with its colours rather than with a veil over it.")]
        public void ASwitchedOffWinUITileTakesTheDisabledColours()
        {
            var tile = this.Show("WinUI");
            tile.IsEnabled = false;
            this.window!.Settle();

            Assert.Multiple(() =>
                {
                    Assert.That(tile.Opacity, Is.EqualTo(1d));
                    Assert.That(tile.Background, Is.SameAs(tile.FindResource("MahApps.Brushes.WinUI.ControlFillDisabled")));
                    Assert.That(tile.Foreground, Is.SameAs(tile.FindResource("MahApps.Brushes.WinUI.TextDisabled")));
                });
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

        private static AccessText TitleOf(Tile tile)
        {
            var title = tile.FindChildren<AccessText>(true).FirstOrDefault(text => text.Text == tile.Title);
            Assert.That(title, Is.Not.Null, "the tile should show its title");
            return title!;
        }

        private Tile Show(string set)
        {
            var tile = new Tile { Title = "Downloads", Count = "42", HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
            var host = new Border { Child = tile };
            host.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri($"pack://application:,,,/MahApps.Metro;component/Styles/{set}/Controls.xaml") });
            this.window!.Content = host;
            this.window.Settle();
            return tile;
        }
    }
}
