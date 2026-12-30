// -------------------------------------------------------------------------------------------------
// <copyright file="LiteralLengthGroup.cs" company="Starion Group S.A.">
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

namespace Kalliope.Generator
{
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// The names of the literals of an enumeration that have the same length
    /// </summary>
    public class LiteralLengthGroup
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LiteralLengthGroup"/> class
        /// </summary>
        /// <param name="length">
        /// The length of the names
        /// </param>
        /// <param name="names">
        /// The names of the literals
        /// </param>
        public LiteralLengthGroup(int length, IReadOnlyList<string> names)
        {
            this.Length = length;
            this.Names = names;

            // the first position with the most different characters leaves the fewest names to compare
            this.Position = Enumerable.Range(0, length)
                .OrderByDescending(position => names.Select(x => x[position]).Distinct().Count())
                .First();

            this.CharacterGroups = names.GroupBy(x => x[this.Position])
                .Select(x => new LiteralCharacterGroup(x.Key, x.ToList()))
                .ToList();
        }

        /// <summary>
        /// Gets the length of the names
        /// </summary>
        public int Length { get; }

        /// <summary>
        /// Gets the names of the literals
        /// </summary>
        public IReadOnlyList<string> Names { get; }

        /// <summary>
        /// Gets the position of the character that distinguishes the names best
        /// </summary>
        public int Position { get; }

        /// <summary>
        /// Gets the names of the literals, grouped by the character at the <see cref="Position"/>
        /// </summary>
        public IReadOnlyList<LiteralCharacterGroup> CharacterGroups { get; }

        /// <summary>
        /// Gets a value indicating whether the names have different characters at the <see cref="Position"/>
        /// </summary>
        public bool HasDifferentCharacters => this.CharacterGroups.Count > 1;
    }
}
