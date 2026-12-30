// -------------------------------------------------------------------------------------------------
// <copyright file="SubtypeFactCalculationModule.cs" company="Starion Group S.A.">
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

namespace Kalliope.Dal.CalculatedProperties
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;

    using Kalliope.Core;

    using ValueType = Kalliope.Core.ValueType;

    /// <summary>
    /// The purpose of the <see cref="SubtypeFactCalculationModule"/> is to determine which supertypes identify a subtype, in the same
    /// way as NORMA does when it loads a file
    /// </summary>
    public class SubtypeFactCalculationModule : ICalculationModule
    {
        /// <summary>
        /// Sets the <see cref="SubtypeFact.ProvidesPreferredIdentifier"/> of every <see cref="SubtypeFact"/>
        /// </summary>
        /// <param name="cache">
        /// The cache that contains all <see cref="ModelThing"/>s
        /// </param>
        public void CalculateProperties(ConcurrentDictionary<string, Lazy<ModelThing>> cache)
        {
            var subtypeFacts = cache.Values.Select(x => x.Value).OfType<SubtypeFact>().ToList();

            var subtypeFactsBySubtype = subtypeFacts
                .Where(x => QuerySubtype(x) != null && QuerySupertype(x) != null)
                .GroupBy(QuerySubtype)
                .ToDictionary(x => x.Key, x => x.ToList());

            var identifyingFacts = new Dictionary<ObjectType, List<SubtypeFact>>();

            foreach (var subtype in subtypeFactsBySubtype.Keys)
            {
                QueryIdentifyingFacts(subtype, subtypeFactsBySubtype, identifyingFacts);
            }

            foreach (var subtypeFact in subtypeFacts)
            {
                var subtype = QuerySubtype(subtypeFact);

                subtypeFact.ProvidesPreferredIdentifier = subtype != null
                    && identifyingFacts.TryGetValue(subtype, out var facts)
                    && facts.Contains(subtypeFact);
            }
        }

        /// <summary>
        /// Queries the <see cref="SubtypeFact"/>s of which the supertype identifies the subtype
        /// </summary>
        /// <param name="subtype">
        /// The subtype
        /// </param>
        /// <param name="subtypeFactsBySubtype">
        /// The <see cref="SubtypeFact"/>s of each subtype
        /// </param>
        /// <param name="identifyingFacts">
        /// The results of the subtypes that have been handled, to which the result of this subtype is added
        /// </param>
        /// <returns>
        /// The <see cref="SubtypeFact"/>s, which are none when the subtype has its own identifier or when it is not clear which supertype
        /// identifies it
        /// </returns>
        private static List<SubtypeFact> QueryIdentifyingFacts(ObjectType subtype, Dictionary<ObjectType, List<SubtypeFact>> subtypeFactsBySubtype, Dictionary<ObjectType, List<SubtypeFact>> identifyingFacts)
        {
            if (identifyingFacts.TryGetValue(subtype, out var result))
            {
                return result;
            }

            // this is the result as long as the subtype is handled, which ends a cycle of subtypes
            identifyingFacts[subtype] = new List<SubtypeFact>();

            if (!subtypeFactsBySubtype.TryGetValue(subtype, out var subtypeFacts))
            {
                return identifyingFacts[subtype];
            }

            if (subtype is ValueType)
            {
                identifyingFacts[subtype] = subtypeFacts;
            }
            else if (!HasPreferredIdentifier(subtype))
            {
                identifyingFacts[subtype] = subtypeFacts.Count == 1
                    ? subtypeFacts
                    : QueryConsistentFacts(subtypeFacts, x => QueryIdentifyingType(QuerySupertype(x), subtypeFactsBySubtype, identifyingFacts));
            }

            return identifyingFacts[subtype];
        }

        /// <summary>
        /// Queries the <see cref="SubtypeFact"/>s of a subtype with more than one supertype, that lead to the same identifying type
        /// </summary>
        /// <param name="subtypeFacts">
        /// The <see cref="SubtypeFact"/>s of the subtype
        /// </param>
        /// <param name="queryIdentifyingType">
        /// Queries the type that identifies the supertype of a <see cref="SubtypeFact"/>
        /// </param>
        /// <returns>
        /// The <see cref="SubtypeFact"/>s, which are none when those that are marked in the file, or all when none is marked, do not lead
        /// to the same type
        /// </returns>
        private static List<SubtypeFact> QueryConsistentFacts(List<SubtypeFact> subtypeFacts, Func<SubtypeFact, ObjectType> queryIdentifyingType)
        {
            var identifyingTypes = subtypeFacts.ToDictionary(x => x, queryIdentifyingType);
            var markedFacts = subtypeFacts.Where(IsMarked).ToList();

            var candidates = (markedFacts.Count == 0 ? subtypeFacts : markedFacts)
                .Select(x => identifyingTypes[x])
                .Distinct()
                .ToList();

            return candidates.Count == 1
                ? subtypeFacts.Where(x => identifyingTypes[x] == candidates[0]).ToList()
                : new List<SubtypeFact>();
        }

        /// <summary>
        /// Queries the type that identifies an <see cref="ObjectType"/>: the type itself, or the supertype at the end of the path
        /// </summary>
        /// <param name="objectType">
        /// The <see cref="ObjectType"/>
        /// </param>
        /// <param name="subtypeFactsBySubtype">
        /// The <see cref="SubtypeFact"/>s of each subtype
        /// </param>
        /// <param name="identifyingFacts">
        /// The results of the subtypes that have been handled
        /// </param>
        /// <returns>
        /// The identifying type, or the last supertype when no supertype has an identifier
        /// </returns>
        private static ObjectType QueryIdentifyingType(ObjectType objectType, Dictionary<ObjectType, List<SubtypeFact>> subtypeFactsBySubtype, Dictionary<ObjectType, List<SubtypeFact>> identifyingFacts)
        {
            var visitedObjectTypes = new HashSet<ObjectType>();

            while (visitedObjectTypes.Add(objectType))
            {
                var subtypeFact = QueryIdentifyingFacts(objectType, subtypeFactsBySubtype, identifyingFacts).FirstOrDefault();

                if (subtypeFact == null)
                {
                    break;
                }

                objectType = QuerySupertype(subtypeFact);
            }

            return objectType;
        }

        /// <summary>
        /// Queries whether a <see cref="SubtypeFact"/> is marked in the file as a path to the identifier
        /// </summary>
        /// <param name="subtypeFact">
        /// The <see cref="SubtypeFact"/>
        /// </param>
        /// <returns>
        /// true when it is marked
        /// </returns>
        private static bool IsMarked(SubtypeFact subtypeFact)
        {
#pragma warning disable CS0618 // these are the properties in a file: IsPrimary is only used by older versions of NORMA
            return subtypeFact.PreferredIdentificationPath || subtypeFact.IsPrimary;
#pragma warning restore CS0618
        }

        /// <summary>
        /// Queries whether an <see cref="ObjectType"/> has a preferred identifier of its own
        /// </summary>
        /// <param name="objectType">
        /// The <see cref="ObjectType"/>
        /// </param>
        /// <returns>
        /// true when it has a preferred identifier
        /// </returns>
        private static bool HasPreferredIdentifier(ObjectType objectType)
        {
            return (objectType as EntityType)?.PreferredIdentifier != null || (objectType as ObjectifiedType)?.PreferredIdentifier != null;
        }

        /// <summary>
        /// Queries the subtype of a <see cref="SubtypeFact"/>
        /// </summary>
        /// <param name="subtypeFact">
        /// The <see cref="SubtypeFact"/>
        /// </param>
        /// <returns>
        /// The subtype, or null when the <see cref="SubtypeFact"/> is not complete
        /// </returns>
        private static ObjectType QuerySubtype(SubtypeFact subtypeFact)
        {
            return subtypeFact.Roles.OfType<SubtypeMetaRole>().FirstOrDefault()?.RolePlayer;
        }

        /// <summary>
        /// Queries the supertype of a <see cref="SubtypeFact"/>
        /// </summary>
        /// <param name="subtypeFact">
        /// The <see cref="SubtypeFact"/>
        /// </param>
        /// <returns>
        /// The supertype, or null when the <see cref="SubtypeFact"/> is not complete
        /// </returns>
        private static ObjectType QuerySupertype(SubtypeFact subtypeFact)
        {
            return subtypeFact.Roles.OfType<SupertypeMetaRole>().FirstOrDefault()?.RolePlayer;
        }
    }
}
