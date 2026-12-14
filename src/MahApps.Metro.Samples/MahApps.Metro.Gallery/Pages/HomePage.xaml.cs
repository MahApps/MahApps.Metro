// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ControlzEx.Theming;
using MahApps.Metro.Controls;
using MahApps.Metro.Controls.Dialogs;
using MahApps.Metro.Gallery.Core;
using MahApps.Metro.Gallery.Windows;
using MahApps.Metro.IconPacks;

namespace MahApps.Metro.Gallery.Pages
{
    /// <summary>
    /// The page the gallery opens on. It says what the library is, shows what sets it apart with
    /// something to try for each, and leads on to the pages. Everything it lists is read off
    /// <see cref="GalleryPages"/>, so a new page turns up here without anybody touching this one.
    /// </summary>
    public partial class HomePage : UserControl
    {
        /// <summary>Identifies the <see cref="FeaturedColumns"/> dependency property.</summary>
        public static readonly DependencyProperty FeaturedColumnsProperty
            = DependencyProperty.Register(nameof(FeaturedColumns), typeof(int), typeof(HomePage), new PropertyMetadata(4));

        /// <summary>Identifies the <see cref="LinkColumns"/> dependency property.</summary>
        public static readonly DependencyProperty LinkColumnsProperty
            = DependencyProperty.Register(nameof(LinkColumns), typeof(int), typeof(HomePage), new PropertyMetadata(4));

        // the pages the tiles under "Start here" lead to, with a line on each, since a title alone says
        // little to somebody who does not know the library yet
        private static readonly (string Title, string Text)[] FeaturedPages =
        {
            ("MetroWindow", "The window everything else stands in, with its title bar, commands and glow."),
            ("HamburgerMenu", "The navigation pane this gallery runs on, wide or compact."),
            ("ContentDialog", "A modal question in the WinUI look that you await like any task."),
            ("Flyout", "Panels that slide in from any edge of the window."),
            ("NumericUpDown", "A box for numbers with buttons, bounds and a format of its own."),
            ("ToggleSwitch", "A switch for on and off, with content for either side."),
            ("ColorPicker", "A canvas, sliders and palettes for picking a colour."),
            ("DataGrid", "Rows and columns, grouped, sorted and edited, in every look.")
        };

        // the accents offered on the page, a spread across the wheel rather than all 23 of them
        private static readonly string[] AccentNames = { "Blue", "Cobalt", "Teal", "Emerald", "Green", "Amber", "Orange", "Crimson", "Magenta", "Purple" };

        public HomePage()
        {
            this.Controls = GalleryPages.All.Where(page => page.Category == "Controls").ToList();
            this.Styles = GalleryPages.All.Where(page => page.Category == "Styles").ToList();
            this.Categories = GalleryPages.All
                                          .GroupBy(page => page.Category)
                                          .Select(group => new HomePageCategory(group.Key, group.ToList()))
                                          .ToList();
            this.Featured = FeaturedPages
                            .Select(featured => (Page: GalleryPages.All.FirstOrDefault(page => page.Title == featured.Title), featured.Text))
                            .Where(featured => featured.Page is not null)
                            .Select(featured => new HomePageTile(featured.Page!, featured.Text))
                            .ToList();
            this.FirstControl = this.Controls.FirstOrDefault();
            this.Accents = AccentNames
                           .Select(name => ThemeManager.Current.GetTheme("Light." + name))
                           .Where(theme => theme is not null)
                           .Select(theme => new HomePageAccent(theme!.ColorScheme, theme.ShowcaseBrush))
                           .ToList();

            // a build of the library made here carries no number of its own, and says so rather than showing a stray word
            var version = GalleryLink.VersionOf(typeof(MetroWindow).Assembly);
            this.Version = version.Length > 0 && char.IsDigit(version[0])
                ? "MahApps.Metro " + version
                : "MahApps.Metro, built from source";

            this.InitializeComponent();

            this.DataContext = this;

            // the same markup three times over, each time in another set
            StyleSets.Apply(this.MetroSample, GalleryStyleSet.Metro);
            StyleSets.Apply(this.Win10Sample, GalleryStyleSet.Win10);
            StyleSets.Apply(this.WinUISample, GalleryStyleSet.WinUI);

            this.SizeChanged += (_, _) => this.Fit();

            // the switch says what the gallery is in, which can change in Windows or anywhere else as well
            this.Loaded += (_, _) => this.ShowBaseColor(ThemeManager.Current.DetectTheme(Application.Current));
            ThemeManager.Current.ThemeChanged += (_, e) => this.ShowBaseColor(e.NewTheme);
        }

        private void ShowBaseColor(Theme? theme)
        {
            this.DarkSwitch.SetCurrentValue(ToggleSwitch.IsOnProperty, theme?.BaseColorScheme == ThemeManager.BaseColorDark);
        }

        /// <summary>
        /// The accents the page offers to switch to.
        /// </summary>
        public IReadOnlyList<HomePageAccent> Accents { get; }

        /// <summary>
        /// The library and the version of it that is loaded, for the label on the banner.
        /// </summary>
        public string Version { get; }

        public GalleryPage? FirstControl { get; }

        public IReadOnlyList<GalleryPage> Controls { get; }

        public IReadOnlyList<GalleryPage> Styles { get; }

        public IReadOnlyList<HomePageCategory> Categories { get; }

        public IReadOnlyList<HomePageTile> Featured { get; }

        public IReadOnlyList<HomePageLink> Links { get; } = new[]
                                                           {
                                                               new HomePageLink("Documentation", "Guides, styles and every helper, on mahapps.com.", GalleryPage.DocumentationHome, PackIconMaterialKind.BookOpenPageVariantOutline),
                                                               new HomePageLink("Source", "The library and this gallery, on GitHub.", "https://github.com/MahApps/MahApps.Metro", PackIconMaterialKind.SourceBranch),
                                                               new HomePageLink("NuGet", "The package to add to a project of your own.", "https://www.nuget.org/packages/MahApps.Metro", PackIconMaterialKind.PackageVariantClosed),
                                                               new HomePageLink("Releases", "What changed from one version to the next.", "https://github.com/MahApps/MahApps.Metro/releases", PackIconMaterialKind.TagMultipleOutline)
                                                           };

        /// <summary>
        /// Gets or sets how many tiles stand side by side under "Start here".
        /// </summary>
        public int FeaturedColumns
        {
            get => (int)this.GetValue(FeaturedColumnsProperty);
            set => this.SetValue(FeaturedColumnsProperty, value);
        }

        /// <summary>
        /// Gets or sets how many links stand side by side at the foot of the page.
        /// </summary>
        public int LinkColumns
        {
            get => (int)this.GetValue(LinkColumnsProperty);
            set => this.SetValue(LinkColumnsProperty, value);
        }

        /// <summary>
        /// A narrow window gets fewer cards to a row, so that nothing ends up squeezed to a sliver.
        /// </summary>
        private void Fit()
        {
            var width = this.ActualWidth;

            this.FeaturedColumns = width < 640 ? 1 : width < 980 ? 2 : 4;
            this.LinkColumns = width < 640 ? 1 : width < 980 ? 2 : 4;
            this.Looks.Columns = width < 900 ? 1 : 3;

            foreach (var row in new[] { this.ThemeRow, this.WindowRow, this.DialogRow, this.HelperRow })
            {
                row.Columns = width < 900 ? 1 : 2;
            }
        }

        private void OnAccentClick(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement { Tag: string name })
            {
                ThemeManager.Current.ChangeThemeColorScheme(Application.Current, name);
            }
        }

        private void OnDarkToggled(object sender, RoutedEventArgs e)
        {
            // the switch also follows the theme, and a theme that is already what the switch says needs no change
            var wanted = this.DarkSwitch.IsOn ? ThemeManager.BaseColorDark : ThemeManager.BaseColorLight;
            if (!this.IsLoaded || ThemeManager.Current.DetectTheme(Application.Current)?.BaseColorScheme == wanted)
            {
                return;
            }

            ThemeManager.Current.ChangeThemeBaseColor(Application.Current, wanted);
        }

        private void OnOpenWindowClick(object sender, RoutedEventArgs e)
        {
            new SampleWindow { Owner = Window.GetWindow(this) }.Show();
        }

        private async void OnAskClick(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is not MetroWindow window)
            {
                return;
            }

            var answer = await window.ShowMessageAsync("Save the changes?", "42 of them are waiting.", MessageDialogStyle.AffirmativeAndNegative);

            this.Answer.Text = answer == MessageDialogResult.Affirmative ? "You saved them." : "You left them.";
        }
    }

    /// <summary>
    /// A tile under "Start here": a page and a line on what it shows.
    /// </summary>
    public sealed class HomePageTile
    {
        public HomePageTile(GalleryPage page, string text)
        {
            this.Page = page;
            this.Text = text;
        }

        public GalleryPage Page { get; }

        public string Text { get; }
    }

    /// <summary>
    /// The pages of one category in the overview at the foot of the page.
    /// </summary>
    public sealed class HomePageCategory
    {
        public HomePageCategory(string name, IReadOnlyList<GalleryPage> pages)
        {
            this.Name = name;
            this.Pages = pages;
        }

        public string Name { get; }

        public IReadOnlyList<GalleryPage> Pages { get; }
    }

    /// <summary>
    /// A link at the foot of the page, to somewhere outside the gallery.
    /// </summary>
    public sealed class HomePageLink
    {
        public HomePageLink(string title, string text, string uri, PackIconMaterialKind icon)
        {
            this.Title = title;
            this.Text = text;
            this.Uri = uri;
            this.Icon = icon;
        }

        public string Title { get; }

        public string Text { get; }

        public string Uri { get; }

        public PackIconMaterialKind Icon { get; }
    }

    /// <summary>
    /// An accent the page offers, by its name and the colour it shows.
    /// </summary>
    public sealed class HomePageAccent
    {
        public HomePageAccent(string name, Brush? brush)
        {
            this.Name = name;
            this.Brush = brush;
        }

        public string Name { get; }

        public Brush? Brush { get; }
    }
}
