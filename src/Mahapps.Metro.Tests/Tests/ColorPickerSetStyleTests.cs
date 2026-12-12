// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using MahApps.Metro.Controls;
using MahApps.Metro.Tests.TestHelpers;
using NUnit.Framework;

namespace MahApps.Metro.Tests.Tests
{
    /// <summary>
    /// A box a colour is picked in is the combo box of its set with a swatch and a name where the
    /// one pick would stand, so each of the three sets hands it the outfit of its own combo box and
    /// fills the drop-down behind it with the palettes and the canvas of that set.
    /// </summary>
    [TestFixture]
    public class ColorPickerSetStyleTests : WindowTestFixture<TestWindow>
    {
        [TestCase("MahApps.Styles.ColorPicker.Win10", "MahApps.Styles.ComboBox.Win10")]
        [TestCase("MahApps.Styles.ColorPicker.WinUI", "MahApps.Styles.ComboBox.WinUI")]
        [Description("The picker wears the chrome of the combo box of its own set, so the two stand next to each other in a form the way Windows draws them.")]
        public void ThePickerWearsTheChromeOfItsComboBox(string key, string comboBoxKey)
        {
            var picker = this.Show(key);
            // the picker is typed into, so the box to hold it against is the combo box that can be
            var reference = new ComboBox { Style = (Style)Application.Current.FindResource(comboBoxKey), IsEditable = true };

            Assert.Multiple(() =>
                {
                    Assert.That(picker.Background, Is.SameAs(reference.Background), "the fill");
                    Assert.That(picker.BorderBrush, Is.SameAs(reference.BorderBrush), "the frame");
                    Assert.That(picker.BorderThickness, Is.EqualTo(reference.BorderThickness), "how thick that frame is");
                    Assert.That(picker.MinHeight, Is.EqualTo(reference.MinHeight), "and how tall it is");
                    Assert.That(picker.Padding, Is.EqualTo(reference.Padding), "where what it shows stands in it");
                    Assert.That(ControlsHelper.GetCornerRadius(picker), Is.EqualTo(ControlsHelper.GetCornerRadius(reference)), "its corners");
                    Assert.That(ControlsHelper.GetFocusBorderBrush(picker), Is.SameAs(ControlsHelper.GetFocusBorderBrush(reference)), "the frame with the caret in it");
                    Assert.That(ControlsHelper.GetMouseOverBorderBrush(picker), Is.SameAs(ControlsHelper.GetMouseOverBorderBrush(reference)), "the frame under the pointer");
                    Assert.That(ControlsHelper.GetBottomBorderBrush(picker), Is.SameAs(ControlsHelper.GetBottomBorderBrush(reference)), "the edge along its bottom");
                    Assert.That(ControlsHelper.GetDisabledBorderBrush(picker), Is.SameAs(ControlsHelper.GetDisabledBorderBrush(reference)), "the frame of a picker that is off");
                    Assert.That(TextBoxHelper.GetButtonTemplate(picker), Is.SameAs(TextBoxHelper.GetButtonTemplate(reference)), "and the delete button is the one that box draws");
                });
        }

        [TestCase("MahApps.Styles.ColorPicker", "MahApps.Styles.ComboBox")]
        [TestCase("MahApps.Styles.ColorPicker.Win10", "MahApps.Styles.ComboBox.Win10")]
        [TestCase("MahApps.Styles.ColorPicker.WinUI", "MahApps.Styles.ComboBox.WinUI")]
        [Description("A picker is as tall as the combo box beside it, so a form holding both keeps its rows in line.")]
        public void ThePickerIsAsTallAsItsComboBox(string key, string comboBoxKey)
        {
            Assert.That(this.window, Is.Not.Null);

            var picker = new ColorPicker
                         {
                             Style = (Style)Application.Current.FindResource(key),
                             SelectedColor = Colors.SteelBlue,
                             Width = 280,
                             VerticalAlignment = VerticalAlignment.Top
                         };

            var reference = new ComboBox
                            {
                                Style = (Style)Application.Current.FindResource(comboBoxKey),
                                ItemsSource = new[] { "Steel blue", "Sea green" },
                                SelectedIndex = 0,
                                Width = 280,
                                VerticalAlignment = VerticalAlignment.Top
                            };

            var page = new StackPanel();
            page.Children.Add(picker);
            page.Children.Add(reference);

            this.window!.Content = page;
            this.window.Settle();

            Assert.That(picker.ActualHeight, Is.EqualTo(reference.ActualHeight).Within(0.01));
        }

        [TestCase("MahApps.Styles.ColorPicker", "MahApps.Styles.ComboBox")]
        [TestCase("MahApps.Styles.ColorPicker.Win10", "MahApps.Styles.ComboBox.Win10")]
        [TestCase("MahApps.Styles.ColorPicker.WinUI", "MahApps.Styles.ComboBox.WinUI")]
        [Description("The palettes come up in the drop-down of that set, down to the corners a WinUI flyout is rounded by.")]
        public void ThePalettesComeUpInTheDropDownOfItsSet(string key, string comboBoxKey)
        {
            var picker = this.Show(key);
            var reference = new ComboBox { Style = (Style)Application.Current.FindResource(comboBoxKey) };

            Assert.Multiple(() =>
                {
                    Assert.That(ComboBoxHelper.GetDropDownBackground(picker), Is.SameAs(ComboBoxHelper.GetDropDownBackground(reference)), "what the drop-down is filled with");
                    Assert.That(ComboBoxHelper.GetDropDownBorderBrush(picker), Is.SameAs(ComboBoxHelper.GetDropDownBorderBrush(reference)), "the frame round it");
                    Assert.That(ComboBoxHelper.GetDropDownCornerRadius(picker), Is.EqualTo(ComboBoxHelper.GetDropDownCornerRadius(reference)), "and how it is rounded");
                });
        }

        [TestCase("MahApps.Styles.ColorPicker")]
        [TestCase("MahApps.Styles.ColorPicker.Win10")]
        [TestCase("MahApps.Styles.ColorPicker.WinUI")]
        [Description("The frame of the drop-down reads the control rather than the dictionary, which is what lets a set say anything about it at all.")]
        public void TheDropDownIsFilledByTheControl(string key)
        {
            var picker = this.Show(key);

            var popupBorder = picker.PartOf<Border>("PopupBorder");

            Assert.Multiple(() =>
                {
                    Assert.That(popupBorder.Background, Is.SameAs(ComboBoxHelper.GetDropDownBackground(picker)), "the fill");
                    Assert.That(popupBorder.BorderBrush, Is.SameAs(ComboBoxHelper.GetDropDownBorderBrush(picker)), "the frame");
                    Assert.That(popupBorder.CornerRadius, Is.EqualTo(ComboBoxHelper.GetDropDownCornerRadius(picker)), "and the corners");
                });
        }

        [TestCase("MahApps.Styles.ColorPicker", "MahApps.Styles.ColorPalette.ColorPickerDropDown")]
        [TestCase("MahApps.Styles.ColorPicker.Win10", "MahApps.Styles.ColorPalette.ColorPickerDropDown.Win10")]
        [TestCase("MahApps.Styles.ColorPicker.WinUI", "MahApps.Styles.ColorPalette.ColorPickerDropDown.WinUI")]
        [Description("All five palettes in the drop-down are the palette of that set, the custom one that used to be left out with them.")]
        public void EveryPaletteIsThePaletteOfItsSet(string key, string paletteKey)
        {
            var picker = this.Show(key);
            var palette = (Style)Application.Current.FindResource(paletteKey);

            Assert.Multiple(() =>
                {
                    Assert.That(picker.StandardColorPaletteStyle, Is.SameAs(palette), "the standard colours");
                    Assert.That(picker.AvailableColorPaletteStyle, Is.SameAs(palette), "the ones WPF knows by name");
                    Assert.That(picker.CustomColorPalette01Style, Is.SameAs(palette), "the first custom one");
                    Assert.That(picker.CustomColorPalette02Style, Is.SameAs(palette), "the second");
                    Assert.That(picker.RecentColorPaletteStyle, Is.SameAs(palette), "and the ones picked lately");
                });
        }

        [TestCase("MahApps.Styles.ColorPalette.Win10")]
        [TestCase("MahApps.Styles.ColorPalette.WinUI")]
        [Description("Neither Windows set heads a palette with a filled bar and a frame round the swatches: the name stands over them in plain text.")]
        public void ThePaletteOfAWindowsSetIsHeadedByPlainText(string key)
        {
            var palette = new ColorPalette { Style = (Style)Application.Current.FindResource(key) };

            Assert.Multiple(() =>
                {
                    Assert.That(palette.BorderThickness, Is.EqualTo(new Thickness(0)), "no frame round the swatches");
                    Assert.That(((SolidColorBrush)HeaderedControlHelper.GetHeaderBackground(palette)).Color, Is.EqualTo(Colors.Transparent), "nothing filled behind the name");
                    Assert.That(ControlsHelper.GetContentCharacterCasing(palette), Is.EqualTo(CharacterCasing.Normal), "and that name is not shouted");
                });
        }

        [TestCase("MahApps.Styles.ColorPalette.ColorPickerDropDown.Win10")]
        [TestCase("MahApps.Styles.ColorPalette.ColorPickerDropDown.WinUI")]
        [Description("A palette in the drop-down leaves air under itself so the groups read apart, and that air is left once: the panel it stands in honours its margin, so the frame inside its template must not leave it a second time.")]
        public void TheAirUnderAPaletteIsLeftOnce(string key)
        {
            Assert.That(this.window, Is.Not.Null);

            var palette = new ColorPalette
                          {
                              Style = (Style)Application.Current.FindResource(key),
                              ItemsSource = BuildInColorPalettes.StandardColorsPalette,
                              Width = 280,
                              VerticalAlignment = VerticalAlignment.Top
                          };

            this.window!.Content = palette;
            this.window.Settle();

            var inside = palette.Template?.FindName("ContentSite", palette) as FrameworkElement;

            Assert.Multiple(() =>
                {
                    Assert.That(palette.Margin, Is.EqualTo(new Thickness(0, 0, 0, 12)), "the palette leaves the air");
                    Assert.That(inside?.Margin, Is.EqualTo(new Thickness(0)), "and the frame inside it leaves none of its own");
                });
        }

        [TestCase("MahApps.Styles.ColorPalette")]
        [TestCase("MahApps.Styles.ColorPalette.Win10")]
        [TestCase("MahApps.Styles.ColorPalette.WinUI")]
        [Description("A swatch stands on the checks rather than on the flyout behind it, so a transparent entry reads as transparent and a translucent one shows what it lets through.")]
        public void ASwatchStandsOnTheChecks(string key)
        {
            Assert.That(this.window, Is.Not.Null);

            var palette = new ColorPalette
                          {
                              Style = (Style)Application.Current.FindResource(key),
                              ItemsSource = new[] { Colors.Transparent },
                              Width = 280,
                              VerticalAlignment = VerticalAlignment.Top
                          };

            this.window!.Content = palette;
            this.window.Settle();

            var checks = Application.Current.FindResource("MahApps.Brushes.Tile.Small");
            var frames = palette.FindChildren<Border>(true).ToList();
            var layers = palette.FindChildren<Panel>(true).ToList();

            Assert.Multiple(() =>
                {
                    Assert.That(frames.Any(frame => ReferenceEquals(frame.Background, checks)), Is.True, "the checks should stand behind the colour");
                    Assert.That(layers.Any(layer => layer.Background is SolidColorBrush fill && fill.Color == Colors.Transparent), Is.True, "and the colour on top of them");
                });
        }

        [Test]
        [Description("WinUI rounds what shows a colour by the same number it rounds a control by, so the swatches and the square match the boxes beside them.")]
        public void TheWinUISwatchesAreRoundedByTheSameNumber()
        {
            var radius = Application.Current.FindResource("MahApps.CornerRadius.WinUI.Control");

            var palette = new ColorPalette { Style = (Style)Application.Current.FindResource("MahApps.Styles.ColorPalette.WinUI") };
            var canvas = new ColorCanvas { Style = (Style)Application.Current.FindResource("MahApps.Styles.ColorCanvas.WinUI") };

            Assert.Multiple(() =>
                {
                    Assert.That(ControlsHelper.GetCornerRadius(palette), Is.EqualTo(radius), "the swatches in a palette");
                    Assert.That(ControlsHelper.GetCornerRadius(canvas), Is.EqualTo(radius), "and the square, the preview and the bars on the canvas");
                });
        }

        [TestCase("MahApps.Styles.ColorPicker.Win10", "MahApps.Styles.ColorCanvas.Win10", "MahApps.Styles.TextBox.Win10", "MahApps.Styles.NumericUpDown.Win10")]
        [TestCase("MahApps.Styles.ColorPicker.WinUI", "MahApps.Styles.ColorCanvas.WinUI", "MahApps.Styles.TextBox.WinUI", "MahApps.Styles.NumericUpDown.WinUI")]
        [Description("The canvas in the drop-down is the canvas of that set, and the boxes on it are that set's boxes, so a picker wearing the style brings them along rather than waiting for the set to be merged.")]
        public void TheCanvasAndItsBoxesAreTheOnesOfItsSet(string key, string canvasKey, string textBoxKey, string upDownKey)
        {
            var picker = (Style)Application.Current.FindResource(key);
            var canvas = (Style)Application.Current.FindResource(canvasKey);

            Assert.Multiple(() =>
                {
                    Assert.That(((Style?)picker.Resources[typeof(ColorCanvas)])?.BasedOn, Is.SameAs(canvas), "the canvas the drop-down shows");
                    Assert.That(((Style?)canvas.Resources[typeof(TextBox)])?.BasedOn, Is.SameAs(Application.Current.FindResource(textBoxKey)), "the box the name is typed into");
                    Assert.That(((Style?)canvas.Resources[typeof(NumericUpDown)])?.BasedOn, Is.SameAs(Application.Current.FindResource(upDownKey)), "and the box a channel is typed into");
                });
        }

        [TestCase("MahApps.Styles.ColorCanvas")]
        [TestCase("MahApps.Styles.ColorCanvas.Win10")]
        [TestCase("MahApps.Styles.ColorCanvas.WinUI")]
        [Description("The boxes a channel is typed into stand in one column whatever is written in them, because the widest of them says how wide that column is for all three groups rather than for its own.")]
        public void TheBoxesOnTheCanvasStandInOneColumn(string key)
        {
            Assert.That(this.window, Is.Not.Null);

            var canvas = new ColorCanvas
                         {
                             Style = (Style)Application.Current.FindResource(key),
                             SelectedColor = Colors.SteelBlue,
                             Width = 460,
                             VerticalAlignment = VerticalAlignment.Top
                         };

            this.window!.Content = canvas;
            this.window.Settle();

            var boxes = canvas.FindChildren<NumericUpDown>(true).ToList();
            Assert.That(boxes, Has.Count.GreaterThanOrEqualTo(7), "the canvas should carry a box per channel");

            var left = boxes.Select(box => Math.Round(box.TranslatePoint(new Point(0, 0), canvas).X, 2)).Distinct().ToList();

            Assert.That(left, Has.Count.EqualTo(1), $"the boxes start at {string.Join(", ", left)}");
        }

        [TestCase("MahApps.Styles.ColorEyeDropper.Win10", "MahApps.Styles.ColorCanvas.Win10", "MahApps.Styles.ColorEyeDropper.ColorCanvas.Win10", "MahApps.Styles.Button.Win10")]
        [TestCase("MahApps.Styles.ColorEyeDropper.WinUI", "MahApps.Styles.ColorCanvas.WinUI", "MahApps.Styles.ColorEyeDropper.ColorCanvas.WinUI", "MahApps.Styles.Button.WinUI")]
        [Description("The dropper is the button of its set, and a canvas of that set hands its own dropper to the one standing on it.")]
        public void TheDropperIsTheButtonOfItsSet(string key, string canvasKey, string onTheCanvasKey, string buttonKey)
        {
            var dropper = new ColorEyeDropper { Style = (Style)Application.Current.FindResource(key) };
            var reference = new Button { Style = (Style)Application.Current.FindResource(buttonKey) };

            var canvas = (Style)Application.Current.FindResource(canvasKey);
            var onTheCanvas = (Style?)canvas.Resources["MahApps.Styles.ColorEyeDropper.ColorCanvas"];

            Assert.Multiple(() =>
                {
                    Assert.That(dropper.Background, Is.SameAs(reference.Background), "the fill");
                    Assert.That(dropper.BorderBrush, Is.SameAs(reference.BorderBrush), "the frame");
                    Assert.That(dropper.BorderThickness, Is.EqualTo(reference.BorderThickness), "how thick that frame is");
                    Assert.That(dropper.Foreground, Is.SameAs(reference.Foreground), "the glyph on it");
                    Assert.That(dropper.Padding.Left, Is.EqualTo(reference.Padding.Left), "the air either side of that glyph");
                    Assert.That(dropper.Padding.Right, Is.EqualTo(reference.Padding.Right), "on both sides");
                    // a pipette wants the same air over it as under it, and the frame counts towards that air wherever it draws a line
                    Assert.That(dropper.Padding.Bottom + dropper.BorderThickness.Bottom, Is.EqualTo(dropper.Padding.Top + dropper.BorderThickness.Top), "and the same over it as under it");
                    Assert.That(ControlsHelper.GetBottomBorderBrush(dropper), Is.SameAs(ControlsHelper.GetBottomBorderBrush(reference)), "the edge along the bottom, if that set draws one");
                    Assert.That(ControlsHelper.GetDisabledVisualElementVisibility(dropper), Is.EqualTo(Visibility.Collapsed), "and no veil over one that is off");
                    // the dropper switches the plain dotted rectangle off, so it has to take the ring its button draws instead
                    Assert.That(FocusVisualHelper.GetFocusVisualStyle(dropper), Is.Not.Null.And.SameAs(FocusVisualHelper.GetFocusVisualStyle(reference)), "the ring around it under the keyboard focus");
                    Assert.That(onTheCanvas?.BasedOn, Is.SameAs(Application.Current.FindResource(onTheCanvasKey)), "the canvas should hand its dropper the one of its set");
                });
        }

        [TestCase("MahApps.Styles.ColorCanvas.Win10")]
        [TestCase("MahApps.Styles.ColorCanvas.WinUI")]
        [Description("Brought there with the keyboard, the dropper on a canvas of the two Windows sets draws its ring, and nothing around it cuts the ring away.")]
        public void TheDropperOnACanvasShowsItsRing(string canvasKey)
        {
            Assert.That(this.window, Is.Not.Null);

            var canvas = new ColorCanvas
                         {
                             Style = (Style)Application.Current.FindResource(canvasKey),
                             Width = 480,
                             HorizontalAlignment = HorizontalAlignment.Left,
                             VerticalAlignment = VerticalAlignment.Top
                         };
            this.window!.Content = canvas;
            this.window.Settle();

            var dropper = canvas.FindChild<ColorEyeDropper>("PART_ColorEyeDropper");
            Assert.That(dropper, Is.Not.Null, "the canvas should carry its dropper");

            FakeInput.FocusWithTheKeyboard(dropper!);

            var adorner = AdornerLayer.GetAdornerLayer(dropper!)?.GetAdorners(dropper!)?.FirstOrDefault();
            var ring = adorner is null ? null : VisualTreeHelper.GetChild(adorner, 0) as FrameworkElement;

            Assert.Multiple(() =>
                {
                    Assert.That(FocusVisualHelper.GetIsFocusVisualShown(dropper!), Is.True, "the helper should know the keyboard brought the focus");
                    Assert.That(ring?.FindChildren<Border>(true).Any() ?? false, Is.True, "a ring should stand around the dropper");
                    // the ring lies three units outside the dropper, so a clip that is only the dropper's own size would leave nothing of it
                    var clip = adorner is null ? null : VisualTreeHelper.GetClip(adorner);
                    Assert.That(clip is null || clip.Bounds.Width > dropper!.ActualWidth, Is.True, $"the ring should not be clipped to the dropper, clip {clip?.Bounds}");
                });
        }

        [TestCase("MahApps.Styles.ColorEyeDropper")]
        [TestCase("MahApps.Styles.ColorEyeDropper.Win10")]
        [TestCase("MahApps.Styles.ColorEyeDropper.WinUI")]
        [Description("The pipette stands in the middle of the dropper however tall the row it is stretched into, so the air over it is the air under it.")]
        public void ThePipetteStandsInTheMiddle(string key)
        {
            Assert.That(this.window, Is.Not.Null);

            var dropper = new ColorEyeDropper
                          {
                              Style = (Style)Application.Current.FindResource(key),
                              Width = 60,
                              Height = 60,
                              VerticalAlignment = VerticalAlignment.Top
                          };

            this.window!.Content = dropper;
            this.window.Settle();

            var glyph = dropper.FindChild<Viewbox>(null);
            Assert.That(glyph, Is.Not.Null, "the dropper should draw a pipette");

            var over = glyph!.TranslatePoint(new Point(0, 0), dropper);
            var under = dropper.ActualHeight - (over.Y + glyph.ActualHeight);
            var left = over.X;
            var right = dropper.ActualWidth - (left + glyph.ActualWidth);

            Assert.Multiple(() =>
                {
                    // a device pixel at 125 percent is eight tenths of a unit, and layout rounding spends it at one end or the other
                    Assert.That(under, Is.EqualTo(over.Y).Within(1), $"over {over.Y}, under {under}");
                    Assert.That(right, Is.EqualTo(left).Within(1), $"left {left}, right {right}");
                });
        }

        [Test]
        [Description("The Metro dropper keeps the veil it has always drawn over itself.")]
        public void TheMetroDropperKeepsItsVeil()
        {
            var dropper = new ColorEyeDropper { Style = (Style)Application.Current.FindResource("MahApps.Styles.ColorEyeDropper") };

            Assert.That(ControlsHelper.GetDisabledVisualElementVisibility(dropper), Is.EqualTo(Visibility.Visible));
        }

        [TestCase("MahApps.Styles.ColorPicker.Win10")]
        [TestCase("MahApps.Styles.ColorPicker.WinUI")]
        [Description("The chevron is the one the combo box of that set draws, rather than the filled triangle the Metro picker has.")]
        public void TheChevronIsTheOneOfItsSet(string key)
        {
            var picker = this.Show(key);

            var toggle = picker.PartOf<ToggleButton>("PART_DropDownToggle");

            Assert.That(toggle.Style?.BasedOn, Is.SameAs(Application.Current.FindResource("MahApps.Styles.ToggleButton.ComboBoxDropDown.Win10")));
        }

        [TestCase("MahApps.Styles.ColorPicker")]
        [TestCase("MahApps.Styles.ColorPicker.Win10")]
        [Description("A set that draws no edge of its own says the focus with the frame, the way the picker always has.")]
        public void WithoutAnEdgeTheFrameSaysTheFocus(string key)
        {
            var picker = this.Focused(key);

            Assert.Multiple(() =>
                {
                    Assert.That(Frame(picker).BorderBrush, Is.SameAs(ControlsHelper.GetFocusBorderBrush(picker)), "the frame should take the focus brush");
                    Assert.That(Edge(picker).BorderBrush, Is.Null, "while nothing is drawn along the bottom edge");
                });
        }

        [Test]
        [Description("The WinUI picker says it with that edge instead, and the frame behind it stays the colour it was.")]
        public void TheWinUIEdgeSaysTheFocus()
        {
            var picker = this.Focused("MahApps.Styles.ColorPicker.WinUI");

            Assert.Multiple(() =>
                {
                    Assert.That(Edge(picker).BorderBrush, Is.SameAs(ControlsHelper.GetFocusBorderBrush(picker)), "the bottom edge should take the focus brush");
                    Assert.That(Frame(picker).BorderBrush, Is.SameAs(picker.BorderBrush), "and the frame should be left alone");
                });
        }

        [Test]
        [Description("That edge is two units either way, so a picker with the caret in it is as tall as the one beside it and nothing under it moves.")]
        public void TheWinUIEdgeIsTheSameTwoUnitsEitherWay()
        {
            var idle = this.Show("MahApps.Styles.ColorPicker.WinUI");
            var idleEdge = Edge(idle).BorderThickness;

            var focused = this.Focused("MahApps.Styles.ColorPicker.WinUI");

            Assert.Multiple(() =>
                {
                    Assert.That(idleEdge, Is.EqualTo(new Thickness(0, 0, 0, 2)), "at rest");
                    Assert.That(Edge(focused).BorderThickness, Is.EqualTo(idleEdge), "and with the caret in it");
                });
        }

        [TestCase("MahApps.Styles.ColorPicker.Win10")]
        [TestCase("MahApps.Styles.ColorPicker.WinUI")]
        [Description("A picker of these sets that is switched off says so with its colours rather than with a veil over it.")]
        public void ASwitchedOffPickerSaysSoWithItsColours(string key)
        {
            var picker = this.Show(key);
            picker.IsEnabled = false;
            this.window.Settle();

            Assert.Multiple(() =>
                {
                    Assert.That(ControlsHelper.GetDisabledVisualElementVisibility(picker), Is.EqualTo(Visibility.Collapsed), "no veil");
                    Assert.That(Frame(picker).BorderBrush, Is.SameAs(ControlsHelper.GetDisabledBorderBrush(picker)), "the frame goes grey");
                    Assert.That(Edge(picker).BorderBrush, Is.SameAs(ControlsHelper.GetDisabledBorderBrush(picker)), "and so does the edge along the bottom");
                });
        }

        [Test]
        [Description("The Metro picker keeps the veil it has always drawn over itself.")]
        public void TheMetroPickerKeepsItsVeil()
        {
            var picker = this.Show("MahApps.Styles.ColorPicker");
            picker.IsEnabled = false;
            this.window.Settle();

            var veil = picker.PartOf<Border>("DisabledVisualElement");

            Assert.Multiple(() =>
                {
                    Assert.That(ControlsHelper.GetDisabledVisualElementVisibility(picker), Is.EqualTo(Visibility.Visible));
                    Assert.That(veil.Opacity, Is.EqualTo(0.6).Within(0.001), "and it should be drawn over the picker");
                });
        }

        private ColorPicker Focused(string key)
        {
            var picker = this.Show(key);

            picker.Focus();
            Keyboard.Focus(picker);
            this.window.Settle();

            // a build agent hands the keyboard to one window at a time
            Assume.That(picker.IsKeyboardFocusWithin, Is.True);

            return picker;
        }

        [TestCase("MahApps.Styles.ColorPicker", "MahApps.Styles.TabItem.ColorPicker")]
        [TestCase("MahApps.Styles.ColorPicker.Win10", "MahApps.Styles.TabItem.ColorPicker.Win10")]
        [TestCase("MahApps.Styles.ColorPicker.WinUI", "MahApps.Styles.TabItem.ColorPicker.WinUI")]
        [Description("The tabs of the drop-down go with its tab strip, also where a set hands every other tab a look of its own, which in the WinUI set left the header of the open tab unseen.")]
        public void TheTabsOfTheDropDownGoWithItsStrip(string key, string tabKey)
        {
            Assert.That(this.window, Is.Not.Null);

            var picker = new ColorPicker
                         {
                             Style = (Style)Application.Current.FindResource(key),
                             SelectedColor = Colors.SteelBlue,
                             Width = 280,
                             VerticalAlignment = VerticalAlignment.Top
                         };

            var corner = new Border
                         {
                             Resources = new ResourceDictionary { Source = new Uri("pack://application:,,,/MahApps.Metro;component/Styles/WinUI/Controls.xaml", UriKind.Absolute) },
                             Child = picker
                         };

            this.window!.Content = corner;
            this.window.Settle();

            picker.IsDropDownOpen = true;
            this.window.Settle();

            try
            {
                var tab = picker.PartOf<TabItem>("PART_ColorPalettesTab");

                // the corner merges a copy of its own, so the style is the one found from there
                Assert.That(tab.Style, Is.SameAs(picker.FindResource(tabKey)));
            }
            finally
            {
                picker.IsDropDownOpen = false;
                this.window.Settle();
            }
        }

        [TestCase("MahApps.Styles.ColorPicker")]
        [TestCase("MahApps.Styles.ColorPicker.Win10")]
        [TestCase("MahApps.Styles.ColorPicker.WinUI")]
        [Description("The tabs of the drop-down are laid out the first time it opens as they are every time after, rather than in the black and the size a tab falls back to while it has not found its strip yet, which showed for a moment and then jumped.")]
        public void TheTabsComeUpRightTheFirstTime(string key)
        {
            var picker = this.Show(key);
            var tab = picker.PartOf<TabItem>("PART_ColorPalettesTab");

            // what the tab is measured with the first time, which is what the drop-down first shows
            double? firstHeight = null;
            double? firstFontSize = null;
            Brush? firstForeground = null;
            Thickness? firstPadding = null;
            tab.SizeChanged += (_, _) =>
                {
                    if (firstHeight is null)
                    {
                        firstHeight = tab.ActualHeight;
                        firstFontSize = HeaderedControlHelper.GetHeaderFontSize(tab);
                        firstForeground = HeaderedControlHelper.GetHeaderForeground(tab);
                        firstPadding = tab.Padding;
                    }
                };

            picker.IsDropDownOpen = true;
            this.window.Settle();

            try
            {
                Assert.Multiple(() =>
                    {
                        Assert.That(firstHeight, Is.EqualTo(tab.ActualHeight).Within(0.01), "the height");
                        Assert.That(firstFontSize, Is.EqualTo(HeaderedControlHelper.GetHeaderFontSize(tab)), "the size of the header");
                        Assert.That(firstForeground, Is.SameAs(HeaderedControlHelper.GetHeaderForeground(tab)), "its colour");
                        Assert.That(firstPadding, Is.EqualTo(tab.Padding), "and the room round it");
                    });
            }
            finally
            {
                picker.IsDropDownOpen = false;
                this.window.Settle();
            }
        }

        [TestCase("MahApps.Styles.ColorPicker")]
        [TestCase("MahApps.Styles.ColorPicker.Win10")]
        [TestCase("MahApps.Styles.ColorPicker.WinUI")]
        [Description("The drop-down is laid out before its window shows. WPF sizes and places the window of a popup at the end of that layout, so a layout it put off showed the window for a moment in the top left corner of the screen, where it was made.")]
        public void TheDropDownIsLaidOutBeforeItShows(string key)
        {
            var picker = this.Show(key);
            var popup = picker.PartOf<Popup>("PART_Popup");
            var content = (UIElement)popup.Child;

            bool? laidOutWhenShown = null;
            HwndSourceHook hook = (IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled) =>
                {
                    // WM_SHOWWINDOW, the first time it shows
                    if (msg == 0x0018 && wParam != IntPtr.Zero && laidOutWhenShown is null)
                    {
                        laidOutWhenShown = IsLaidOut(content);
                    }

                    return IntPtr.Zero;
                };
            SourceChangedEventHandler sourceChanged = (_, e) => (e.NewSource as HwndSource)?.AddHook(hook);
            PresentationSource.AddSourceChangedHandler(content, sourceChanged);

            try
            {
                picker.IsDropDownOpen = true;
                this.window.Settle();

                Assert.That(laidOutWhenShown, Is.True);
            }
            finally
            {
                PresentationSource.RemoveSourceChangedHandler(content, sourceChanged);
                picker.IsDropDownOpen = false;
                this.window.Settle();
            }
        }

        private static bool IsLaidOut(DependencyObject element)
        {
            // what is collapsed is never measured, so it never counts as laid out either
            if (element is UIElement { Visibility: Visibility.Collapsed })
            {
                return true;
            }

            if (element is UIElement { IsMeasureValid: false } or UIElement { IsArrangeValid: false })
            {
                return false;
            }

            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(element); i++)
            {
                if (!IsLaidOut(VisualTreeHelper.GetChild(element, i)))
                {
                    return false;
                }
            }

            return true;
        }

        [TestCase("MahApps.Styles.ColorPicker.Win10")]
        [TestCase("MahApps.Styles.ColorPicker.WinUI")]
        [Description("The tab strip of a Windows set stands on the drop-down itself, without the band of the theme background the Metro strip lays behind its headers.")]
        public void TheStripOfAWindowsSetStandsOnTheDropDown(string key)
        {
            var strip = Strip(this.Show(key));

            Assert.That(strip.Background, Is.Null.Or.EqualTo(Brushes.Transparent));
        }

        [TestCase("MahApps.Styles.ColorPicker.Win10")]
        [TestCase("MahApps.Styles.ColorPicker.WinUI")]
        [Description("The swatches of a Windows set stand on whatever is under the palette, in the drop-down the drop-down itself, rather than each on a tile of the theme background, which ran as a darker band behind every row.")]
        public void TheSwatchesStandOnTheDropDown(string key)
        {
            var picker = this.Show(key);
            var palette = new ColorPalette { Style = picker.AvailableColorPaletteStyle, ItemsSource = new[] { Colors.SteelBlue, Colors.Gold } };
            this.window!.Content = palette;
            this.window.Settle();

            var swatch = (ListBoxItem)palette.ItemContainerGenerator.ContainerFromIndex(0);

            Assert.That(swatch, Is.Not.Null, "the palette should have made its swatches");
            Assert.That(swatch.Background, Is.Null.Or.EqualTo(Brushes.Transparent));
        }

        [Test]
        [Description("The Windows 10 tabs are read off the Pivot of UWP: the header showing in the colour of the text, the others in the medium one, a step up under the pointer, and nothing in the accent and nothing under them. They write in the size of the set rather than the 24 of a Pivot, which a drop-down has no room for.")]
        public void TheWindows10TabsAreTheHeadersOfAPivot()
        {
            var strip = Strip(this.Show("MahApps.Styles.ColorPicker.Win10"));

            Assert.Multiple(() =>
                {
                    Assert.That(HeaderedControlHelper.GetHeaderForeground(strip), Is.SameAs(strip.FindResource("MahApps.Brushes.SystemControlForegroundBaseMedium")), "the others");
                    Assert.That(HeaderedControlHelper.GetHeaderForegroundMouseOver(strip), Is.SameAs(strip.FindResource("MahApps.Brushes.SystemControlHighlightAltBaseMediumHigh")), "under the pointer");
                    Assert.That(HeaderedControlHelper.GetHeaderForegroundSelected(strip), Is.SameAs(strip.FindResource("MahApps.Brushes.SystemControlHighlightAltBaseHigh")), "the one showing");
                    Assert.That(TabControlHelper.GetUnderlined(strip), Is.EqualTo(UnderlinedType.None), "nothing under them");
                    Assert.That(HeaderedControlHelper.GetHeaderFontSize(strip), Is.EqualTo((double)strip.FindResource("MahApps.Font.Size.Control.Win10")), "in the size of the set");
                });
        }

        [Test]
        [Description("The WinUI tabs are the SelectorBar of that set, which is what WinUI 3 switches between views with inside a flyout: plain headers and a short bar of the accent under the one showing.")]
        public void TheWinUITabsAreTheSelectorBar()
        {
            var picker = this.Show("MahApps.Styles.ColorPicker.WinUI");
            var strip = Strip(picker);

            Assert.Multiple(() =>
                {
                    Assert.That(BasedOnChain(picker.TabControlStyle!), Does.Contain(picker.FindResource("MahApps.Styles.TabControl.WinUI.SelectorBar")), "the strip");
                    Assert.That(BasedOnChain(picker.TabItemStyle!), Does.Contain(picker.FindResource("MahApps.Styles.TabItem.WinUI.SelectorBar")), "and its tabs");
                    Assert.That(TabControlHelper.GetUnderlined(strip), Is.EqualTo(UnderlinedType.SelectedTabItem), "with the bar under the one showing");
                });
        }

        private static TabControl Strip(ColorPicker picker)
        {
            return picker.PartOf<TabControl>("PART_PopupTabControl");
        }

        private static IEnumerable<Style> BasedOnChain(Style style)
        {
            for (var s = style; s is not null; s = s.BasedOn)
            {
                yield return s;
            }
        }

        private ColorPicker Show(string key)
        {
            Assert.That(this.window, Is.Not.Null);

            var picker = new ColorPicker
                         {
                             Style = (Style)Application.Current.FindResource(key),
                             SelectedColor = Colors.SteelBlue,
                             Width = 280,
                             VerticalAlignment = VerticalAlignment.Top
                         };

            this.window!.Content = picker;
            this.window.Settle();

            return picker;
        }

        private static Border Frame(ColorPicker picker)
        {
            return picker.PartOf<Border>("Border");
        }

        private static Border Edge(ColorPicker picker)
        {
            return picker.PartOf<Border>("BottomEdge");
        }
    }
}
