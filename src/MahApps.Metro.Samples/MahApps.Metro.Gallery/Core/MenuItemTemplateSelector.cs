// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Windows;
using System.Windows.Controls;

namespace MahApps.Metro.Gallery.Core
{
    /// <summary>
    /// The pane holds two kinds of row: a category, which opens into the pages under it, and a page
    /// that stands on its own, such as the start page above the categories. This hands each the
    /// template that fits it.
    /// </summary>
    public sealed class MenuItemTemplateSelector : DataTemplateSelector
    {
        /// <summary>
        /// Gets or sets the template of a category.
        /// </summary>
        public DataTemplate? Category { get; set; }

        /// <summary>
        /// Gets or sets the template of a page that stands on its own.
        /// </summary>
        public DataTemplate? Page { get; set; }

        /// <inheritdoc />
        public override DataTemplate? SelectTemplate(object item, DependencyObject container)
        {
            return item is GalleryCategoryItem ? this.Category : this.Page;
        }
    }
}
