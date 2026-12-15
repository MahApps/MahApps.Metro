// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MahApps.Metro.Controls;
using MahApps.Metro.Gallery.Core;

namespace MahApps.Metro.Gallery.Pages
{
    /// <summary>
    /// Interaction logic for AutoSuggestBoxPage.xaml
    /// </summary>
    public partial class AutoSuggestBoxPage : UserControl
    {
        public AutoSuggestBoxPage()
        {
            this.InitializeComponent();

            // what there is for an empty box is on hand from the start, so stepping in can show it
            FillSuggestions(this.Suggest);
            FillSuggestions(this.Events);

            this.SuggestExample.Watch(this.Suggest, IsEnabledProperty, AutoSuggestBox.OpenOnFocusProperty, AutoSuggestBox.SuggestsWhenEmptyProperty);
            this.SuggestExample.Watch("Attached",
                                      this.Suggest,
                                      TextBoxHelper.WatermarkProperty,
                                      TextBoxHelper.ClearTextButtonProperty,
                                      TextBoxHelper.UseFloatingWatermarkProperty);
            this.SuggestExample.Watch("Layout", this.Suggest, WidthProperty, ComboBox.MaxDropDownHeightProperty);
        }

        private void OnTextChanged(object sender, RoutedEventArgs e)
        {
            var reason = ((AutoSuggestBoxTextChangedEventArgs)e).Reason;

            if (ReferenceEquals(sender, this.Events))
            {
                this.EventsOutput.Text = $"TextChanged: \"{this.Events.Text}\" ({reason})";
            }

            // only what the reader typed, otherwise picking a suggestion would ask for suggestions
            // about the suggestion
            if (reason != AutoSuggestionBoxTextChangeReason.UserInput)
            {
                return;
            }

            FillSuggestions((AutoSuggestBox)sender);
        }

        private void OnSuggestionChosen(object sender, RoutedEventArgs e)
        {
            this.EventsOutput.Text = $"SuggestionChosen: {((AutoSuggestBoxSuggestionChosenEventArgs)e).SelectedItem}";
        }

        private void OnQuerySubmitted(object sender, RoutedEventArgs e)
        {
            var args = (AutoSuggestBoxQuerySubmittedEventArgs)e;

            this.EventsOutput.Text = args.ChosenSuggestion is null
                ? $"QuerySubmitted: \"{args.QueryText}\", no suggestion chosen"
                : $"QuerySubmitted: {args.ChosenSuggestion}";
        }

        private static void FillSuggestions(AutoSuggestBox box)
        {
            // the pages of this gallery are the list, so the sample has something to say without
            // carrying data of its own around
            box.ItemsSource = GalleryPages.All
                                          .Select(page => page.Title)
                                          .Where(title => title.IndexOf(box.Text, StringComparison.CurrentCultureIgnoreCase) >= 0)
                                          .Take(8)
                                          .ToList();
        }
    }
}
