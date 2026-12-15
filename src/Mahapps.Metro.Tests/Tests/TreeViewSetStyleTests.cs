// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Shapes;
using MahApps.Metro.Controls;
using MahApps.Metro.Tests.TestHelpers;
using NUnit.Framework;

namespace MahApps.Metro.Tests.Tests
{
    /// <summary>
    /// The trees of the two Windows sets. Windows 10 follows the TreeView of UWP: rows 32 high,
    /// a chevron of the symbol font that points right or down, 16 units of indent a level, and the
    /// accent a few shades off for the node that is picked. WinUI follows the TreeView of WinUI 3:
    /// rows of the same height drawn as rounded tiles a little in from the edge, neutral fills, and a short
    /// bar of the accent along the left of the node that is picked.
    /// </summary>
    [TestFixture]
    public class TreeViewSetStyleTests : WindowTestFixture<TestWindow>
    {
        [TestCase("Win10")]
        [TestCase("WinUI")]
        [Description("A set hands over its tree and its nodes.")]
        public void EachSetHandsOverItsTree(string set)
        {
            var dictionary = Set(set);

            Assert.Multiple(() =>
                {
                    Assert.That(Chain(dictionary[typeof(TreeView)] as Style), Does.Contain(dictionary[$"MahApps.Styles.TreeView.{set}"]));
                    Assert.That(Chain(dictionary[typeof(TreeViewItem)] as Style), Does.Contain(dictionary[$"MahApps.Styles.TreeViewItem.{set}"]));
                });
        }

        [TestCase("Win10", 32d)]
        [TestCase("WinUI", 32d)]
        [Description("A node is as high as the TreeView of the set makes one: 32 in both, which WinUI 3 reaches as a line of 20 with 3 above it, 5 below and the 2 between two tiles.")]
        public void ANodeIsAsHighAsTheSetMakesIt(string set, double height)
        {
            var (_, documents, _) = this.Show(set);

            Assert.That(documents.FindChild<Grid>("RootGrid")!.ActualHeight, Is.EqualTo(height).Within(0.5d));
        }

        [TestCase("Win10")]
        [TestCase("WinUI")]
        [Description("The button that opens a node is the chevron of the symbol font, pointing right while the node is shut and down once it is open, at the size of 8 the TreeView gives it.")]
        public void TheButtonIsTheChevronOfTheSymbolFont(string set)
        {
            var (_, documents, pictures) = this.Show(set);

            var open = Glyph(documents);
            var shut = Glyph(pictures);

            Assert.Multiple(() =>
                {
                    Assert.That(open?.Text, Is.EqualTo(""), "an open node");
                    Assert.That(shut?.Text, Is.EqualTo(""), "a shut node");
                    Assert.That(shut!.FontSize, Is.EqualTo(8d));
                    Assert.That(shut.FontFamily, Is.SameAs(documents.FindResource("MahApps.Fonts.Family.SymbolTheme")));
                });
        }

        [TestCase("Win10")]
        [TestCase("WinUI")]
        [Description("Each level is 16 units further in than the one above it.")]
        public void EachLevelIsSixteenUnitsIn(string set)
        {
            var (_, documents, _) = this.Show(set);
            var invoices = (TreeViewItem)documents.Items[0]!;

            var outer = documents.FindChild<FrameworkElement>("Expander")!.TranslatePoint(new Point(), documents).X;
            var inner = invoices.FindChild<FrameworkElement>("Expander")!.TranslatePoint(new Point(), documents).X;

            Assert.That(inner - outer, Is.EqualTo(16d).Within(0.5d));
        }

        [TestCase("Win10", "MahApps.Brushes.TreeView.Win10.ItemBackgroundSelected")]
        [TestCase("WinUI", "MahApps.Brushes.TreeView.WinUI.ItemBackgroundSelected")]
        [Description("The node that is picked has the fill the TreeView of the set gives it.")]
        public void ThePickedNodeHasTheFillOfTheSet(string set, string fill)
        {
            var (_, documents, _) = this.Show(set);
            var invoices = (TreeViewItem)documents.Items[0]!;

            Assert.That(invoices.FindChild<Border>("Background")!.Background, Is.SameAs(invoices.FindResource(fill)));
        }

        [Test]
        [Description("WinUI marks the node that is picked with a short bar of the accent along its left edge, and no other node carries one.")]
        public void TheWinUINodeThatIsPickedHasTheBar()
        {
            var (_, documents, _) = this.Show("WinUI");
            var invoices = (TreeViewItem)documents.Items[0]!;

            var bar = invoices.FindChild<Rectangle>("SelectionIndicator");
            var other = documents.FindChild<Rectangle>("SelectionIndicator");

            Assert.That(bar, Is.Not.Null);
            Assert.Multiple(() =>
                {
                    Assert.That(bar!.IsVisible && bar.Opacity > 0d, Is.True, "the picked node has no bar");
                    Assert.That(bar.ActualWidth, Is.EqualTo(3d).Within(0.5d));
                    Assert.That(bar.ActualHeight, Is.EqualTo(16d).Within(0.5d));
                    Assert.That(bar.Fill, Is.SameAs(invoices.FindResource("MahApps.Brushes.WinUI.AccentFillDefault")));
                    Assert.That(other!.IsVisible && other.Opacity > 0d, Is.False, "a node that is not picked has a bar");
                    Assert.That(invoices.FindChild<Border>("Background")!.CornerRadius, Is.EqualTo(new CornerRadius(4d)));
                });
        }

        [Test]
        [Description("Windows 10 says which node is picked with the fill alone.")]
        public void TheWin10NodeThatIsPickedHasNoBar()
        {
            var (_, documents, _) = this.Show("Win10");
            var bar = ((TreeViewItem)documents.Items[0]!).FindChild<Rectangle>("SelectionIndicator");

            Assert.That(bar is null || !bar.IsVisible || bar.Opacity == 0d, Is.True);
        }

        [TestCase("Win10")]
        [TestCase("WinUI")]
        [Description("A tree that wears the style of a set by key, with the set not merged, still draws the nodes of every level in that look.")]
        public void ATreeByKeyDrawsEveryLevelInItsLook(string set)
        {
            var tree = new TreeView { Width = 280, Height = 200 };
            tree.SetResourceReference(FrameworkElement.StyleProperty, $"MahApps.Styles.TreeView.{set}");
            var documents = new TreeViewItem { Header = "Documents", IsExpanded = true };
            var invoices = new TreeViewItem { Header = "Invoices" };
            documents.Items.Add(invoices);
            tree.Items.Add(documents);

            this.window!.Content = tree;
            this.window.Settle();

            var expected = tree.FindResource($"MahApps.Styles.TreeViewItem.{set}");

            Assert.Multiple(() =>
                {
                    Assert.That(Chain(documents.Style), Does.Contain(expected), "the first level");
                    Assert.That(Chain(invoices.Style), Does.Contain(expected), "the level below it");
                });
        }

        private static TextBlock? Glyph(TreeViewItem item)
        {
            var expander = item.FindChild<ToggleButton>("Expander");
            return expander?.FindChild<TextBlock>();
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

        private (TreeView Tree, TreeViewItem Documents, TreeViewItem Pictures) Show(string set)
        {
            var tree = new TreeView { Width = 280, Height = 200 };
            var documents = new TreeViewItem { Header = "Documents", IsExpanded = true };
            documents.Items.Add(new TreeViewItem { Header = "Invoices", IsSelected = true });
            documents.Items.Add(new TreeViewItem { Header = "Contracts" });
            var pictures = new TreeViewItem { Header = "Pictures" };
            pictures.Items.Add(new TreeViewItem { Header = "Holiday" });
            tree.Items.Add(documents);
            tree.Items.Add(pictures);

            var host = new Border { Child = tree };
            host.Resources.MergedDictionaries.Add(Set(set));
            this.window!.Content = host;
            this.window.Settle();

            return (tree, documents, pictures);
        }
    }
}
