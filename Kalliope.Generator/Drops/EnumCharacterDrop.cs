// -------------------------------------------------------------------------------------------------
// <copyright file="EnumCharacterDrop.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="EnumCharacterDrop"/> is to provide the enumeration literals that have the same character at the
    /// position that distinguishes the names of the same length
    /// </summary>
    public class EnumCharacterDrop : Drop
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EnumCharacterDrop"/> class
        /// </summary>
        /// <param name="character">
        /// The character
        /// </param>
        /// <param name="names">
        /// The names of the literals
        /// </param>
        public EnumCharacterDrop(char character, List<string> names)
        {
            this.Character = character.ToString();
            this.Literals = names.Select(x => new EnumLiteralDrop(x)).ToList();
        }

        /// <summary>
        /// Gets the character
        /// </summary>
        public string Character { get; }

        /// <summary>
        /// Gets the literals
        /// </summary>
        public List<EnumLiteralDrop> Literals { get; }
    }
}
