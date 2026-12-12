// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Windows.Controls;
using MahApps.Metro.Controls;
using MahApps.Metro.Gallery.Controls;

namespace MahApps.Metro.Gallery.Pages
{
    /// <summary>
    /// Interaction logic for ColorPickerPage.xaml
    /// </summary>
    public partial class ColorPickerPage : UserControl
    {
        public ColorPickerPage()
        {
            this.InitializeComponent();

            this.PickerExample.Watch(this.Picker,
                                     ColorPickerBase.SelectedColorProperty,
                                     ColorPickerBase.DefaultColorProperty,
                                     ColorPicker.CloseOnSelectedColorChangedProperty,
                                     ColorPicker.AddToRecentColorsTriggerProperty,
                                     IsEnabledProperty);
            this.PickerExample.Watch("Palettes",
                                     this.Picker,
                                     ColorPicker.IsColorPalettesTabVisibleProperty,
                                     ColorPicker.IsAvailableColorPaletteVisibleProperty,
                                     ColorPicker.IsStandardColorPaletteVisibleProperty,
                                     ColorPicker.IsRecentColorPaletteVisibleProperty,
                                     ColorPicker.IsAdvancedTabVisibleProperty);
            WatchTheParts(this.PickerExample, this.Picker);
            this.PickerExample.Watch("Attached",
                                     this.Picker,
                                     TextBoxHelper.WatermarkProperty,
                                     TextBoxHelper.ClearTextButtonProperty);
            this.PickerExample.Watch("Layout",
                                     this.Picker,
                                     WidthProperty,
                                     ColorPicker.DropDownWidthProperty,
                                     ColorPicker.DropDownHeightProperty);

            this.CanvasExample.Watch(this.Canvas,
                                     ColorPickerBase.SelectedColorProperty,
                                     IsEnabledProperty);
            WatchTheParts(this.CanvasExample, this.Canvas);
            this.CanvasExample.Watch("Layout", this.Canvas, WidthProperty);

            this.DropperExample.Watch(this.Dropper,
                                      ColorEyeDropper.SelectedColorProperty,
                                      ContentControl.ContentProperty,
                                      ColorEyeDropper.PreviewImageOuterPixelCountProperty,
                                      IsEnabledProperty);

            // the content of this one is the sample, so it is not an option to type over
            this.DropperContentExample.Watch(this.DropperWithContent,
                                             ColorEyeDropper.SelectedColorProperty,
                                             IsEnabledProperty);
        }

        /// <summary>
        /// The parts of the canvas, which the picker shows behind its second tab.
        /// </summary>
        private static void WatchTheParts(ControlExample example, ColorPickerBase picker)
        {
            example.Watch("Parts",
                          picker,
                          ColorPickerBase.AreRgbChannelsVisibleProperty,
                          ColorPickerBase.AreHsvChannelsVisibleProperty,
                          ColorPickerBase.IsAlphaChannelVisibleProperty,
                          ColorPickerBase.IsColorNameVisibleProperty,
                          ColorPickerBase.IsEyeDropperVisibleProperty);
        }
    }
}
