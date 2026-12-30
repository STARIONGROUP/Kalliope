// -------------------------------------------------------------------------------------------------
// <copyright file="EnumLengthDrop.cs" company="Starion Group S.A.">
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

    using DotLiquid;

    /// <summary>
    /// The purpose of the <see cref="EnumLengthDrop"/> is to provide the enumeration literals that have a name of the same length
    /// </summary>
    public class EnumLengthDrop : Drop
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EnumLengthDrop"/> class
        /// </summary>
        /// <param name="length">
        /// The length of the names
        /// </param>
        /// <param name="names">
        /// The names of the literals
        /// </param>
        public EnumLengthDrop(int length, List<string> names)
        {
            this.Length = length;

            // the first position with the most different characters leaves the fewest names to compare
            this.Position = Enumerable.Range(0, length)
                .OrderByDescending(position => names.Select(x => x[position]).Distinct().Count())
                .First();

            this.Characters = names.GroupBy(x => x[this.Position])
                .Select(x => new EnumCharacterDrop(x.Key, x.ToList()))
                .ToList();
        }

        /// <summary>
        /// Gets the length of the names
        /// </summary>
        public int Length { get; }

        /// <summary>
        /// Gets the position of the character that distinguishes the names
        /// </summary>
        public int Position { get; }

        /// <summary>
        /// Gets the literals, grouped by the character at the <see cref="Position"/>
        /// </summary>
        public List<EnumCharacterDrop> Characters { get; }

        /// <summary>
        /// Gets a value indicating whether the names have different characters at the <see cref="Position"/>
        /// </summary>
        public bool HasDifferentCharacters => this.Characters.Count > 1;
    }
}
