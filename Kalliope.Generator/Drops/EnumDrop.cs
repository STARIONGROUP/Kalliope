// -------------------------------------------------------------------------------------------------
// <copyright file="EnumDrop.cs" company="Starion Group S.A.">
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
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using DotLiquid;

    /// <summary>
    /// The purpose of the <see cref="EnumDrop"/> is to provide the data of an enumeration to the templates of its parser
    /// </summary>
    public class EnumDrop : Drop
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EnumDrop"/> class
        /// </summary>
        /// <param name="type">
        /// The <see cref="Type"/> of the enumeration
        /// </param>
        public EnumDrop(Type type)
        {
            this.Name = type.Name;

            this.Lengths = Enum.GetNames(type)
                .GroupBy(x => x.Length)
                .OrderBy(x => x.Key)
                .Select(x => new EnumLengthDrop(x.Key, x.ToList()))
                .ToList();
        }

        /// <summary>
        /// Gets the name of the enumeration
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the literals of the enumeration, grouped by the length of their name
        /// </summary>
        public List<EnumLengthDrop> Lengths { get; }
    }
}
