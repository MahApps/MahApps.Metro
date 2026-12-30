// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media.Animation;
using NUnit.Framework;

namespace MahApps.Metro.Tests.TestHelpers
{
    /// <summary>
    /// Reads what a trigger animates instead of waiting for the animation. How far the clock has come
    /// after a while depends on how busy the machine is, what the animation goes to does not.
    /// </summary>
    public static class TriggerAnimations
    {
        /// <summary>
        /// The trigger that fires on the property taking the value, alone or as one condition of several.
        /// </summary>
        public static TriggerBase TriggerOn(IEnumerable<TriggerBase> triggers, DependencyProperty property, object value)
        {
            var trigger = triggers.FirstOrDefault(t => t switch
                {
                    Trigger single => single.Property == property && Equals(single.Value, value),
                    MultiTrigger multi => multi.Conditions.Any(c => c.Property == property && Equals(c.Value, value)),
                    _ => false
                });

            Assert.That(trigger, Is.Not.Null, $"there should be a trigger on {property.Name} being {value}");

            return trigger!;
        }

        /// <summary>
        /// The animation the trigger starts on the named element when it fires.
        /// </summary>
        public static DoubleAnimation EnterAnimation(TriggerBase trigger, string targetName) => AnimationOf(trigger.EnterActions, targetName, "when it fires");

        /// <summary>
        /// The animation the trigger starts on the named element when it lets go.
        /// </summary>
        public static DoubleAnimation ExitAnimation(TriggerBase trigger, string targetName) => AnimationOf(trigger.ExitActions, targetName, "when it lets go");

        private static DoubleAnimation AnimationOf(TriggerActionCollection actions, string targetName, string when)
        {
            var animation = actions.OfType<BeginStoryboard>()
                                   .SelectMany(begin => begin.Storyboard.Children.OfType<DoubleAnimation>())
                                   .FirstOrDefault(a => Storyboard.GetTargetName(a) == targetName);

            Assert.That(animation, Is.Not.Null, $"the trigger should animate {targetName} {when}");

            return animation!;
        }
    }
}
