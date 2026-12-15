// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using MahApps.Metro.Controls;
using MahApps.Metro.Tests.TestHelpers;
using NUnit.Framework;

namespace MahApps.Metro.Tests.Tests
{
    /// <summary>
    /// The template of a MetroContentControl starts out with its content hidden, and the transition
    /// that brings the content in is played when the control is loaded. A control that is given a new
    /// template while it is loaded, which is what merging another set of styles above it does, is not
    /// loaded a second time, so its content stayed hidden for good.
    /// </summary>
    [TestFixture]
    public class MetroContentControlTemplateTests : WindowTestFixture<TestWindow>
    {
        [Test]
        [Description("A loaded MetroContentControl that gets a new template brings its content in again.")]
        public void ANewTemplateBringsTheContentInAgain()
        {
            var control = new MetroContentControl { Content = new TextBox { Width = 200, Text = "42" } };
            var host = new Border { Child = control };
            this.window!.Content = host;
            this.window.Settle();
            Pump(1500);

            Assume.That(RootGrid(control).Opacity, Is.EqualTo(1), "the content should be in after the first transition");

            // a set of styles merged above it hands the control a template of its own
            var template = control.Template;
            host.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("pack://application:,,,/MahApps.Metro;component/Styles/WinUI/Controls.xaml") });
            this.window.Settle();
            Assume.That(control.Template, Is.Not.SameAs(template), "the set should have handed over a new template");

            this.window.Settle();
            Pump(1500);

            Assert.That(RootGrid(control).Opacity, Is.EqualTo(1), "the content of the new template should be in as well");
        }

        private static FrameworkElement RootGrid(MetroContentControl control)
        {
            return (FrameworkElement)control.Template.FindName("RootGrid", control);
        }

        private static void Pump(int milliseconds)
        {
            var frame = new DispatcherFrame();
            var timer = new DispatcherTimer(TimeSpan.FromMilliseconds(milliseconds), DispatcherPriority.Background, (_, _) => frame.Continue = false, Dispatcher.CurrentDispatcher);
            Dispatcher.PushFrame(frame);
            timer.Stop();
        }
    }
}
