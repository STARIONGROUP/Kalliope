// -------------------------------------------------------------------------------------------------
// <copyright file="LiteralCharacterGroup.cs" company="Starion Group S.A.">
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

    /// <summary>
    /// The names of the literals of an enumeration that have the same length and the same character at a position
    /// </summary>
    public class LiteralCharacterGroup
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LiteralCharacterGroup"/> class
        /// </summary>
        /// <param name="character">
        /// The character that the names have in common
        /// </param>
        /// <param name="names">
        /// The names of the literals
        /// </param>
        public LiteralCharacterGroup(char character, IReadOnlyList<string> names)
        {
            this.Character = character;
            this.Names = names;
        }

        /// <summary>
        /// Gets the character that the names have in common
        /// </summary>
        public char Character { get; }

        /// <summary>
        /// Gets the names of the literals
        /// </summary>
        public IReadOnlyList<string> Names { get; }
    }
}
