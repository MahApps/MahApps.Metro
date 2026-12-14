// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Linq;
using System.Windows.Controls;

namespace MahApps.Metro.Gallery.Pages
{
    /// <summary>
    /// Interaction logic for ListBoxPage.xaml
    /// </summary>
    public partial class ListBoxPage : UserControl
    {
        public ListBoxPage()
        {
            this.InitializeComponent();

            this.Long.ItemsSource = Enumerable.Range(1, 4200).Select(item => $"Item {item}").ToList();

            this.ListExample.Watch(this.List,
                                   ListBox.SelectionModeProperty,
                                   IsEnabledProperty);
            this.ListExample.Watch("Look", this.List, Control.BorderThicknessProperty, Control.BorderBrushProperty, Control.BackgroundProperty);
            this.ListExample.Watch("Layout", this.List, WidthProperty, HeightProperty);

            this.LongExample.Watch(this.Long, ListBox.SelectionModeProperty);
            this.LongExample.Watch("Layout", this.Long, WidthProperty, HeightProperty);
        }
    }
}
