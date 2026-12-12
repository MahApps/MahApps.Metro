// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using MahApps.Metro.Controls;
using MahApps.Metro.Tests.TestHelpers;
using NUnit.Framework;

namespace MahApps.Metro.Tests.Tests
{
    /// <summary>
    /// The red frame of the error template lies over the box, so it has to follow the corners of
    /// the box. It took the radius from the placeholder of the template, which never has one, and
    /// so it stayed square on the rounded boxes of the WinUI set.
    /// </summary>
    [TestFixture]
    public class ValidationErrorCornerTests : WindowTestFixture<TestWindow>
    {
        [Test]
        [Description("The red frame takes the corners of the box it lies on, all but the one under the triangle.")]
        public void TheFrameFollowsTheCornersOfTheBox()
        {
            var box = new TextBox { Width = 200, Text = "42" };
            ControlsHelper.SetCornerRadius(box, new CornerRadius(4));

            Assert.That(FrameOf(box).CornerRadius, Is.EqualTo(new CornerRadius(4, 0, 4, 4)));
        }

        [Test]
        [Description("A box of the WinUI set gets a rounded red frame.")]
        public void TheFrameOfAWinUIBoxIsRounded()
        {
            var box = new TextBox { Width = 200, Text = "42" };
            var host = new Border { Child = box };
            host.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("pack://application:,,,/MahApps.Metro;component/Styles/WinUI/Controls.xaml") });

            var frame = FrameOf(box, host);

            var radius = ControlsHelper.GetCornerRadius(box);
            Assume.That(radius.BottomLeft, Is.GreaterThan(0), "the WinUI box should be rounded");
            Assert.That(frame.CornerRadius, Is.EqualTo(new CornerRadius(radius.TopLeft, 0, radius.BottomRight, radius.BottomLeft)));
        }

        private Border FrameOf(TextBox box, FrameworkElement? host = null)
        {
            this.window!.Content = new AdornerDecorator { Child = host ?? box };
            this.window.Settle();

            var binding = new Binding("Text") { Source = new object(), Mode = BindingMode.OneTime };
            var expression = BindingOperations.SetBinding(box, FrameworkElement.TagProperty, binding);
            Validation.MarkInvalid(expression, new ValidationError(new ExceptionValidationRule(), binding, "An address is needed", null));
            this.window.Settle();

            var layer = AdornerLayer.GetAdornerLayer(box);
            Assume.That(layer, Is.Not.Null, "the box should carry an adorner layer to draw the error on");

            var frame = layer!.FindChildren<Border>(true).FirstOrDefault(border => border.Name == "ValidationErrorElement");
            Assert.That(frame, Is.Not.Null, "the error template should have drawn its frame");

            return frame!;
        }
    }
}
