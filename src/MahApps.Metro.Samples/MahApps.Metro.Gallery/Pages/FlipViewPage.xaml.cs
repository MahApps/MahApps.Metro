// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Windows.Controls;
using MahApps.Metro.Controls;

namespace MahApps.Metro.Gallery.Pages
{
    /// <summary>
    /// Interaction logic for FlipViewPage.xaml
    /// </summary>
    public partial class FlipViewPage : UserControl
    {
        public FlipViewPage()
        {
            this.InitializeComponent();

            this.FlipExample.Watch(this.Flip,
                                   FlipView.SelectedIndexProperty,
                                   FlipView.OrientationProperty,
                                   FlipView.CircularNavigationProperty,
                                   FlipView.IsNavigationEnabledProperty,
                                   FlipView.NavigationButtonsPositionProperty,
                                   FlipView.IsSwipeEnabledProperty,
                                   IsEnabledProperty);
            this.FlipExample.Watch("Banner",
                                   this.Flip,
                                   FlipView.IsBannerEnabledProperty,
                                   FlipView.BannerTextProperty,
                                   FlipView.BannerBackgroundProperty,
                                   FlipView.BannerForegroundProperty,
                                   FlipView.BannerOpacityProperty);
            this.FlipExample.Watch("Border",
                                   this.Flip,
                                   FlipView.MouseHoverBorderEnabledProperty,
                                   FlipView.MouseHoverBorderBrushProperty,
                                   FlipView.MouseHoverBorderThicknessProperty);
            this.FlipExample.Watch("Transitions",
                                   this.Flip,
                                   FlipView.LeftTransitionProperty,
                                   FlipView.RightTransitionProperty,
                                   FlipView.UpTransitionProperty,
                                   FlipView.DownTransitionProperty);
            this.FlipExample.Watch("Layout", this.Flip, WidthProperty, HeightProperty);

            this.ManyExample.Watch(this.ManyFlip,
                                   FlipView.ShowIndexProperty,
                                   FlipView.IndexPlacementProperty,
                                   FlipView.IndexHorizontalAlignmentProperty,
                                   FlipView.IndexVerticalAlignmentProperty,
                                   FlipView.SelectedIndexProperty,
                                   FlipView.CircularNavigationProperty);
        }
    }
}
