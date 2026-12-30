// -------------------------------------------------------------------------------------------------
// <copyright file="ElementOrganizationsExtensions.cs" company="Starion Group S.A.">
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
    /// A static class that provides extension methods for the <see cref="ElementOrganizations"/> class
    /// </summary>
    public static class ElementOrganizationsExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="ElementOrganizations"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ElementOrganizations"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="ElementOrganizations"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Absorption.ElementOrganizations poco, Kalliope.DTO.ElementOrganizations dto)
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

            if (poco.ActiveOrganization != null && poco.ActiveOrganization.Id != dto.ActiveOrganization)
            {
                poco.ActiveOrganization = null;
            }

            var hierarchiesToDelete = poco.Hierarchies.Select(x => x.Id).Except(dto.Hierarchies).ToList();
            identifiersOfObjectsToDelete.AddRange(hierarchiesToDelete);
            foreach (var identifier in hierarchiesToDelete)
            {
                var hierarchy = poco.Hierarchies.Single(x => x.Id == identifier);
                poco.Hierarchies.Remove(hierarchy);
            }

            var hierarchyColorSchemesToDelete = poco.HierarchyColorSchemes.Select(x => x.Id).Except(dto.HierarchyColorSchemes).ToList();
            identifiersOfObjectsToDelete.AddRange(hierarchyColorSchemesToDelete);
            foreach (var identifier in hierarchyColorSchemesToDelete)
            {
                var hierarchyColorScheme = poco.HierarchyColorSchemes.Single(x => x.Id == identifier);
                poco.HierarchyColorSchemes.Remove(hierarchyColorScheme);
            }

            if (poco.Model != null && poco.Model.Id != dto.Model)
            {
                poco.Model = null;
            }

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="ElementOrganizations"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ElementOrganizations"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="ElementOrganizations"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Absorption.ElementOrganizations poco, Kalliope.DTO.ElementOrganizations dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            if (poco.ActiveOrganization == null && !string.IsNullOrEmpty(dto.ActiveOrganization) && cache.TryGetValue(dto.ActiveOrganization, out var lazyActiveOrganization))
            {
                poco.ActiveOrganization = (Hierarchy)lazyActiveOrganization.Value;
            }

            poco.Hierarchies.UpdateReferences(dto.Hierarchies, cache);

            poco.HierarchyColorSchemes.UpdateReferences(dto.HierarchyColorSchemes, cache);

            if (poco.Model == null && !string.IsNullOrEmpty(dto.Model) && cache.TryGetValue(dto.Model, out var lazyModel))
            {
                poco.Model = (OrmModel)lazyModel.Value;
            }
        }

        /// <summary>
        /// Queries the objects that are contained by the <see cref="ElementOrganizations"/>, which are the values of its
        /// <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ElementOrganizations"/> that is the container
        /// </param>
        /// <returns>
        /// The contained objects
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> is null
        /// </exception>
        public static IEnumerable<Kalliope.Core.ModelThing> QueryContainedModelThings(this Kalliope.Absorption.ElementOrganizations poco)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            var modelThings = new List<Kalliope.Core.ModelThing>();

            modelThings.AddRange(poco.Hierarchies);

            modelThings.AddRange(poco.HierarchyColorSchemes);

            return modelThings;
        }

        /// <summary>
        /// Removes objects from the <see cref="AggregationKind.Composite"/> properties of the <see cref="ElementOrganizations"/>, because they
        /// have been moved to another container. A <see cref="Kalliope.Core.ModelError"/> is not removed, as it is contained by every object that has the error
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ElementOrganizations"/> that is the previous container
        /// </param>
        /// <param name="identifiers">
        /// The unique identifiers of the objects that have been moved
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="identifiers"/> is null
        /// </exception>
        public static void RemoveContainedModelThings(this Kalliope.Absorption.ElementOrganizations poco, HashSet<string> identifiers)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            if (identifiers == null)
            {
                throw new ArgumentNullException(nameof(identifiers), $"the {nameof(identifiers)} may not be null");
            }

            poco.Hierarchies.RemoveAll(x => identifiers.Contains(x.Id));

            poco.HierarchyColorSchemes.RemoveAll(x => identifiers.Contains(x.Id));
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
