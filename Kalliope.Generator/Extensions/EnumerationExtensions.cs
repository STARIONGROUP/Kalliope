// -------------------------------------------------------------------------------------------------
// <copyright file="EnumerationExtensions.cs" company="Starion Group S.A.">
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

    /// <summary>
    /// Extension methods for a <see cref="Type"/> that is an enumeration of the model
    /// </summary>
    public static class EnumerationExtensions
    {
        /// <summary>
        /// Queries the names of the literals, grouped by their length
        /// </summary>
        /// <param name="type">
        /// The enumeration
        /// </param>
        /// <returns>
        /// The groups, ordered by length
        /// </returns>
        public static IReadOnlyList<LiteralLengthGroup> QueryLiteralLengthGroups(this Type type)
        {
            return Enum.GetNames(type)
                .GroupBy(x => x.Length)
                .OrderBy(x => x.Key)
                .Select(x => new LiteralLengthGroup(x.Key, x.ToList()))
                .ToList();
        }
    }
}
