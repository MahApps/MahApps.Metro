// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls
{
    /// <summary>
    /// A helper class that provides various attached properties for the Expander control.
    /// <see cref="Expander"/>
    /// </summary>
    [StyleTypedProperty(Property = "HeaderUpStyle", StyleTargetType = typeof(ToggleButton))]
    [StyleTypedProperty(Property = "HeaderDownStyle", StyleTargetType = typeof(ToggleButton))]
    [StyleTypedProperty(Property = "HeaderLeftStyle", StyleTargetType = typeof(ToggleButton))]
    [StyleTypedProperty(Property = "HeaderRightStyle", StyleTargetType = typeof(ToggleButton))]
    public static class ExpanderHelper
    {
        public static readonly DependencyProperty ShowToggleButtonProperty
            = DependencyProperty.RegisterAttached("ShowToggleButton",
                                                  typeof(bool),
                                                  typeof(ExpanderHelper),
                                                  new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Helper for getting <see cref="ShowToggleButtonProperty"/> from <paramref name="element"/>.</summary>
        /// <param name="element"><see cref="DependencyObject"/> to read <see cref="ShowToggleButtonProperty"/> from.</param>
        /// <remarks>Gets the value whether the toggle button of the header should be visible or not.</remarks>
        /// <returns>ShowToggleButton property value.</returns>
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        public static bool GetShowToggleButton(DependencyObject element)
        {
            return (bool)element.GetValue(ShowToggleButtonProperty);
        }

        /// <summary>Helper for setting <see cref="ShowToggleButtonProperty"/> on <paramref name="element"/>.</summary>
        /// <param name="element"><see cref="DependencyObject"/> to set <see cref="ShowToggleButtonProperty"/> on.</param>
        /// <param name="value">ShowToggleButton property value.</param>
        /// <remarks>Sets the value whether the toggle button of the header should be visible or not.</remarks>
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        public static void SetShowToggleButton(DependencyObject element, bool value)
        {
            element.SetValue(ShowToggleButtonProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ToggleButtonForegroundProperty
            = DependencyProperty.RegisterAttached("ToggleButtonForeground",
                                                  typeof(Brush),
                                                  typeof(ExpanderHelper),
                                                  new PropertyMetadata(null));

        /// <summary>Helper for getting <see cref="ToggleButtonForegroundProperty"/> from <paramref name="element"/>.</summary>
        /// <param name="element"><see cref="DependencyObject"/> to read <see cref="ToggleButtonForegroundProperty"/> from.</param>
        /// <remarks>Gets the brush the circle and the arrow of the toggle button are drawn with at rest. Left unset, they take the foreground of the header, which is the colour that reads on whatever the header is painted with.</remarks>
        /// <returns>ToggleButtonForeground property value.</returns>
        [Category(AppName.MahApps)]
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        [AttachedPropertyBrowsableForType(typeof(ToggleButton))]
        public static Brush? GetToggleButtonForeground(DependencyObject element)
        {
            return (Brush?)element.GetValue(ToggleButtonForegroundProperty);
        }

        /// <summary>Helper for setting <see cref="ToggleButtonForegroundProperty"/> on <paramref name="element"/>.</summary>
        /// <param name="element"><see cref="DependencyObject"/> to set <see cref="ToggleButtonForegroundProperty"/> on.</param>
        /// <param name="value">ToggleButtonForeground property value.</param>
        /// <remarks>Sets the brush the circle and the arrow of the toggle button are drawn with at rest. Left unset, they take the foreground of the header, which is the colour that reads on whatever the header is painted with.</remarks>
        [Category(AppName.MahApps)]
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        [AttachedPropertyBrowsableForType(typeof(ToggleButton))]
        public static void SetToggleButtonForeground(DependencyObject element, Brush? value)
        {
            element.SetValue(ToggleButtonForegroundProperty, value);
        }

        public static readonly DependencyProperty ToggleButtonForegroundMouseOverProperty
            = DependencyProperty.RegisterAttached("ToggleButtonForegroundMouseOver",
                                                  typeof(Brush),
                                                  typeof(ExpanderHelper),
                                                  new PropertyMetadata(null));

        /// <summary>Helper for getting <see cref="ToggleButtonForegroundMouseOverProperty"/> from <paramref name="element"/>.</summary>
        /// <param name="element"><see cref="DependencyObject"/> to read <see cref="ToggleButtonForegroundMouseOverProperty"/> from.</param>
        /// <remarks>Gets the brush the circle and the arrow of the toggle button are drawn with while the mouse is over the header. Left unset, they keep the colour they have at rest.</remarks>
        /// <returns>ToggleButtonForegroundMouseOver property value.</returns>
        [Category(AppName.MahApps)]
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        [AttachedPropertyBrowsableForType(typeof(ToggleButton))]
        public static Brush? GetToggleButtonForegroundMouseOver(DependencyObject element)
        {
            return (Brush?)element.GetValue(ToggleButtonForegroundMouseOverProperty);
        }

        /// <summary>Helper for setting <see cref="ToggleButtonForegroundMouseOverProperty"/> on <paramref name="element"/>.</summary>
        /// <param name="element"><see cref="DependencyObject"/> to set <see cref="ToggleButtonForegroundMouseOverProperty"/> on.</param>
        /// <param name="value">ToggleButtonForegroundMouseOver property value.</param>
        /// <remarks>Sets the brush the circle and the arrow of the toggle button are drawn with while the mouse is over the header. Left unset, they keep the colour they have at rest.</remarks>
        [Category(AppName.MahApps)]
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        [AttachedPropertyBrowsableForType(typeof(ToggleButton))]
        public static void SetToggleButtonForegroundMouseOver(DependencyObject element, Brush? value)
        {
            element.SetValue(ToggleButtonForegroundMouseOverProperty, value);
        }

        public static readonly DependencyProperty ToggleButtonForegroundPressedProperty
            = DependencyProperty.RegisterAttached("ToggleButtonForegroundPressed",
                                                  typeof(Brush),
                                                  typeof(ExpanderHelper),
                                                  new PropertyMetadata(null));

        /// <summary>Helper for getting <see cref="ToggleButtonForegroundPressedProperty"/> from <paramref name="element"/>.</summary>
        /// <param name="element"><see cref="DependencyObject"/> to read <see cref="ToggleButtonForegroundPressedProperty"/> from.</param>
        /// <remarks>Gets the brush the circle and the arrow of the toggle button are drawn with while the expander is open. Left unset, they keep the colour they have at rest.</remarks>
        /// <returns>ToggleButtonForegroundPressed property value.</returns>
        [Category(AppName.MahApps)]
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        [AttachedPropertyBrowsableForType(typeof(ToggleButton))]
        public static Brush? GetToggleButtonForegroundPressed(DependencyObject element)
        {
            return (Brush?)element.GetValue(ToggleButtonForegroundPressedProperty);
        }

        /// <summary>Helper for setting <see cref="ToggleButtonForegroundPressedProperty"/> on <paramref name="element"/>.</summary>
        /// <param name="element"><see cref="DependencyObject"/> to set <see cref="ToggleButtonForegroundPressedProperty"/> on.</param>
        /// <param name="value">ToggleButtonForegroundPressed property value.</param>
        /// <remarks>Sets the brush the circle and the arrow of the toggle button are drawn with while the expander is open. Left unset, they keep the colour they have at rest.</remarks>
        [Category(AppName.MahApps)]
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        [AttachedPropertyBrowsableForType(typeof(ToggleButton))]
        public static void SetToggleButtonForegroundPressed(DependencyObject element, Brush? value)
        {
            element.SetValue(ToggleButtonForegroundPressedProperty, value);
        }

        public static readonly DependencyProperty ToggleButtonBackgroundProperty
            = DependencyProperty.RegisterAttached("ToggleButtonBackground",
                                                  typeof(Brush),
                                                  typeof(ExpanderHelper),
                                                  new PropertyMetadata(null));

        /// <summary>Helper for getting <see cref="ToggleButtonBackgroundProperty"/> from <paramref name="element"/>.</summary>
        /// <param name="element"><see cref="DependencyObject"/> to read <see cref="ToggleButtonBackgroundProperty"/> from.</param>
        /// <remarks>Gets the brush behind the toggle button of the header at rest. Left unset, nothing is drawn behind it and what shows is the header.</remarks>
        /// <returns>ToggleButtonBackground property value.</returns>
        [Category(AppName.MahApps)]
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        [AttachedPropertyBrowsableForType(typeof(ToggleButton))]
        public static Brush? GetToggleButtonBackground(DependencyObject element)
        {
            return (Brush?)element.GetValue(ToggleButtonBackgroundProperty);
        }

        /// <summary>Helper for setting <see cref="ToggleButtonBackgroundProperty"/> on <paramref name="element"/>.</summary>
        /// <param name="element"><see cref="DependencyObject"/> to set <see cref="ToggleButtonBackgroundProperty"/> on.</param>
        /// <param name="value">ToggleButtonBackground property value.</param>
        /// <remarks>Sets the brush behind the toggle button of the header at rest. Left unset, nothing is drawn behind it and what shows is the header.</remarks>
        [Category(AppName.MahApps)]
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        [AttachedPropertyBrowsableForType(typeof(ToggleButton))]
        public static void SetToggleButtonBackground(DependencyObject element, Brush? value)
        {
            element.SetValue(ToggleButtonBackgroundProperty, value);
        }

        public static readonly DependencyProperty ToggleButtonBackgroundMouseOverProperty
            = DependencyProperty.RegisterAttached("ToggleButtonBackgroundMouseOver",
                                                  typeof(Brush),
                                                  typeof(ExpanderHelper),
                                                  new PropertyMetadata(null));

        /// <summary>Helper for getting <see cref="ToggleButtonBackgroundMouseOverProperty"/> from <paramref name="element"/>.</summary>
        /// <param name="element"><see cref="DependencyObject"/> to read <see cref="ToggleButtonBackgroundMouseOverProperty"/> from.</param>
        /// <remarks>Gets the brush behind the toggle button of the header while the mouse is over it. Left unset, it keeps what it has at rest.</remarks>
        /// <returns>ToggleButtonBackgroundMouseOver property value.</returns>
        [Category(AppName.MahApps)]
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        [AttachedPropertyBrowsableForType(typeof(ToggleButton))]
        public static Brush? GetToggleButtonBackgroundMouseOver(DependencyObject element)
        {
            return (Brush?)element.GetValue(ToggleButtonBackgroundMouseOverProperty);
        }

        /// <summary>Helper for setting <see cref="ToggleButtonBackgroundMouseOverProperty"/> on <paramref name="element"/>.</summary>
        /// <param name="element"><see cref="DependencyObject"/> to set <see cref="ToggleButtonBackgroundMouseOverProperty"/> on.</param>
        /// <param name="value">ToggleButtonBackgroundMouseOver property value.</param>
        /// <remarks>Sets the brush behind the toggle button of the header while the mouse is over it. Left unset, it keeps what it has at rest.</remarks>
        [Category(AppName.MahApps)]
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        [AttachedPropertyBrowsableForType(typeof(ToggleButton))]
        public static void SetToggleButtonBackgroundMouseOver(DependencyObject element, Brush? value)
        {
            element.SetValue(ToggleButtonBackgroundMouseOverProperty, value);
        }

        public static readonly DependencyProperty ToggleButtonBackgroundPressedProperty
            = DependencyProperty.RegisterAttached("ToggleButtonBackgroundPressed",
                                                  typeof(Brush),
                                                  typeof(ExpanderHelper),
                                                  new PropertyMetadata(null));

        /// <summary>Helper for getting <see cref="ToggleButtonBackgroundPressedProperty"/> from <paramref name="element"/>.</summary>
        /// <param name="element"><see cref="DependencyObject"/> to read <see cref="ToggleButtonBackgroundPressedProperty"/> from.</param>
        /// <remarks>Gets the brush behind the toggle button of the header while it is held down. Left unset, it keeps what it has at rest.</remarks>
        /// <returns>ToggleButtonBackgroundPressed property value.</returns>
        [Category(AppName.MahApps)]
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        [AttachedPropertyBrowsableForType(typeof(ToggleButton))]
        public static Brush? GetToggleButtonBackgroundPressed(DependencyObject element)
        {
            return (Brush?)element.GetValue(ToggleButtonBackgroundPressedProperty);
        }

        /// <summary>Helper for setting <see cref="ToggleButtonBackgroundPressedProperty"/> on <paramref name="element"/>.</summary>
        /// <param name="element"><see cref="DependencyObject"/> to set <see cref="ToggleButtonBackgroundPressedProperty"/> on.</param>
        /// <param name="value">ToggleButtonBackgroundPressed property value.</param>
        /// <remarks>Sets the brush behind the toggle button of the header while it is held down. Left unset, it keeps what it has at rest.</remarks>
        [Category(AppName.MahApps)]
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        [AttachedPropertyBrowsableForType(typeof(ToggleButton))]
        public static void SetToggleButtonBackgroundPressed(DependencyObject element, Brush? value)
        {
            element.SetValue(ToggleButtonBackgroundPressedProperty, value);
        }

        public static readonly DependencyProperty HeaderUpStyleProperty
            = DependencyProperty.RegisterAttached(
                "HeaderUpStyle",
                typeof(Style),
                typeof(ExpanderHelper),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>
        /// Gets the toggle button style used for the ExpandDirection Up.
        /// </summary>
        [Category(AppName.MahApps)]
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        public static Style? GetHeaderUpStyle(UIElement element)
        {
            return (Style?)element.GetValue(HeaderUpStyleProperty);
        }

        /// <summary>
        /// Sets the toggle button style used for the ExpandDirection Up.
        /// </summary>
        public static void SetHeaderUpStyle(UIElement element, Style? value)
        {
            element.SetValue(HeaderUpStyleProperty, value);
        }

        public static readonly DependencyProperty HeaderDownStyleProperty
            = DependencyProperty.RegisterAttached(
                "HeaderDownStyle",
                typeof(Style),
                typeof(ExpanderHelper),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>
        /// Gets the toggle button style used for the ExpandDirection Down.
        /// </summary>
        [Category(AppName.MahApps)]
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        public static Style? GetHeaderDownStyle(UIElement element)
        {
            return (Style?)element.GetValue(HeaderDownStyleProperty);
        }

        /// <summary>
        /// Sets the toggle button style used for the ExpandDirection Down.
        /// </summary>
        public static void SetHeaderDownStyle(UIElement element, Style? value)
        {
            element.SetValue(HeaderDownStyleProperty, value);
        }

        public static readonly DependencyProperty HeaderLeftStyleProperty
            = DependencyProperty.RegisterAttached(
                "HeaderLeftStyle",
                typeof(Style),
                typeof(ExpanderHelper),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>
        /// Gets the toggle button style used for the ExpandDirection Left.
        /// </summary>
        [Category(AppName.MahApps)]
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        public static Style? GetHeaderLeftStyle(UIElement element)
        {
            return (Style?)element.GetValue(HeaderLeftStyleProperty);
        }

        /// <summary>
        /// Sets the toggle button style used for the ExpandDirection Left.
        /// </summary>
        public static void SetHeaderLeftStyle(UIElement element, Style? value)
        {
            element.SetValue(HeaderLeftStyleProperty, value);
        }

        public static readonly DependencyProperty HeaderRightStyleProperty
            = DependencyProperty.RegisterAttached(
                "HeaderRightStyle",
                typeof(Style),
                typeof(ExpanderHelper),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>
        /// Gets the toggle button style used for the ExpandDirection Right.
        /// </summary>
        [Category(AppName.MahApps)]
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        public static Style? GetHeaderRightStyle(UIElement element)
        {
            return (Style?)element.GetValue(HeaderRightStyleProperty);
        }

        /// <summary>
        /// Sets the toggle button style used for the ExpandDirection Right.
        /// </summary>
        public static void SetHeaderRightStyle(UIElement element, Style? value)
        {
            element.SetValue(HeaderRightStyleProperty, value);
        }

        /// <summary>
        /// The DependencyProperty for the <see cref="Expander"/>' ExpandStoryboard property.
        ///
        /// If the Storyboard is set, the expanded event applies this to the inner grid.
        /// </summary>
        public static readonly DependencyProperty ExpandStoryboardProperty
            = DependencyProperty.RegisterAttached(
                "ExpandStoryboard",
                typeof(Storyboard),
                typeof(ExpanderHelper),
                new FrameworkPropertyMetadata(null, OnExpandStoryboardPropertyChangedCallback));

        private static void OnExpandStoryboardPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
        {
            if (e.OldValue != e.NewValue && dependencyObject is Expander expander)
            {
                expander.Expanded -= Expander_Expanded;
                expander.ExecuteWhenLoaded(() =>
                    {
                        if (expander.IsExpanded)
                        {
                            var expandSite = GetExpandSite(expander);
                            if (expandSite is null)
                            {
                                return;
                            }

                            expandSite.SetCurrentValue(UIElement.OpacityProperty, 1d);
                            expandSite.SetCurrentValue(UIElement.VisibilityProperty, Visibility.Visible);
                        }
                    });

                if (e.NewValue is Storyboard)
                {
                    expander.Expanded += Expander_Expanded;
                }
            }
        }

        private static void Expander_Expanded(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is Expander expander && Equals(sender, e.OriginalSource))
            {
                var expandSite = GetExpandSite(expander);
                if (expandSite is null)
                {
                    return;
                }

                var storyBoard = GetExpandStoryboard(expander);
                if (storyBoard is null)
                {
                    expandSite.SetCurrentValue(UIElement.OpacityProperty, 1d);
                    return;
                }

                try
                {
                    storyBoard.Begin(expandSite);
                }
                catch (Exception exception)
                {
                    Trace.TraceError($"The storyboard {storyBoard} could not be applied: {exception}");
                }
            }
        }

        /// <summary>
        /// Helper for getting <see cref="ExpandStoryboardProperty"/> from <paramref name="element"/>.
        ///
        /// If the Storyboard is set, the expanded event applies this to the inner grid.
        /// </summary>
        /// <param name="element"><see cref="UIElement"/> to read <see cref="ExpandStoryboardProperty"/> from.</param>
        /// <returns>ExpandStoryboard property value.</returns>
        [Category(AppName.MahApps)]
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        public static Storyboard? GetExpandStoryboard(UIElement element)
        {
            return (Storyboard?)element.GetValue(ExpandStoryboardProperty);
        }

        /// <summary>
        /// Helper for setting <see cref="ExpandStoryboardProperty"/> on <paramref name="element"/>.
        ///
        /// If the Storyboard is set, the expanded event applies this to the inner grid.
        /// </summary>
        /// <param name="element"><see cref="UIElement"/> to set <see cref="ExpandStoryboardProperty"/> on.</param>
        /// <param name="value">ExpandStoryboard property value.</param>
        [Category(AppName.MahApps)]
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        public static void SetExpandStoryboard(UIElement element, Storyboard? value)
        {
            element.SetValue(ExpandStoryboardProperty, value);
        }

        /// <summary>
        /// The DependencyProperty for the <see cref="Expander"/>' CollapseStoryboard property.
        ///
        /// If the Storyboard is set, the collapsed event applies this to the inner grid.
        /// </summary>
        public static readonly DependencyProperty CollapseStoryboardProperty
            = DependencyProperty.RegisterAttached(
                "CollapseStoryboard",
                typeof(Storyboard),
                typeof(ExpanderHelper),
                new FrameworkPropertyMetadata(null, OnCollapseStoryboardPropertyChangedCallback));

        private static void OnCollapseStoryboardPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
        {
            if (e.OldValue != e.NewValue && dependencyObject is Expander expander)
            {
                expander.Collapsed -= Expander_Collapsed;
                expander.ExecuteWhenLoaded(() =>
                    {
                        if (!expander.IsExpanded)
                        {
                            var expandSite = GetExpandSite(expander);
                            if (expandSite is null)
                            {
                                return;
                            }

                            expandSite.SetCurrentValue(UIElement.OpacityProperty, 0d);
                            expandSite.SetCurrentValue(UIElement.VisibilityProperty, Visibility.Collapsed);
                        }
                    });

                if (e.NewValue is Storyboard)
                {
                    expander.Collapsed += Expander_Collapsed;
                }
            }
        }

        private static void Expander_Collapsed(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is Expander expander && Equals(sender, e.OriginalSource))
            {
                var expandSite = GetExpandSite(expander);
                if (expandSite is null)
                {
                    return;
                }

                var storyBoard = GetCollapseStoryboard(expander);
                if (storyBoard is null)
                {
                    expandSite.SetCurrentValue(UIElement.OpacityProperty, 0d);
                    return;
                }

                try
                {
                    storyBoard.Begin(expandSite);
                }
                catch (Exception exception)
                {
                    Trace.TraceError($"The storyboard {storyBoard} could not be applied: {exception}");
                }
            }
        }

        /// <summary>
        /// Helper for getting <see cref="CollapseStoryboardProperty"/> from <paramref name="element"/>.
        ///
        /// If the Storyboard is set, the collapsed event applies this to the inner grid.
        /// </summary>
        /// <param name="element"><see cref="UIElement"/> to read <see cref="CollapseStoryboardProperty"/> from.</param>
        /// <returns>CollapseStoryboard property value.</returns>
        [Category(AppName.MahApps)]
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        public static Storyboard? GetCollapseStoryboard(UIElement element)
        {
            return (Storyboard?)element.GetValue(CollapseStoryboardProperty);
        }

        /// <summary>
        /// Helper for setting <see cref="CollapseStoryboardProperty"/> on <paramref name="element"/>.
        ///
        /// If the Storyboard is set, the collapsed event applies this to the inner grid.
        /// </summary>
        /// <param name="element"><see cref="UIElement"/> to set <see cref="CollapseStoryboardProperty"/> on.</param>
        /// <param name="value">CollapseStoryboard property value.</param>
        [Category(AppName.MahApps)]
        [AttachedPropertyBrowsableForType(typeof(Expander))]
        public static void SetCollapseStoryboard(UIElement element, Storyboard? value)
        {
            element.SetValue(CollapseStoryboardProperty, value);
        }

        /// <summary>Identifies the <see cref="P:ContentSlide"/> attached property.</summary>
        public static readonly DependencyProperty ContentSlideProperty
            = DependencyProperty.RegisterAttached("ContentSlide",
                                                  typeof(double),
                                                  typeof(ExpanderHelper),
                                                  new PropertyMetadata(0d));

        /// <summary>Helper for getting <see cref="ContentSlideProperty"/> from <paramref name="element"/>.</summary>
        /// <param name="element"><see cref="DependencyObject"/> to read <see cref="ContentSlideProperty"/> from.</param>
        /// <remarks>Gets how much of the content area still stands behind the header, as a part of its own size.</remarks>
        /// <returns>ContentSlide property value.</returns>
        [Category(AppName.MahApps)]
        public static double GetContentSlide(DependencyObject element)
        {
            return (double)element.GetValue(ContentSlideProperty);
        }

        /// <summary>Helper for setting <see cref="ContentSlideProperty"/> on <paramref name="element"/>.</summary>
        /// <param name="element"><see cref="DependencyObject"/> to set <see cref="ContentSlideProperty"/> on.</param>
        /// <param name="value">ContentSlide property value.</param>
        /// <remarks>
        /// Sets how much of the content area still stands behind the header, as a part of its own size: 1 is
        /// all of it, 0 is none. The template of the expander moves its content site by that much of its height,
        /// or of its width when it opens sideways, towards the header. A storyboard cannot be told how tall the
        /// content is, so the storyboards of the Windows sets animate this instead of the transform itself.
        /// </remarks>
        [Category(AppName.MahApps)]
        public static void SetContentSlide(DependencyObject element, double value)
        {
            element.SetValue(ContentSlideProperty, value);
        }

        internal static FrameworkElement? GetExpandSite(Expander? expander)
        {
            if (expander is null)
            {
                return null;
            }

            // the site remembered belongs to the template it was found in; once a new template has
            // come, that one is gone and its storyboards would look for their names in it in vain
            var expandSite = GetExpandSiteControl(expander);
            if (expandSite is null || !ReferenceEquals(expander.Template?.FindName("ExpandSite", expander), expandSite))
            {
                expander.ApplyTemplate();
                expandSite = expander.Template?.FindName("ExpandSite", expander) as FrameworkElement;

                SetExpandSiteControl(expander, expandSite);
            }

            return expandSite;
        }

        internal static readonly DependencyProperty ExpandSiteControlProperty
            = DependencyProperty.RegisterAttached(
                "ExpandSiteControl",
                typeof(FrameworkElement),
                typeof(ExpanderHelper),
                new PropertyMetadata(default(FrameworkElement)));

        internal static FrameworkElement? GetExpandSiteControl(UIElement element)
        {
            return (FrameworkElement?)element.GetValue(ExpandSiteControlProperty);
        }

        internal static void SetExpandSiteControl(UIElement element, FrameworkElement? value)
        {
            element.SetValue(ExpandSiteControlProperty, value);
        }
    }
}