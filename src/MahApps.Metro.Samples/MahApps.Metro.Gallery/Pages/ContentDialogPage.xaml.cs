// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using MahApps.Metro.Controls;
using MahApps.Metro.Gallery.Controls;
using MahApps.Metro.Gallery.Core;
using MahApps.Metro.Gallery.Pages.ContentDialogExamples;
using ShowMeTheXAML;

namespace MahApps.Metro.Gallery.Pages
{
    /// <summary>
    /// Interaction logic for ContentDialogPage.xaml
    /// </summary>
    public partial class ContentDialogPage : UserControl
    {
        /// <summary>
        /// The dialogs declared in the markup, by the card that shows them.
        /// </summary>
        private readonly Dictionary<string, (ContentDialog Dialog, ControlExample Example)> dialogs = new();

        public ContentDialogPage()
        {
            this.InitializeComponent();

            this.Loaded += this.OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (this.dialogs.Count > 0)
            {
                return;
            }

            var threeButtons = this.TakeDialog("ThreeButtons", "ThreeButtonsDisplay", this.ThreeButtonsExample);
            this.TakeDialog("Result", "ResultDisplay", this.ResultExample);
            this.TakeDialog("Input", "InputDisplay", this.InputExample);

            this.ThreeButtonsExample.Watch(threeButtons,
                                           ContentDialog.TitleProperty,
                                           ContentDialog.PrimaryButtonTextProperty,
                                           ContentDialog.SecondaryButtonTextProperty,
                                           ContentDialog.CloseButtonTextProperty,
                                           ContentDialog.DefaultButtonProperty,
                                           ContentDialog.IsPrimaryButtonEnabledProperty,
                                           ContentDialog.IsSecondaryButtonEnabledProperty);
            this.ThreeButtonsExample.Watch("Title bar",
                                           threeButtons,
                                           ChildWindow.ShowTitleBarProperty,
                                           ChildWindow.AllowMoveProperty,
                                           ChildWindow.ShowTitleBarCloseButtonProperty);
            this.ThreeButtonsExample.Watch("Closing",
                                           threeButtons,
                                           ChildWindow.CloseByEscapeProperty,
                                           ChildWindow.CloseOnOverlayProperty);
        }

        /// <summary>
        /// Takes the dialog out of the display, so the window can put it into its dialog container.
        /// </summary>
        private ContentDialog TakeDialog(string name, string displayKey, ControlExample example)
        {
            var display = (XamlDisplay)this.FindResource(displayKey);
            var dialog = (ContentDialog)display.Content;
            display.Content = null;

            this.dialogs[name] = (dialog, example);

            return dialog;
        }

        private async void OnShow(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement { Tag: string name }
                && this.dialogs.TryGetValue(name, out var entry)
                && entry.Dialog is { IsOpen: false, Parent: null } dialog)
            {
                var result = await InSet(dialog, entry.Example).ShowAsync(this.Window);
                if (name == "Result")
                {
                    this.ResultText.Text = $"The dialog handed back: {result}";
                }
            }
        }

        /// <summary>
        /// Puts the dialog into the style set chosen above the page. It opens in the window, which
        /// wears the set of the gallery, so the card cannot hand its set down to it. An application
        /// has nothing of the kind to do: there the dialog takes the set the application merged.
        /// </summary>
        private static ContentDialog InSet(ContentDialog dialog, ControlExample example)
        {
            StyleSets.Apply(dialog, example.StyleSet);
            return dialog;
        }

        private void OnAnswerTextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox box && box.TryFindParent<ContentDialog>() is { } dialog)
            {
                dialog.SetCurrentValue(ContentDialog.IsPrimaryButtonEnabledProperty, !string.IsNullOrWhiteSpace(box.Text));
            }
        }

        private MetroWindow Window => (MetroWindow)System.Windows.Window.GetWindow(this)!;

        #region Message
        private async void OnCodeMessage(object sender, RoutedEventArgs e)
        {
            var dialog = InSet(new ContentDialog
                                {
                                    Title = "Deep Thought",
                                    Content = "Come back in seven and a half million years.",
                                    CloseButtonText = "OK"
                                },
                                this.CodeMessageExample);

            await dialog.ShowAsync(this.Window);

            this.CodeMessageAnswer.Text = "Read";
        }
        #endregion

        #region Login
        private async void OnCodeLogin(object sender, RoutedEventArgs e)
        {
            var model = new LoginViewModel();
            var content = new LoginContent { DataContext = model };
            var dialog = InSet(new ContentDialog
                                {
                                    Title = "Sign in",
                                    Content = content,
                                    PrimaryButtonText = "Sign in",
                                    CloseButtonText = "Cancel",
                                    DefaultButton = ContentDialogButton.Primary
                                },
                                this.CodeLoginExample);
            dialog.SetBinding(ContentDialog.IsPrimaryButtonEnabledProperty, new Binding(nameof(LoginViewModel.CanSignIn)) { Source = model });

            var result = await dialog.ShowAsync(this.Window);

            this.CodeLoginAnswer.Text = result == ContentDialogResult.Primary
                                            ? $"Signed in as {model.UserName} with a password of {content.Password.Length} characters, remembered: {model.RememberMe}"
                                            : "Cancelled";
        }
        #endregion

        #region Input
        private async void OnCodeInput(object sender, RoutedEventArgs e)
        {
            var model = new InputViewModel { Question = "What is the answer to everything?" };
            var dialog = InSet(new ContentDialog
                                {
                                    Title = "Deep Thought",
                                    Content = new InputContent { DataContext = model },
                                    PrimaryButtonText = "OK",
                                    CloseButtonText = "Cancel",
                                    DefaultButton = ContentDialogButton.Primary
                                },
                                this.CodeInputExample);
            dialog.SetBinding(ContentDialog.IsPrimaryButtonEnabledProperty, new Binding(nameof(InputViewModel.HasText)) { Source = model });

            var result = await dialog.ShowAsync(this.Window);

            this.CodeInputAnswer.Text = result == ContentDialogResult.Primary ? $"The answer is {model.Text}" : "Cancelled";
        }
        #endregion

        #region Progress
        private async void OnCodeProgress(object sender, RoutedEventArgs e)
        {
            var model = new ProgressViewModel();
            using var cancel = new CancellationTokenSource();
            var dialog = InSet(new ContentDialog
                                {
                                    Title = "Please wait...",
                                    Content = new ProgressContent { DataContext = model },
                                    CloseButtonText = "Cancel"
                                },
                                this.CodeProgressExample);

            // the close button, Escape and the X all come through here; Hide does not
            dialog.CloseButtonClick += (_, _) => cancel.Cancel();

            var showing = dialog.ShowAsync(this.Window);

            try
            {
                for (var cupcake = 1; cupcake <= 12; cupcake++)
                {
                    model.Message = $"Baking cupcake {cupcake} of 12...";
                    model.Value = cupcake / 12.0;
                    await Task.Delay(250, cancel.Token);
                }

                dialog.Hide();
            }
            catch (TaskCanceledException)
            {
                // the dialog closed itself through its button
            }

            await showing;

            this.CodeProgressAnswer.Text = cancel.IsCancellationRequested ? "You stopped baking" : "Twelve cupcakes";
        }
        #endregion

        #region Selection
        private async void OnCodeSelection(object sender, RoutedEventArgs e)
        {
            var model = new SelectionViewModel { People = SamplePeople.All };
            var dialog = InSet(new ContentDialog
                                {
                                    Title = "Who goes first?",
                                    Content = new SelectionContent { DataContext = model },
                                    PrimaryButtonText = "Choose",
                                    CloseButtonText = "Cancel",
                                    DefaultButton = ContentDialogButton.Primary
                                },
                                this.CodeSelectionExample);
            dialog.SetBinding(ContentDialog.IsPrimaryButtonEnabledProperty, new Binding(nameof(SelectionViewModel.HasSelection)) { Source = model });

            var result = await dialog.ShowAsync(this.Window);

            this.CodeSelectionAnswer.Text = result == ContentDialogResult.Primary && model.Selected is { } person ? $"{person.Name} goes first" : "Cancelled";
        }
        #endregion
    }
}
