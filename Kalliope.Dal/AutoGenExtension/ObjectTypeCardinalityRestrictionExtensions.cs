// -------------------------------------------------------------------------------------------------
// <copyright file="ObjectTypeCardinalityRestrictionExtensions.cs" company="Starion Group S.A.">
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

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------

namespace Kalliope.Dal
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;

    using Kalliope.Absorption;
    using Kalliope.Common;
    using Kalliope.Core;
    using Kalliope.CustomProperties;
    using Kalliope.Diagrams;

    /// <summary>
    /// A static class that provides extension methods for the <see cref="ObjectTypeCardinalityRestriction"/> class
    /// </summary>
    public static class ObjectTypeCardinalityRestrictionExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="ObjectTypeCardinalityRestriction"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ObjectTypeCardinalityRestriction"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="ObjectTypeCardinalityRestriction"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Core.ObjectTypeCardinalityRestriction poco, Kalliope.DTO.ObjectTypeCardinalityRestriction dto)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), $"the {nameof(dto)} may not be null");
            }

            var identifiersOfObjectsToDelete = new List<string>();

            if (poco.CardinalityConstraint != null && poco.CardinalityConstraint.Id != dto.CardinalityConstraint)
            {
                identifiersOfObjectsToDelete.Add(poco.CardinalityConstraint.Id);
                poco.CardinalityConstraint = null;
            }

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="ObjectTypeCardinalityRestriction"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ObjectTypeCardinalityRestriction"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="ObjectTypeCardinalityRestriction"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Core.ObjectTypeCardinalityRestriction poco, Kalliope.DTO.ObjectTypeCardinalityRestriction dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), $"the {nameof(dto)} may not be null");
            }

            if (cache == null)
            {
                throw new ArgumentNullException(nameof(cache), $"the {nameof(cache)} may not be null");
            }

            if (poco.CardinalityConstraint == null && !string.IsNullOrEmpty(dto.CardinalityConstraint) && cache.TryGetValue(dto.CardinalityConstraint, out var lazyCardinalityConstraint))
            {
                poco.CardinalityConstraint = (CardinalityConstraint)lazyCardinalityConstraint.Value;
            }
        }

        /// <summary>
        /// Queries the objects that are contained by the <see cref="ObjectTypeCardinalityRestriction"/>, which are the values of its
        /// <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ObjectTypeCardinalityRestriction"/> that is the container
        /// </param>
        /// <returns>
        /// The contained objects
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> is null
        /// </exception>
        public static IEnumerable<Kalliope.Core.ModelThing> QueryContainedModelThings(this Kalliope.Core.ObjectTypeCardinalityRestriction poco)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            var modelThings = new List<Kalliope.Core.ModelThing>();

            if (poco.CardinalityConstraint != null)
            {
                modelThings.Add(poco.CardinalityConstraint);
            }

            return modelThings;
        }

        /// <summary>
        /// Removes objects from the <see cref="AggregationKind.Composite"/> properties of the <see cref="ObjectTypeCardinalityRestriction"/>, because they
        /// have been moved to another container. A <see cref="Kalliope.Core.ModelError"/> is not removed, as it is contained by every object that has the error
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ObjectTypeCardinalityRestriction"/> that is the previous container
        /// </param>
        /// <param name="identifiers">
        /// The unique identifiers of the objects that have been moved
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="identifiers"/> is null
        /// </exception>
        public static void RemoveContainedModelThings(this Kalliope.Core.ObjectTypeCardinalityRestriction poco, HashSet<string> identifiers)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            if (identifiers == null)
            {
                throw new ArgumentNullException(nameof(identifiers), $"the {nameof(identifiers)} may not be null");
            }

            if (poco.CardinalityConstraint != null && identifiers.Contains(poco.CardinalityConstraint.Id))
            {
                poco.CardinalityConstraint = null;
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
