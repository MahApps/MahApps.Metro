// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MahApps.Metro.Controls;
using NUnit.Framework;

namespace MahApps.Metro.Tests.Tests
{
    /// <summary>
    /// GH-4294: what colour the text of a data grid row has while the mouse is on it. Only the cell the
    /// mouse is on has IsMouseOver, so a cell answering for itself left a row selected as a whole in two
    /// colours. The pointer itself is no state a test can put anywhere, so these read what the styles
    /// do with it.
    /// </summary>
    [TestFixture]
    public class DataGridSelectionForegroundTests
    {
        private static IEnumerable<MultiTrigger> MouseOverForegroundTriggers(string styleKey)
        {
            var style = (Style)Application.Current.FindResource(styleKey);

            return style.Triggers.OfType<MultiTrigger>()
                        .Where(t => t.Conditions.Any(c => c.Property == UIElement.IsMouseOverProperty && Equals(c.Value, true))
                                    && t.Setters.OfType<Setter>().Any(s => s.Property == Control.ForegroundProperty));
        }

        private static IEnumerable<DataGridSelectionUnit> SelectionUnitsOf(MultiTrigger trigger)
        {
            return trigger.Conditions.Where(c => c.Property == DataGridHelper.SelectionUnitProperty).Select(c => (DataGridSelectionUnit)c.Value);
        }

        [Test]
        [Description("A cell answers the mouse with its text only where cells are what gets selected.")]
        public void ACellAnswersTheMouseOnlyWhereCellsAreSelected()
        {
            var units = MouseOverForegroundTriggers("MahApps.Styles.DataGridCell").Select(t => SelectionUnitsOf(t).ToList()).ToList();

            Assert.Multiple(() =>
                {
                    Assert.That(units, Is.Not.Empty, "the cell should answer the mouse somewhere");
                    Assert.That(units, Has.All.Count.EqualTo(1), "and every time only for a selection unit it names");
                    Assert.That(units.SelectMany(u => u), Is.EquivalentTo(new[] { DataGridSelectionUnit.Cell, DataGridSelectionUnit.CellOrRowHeader }), "which are the two where cells get selected");
                });
        }

        [Test]
        [Description("Where rows are what gets selected, the row answers the mouse with its text, so the whole row answers as one.")]
        public void TheRowAnswersTheMouseWhereRowsAreSelected()
        {
            var units = MouseOverForegroundTriggers("MahApps.Styles.DataGridRow").SelectMany(SelectionUnitsOf);

            Assert.That(units, Is.EquivalentTo(new[] { DataGridSelectionUnit.FullRow }));
        }
    }
}
