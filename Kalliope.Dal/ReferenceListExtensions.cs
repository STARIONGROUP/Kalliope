// -------------------------------------------------------------------------------------------------
// <copyright file="ReferenceListExtensions.cs" company="Starion Group S.A.">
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

namespace Kalliope.Dal
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;

    using Kalliope.Core;

    /// <summary>
    /// A static class that provides extension methods for the lists of references of a <see cref="ModelThing"/>
    /// </summary>
    internal static class ReferenceListExtensions
    {
        /// <summary>
        /// Updates a list of references so that it contains the objects with the provided identifiers, in the order of the identifiers.
        /// An identifier that is not in the cache is ignored
        /// </summary>
        /// <typeparam name="T">
        /// The type of the objects in the list
        /// </typeparam>
        /// <param name="references">
        /// The list that is to be updated
        /// </param>
        /// <param name="identifiers">
        /// The unique identifiers of the objects that the list has to contain
        /// </param>
        /// <param name="cache">
        /// The cache that contains all <see cref="ModelThing"/>s
        /// </param>
        internal static void UpdateReferences<T>(this List<T> references, IEnumerable<string> identifiers, ConcurrentDictionary<string, Lazy<ModelThing>> cache) where T : ModelThing
        {
            references.Clear();

            foreach (var identifier in identifiers.Distinct())
            {
                if (cache.TryGetValue(identifier, out var lazyPoco))
                {
                    references.Add((T)lazyPoco.Value);
                }
            }
        }
    }
}
