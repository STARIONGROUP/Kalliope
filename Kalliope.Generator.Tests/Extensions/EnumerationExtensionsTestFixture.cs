// -------------------------------------------------------------------------------------------------
// <copyright file="EnumerationExtensionsTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2022-2026 Starion Group S.A.
//
//   Licensed under the Apache License, Version 2.0 (the "License");
//   you may not use this file except in compliance with the License.
//   You may obtain a copy of the License at
//
//       http://www.apache.org/licenses/LICENSE-2.0
//
//   Unless required by applicable law or agreed to in writing, software
//   distributed under the License is distributed on an "AS IS" BASIS,
//   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//   See the License for the specific language governing permissions and
//   limitations under the License.
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Kalliope.Generator.Tests
{
    using System;
    using System.Linq;

    using Kalliope.Common;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests for the <see cref="EnumerationExtensions"/>
    /// </summary>
    [TestFixture]
    public class EnumerationExtensionsTestFixture
    {
        /// <summary>
        /// Verifies that names with a different length are in groups of their own, ordered by length
        /// </summary>
        [Test]
        public void Verify_that_the_names_are_grouped_by_length()
        {
            var groups = typeof(ConstraintModality).QueryLiteralLengthGroups();

            Assert.That(groups.Select(x => x.Length), Is.Ordered.And.Unique);
            Assert.That(groups.SelectMany(x => x.Names), Is.EquivalentTo(Enum.GetNames<ConstraintModality>()));
        }

        /// <summary>
        /// Verifies that names with the same length are grouped by the character that distinguishes them best
        /// </summary>
        [Test]
        public void Verify_that_the_names_with_the_same_length_are_grouped_by_character()
        {
            var group = new LiteralLengthGroup(4, new[] { "Left", "Lent", "Lead" });

            Assert.That(group.Position, Is.EqualTo(2));
            Assert.That(group.HasDifferentCharacters, Is.True);
            Assert.That(group.CharacterGroups.Select(x => x.Character), Is.EqualTo(new[] { 'f', 'n', 'a' }));
            Assert.That(group.CharacterGroups.Select(x => x.Names.Single()), Is.EqualTo(new[] { "Left", "Lent", "Lead" }));
        }

        /// <summary>
        /// Verifies that a single name is not distinguished by a character
        /// </summary>
        [Test]
        public void Verify_that_a_single_name_has_no_different_characters()
        {
            Assert.That(new LiteralLengthGroup(4, new[] { "Left" }).HasDifferentCharacters, Is.False);
        }
    }
}
