// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using JetBrains.Annotations;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls
{
    /// <summary>
    ///     Represents a base-class for time picking.
    /// </summary>
    [TemplatePart(Name = ElementButton, Type = typeof(Button))]
    [TemplatePart(Name = ElementHourHand, Type = typeof(UIElement))]
    [TemplatePart(Name = ElementHourPicker, Type = typeof(Selector))]
    [TemplatePart(Name = ElementMinuteHand, Type = typeof(UIElement))]
    [TemplatePart(Name = ElementSecondHand, Type = typeof(UIElement))]
    [TemplatePart(Name = ElementSecondPicker, Type = typeof(Selector))]
    [TemplatePart(Name = ElementMinutePicker, Type = typeof(Selector))]
    [TemplatePart(Name = ElementNowButton, Type = typeof(Button))]
    [TemplatePart(Name = ElementAmPmSwitcher, Type = typeof(Selector))]
    [TemplatePart(Name = ElementTextBox, Type = typeof(DatePickerTextBox))]
    [TemplatePart(Name = ElementPopup, Type = typeof(Popup))]
    [StyleTypedProperty(Property = nameof(ClockStyle), StyleTargetType = typeof(AnalogClock))]
    [StyleTypedProperty(Property = nameof(NowButtonStyle), StyleTargetType = typeof(Button))]
    [StyleTypedProperty(Property = nameof(PopupStyle), StyleTargetType = typeof(Popup))]
    [DefaultEvent("SelectedDateTimeChanged")]
    public abstract class TimePickerBase : Control
    {
        private const string ElementAmPmSwitcher = "PART_AmPmSwitcher";
        private const string ElementButton = "PART_Button";
        private const string ElementHourHand = "PART_HourHand";
        private const string ElementHourPicker = "PART_HourPicker";
        private const string ElementMinuteHand = "PART_MinuteHand";
        private const string ElementMinutePicker = "PART_MinutePicker";
        private const string ElementNowButton = "PART_NowButton";
        private const string ElementPopup = "PART_Popup";
        private const string ElementSecondHand = "PART_SecondHand";
        private const string ElementSecondPicker = "PART_SecondPicker";
        private const string ElementTextBox = "PART_TextBox";

        private Selector? ampmSwitcher;
        private Button? dropDownButton;
        private Button? nowButton;
        private bool deactivateRangeBaseEvent;
        private bool deactivateTextChangedEvent;
        private bool textInputChanged;
        private UIElement? hourHand;
        protected Selector? hourInput;
        private UIElement? minuteHand;
        private Selector? minuteInput;
        private Popup? popUp;
        private bool disablePopupReopen;
        private UIElement? secondHand;
        private Selector? secondInput;
        protected DatePickerTextBox? textBox;
        protected DateTime? originalSelectedDateTime;

        /// <summary>
        /// This list contains values from 0 to 55 with an interval of 5. It can be used to bind to <see cref="SourceMinutes"/> and <see cref="SourceSeconds"/>.
        /// </summary>
        /// <example>
        /// <code>&lt;MahApps:TimePicker SourceSeconds="{x:Static MahApps:TimePickerBase.IntervalOf5}" /&gt;</code>
        /// <code>&lt;MahApps:DateTimePicker SourceSeconds="{x:Static MahApps:TimePickerBase.IntervalOf5}" /&gt;</code>
        /// </example>
        /// <returns>
        /// Returns a list containing {0, 5, 10, 15, 20, 25, 30, 35, 40, 45, 50, 55}.
        /// </returns>
        public static readonly IEnumerable<int> IntervalOf5 = CreateValueList(5);

        /// <summary>
        /// This list contains values from 0 to 50 with an interval of 10. It can be used to bind to <see cref="SourceMinutes"/> and <see cref="SourceSeconds"/>.
        /// </summary>
        /// <example>
        /// <code>&lt;MahApps:TimePicker SourceSeconds="{x:Static MahApps:TimePickerBase.IntervalOf10}" /&gt;</code>
        /// <code>&lt;MahApps:DateTimePicker SourceSeconds="{x:Static MahApps:TimePickerBase.IntervalOf10}" /&gt;</code>
        /// </example>
        /// <returns>
        /// Returns a list containing {0, 10, 20, 30, 40, 50}.
        /// </returns>
        public static readonly IEnumerable<int> IntervalOf10 = CreateValueList(10);

        /// <summary>
        /// This list contains values from 0 to 45 with an interval of 15. It can be used to bind to <see cref="SourceMinutes"/> and <see cref="SourceSeconds"/>.
        /// </summary>
        /// <example>
        /// <code>&lt;MahApps:TimePicker SourceSeconds="{x:Static MahApps:TimePickerBase.IntervalOf15}" /&gt;</code>
        /// <code>&lt;MahApps:DateTimePicker SourceSeconds="{x:Static MahApps:TimePickerBase.IntervalOf15}" /&gt;</code>
        /// </example>
        /// <returns>
        /// Returns a list containing {0, 15, 30, 45}.
        /// </returns>
        public static readonly IEnumerable<int> IntervalOf15 = CreateValueList(15);

        /// <summary>Identifies the <see cref="SourceHours"/> dependency property.</summary>
        public static readonly DependencyProperty SourceHoursProperty
            = DependencyProperty.Register(nameof(SourceHours),
                                          typeof(IEnumerable<int>),
                                          typeof(TimePickerBase),
                                          new FrameworkPropertyMetadata(Enumerable.Range(0, 24), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, null, CoerceSourceHours));

        [MustUseReturnValue]
        private static object CoerceSourceHours(DependencyObject d, object? basevalue)
        {
            if (d is TimePickerBase timePicker && basevalue is IEnumerable<int> hourList)
            {
                if (timePicker.IsMilitaryTime)
                {
                    if (timePicker.SourceHoursAmPmComparer is not null)
                    {
                        return hourList.Where(i => i > 0 && i <= 12).OrderBy(i => i, timePicker.SourceHoursAmPmComparer);
                    }

                    return hourList.Where(i => i > 0 && i <= 12);
                }

                return hourList.Where(i => i >= 0 && i < 24);
            }

            return Enumerable.Empty<int>();
        }

        /// <summary>
        ///     Gets or sets a collection used to generate the content for selecting the hours.
        /// </summary>
        /// <returns>
        ///     A collection that is used to generate the content for selecting the hours. The default is a list of integer from 0
        ///     to 23 if <see cref="IsMilitaryTime" /> is false or a list of integer from
        ///     1 to 12 otherwise.
        /// </returns>
        [Category("Common")]
        public IEnumerable<int> SourceHours
        {
            get => (IEnumerable<int>)this.GetValue(SourceHoursProperty);
            set => this.SetValue(SourceHoursProperty, value);
        }

        /// <summary>Identifies the <see cref="SourceHoursAmPmComparer"/> dependency property.</summary>
        public static readonly DependencyProperty SourceHoursAmPmComparerProperty
            = DependencyProperty.Register(nameof(SourceHoursAmPmComparer),
                                          typeof(IComparer<int>),
                                          typeof(TimePickerBase),
                                          new FrameworkPropertyMetadata(null, OnSourceHoursAmPmComparerPropertyChanged));

        private static void OnSourceHoursAmPmComparerPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TimePickerBase timePicker && e.OldValue != e.NewValue)
            {
                timePicker.CoerceValue(SourceHoursProperty);
            }
        }

        /// <summary>
        ///     Gets or sets a comparer for the Am/Pm collection used to generate the content for selecting the hours.
        /// </summary>
        [Category("Common")]
        public IComparer<int>? SourceHoursAmPmComparer
        {
            get => (IComparer<int>?)this.GetValue(SourceHoursAmPmComparerProperty);
            set => this.SetValue(SourceHoursAmPmComparerProperty, value);
        }

        /// <summary>Identifies the <see cref="SourceMinutes"/> dependency property.</summary>
        public static readonly DependencyProperty SourceMinutesProperty
            = DependencyProperty.Register(nameof(SourceMinutes),
                                          typeof(IEnumerable<int>),
                                          typeof(TimePickerBase),
                                          new FrameworkPropertyMetadata(Enumerable.Range(0, 60), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, null, CoerceSource60));

        [MustUseReturnValue]
        private static object CoerceSource60(DependencyObject d, object? basevalue)
        {
            if (basevalue is IEnumerable<int> list)
            {
                return list.Where(i => i >= 0 && i < 60);
            }

            return Enumerable.Empty<int>();
        }

        /// <summary>
        ///     Gets or sets a collection used to generate the content for selecting the minutes.
        /// </summary>
        /// <returns>
        ///     A collection that is used to generate the content for selecting the minutes. The default is a list of int from
        ///     0 to 59.
        /// </returns>
        [Category("Common")]
        public IEnumerable<int> SourceMinutes
        {
            get => (IEnumerable<int>)this.GetValue(SourceMinutesProperty);
            set => this.SetValue(SourceMinutesProperty, value);
        }

        /// <summary>Identifies the <see cref="SourceSeconds"/> dependency property.</summary>
        public static readonly DependencyProperty SourceSecondsProperty
            = DependencyProperty.Register(nameof(SourceSeconds),
                                          typeof(IEnumerable<int>),
                                          typeof(TimePickerBase),
                                          new FrameworkPropertyMetadata(Enumerable.Range(0, 60), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, null, CoerceSource60));

        /// <summary>
        ///     Gets or sets a collection used to generate the content for selecting the seconds.
        /// </summary>
        /// <returns>
        ///     A collection that is used to generate the content for selecting the minutes. The default is a list of int from
        ///     0 to 59.
        /// </returns>
        [Category("Common")]
        public IEnumerable<int> SourceSeconds
        {
            get => (IEnumerable<int>)this.GetValue(SourceSecondsProperty);
            set => this.SetValue(SourceSecondsProperty, value);
        }

        /// <summary>Identifies the <see cref="IsDropDownOpen"/> dependency property.</summary>
        public static readonly DependencyProperty IsDropDownOpenProperty
            = DatePicker.IsDropDownOpenProperty.AddOwner(typeof(TimePickerBase),
                                                         new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsDropDownOpenChanged, OnCoerceIsDropDownOpen));

        [MustUseReturnValue]
        private static object? OnCoerceIsDropDownOpen(DependencyObject d, object? baseValue)
        {
            if (d is TimePickerBase tp && !tp.IsEnabled)
            {
                return false;
            }

            return baseValue;
        }

        /// <summary>
        /// IsDropDownOpenProperty property changed handler.
        /// </summary>
        /// <param name="d">DatePicker that changed its IsDropDownOpen.</param>
        /// <param name="e">DependencyPropertyChangedEventArgs.</param>
        private static void OnIsDropDownOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not TimePickerBase tp)
            {
                return;
            }

            bool newValue = (bool)e.NewValue;
            if (tp.popUp != null && tp.popUp.IsOpen != newValue)
            {
                tp.popUp.IsOpen = newValue;
                if (newValue)
                {
                    tp.originalSelectedDateTime = tp.SelectedDateTime;

                    tp.FocusElementAfterIsDropDownOpenChanged();
                }
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether the drop-down for a <see cref="TimePickerBase"/> box is currently
        ///         open.
        /// </summary>
        /// <returns>true if the drop-down is open; otherwise, false. The default is false.</returns>
        public bool IsDropDownOpen
        {
            get => (bool)this.GetValue(IsDropDownOpenProperty);
            set => this.SetValue(IsDropDownOpenProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// This method is invoked when the <see cref="IsDropDownOpenProperty"/> changes.
        /// </summary>
        protected virtual void FocusElementAfterIsDropDownOpenChanged()
        {
            // noting here
        }

        /// <summary>Identifies the <see cref="IsClockVisible"/> dependency property.</summary>
        public static readonly DependencyProperty IsClockVisibleProperty
            = DependencyProperty.Register(nameof(IsClockVisible),
                                          typeof(bool),
                                          typeof(TimePickerBase),
                                          new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>
        ///     Gets or sets a value indicating whether the clock of this control is visible in the user interface (UI). This is a
        ///     dependency property.
        /// </summary>
        /// <remarks>
        ///     If this value is set to false then <see cref="Orientation" /> is set to
        ///     <see cref="System.Windows.Controls.Orientation.Vertical" />
        /// </remarks>
        /// <returns>
        ///     true if the clock is visible; otherwise, false. The default value is true.
        /// </returns>
        [Category("Appearance")]
        public bool IsClockVisible
        {
            get => (bool)this.GetValue(IsClockVisibleProperty);
            set => this.SetValue(IsClockVisibleProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <see cref="IsReadOnly"/> dependency property.</summary>
        public static readonly DependencyProperty IsReadOnlyProperty
            = DependencyProperty.Register(nameof(IsReadOnly),
                                          typeof(bool),
                                          typeof(TimePickerBase),
                                          new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>
        ///     Gets or sets a value indicating whether the contents of the <see cref="TimePickerBase" /> are not editable.
        /// </summary>
        /// <returns>
        ///     true if the <see cref="TimePickerBase" /> is read-only; otherwise, false. The default is false.
        /// </returns>
        public bool IsReadOnly
        {
            get => (bool)this.GetValue(IsReadOnlyProperty);
            set => this.SetValue(IsReadOnlyProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <see cref="HandVisibility"/> dependency property.</summary>
        public static readonly DependencyProperty HandVisibilityProperty
            = DependencyProperty.Register(nameof(HandVisibility),
                                          typeof(TimePartVisibility),
                                          typeof(TimePickerBase),
                                          new PropertyMetadata(TimePartVisibility.All, OnHandVisibilityChanged));

        private static void OnHandVisibilityChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((TimePickerBase)d).SetHandVisibility((TimePartVisibility)e.NewValue);
        }

        /// <summary>
        ///     Gets or sets a value indicating the visibility of the clock hands in the user interface (UI).
        /// </summary>
        /// <returns>
        ///     The visibility definition of the clock hands. The default is <see cref="TimePartVisibility.All" />.
        /// </returns>
        [Category("Appearance")]
        [DefaultValue(TimePartVisibility.All)]
        public TimePartVisibility HandVisibility
        {
            get => (TimePartVisibility)this.GetValue(HandVisibilityProperty);
            set => this.SetValue(HandVisibilityProperty, value);
        }

        /// <summary>Identifies the <see cref="ClockSize"/> dependency property.</summary>
        public static readonly DependencyProperty ClockSizeProperty
            = DependencyProperty.Register(nameof(ClockSize),
                                          typeof(double),
                                          typeof(TimePickerBase),
                                          new PropertyMetadata(120d));

        /// <summary>
        /// Gets or sets how large the clock in the drop-down is drawn. The face scales with it, so
        /// one number is the whole of it.
        /// </summary>
        /// <remarks>
        /// The size lives here and not as a <see cref="FrameworkElement.Width"/> in
        /// <see cref="ClockStyle"/>, because the template hands it to the clock and what a template
        /// sets on one of its own elements beats what a style sets on it.
        /// </remarks>
        [Category("Appearance")]
        [DefaultValue(120d)]
        public double ClockSize
        {
            get => (double)this.GetValue(ClockSizeProperty);
            set => this.SetValue(ClockSizeProperty, value);
        }

        /// <summary>Identifies the <see cref="ClockStyle"/> dependency property.</summary>
        public static readonly DependencyProperty ClockStyleProperty
            = DependencyProperty.Register(nameof(ClockStyle),
                                          typeof(Style),
                                          typeof(TimePickerBase),
                                          new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the style of the clock in the drop-down. Left alone, the clock wears the one
        /// the theme gives it. The size is <see cref="ClockSize"/> either way.
        /// </summary>
        public Style? ClockStyle
        {
            get => (Style?)this.GetValue(ClockStyleProperty);
            set => this.SetValue(ClockStyleProperty, value);
        }

        /// <summary>Identifies the <see cref="NowButtonStyle"/> dependency property.</summary>
        public static readonly DependencyProperty NowButtonStyleProperty
            = DependencyProperty.Register(nameof(NowButtonStyle),
                                          typeof(Style),
                                          typeof(TimePickerBase),
                                          new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the style of the button in the drop-down that puts the picker on the here
        /// and now.
        /// </summary>
        public Style? NowButtonStyle
        {
            get => (Style?)this.GetValue(NowButtonStyleProperty);
            set => this.SetValue(NowButtonStyleProperty, value);
        }

        /// <summary>Identifies the <see cref="PopupStyle"/> dependency property.</summary>
        public static readonly DependencyProperty PopupStyleProperty
            = DependencyProperty.Register(nameof(PopupStyle),
                                          typeof(Style),
                                          typeof(TimePickerBase),
                                          new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the style of the drop-down, which is where its placement, its offsets and
        /// the room it is allowed to take come from.
        /// </summary>
        /// <remarks>
        /// A style of your own stands on <c>MahApps.Styles.Popup.TimePickerBase</c>, since that one
        /// carries what a drop-down needs to behave like one.
        /// </remarks>
        public Style? PopupStyle
        {
            get => (Style?)this.GetValue(PopupStyleProperty);
            set => this.SetValue(PopupStyleProperty, value);
        }

        /// <summary>Identifies the <see cref="Culture"/> dependency property.</summary>
        /// <summary>Identifies the <see cref="IsNowButtonVisible"/> dependency property.</summary>
        public static readonly DependencyProperty IsNowButtonVisibleProperty
            = DependencyProperty.Register(nameof(IsNowButtonVisible),
                                          typeof(bool),
                                          typeof(TimePickerBase),
                                          new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>
        /// Gets or sets whether the drop-down carries a button that puts the picker on the here and
        /// now, the time of day along with the date.
        /// </summary>
        public bool IsNowButtonVisible
        {
            get => (bool)this.GetValue(IsNowButtonVisibleProperty);
            set => this.SetValue(IsNowButtonVisibleProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <see cref="NowButtonContent"/> dependency property.</summary>
        public static readonly DependencyProperty NowButtonContentProperty
            = DependencyProperty.Register(nameof(NowButtonContent),
                                          typeof(object),
                                          typeof(TimePickerBase),
                                          new PropertyMetadata("Now"));

        /// <summary>
        /// Gets or sets what that button reads, which is a word worth translating.
        /// </summary>
        public object? NowButtonContent
        {
            get => this.GetValue(NowButtonContentProperty);
            set => this.SetValue(NowButtonContentProperty, value);
        }

        public static readonly DependencyProperty CultureProperty
            = DependencyProperty.Register(nameof(Culture),
                                          typeof(CultureInfo),
                                          typeof(TimePickerBase),
                                          new PropertyMetadata(null, OnCultureChanged));

        private static void OnCultureChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var timePartPickerBase = (TimePickerBase)d;

            timePartPickerBase.Language = e.NewValue is CultureInfo info ? XmlLanguage.GetLanguage(info.IetfLanguageTag) : XmlLanguage.Empty;

            timePartPickerBase.ApplyCulture();
        }

        /// <summary>
        ///     Gets or sets a value indicating the culture to be used in string formatting operations.
        /// </summary>
        [Category("Behavior")]
        [DefaultValue(null)]
        public CultureInfo? Culture
        {
            get => (CultureInfo?)this.GetValue(CultureProperty);
            set => this.SetValue(CultureProperty, value);
        }

        /// <summary>Identifies the <see cref="PickerVisibility"/> dependency property.</summary>
        public static readonly DependencyProperty PickerVisibilityProperty
            = DependencyProperty.Register(nameof(PickerVisibility),
                                          typeof(TimePartVisibility),
                                          typeof(TimePickerBase),
                                          new PropertyMetadata(TimePartVisibility.All, OnPickerVisibilityChanged));

        private static void OnPickerVisibilityChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((TimePickerBase)d).SetPickerVisibility((TimePartVisibility)e.NewValue);
        }

        /// <summary>
        ///     Gets or sets a value indicating the visibility of the selectable date-time-parts in the user interface (UI).
        /// </summary>
        /// <returns>
        ///     visibility definition of the selectable date-time-parts. The default is <see cref="TimePartVisibility.All" />.
        /// </returns>
        [Category("Appearance")]
        [DefaultValue(TimePartVisibility.All)]
        public TimePartVisibility PickerVisibility
        {
            get => (TimePartVisibility)this.GetValue(PickerVisibilityProperty);
            set => this.SetValue(PickerVisibilityProperty, value);
        }

        public static readonly RoutedEvent SelectedDateTimeChangedEvent
            = EventManager.RegisterRoutedEvent(nameof(SelectedDateTimeChanged),
                                               RoutingStrategy.Bubble,
                                               typeof(RoutedPropertyChangedEventHandler<DateTime?>),
                                               typeof(TimePickerBase));

        /// <summary>
        ///     Occurs when the <see cref="SelectedDateTime" /> property is changed.
        /// </summary>
        public event RoutedPropertyChangedEventHandler<DateTime?> SelectedDateTimeChanged
        {
            add => this.AddHandler(SelectedDateTimeChangedEvent, value);
            remove => this.RemoveHandler(SelectedDateTimeChangedEvent, value);
        }

        /// <summary>Identifies the <see cref="DateTimeValidationError"/> routed event.</summary>
        public static readonly RoutedEvent DateTimeValidationErrorEvent
            = EventManager.RegisterRoutedEvent(nameof(DateTimeValidationError),
                                               RoutingStrategy.Bubble,
                                               typeof(EventHandler<DateTimeValidationErrorEventArgs>),
                                               typeof(TimePickerBase));

        /// <summary>
        ///     Occurs when what was typed into the field cannot be read as a date and a time.
        /// </summary>
        /// <remarks>
        /// The picker keeps its <see cref="SelectedDateTime"/> and writes it back into the field, so
        /// this event is the only sign that something unreadable was typed. An emptied field clears
        /// the value and raises nothing.
        /// </remarks>
        public event EventHandler<DateTimeValidationErrorEventArgs> DateTimeValidationError
        {
            add => this.AddHandler(DateTimeValidationErrorEvent, value);
            remove => this.RemoveHandler(DateTimeValidationErrorEvent, value);
        }

        /// <summary>
        /// Raises <see cref="DateTimeValidationError"/> for text that would not parse. An empty field
        /// is somebody clearing the value rather than a typo, so it goes through without an event.
        /// </summary>
        protected void RaiseDateTimeValidationErrorEvent(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            this.RaiseEvent(new DateTimeValidationErrorEventArgs(DateTimeValidationErrorEvent, this, text));
        }

        /// <summary>Identifies the <see cref="SelectedDateTime"/> dependency property.</summary>
        public static readonly DependencyProperty SelectedDateTimeProperty
            = DependencyProperty.Register(nameof(SelectedDateTime),
                                          typeof(DateTime?),
                                          typeof(TimePickerBase),
                                          new FrameworkPropertyMetadata(default(DateTime?), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedDateTimeChanged));

        private static void OnSelectedDateTimeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var timePartPickerBase = (TimePickerBase)d;

            // The time of day is this value without its date, so it follows the value itself,
            // the paths included that the guard below keeps away from the parts of the control.
            timePartPickerBase.SetCurrentValue(SelectedTimeProperty, (e.NewValue as DateTime?)?.TimeOfDay);

            if (timePartPickerBase.deactivateRangeBaseEvent)
            {
                return;
            }

            timePartPickerBase.OnSelectedDateTimeChanged(e.OldValue as DateTime?, e.NewValue as DateTime?);

            timePartPickerBase.WriteValueToTextBox();

            timePartPickerBase.RaiseSelectedDateTimeChangedEvent(e.OldValue as DateTime?, e.NewValue as DateTime?);
        }

        /// <summary>
        ///     Gets or sets the currently selected date and time.
        /// </summary>
        /// <returns>
        ///     The date and time which is currently selected. The default is null.
        /// </returns>
        public DateTime? SelectedDateTime
        {
            get => (DateTime?)this.GetValue(SelectedDateTimeProperty);
            set => this.SetValue(SelectedDateTimeProperty, value);
        }

        /// <summary>Identifies the <see cref="SelectedTime"/> dependency property.</summary>
        public static readonly DependencyProperty SelectedTimeProperty
            = DependencyProperty.Register(nameof(SelectedTime),
                                          typeof(TimeSpan?),
                                          typeof(TimePickerBase),
                                          new FrameworkPropertyMetadata(default(TimeSpan?), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedTimeChanged));

        private static void OnSelectedTimeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var timePartPickerBase = (TimePickerBase)d;

            if (e.NewValue is not TimeSpan time)
            {
                timePartPickerBase.SetCurrentValue(SelectedDateTimeProperty, null);
                return;
            }

            // The day this time of day belongs to is the one already selected. Without one it is
            // today and without a kind, which is what the drop-down and the text box produce.
            var date = timePartPickerBase.SelectedDateTime ?? DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified);

            timePartPickerBase.SetCurrentValue(SelectedDateTimeProperty, date.Date + time);
        }

        /// <summary>
        ///     Gets or sets the currently selected time of day, which is <see cref="SelectedDateTime"/>
        ///     without the day it falls on.
        /// </summary>
        /// <remarks>
        /// The two follow each other, so a model that keeps a <see cref="TimeSpan"/> can be bound
        /// here and needs no converter on the way. Set, this one keeps the day that is already
        /// selected and puts its own time on it, or settles on today where there is none; a value
        /// past a day takes the date along, the way adding it to that day would. Null clears the
        /// selection.
        /// </remarks>
        /// <returns>
        ///     The time of day which is currently selected. The default is null.
        /// </returns>
        public TimeSpan? SelectedTime
        {
            get => (TimeSpan?)this.GetValue(SelectedTimeProperty);
            set => this.SetValue(SelectedTimeProperty, value);
        }

        /// <summary>Identifies the <see cref="SelectedTimeFormat"/> dependency property.</summary>
        public static readonly DependencyProperty SelectedTimeFormatProperty
            = DependencyProperty.Register(nameof(SelectedTimeFormat),
                                          typeof(TimePickerFormat),
                                          typeof(TimePickerBase),
                                          new PropertyMetadata(TimePickerFormat.Long, OnSelectedTimeFormatChanged));

        /// <summary>
        /// Gets or sets the format that is used to display the selected time.
        /// </summary>
        [Category("Appearance")]
        [DefaultValue(TimePickerFormat.Long)]
        public TimePickerFormat SelectedTimeFormat
        {
            get => (TimePickerFormat)this.GetValue(SelectedTimeFormatProperty);
            set => this.SetValue(SelectedTimeFormatProperty, value);
        }

        /// <summary>Identifies the <see cref="SelectedDateTimeFormat"/> dependency property.</summary>
        public static readonly DependencyProperty SelectedDateTimeFormatProperty
            = DependencyProperty.Register(nameof(SelectedDateTimeFormat),
                                          typeof(string),
                                          typeof(TimePickerBase),
                                          new PropertyMetadata(null, OnSelectedDateTimeFormatChanged));

        private static void OnSelectedDateTimeFormatChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TimePickerBase timePartPickerBase)
            {
                timePartPickerBase.WriteValueToTextBox();
            }
        }

        /// <summary>
        /// Gets or sets the format the field writes its value in and reads it back from, for example
        /// <c>dd.MM.yyyy HH:mm</c>. Set, it has the first word over <see cref="SelectedTimeFormat"/>
        /// and, on a <see cref="DateTimePicker"/>, over its <c>SelectedDateFormat</c>; left alone,
        /// those two go on saying what the field looks like.
        /// </summary>
        /// <remarks>
        /// The drop-down is untouched by it: what the hour, minute and second lists read is
        /// <see cref="HoursItemStringFormat"/> and the two beside it. Typing stays as forgiving as it
        /// is without a format, because anything the culture can make sense of is still accepted.
        /// </remarks>
        [Category("Appearance")]
        [DefaultValue(null)]
        public string? SelectedDateTimeFormat
        {
            get => (string?)this.GetValue(SelectedDateTimeFormatProperty);
            set => this.SetValue(SelectedDateTimeFormatProperty, value);
        }

        /// <summary>Identifies the <see cref="HoursItemStringFormat"/> dependency property.</summary>
        public static readonly DependencyProperty HoursItemStringFormatProperty
            = DependencyProperty.Register(nameof(HoursItemStringFormat),
                                          typeof(string),
                                          typeof(TimePickerBase),
                                          new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Gets or sets a composite string that specifies how to format the hour items.
        /// </summary>
        public string? HoursItemStringFormat
        {
            get => (string?)this.GetValue(HoursItemStringFormatProperty);
            set => this.SetValue(HoursItemStringFormatProperty, value);
        }

        /// <summary>Identifies the <see cref="MinutesItemStringFormat"/> dependency property.</summary>
        public static readonly DependencyProperty MinutesItemStringFormatProperty
            = DependencyProperty.Register(nameof(MinutesItemStringFormat),
                                          typeof(string),
                                          typeof(TimePickerBase),
                                          new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Gets or sets a composite string that specifies how to format the minute items.
        /// </summary>
        public string? MinutesItemStringFormat
        {
            get => (string?)this.GetValue(MinutesItemStringFormatProperty);
            set => this.SetValue(MinutesItemStringFormatProperty, value);
        }

        /// <summary>Identifies the <see cref="SecondsItemStringFormat"/> dependency property.</summary>
        public static readonly DependencyProperty SecondsItemStringFormatProperty
            = DependencyProperty.Register(nameof(SecondsItemStringFormat),
                                          typeof(string),
                                          typeof(TimePickerBase),
                                          new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Gets or sets a composite string that specifies how to format the second items.
        /// </summary>
        public string? SecondsItemStringFormat
        {
            get => (string?)this.GetValue(SecondsItemStringFormatProperty);
            set => this.SetValue(SecondsItemStringFormatProperty, value);
        }

        #region Do not change order of fields inside this region

        /// <summary>
        /// This readonly dependency property is to control whether to show the date-picker (in case of <see cref="DateTimePicker"/>) or hide it (in case of <see cref="TimePicker"/>.
        /// </summary>
        private static readonly DependencyPropertyKey IsDatePickerVisiblePropertyKey
            = DependencyProperty.RegisterReadOnly(nameof(IsDatePickerVisible),
                                                  typeof(bool),
                                                  typeof(TimePickerBase),
                                                  new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Identifies the <see cref="IsDatePickerVisible"/> dependency property.</summary>
        [SuppressMessage("StyleCop.CSharp.OrderingRules", "SA1202:ElementsMustBeOrderedByAccess", Justification = "Otherwise we have \"Static member initializer refers to static member below or in other type part\" and thus resulting in having \"null\" as value")]
        public static readonly DependencyProperty IsDatePickerVisibleProperty = IsDatePickerVisiblePropertyKey.DependencyProperty;

        /// <summary>
        /// Gets or sets a value indicating whether the date can be selected or not. This property is read-only.
        /// </summary>
        public bool IsDatePickerVisible
        {
            get => (bool)this.GetValue(IsDatePickerVisibleProperty);
            protected set => this.SetValue(IsDatePickerVisiblePropertyKey, BooleanBoxes.Box(value));
        }

        #endregion

        public void Clear()
        {
            this.SetCurrentValue(SelectedDateTimeProperty, null);
            this.WriteValueToTextBox();
        }

        static TimePickerBase()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TimePickerBase), new FrameworkPropertyMetadata(typeof(TimePickerBase)));
            EventManager.RegisterClassHandler(typeof(TimePickerBase), GotFocusEvent, new RoutedEventHandler(OnGotFocus));
            VerticalContentAlignmentProperty.OverrideMetadata(typeof(TimePickerBase), new FrameworkPropertyMetadata(VerticalAlignment.Center));
            LanguageProperty.OverrideMetadata(typeof(TimePickerBase), new FrameworkPropertyMetadata(OnLanguageChanged));
            IsEnabledProperty.OverrideMetadata(typeof(TimePickerBase), new UIPropertyMetadata(OnIsEnabledChanged));
        }

        protected TimePickerBase()
        {
            this.SetCurrentValue(SourceHoursAmPmComparerProperty, new AmPmComparer());

            Mouse.AddPreviewMouseDownOutsideCapturedElementHandler(this, this.OutsideCapturedElementHandler);
        }

        private static void OnLanguageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var timePartPickerBase = (TimePickerBase)d;

            timePartPickerBase.Language = e.NewValue as XmlLanguage ?? XmlLanguage.Empty;

            timePartPickerBase.ApplyCulture();
        }

        private static void OnIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TimePickerBase tp)
            {
                tp.CoerceValue(IsDropDownOpenProperty);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether the <see cref="DateTimeFormatInfo.AMDesignator" /> that is specified by the
        ///     <see cref="CultureInfo" />
        ///     set by the <see cref="Culture" /> (<see cref="FrameworkElement.Language" /> if null) has not a value.
        /// </summary>
        public bool IsMilitaryTime
        {
            get
            {
                var dateTimeFormat = this.SpecificCultureInfo.DateTimeFormat;
                return !string.IsNullOrEmpty(dateTimeFormat.AMDesignator) && (dateTimeFormat.ShortTimePattern.Contains("h") || dateTimeFormat.LongTimePattern.Contains("h"));
            }
        }

        /// <summary>
        /// The culture the picker reads and writes its dates and times in. <see cref="Culture"/> has
        /// the first word, then a language somebody set or passed down the tree, and failing both the
        /// culture of the thread.
        /// </summary>
        /// <remarks>
        /// That last step is there because <see cref="FrameworkElement.Language"/> starts out at en-US
        /// whatever the thread is set to, while the date controls WPF brings along go by the thread.
        /// Going by the language alone left a picker showing an American date next to a DatePicker
        /// showing a German one, in the same window and with nothing to tell them apart.
        /// </remarks>
        protected CultureInfo SpecificCultureInfo
        {
            get
            {
                if (this.Culture is not null)
                {
                    return this.Culture;
                }

                return DependencyPropertyHelper.GetValueSource(this, LanguageProperty).BaseValueSource == BaseValueSource.Default
                    ? CultureInfo.CurrentCulture
                    : this.Language.GetSpecificCulture();
            }
        }

        /// <summary>
        ///     When overridden in a derived class, is invoked whenever application code or internal processes call
        ///     <see cref="M:System.Windows.FrameworkElement.ApplyTemplate" />.
        /// </summary>
        public override void OnApplyTemplate()
        {
            this.UnSubscribeEvents();

            base.OnApplyTemplate();

            this.popUp = this.GetTemplateChild(ElementPopup) as Popup;

            this.dropDownButton = this.GetTemplateChild(ElementButton) as Button;
            this.nowButton = this.GetTemplateChild(ElementNowButton) as Button;
            this.hourInput = this.GetTemplateChild(ElementHourPicker) as Selector;
            this.minuteInput = this.GetTemplateChild(ElementMinutePicker) as Selector;
            this.secondInput = this.GetTemplateChild(ElementSecondPicker) as Selector;
            // The clock draws its own hands and hides them itself. These three are looked up for
            // a template written before it was a control of its own, which still has them.
            this.hourHand = this.GetTemplateChild(ElementHourHand) as FrameworkElement;
            this.ampmSwitcher = this.GetTemplateChild(ElementAmPmSwitcher) as Selector;
            this.minuteHand = this.GetTemplateChild(ElementMinuteHand) as FrameworkElement;
            this.secondHand = this.GetTemplateChild(ElementSecondHand) as FrameworkElement;
            this.textBox = this.GetTemplateChild(ElementTextBox) as DatePickerTextBox;

            this.SetHandVisibility(this.HandVisibility);
            this.SetPickerVisibility(this.PickerVisibility);

            this.SetHourPartValues(this.SelectedDateTime.GetValueOrDefault().TimeOfDay);
            this.WriteValueToTextBox();

            this.SetDefaultTimeOfDayValues();
            this.SubscribeEvents();
            this.ApplyCulture();
        }

        protected virtual void ApplyCulture()
        {
            this.deactivateRangeBaseEvent = true;
            try
            {
                if (this.ampmSwitcher != null)
                {
                    this.ampmSwitcher.Items.Clear();
                    if (!string.IsNullOrEmpty(this.SpecificCultureInfo.DateTimeFormat.AMDesignator))
                    {
                        this.ampmSwitcher.Items.Add(this.SpecificCultureInfo.DateTimeFormat.AMDesignator);
                    }

                    if (!string.IsNullOrEmpty(this.SpecificCultureInfo.DateTimeFormat.PMDesignator))
                    {
                        this.ampmSwitcher.Items.Add(this.SpecificCultureInfo.DateTimeFormat.PMDesignator);
                    }
                }

                this.SetAmPmVisibility();

                this.CoerceValue(SourceHoursProperty);

                if (this.SelectedDateTime.HasValue)
                {
                    this.SetHourPartValues(this.SelectedDateTime.Value.TimeOfDay);
                }

                this.SetDefaultTimeOfDayValues();
            }
            finally
            {
                this.deactivateRangeBaseEvent = false;
            }

            this.WriteValueToTextBox();
        }

        protected Binding GetBinding(DependencyProperty property, BindingMode bindingMode = BindingMode.Default)
        {
            return new Binding(property.Name) { Source = this, Mode = bindingMode };
        }

        protected virtual string? GetValueForTextBox()
        {
            var format = this.SelectedDateTimeFormat;
            if (string.IsNullOrEmpty(format))
            {
                format = this.SelectedTimeFormat == TimePickerFormat.Long ? string.Intern(this.SpecificCultureInfo.DateTimeFormat.LongTimePattern) : string.Intern(this.SpecificCultureInfo.DateTimeFormat.ShortTimePattern);
            }

            var valueForTextBox = this.SelectedDateTime?.ToString(format, this.SpecificCultureInfo);
            return valueForTextBox;
        }

        /// <summary>
        /// Reads a date and a time out of whatever is in the field. A <see cref="SelectedDateTimeFormat"/>
        /// is tried first, so a value the field wrote itself always reads back; what the culture makes
        /// of the text is the fallback, so a format costs nothing in what may be typed.
        /// </summary>
        protected bool TryParseValueFromTextBox(DateTimeStyles styles, out DateTime result)
        {
            var text = this.textBox?.Text;

            var format = this.SelectedDateTimeFormat;
            if (!string.IsNullOrEmpty(format)
                && DateTime.TryParseExact(text, format, this.SpecificCultureInfo, styles, out result))
            {
                return true;
            }

            return DateTime.TryParse(text, this.SpecificCultureInfo, styles, out result);
        }

        protected virtual void ClockSelectedTimeChanged()
        {
            var time = this.GetSelectedTimeFromGUI() ?? TimeSpan.Zero;

            // Today's date, but without a kind: the calendar and the text box both produce
            // Unspecified, and DateTime.Today would make this the one path yielding Local.
            var date = this.SelectedDateTime ?? DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified);

            this.SetCurrentValue(SelectedDateTimeProperty, date.Date + time);
        }

        protected void RaiseSelectedDateTimeChangedEvent(DateTime? oldValue, DateTime? newValue)
        {
            var args = new RoutedPropertyChangedEventArgs<DateTime?>(oldValue, newValue) { RoutedEvent = SelectedDateTimeChangedEvent };
            this.RaiseEvent(args);
        }

        private static void OnSelectedTimeFormatChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TimePickerBase tp)
            {
                tp.WriteValueToTextBox();
            }
        }

        protected void SetDefaultTimeOfDayValues()
        {
            SetDefaultTimeOfDayValue(this.hourInput, this.hourInput?.Items.IndexOf(this.IsMilitaryTime ? 12 : 0));
            SetDefaultTimeOfDayValue(this.minuteInput, 0);
            SetDefaultTimeOfDayValue(this.secondInput, 0);
            SetDefaultTimeOfDayValue(this.ampmSwitcher, 0);
        }

        /// <summary>
        /// Puts the picker on the here and now, the time of day along with the date, which is what
        /// somebody reaching for that button is after.
        /// </summary>
        private void OnNowButtonClicked(object sender, RoutedEventArgs e)
        {
            this.SetCurrentValue(SelectedDateTimeProperty, DateTime.Now);
        }

        /// <summary>
        /// The wheel stops at the drop-down. A routed event leaves a popup along the tree it hangs
        /// in, so one that nobody inside the drop-down wanted travels on to whatever the picker
        /// itself stands in, and a page scrolls out from under a drop-down that stays where it is.
        /// Anything in there that wants the wheel, a list of hours among them, has already had it by
        /// the time this runs.
        /// </summary>
        private static void PopUp_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            e.Handled = true;
        }

        private void SubscribeEvents()
        {
            if (this.popUp != null)
            {
                this.popUp.AddHandler(PreviewMouseLeftButtonDownEvent, new MouseButtonEventHandler(this.PopUp_PreviewMouseLeftButtonDown));
                this.popUp.AddHandler(MouseWheelEvent, new MouseWheelEventHandler(PopUp_MouseWheel));
                this.popUp.Opened += this.PopUp_Opened;
                this.popUp.Closed += this.PopUp_Closed;

                if (this.IsDropDownOpen)
                {
                    this.popUp.IsOpen = true;
                }
            }

            this.SubscribeTimePickerEvents(this.hourInput, this.minuteInput, this.secondInput, this.ampmSwitcher);

            if (this.nowButton != null)
            {
                this.nowButton.Click += this.OnNowButtonClicked;
                this.nowButton.PreviewKeyDown += this.NowButtonPreviewKeyDown;
            }

            if (this.dropDownButton != null)
            {
                this.dropDownButton.Click += this.OnDropDownButtonClicked;
                this.dropDownButton.AddHandler(MouseLeaveEvent, new MouseEventHandler(this.DropDownButton_MouseLeave), true);
            }

            if (this.textBox != null)
            {
                this.textBox.AddHandler(KeyDownEvent, new KeyEventHandler(this.TextBox_KeyDown), true);
                this.textBox.TextChanged += this.TextBox_TextChanged;
                this.textBox.LostFocus += this.TextBox_LostFocus;
            }
        }

        private void UnSubscribeEvents()
        {
            if (this.popUp != null)
            {
                this.popUp.RemoveHandler(PreviewMouseLeftButtonDownEvent, new MouseButtonEventHandler(this.PopUp_PreviewMouseLeftButtonDown));
                this.popUp.RemoveHandler(MouseWheelEvent, new MouseWheelEventHandler(PopUp_MouseWheel));
                this.popUp.Opened -= this.PopUp_Opened;
                this.popUp.Closed -= this.PopUp_Closed;
            }

            this.UnsubscribeTimePickerEvents(this.hourInput, this.minuteInput, this.secondInput, this.ampmSwitcher);

            if (this.nowButton != null)
            {
                this.nowButton.Click -= this.OnNowButtonClicked;
                this.nowButton.PreviewKeyDown -= this.NowButtonPreviewKeyDown;
            }

            if (this.dropDownButton != null)
            {
                this.dropDownButton.Click -= this.OnDropDownButtonClicked;
                this.dropDownButton.RemoveHandler(MouseLeaveEvent, new MouseEventHandler(this.DropDownButton_MouseLeave));
            }

            if (this.textBox != null)
            {
                this.textBox.RemoveHandler(KeyDownEvent, new KeyEventHandler(this.TextBox_KeyDown));
                this.textBox.TextChanged -= this.TextBox_TextChanged;
                this.textBox.LostFocus -= this.TextBox_LostFocus;
            }
        }

        private void OutsideCapturedElementHandler(object sender, MouseButtonEventArgs e)
        {
            if (this.IsDropDownOpen)
            {
                if (!(this.dropDownButton?.InputHitTest(e.GetPosition(this.dropDownButton)) is null))
                {
                    return;
                }

                this.SetCurrentValue(IsDropDownOpenProperty, BooleanBoxes.FalseBox);
            }
        }

        private void PopUp_PreviewMouseLeftButtonDown(object? sender, MouseButtonEventArgs e)
        {
            if (sender is Popup popup && !popup.StaysOpen)
            {
                if (this.dropDownButton?.InputHitTest(e.GetPosition(this.dropDownButton)) != null)
                {
                    // This popup is being closed by a mouse press on the drop down button
                    // The following mouse release will cause the closed popup to immediately reopen.
                    // Raise a flag to block reopeneing the popup
                    this.disablePopupReopen = true;
                }
            }
        }

        private void PopUp_Opened(object? sender, EventArgs e)
        {
            if (!this.IsDropDownOpen)
            {
                this.SetCurrentValue(IsDropDownOpenProperty, BooleanBoxes.TrueBox);
            }

            this.OnPopUpOpened();
        }

        protected virtual void OnPopUpOpened()
        {
            // nothing here
        }

        private void PopUp_Closed(object? sender, EventArgs e)
        {
            if (this.IsDropDownOpen)
            {
                this.SetCurrentValue(IsDropDownOpenProperty, BooleanBoxes.FalseBox);
            }

            this.OnPopUpClosed();
        }

        protected virtual void OnPopUpClosed()
        {
            // nothing here
        }

        protected virtual void WriteValueToTextBox()
        {
            if (this.textBox != null)
            {
                this.deactivateTextChangedEvent = true;
                this.textBox.Text = this.GetValueForTextBox();
                this.deactivateTextChangedEvent = false;
            }
        }

        private static IList<int> CreateValueList(int interval)
        {
            return Enumerable.Repeat(interval, 60 / interval)
                             .Select((value, index) => value * index)
                             .ToList();
        }

        private void TimePickerPreviewKeyDown(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is not Selector)
            {
                return;
            }

            var selector = sender as Selector;
            var keyEventArgs = (KeyEventArgs)e;

            Debug.Assert(selector != null);
            Debug.Assert(keyEventArgs != null);

            if (keyEventArgs is not null)
            {
                this.CloseOnKey(keyEventArgs.Key);
            }
        }

        /// <summary>
        /// Escape, enter and space shut the drop-down from anywhere inside it, escape putting back
        /// what was there before it was opened.
        /// </summary>
        private void CloseOnKey(Key key)
        {
            if (key != Key.Escape && key != Key.Enter && key != Key.Space)
            {
                return;
            }

            this.SetCurrentValue(IsDropDownOpenProperty, BooleanBoxes.FalseBox);

            if (key == Key.Escape)
            {
                this.SetCurrentValue(SelectedDateTimeProperty, this.originalSelectedDateTime);
            }
        }

        /// <summary>
        /// The same for the now button, which is no Selector and would otherwise swallow the key and
        /// leave the drop-down standing open.
        /// </summary>
        private void NowButtonPreviewKeyDown(object sender, KeyEventArgs e)
        {
            // space and enter are how a button is pressed, so only escape has anything to do here
            if (e.Key == Key.Escape)
            {
                this.CloseOnKey(e.Key);
                e.Handled = true;
            }
        }

        private void TimePickerSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.deactivateRangeBaseEvent)
            {
                return;
            }

            this.ClockSelectedTimeChanged();
        }

        private static void OnGotFocus(object sender, RoutedEventArgs e)
        {
            TimePickerBase picker = (TimePickerBase)sender;
            if (!e.Handled && picker.Focusable)
            {
                if (Equals(e.OriginalSource, picker))
                {
                    // MoveFocus takes a TraversalRequest as its argument.
                    var request = new TraversalRequest((Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift ? FocusNavigationDirection.Previous : FocusNavigationDirection.Next);
                    // Gets the element with keyboard focus.
                    // Change keyboard focus.
                    if (Keyboard.FocusedElement is UIElement elementWithFocus)
                    {
                        elementWithFocus.MoveFocus(request);
                    }
                    else
                    {
                        picker.Focus();
                    }

                    e.Handled = true;
                }
                else if (picker.textBox != null && Equals(e.OriginalSource, picker.textBox))
                {
                    picker.textBox.SelectAll();
                    e.Handled = true;
                }
            }
        }

        protected virtual void OnSelectedDateTimeChanged(DateTime? oldValue, DateTime? newValue)
        {
            this.SetHourPartValues(newValue.GetValueOrDefault().TimeOfDay);
        }

        private static void SetVisibility(UIElement? partHours, UIElement? partMinutes, UIElement? partSeconds, TimePartVisibility visibility)
        {
            if (partHours != null)
            {
                partHours.Visibility = visibility.HasFlag(TimePartVisibility.Hour) ? Visibility.Visible : Visibility.Collapsed;
            }

            if (partMinutes != null)
            {
                partMinutes.Visibility = visibility.HasFlag(TimePartVisibility.Minute) ? Visibility.Visible : Visibility.Collapsed;
            }

            if (partSeconds != null)
            {
                partSeconds.Visibility = visibility.HasFlag(TimePartVisibility.Second) ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private static bool IsValueSelected(Selector? selector)
        {
            return selector?.SelectedItem is not null;
        }

        private static void SetDefaultTimeOfDayValue(Selector? selector, int? defaultIndex)
        {
            if (selector is not null && selector.SelectedValue is null)
            {
                selector.SelectedIndex = defaultIndex.GetValueOrDefault(0);
            }
        }

        protected virtual TimeSpan? GetSelectedTimeFromGUI()
        {
            if (IsValueSelected(this.hourInput) &&
                IsValueSelected(this.minuteInput) &&
                IsValueSelected(this.secondInput))
            {
                var hours = (int)this.hourInput!.SelectedItem;
                var minutes = (int)this.minuteInput!.SelectedItem;
                var seconds = (int)this.secondInput!.SelectedItem;

                hours += this.GetAmPmOffset(hours);

                return new TimeSpan(hours, minutes, seconds);
            }

            return null;
        }

        /// <summary>
        ///     Gets the offset from the selected <paramref name="currentHour" /> to use it in <see cref="TimeSpan" /> as hour
        ///     parameter.
        /// </summary>
        /// <param name="currentHour">The current hour.</param>
        /// <returns>
        ///     An integer representing the offset to add to the hour that is selected in the hour-picker for setting the correct
        ///     <see cref="DateTime.TimeOfDay" />. The offset is determined as follows:
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Condition</term><description>Offset</description>
        ///         </listheader>
        ///         <item>
        ///             <term><see cref="IsMilitaryTime" /> is false</term><description>0</description>
        ///         </item>
        ///         <item>
        ///             <term>Selected hour is between 1 AM and 11 AM</term><description>0</description>
        ///         </item>
        ///         <item>
        ///             <term>Selected hour is 12 AM</term><description>-12h</description>
        ///         </item>
        ///         <item>
        ///             <term>Selected hour is between 12 PM and 11 PM</term><description>+12h</description>
        ///         </item>
        ///     </list>
        /// </returns>
        private int GetAmPmOffset(int currentHour)
        {
            if (this.IsMilitaryTime
                && this.ampmSwitcher is not null)
            {
                if (currentHour == 12)
                {
                    if (Equals(this.ampmSwitcher.SelectedItem, this.SpecificCultureInfo.DateTimeFormat.AMDesignator))
                    {
                        return -12;
                    }
                }
                else if (Equals(this.ampmSwitcher.SelectedItem, this.SpecificCultureInfo.DateTimeFormat.PMDesignator))
                {
                    return 12;
                }
            }

            return 0;
        }

        private void OnDropDownButtonClicked(object sender, RoutedEventArgs e)
        {
            this.TogglePopUp();
        }

        private void DropDownButton_MouseLeave(object sender, MouseEventArgs e)
        {
            this.disablePopupReopen = false;
        }

        private void TogglePopUp()
        {
            if (this.IsDropDownOpen)
            {
                this.SetCurrentValue(IsDropDownOpenProperty, BooleanBoxes.FalseBox);
            }
            else
            {
                if (this.disablePopupReopen)
                {
                    this.disablePopupReopen = false;
                }
                else
                {
                    this.SetSelectedDateTime();
                    this.SetCurrentValue(IsDropDownOpenProperty, BooleanBoxes.TrueBox);
                }
            }
        }

        private void SetAmPmVisibility()
        {
            if (this.ampmSwitcher != null)
            {
                if (!this.PickerVisibility.HasFlag(TimePartVisibility.Hour))
                {
                    this.ampmSwitcher.Visibility = Visibility.Collapsed;
                }
                else
                {
                    this.ampmSwitcher.Visibility = this.IsMilitaryTime ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }

        private void SetHandVisibility(TimePartVisibility visibility)
        {
            SetVisibility(this.hourHand, this.minuteHand, this.secondHand, visibility);
        }

        private void SetHourPartValues(TimeSpan timeOfDay)
        {
            if (this.deactivateRangeBaseEvent)
            {
                return;
            }

            this.deactivateRangeBaseEvent = true;
            try
            {
                if (this.hourInput != null)
                {
                    if (this.IsMilitaryTime)
                    {
                        if (this.ampmSwitcher is not null)
                        {
                            this.ampmSwitcher.SelectedValue = timeOfDay.Hours < 12 ? this.SpecificCultureInfo.DateTimeFormat.AMDesignator : this.SpecificCultureInfo.DateTimeFormat.PMDesignator;
                            if (timeOfDay.Hours == 0 || timeOfDay.Hours == 12)
                            {
                                this.hourInput.SelectedValue = 12;
                            }
                            else
                            {
                                this.hourInput.SelectedValue = timeOfDay.Hours % 12;
                            }
                        }
                    }
                    else
                    {
                        this.hourInput.SelectedValue = timeOfDay.Hours;
                    }
                }

                if (this.minuteInput != null)
                {
                    this.minuteInput.SelectedValue = timeOfDay.Minutes;
                }

                if (this.secondInput != null)
                {
                    this.secondInput.SelectedValue = timeOfDay.Seconds;
                }
            }
            finally
            {
                this.deactivateRangeBaseEvent = false;
            }
        }

        private void SetPickerVisibility(TimePartVisibility visibility)
        {
            SetVisibility(this.hourInput, this.minuteInput, this.secondInput, visibility);
            this.SetAmPmVisibility();
        }

        private void UnsubscribeTimePickerEvents(params Selector?[] selectors)
        {
            foreach (var selector in selectors)
            {
                if (selector is null)
                {
                    continue;
                }

                selector.PreviewKeyDown -= this.TimePickerPreviewKeyDown;
                selector.SelectionChanged -= this.TimePickerSelectionChanged;
            }
        }

        private void SubscribeTimePickerEvents(params Selector?[] selectors)
        {
            foreach (var selector in selectors)
            {
                if (selector is null)
                {
                    continue;
                }

                selector.PreviewKeyDown += this.TimePickerPreviewKeyDown;
                selector.SelectionChanged += this.TimePickerSelectionChanged;
            }
        }

        private bool ProcessKey(KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.System:
                {
                    switch (e.SystemKey)
                    {
                        case Key.Down:
                        {
                            if ((Keyboard.Modifiers & ModifierKeys.Alt) == ModifierKeys.Alt)
                            {
                                this.TogglePopUp();
                                return true;
                            }

                            break;
                        }
                    }

                    break;
                }

                case Key.Enter:
                {
                    this.SetSelectedDateTime();
                    return true;
                }
            }

            return false;
        }

        protected abstract void SetSelectedDateTime();

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (this.textInputChanged)
            {
                this.textInputChanged = false;

                this.SetSelectedDateTime();
            }
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = this.ProcessKey(e) || e.Handled;
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!this.deactivateTextChangedEvent)
            {
                this.textInputChanged = true;
            }
        }
    }
}
