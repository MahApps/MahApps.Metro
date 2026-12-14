// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Windows;
using System.Windows.Controls;
using MahApps.Metro.Controls;
using MahApps.Metro.Tests.TestHelpers;
using NUnit.Framework;

namespace MahApps.Metro.Tests.Tests
{
    /// <summary>
    /// The overhang of a badge is half of its own size, and the margin that carries it leaves the
    /// container a desired size of nothing whatever the badge holds. So a badge that only changes
    /// its width does not ask the control around it for another layout pass, and it kept the
    /// overhang of the badge before it until something else moved.
    /// </summary>
    [TestFixture]
    public class BadgedResizeTests : WindowTestFixture<TestWindow>
    {
        [TestCase("1234567", "4")]
        [TestCase("4", "1234567")]
        [Description("A badge that gets narrower or wider hangs over its corner by half of its new self straight away, not by half of the old one.")]
        public void TheOverhangFollowsTheBadgeWhenItsWidthChanges(string before, string after)
        {
            var badged = new Badged
                         {
                             Badge = before,
                             HorizontalAlignment = HorizontalAlignment.Left,
                             Margin = new Thickness(40),
                             Content = new Border { Width = 28, Height = 28 }
                         };
            this.window!.Content = badged;
            this.window.Settle();

            badged.Badge = after;
            this.window.Settle();

            var container = badged.FindChild<FrameworkElement>("PART_BadgeContainer");
            Assert.That(container, Is.Not.Null, "the template should carry the badge container");

            Assert.That(container!.Margin.Left,
                        Is.EqualTo(0 - (container.ActualWidth / 2)).Within(0.01),
                        "the badge should hang over by half of what it is now");
        }
    }
}
