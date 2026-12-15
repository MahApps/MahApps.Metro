// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using MahApps.Metro.Controls;
using MahApps.Metro.Gallery.Controls;
using MahApps.Metro.Gallery.Core;
using ShowMeTheXAML;

namespace MahApps.Metro.Gallery.Pages
{
    /// <summary>
    /// Interaction logic for ChildWindowPage.xaml
    /// </summary>
    public partial class ChildWindowPage : UserControl
    {
        private ChildWindow? plain;
        private ChildWindow? answer;

        public ChildWindowPage()
        {
            this.InitializeComponent();

            this.Loaded += this.OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (this.plain is not null)
            {
                return;
            }

            this.plain = this.TakeChildWindow("PlainChildWindow");
            this.answer = this.TakeChildWindow("AnswerChildWindow");

            this.PlainExample.Watch(this.plain,
                                    ChildWindow.TitleProperty,
                                    ChildWindow.IsModalProperty,
                                    ChildWindow.AllowMoveProperty,
                                    ChildWindow.CloseOnOverlayProperty,
                                    ChildWindow.CloseByEscapeProperty,
                                    ChildWindow.IsAutoCloseEnabledProperty,
                                    ChildWindow.AutoCloseIntervalProperty);
            this.PlainExample.Watch("Title bar",
                                    this.plain,
                                    ChildWindow.ShowTitleBarProperty,
                                    ChildWindow.ShowTitleBarCloseButtonProperty,
                                    ChildWindow.TitleBarHeightProperty,
                                    ChildWindow.TitleCharacterCasingProperty,
                                    ChildWindow.TitleHorizontalAlignmentProperty,
                                    ChildWindow.TitleFontSizeProperty,
                                    ChildWindow.TitleBarBackgroundProperty,
                                    ChildWindow.TitleBarForegroundProperty);
            this.PlainExample.Watch("Look",
                                    this.plain,
                                    ChildWindow.OverlayBrushProperty,
                                    ChildWindow.GlowBrushProperty,
                                    ChildWindow.EnableDropShadowProperty,
                                    ChildWindow.CornerRadiusProperty);
            this.PlainExample.Watch("Layout",
                                    this.plain,
                                    ChildWindow.ChildWindowWidthProperty,
                                    ChildWindow.ChildWindowHeightProperty,
                                    HorizontalContentAlignmentProperty,
                                    VerticalContentAlignmentProperty);

            this.AnswerExample.Watch(this.answer,
                                     ChildWindow.TitleProperty,
                                     ChildWindow.CloseByEscapeProperty);
        }

        /// <summary>
        /// Takes the child window out of the display that holds it, so the window can put it into
        /// its dialog container.
        /// </summary>
        private ChildWindow TakeChildWindow(string key)
        {
            var display = (XamlDisplay)this.FindResource(key);
            var childWindow = (ChildWindow)display.Content;

            display.Content = null;

            return childWindow;
        }

        /// <summary>
        /// Opens the child window in the set chosen above the page. It opens outside the card, in the
        /// window the gallery wears its own set in, so the card cannot hand the set down to it.
        /// </summary>
        private async Task<T?> ShowAsync<T>(ControlExample example, ChildWindow? childWindow)
        {
            // still on its way out, it is in the container until the hide is over
            if (childWindow is not { IsOpen: false, Parent: null } || Window.GetWindow(this) is not MetroWindow window)
            {
                return default;
            }

            StyleSets.Apply(childWindow, example.StyleSet);

            return await window.ShowChildWindowAsync<T>(childWindow);
        }

        private async void OnShowPlain(object sender, RoutedEventArgs e)
        {
            await this.ShowAsync<object>(this.PlainExample, this.plain);
        }

        private async void OnShowAnswer(object sender, RoutedEventArgs e)
        {
            if (this.answer is not { IsOpen: false, Parent: null })
            {
                return;
            }

            var result = await this.ShowAsync<object>(this.AnswerExample, this.answer);
            this.AnswerText.Text = $"The answer was: {result}";
        }

        private void OnClose(object sender, RoutedEventArgs e)
        {
            (sender as DependencyObject)?.TryFindParent<ChildWindow>()?.Close();
        }

        private void OnAnswer(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement button)
            {
                button.TryFindParent<ChildWindow>()?.Close(button.Tag);
            }
        }
    }
}
