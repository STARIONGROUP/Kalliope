// -------------------------------------------------------------------------------------------------
// <copyright file="DynamicRuleExtensions.cs" company="Starion Group S.A.">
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
    /// A static class that provides extension methods for the <see cref="DynamicRule"/> class
    /// </summary>
    public static class DynamicRuleExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="DynamicRule"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="DynamicRule"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="DynamicRule"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Core.DynamicRule poco, Kalliope.DTO.DynamicRule dto)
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

            var associatedModelErrorsToDelete = poco.AssociatedModelErrors.Select(x => x.Id).Except(dto.AssociatedModelErrors).ToList();
            foreach (var identifier in associatedModelErrorsToDelete)
            {
                var modelError = poco.AssociatedModelErrors.Single(x => x.Id == identifier);
                poco.AssociatedModelErrors.Remove(modelError);
            }

            if (poco.DisjunctionRequiresPositiveEventError != null && poco.DisjunctionRequiresPositiveEventError.Id != dto.DisjunctionRequiresPositiveEventError)
            {
                identifiersOfObjectsToDelete.Add(poco.DisjunctionRequiresPositiveEventError.Id);
                poco.DisjunctionRequiresPositiveEventError = null;
            }

            if (poco.DuplicateNameError != null && poco.DuplicateNameError.Id != dto.DuplicateNameError)
            {
                poco.DuplicateNameError = null;
            }

            var extensionModelErrorsToDelete = poco.ExtensionModelErrors.Select(x => x.Id).Except(dto.ExtensionModelErrors).ToList();
            foreach (var identifier in extensionModelErrorsToDelete)
            {
                var modelError = poco.ExtensionModelErrors.Single(x => x.Id == identifier);
                poco.ExtensionModelErrors.Remove(modelError);
            }

            var extensionsToDelete = poco.Extensions.Select(x => x.Id).Except(dto.Extensions).ToList();
            identifiersOfObjectsToDelete.AddRange(extensionsToDelete);
            foreach (var identifier in extensionsToDelete)
            {
                var extension = poco.Extensions.Single(x => x.Id == identifier);
                poco.Extensions.Remove(extension);
            }

            if (poco.LeadRolePath != null && poco.LeadRolePath.Id != dto.LeadRolePath)
            {
                identifiersOfObjectsToDelete.Add(poco.LeadRolePath.Id);
                poco.LeadRolePath = null;
            }

            poco.Name = dto.Name;

            if (poco.NoDisjunctiveOrNegatedActionError != null && poco.NoDisjunctiveOrNegatedActionError.Id != dto.NoDisjunctiveOrNegatedActionError)
            {
                identifiersOfObjectsToDelete.Add(poco.NoDisjunctiveOrNegatedActionError.Id);
                poco.NoDisjunctiveOrNegatedActionError = null;
            }

            if (poco.RequiresEventAndActionError != null && poco.RequiresEventAndActionError.Id != dto.RequiresEventAndActionError)
            {
                identifiersOfObjectsToDelete.Add(poco.RequiresEventAndActionError.Id);
                poco.RequiresEventAndActionError = null;
            }

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="DynamicRule"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="DynamicRule"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="DynamicRule"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Core.DynamicRule poco, Kalliope.DTO.DynamicRule dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            poco.AssociatedModelErrors.UpdateReferences(dto.AssociatedModelErrors, cache);

            if (poco.DisjunctionRequiresPositiveEventError == null && !string.IsNullOrEmpty(dto.DisjunctionRequiresPositiveEventError) && cache.TryGetValue(dto.DisjunctionRequiresPositiveEventError, out var lazyDisjunctionRequiresPositiveEventError))
            {
                poco.DisjunctionRequiresPositiveEventError = (DynamicRuleDisjunctionRequiresPositiveEventError)lazyDisjunctionRequiresPositiveEventError.Value;
            }

            if (poco.DuplicateNameError == null && !string.IsNullOrEmpty(dto.DuplicateNameError) && cache.TryGetValue(dto.DuplicateNameError, out var lazyDuplicateNameError))
            {
                poco.DuplicateNameError = (GeneralRuleDuplicateNameError)lazyDuplicateNameError.Value;
            }

            poco.ExtensionModelErrors.UpdateReferences(dto.ExtensionModelErrors, cache);

            poco.Extensions.UpdateReferences(dto.Extensions, cache);

            if (poco.LeadRolePath == null && !string.IsNullOrEmpty(dto.LeadRolePath) && cache.TryGetValue(dto.LeadRolePath, out var lazyLeadRolePath))
            {
                poco.LeadRolePath = (LeadRolePath)lazyLeadRolePath.Value;
            }

            if (poco.NoDisjunctiveOrNegatedActionError == null && !string.IsNullOrEmpty(dto.NoDisjunctiveOrNegatedActionError) && cache.TryGetValue(dto.NoDisjunctiveOrNegatedActionError, out var lazyNoDisjunctiveOrNegatedActionError))
            {
                poco.NoDisjunctiveOrNegatedActionError = (DynamicRuleNoDisjunctiveOrNegatedActionError)lazyNoDisjunctiveOrNegatedActionError.Value;
            }

            if (poco.RequiresEventAndActionError == null && !string.IsNullOrEmpty(dto.RequiresEventAndActionError) && cache.TryGetValue(dto.RequiresEventAndActionError, out var lazyRequiresEventAndActionError))
            {
                poco.RequiresEventAndActionError = (DynamicRuleRequiresEventAndActionError)lazyRequiresEventAndActionError.Value;
            }
        }

        /// <summary>
        /// Queries the objects that are contained by the <see cref="DynamicRule"/>, which are the values of its
        /// <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="DynamicRule"/> that is the container
        /// </param>
        /// <returns>
        /// The contained objects
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> is null
        /// </exception>
        public static IEnumerable<Kalliope.Core.ModelThing> QueryContainedModelThings(this Kalliope.Core.DynamicRule poco)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            var modelThings = new List<Kalliope.Core.ModelThing>();

            if (poco.DisjunctionRequiresPositiveEventError != null)
            {
                modelThings.Add(poco.DisjunctionRequiresPositiveEventError);
            }

            modelThings.AddRange(poco.Extensions);

            if (poco.LeadRolePath != null)
            {
                modelThings.Add(poco.LeadRolePath);
            }

            if (poco.NoDisjunctiveOrNegatedActionError != null)
            {
                modelThings.Add(poco.NoDisjunctiveOrNegatedActionError);
            }

            if (poco.RequiresEventAndActionError != null)
            {
                modelThings.Add(poco.RequiresEventAndActionError);
            }

            return modelThings;
        }

        /// <summary>
        /// Removes objects from the <see cref="AggregationKind.Composite"/> properties of the <see cref="DynamicRule"/>, because they
        /// have been moved to another container. A <see cref="Kalliope.Core.ModelError"/> is not removed, as it is contained by every object that has the error
        /// </summary>
        /// <param name="poco">
        /// The <see cref="DynamicRule"/> that is the previous container
        /// </param>
        /// <param name="identifiers">
        /// The unique identifiers of the objects that have been moved
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="identifiers"/> is null
        /// </exception>
        public static void RemoveContainedModelThings(this Kalliope.Core.DynamicRule poco, HashSet<string> identifiers)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            if (identifiers == null)
            {
                throw new ArgumentNullException(nameof(identifiers), $"the {nameof(identifiers)} may not be null");
            }

            poco.Extensions.RemoveAll(x => identifiers.Contains(x.Id));

            if (poco.LeadRolePath != null && identifiers.Contains(poco.LeadRolePath.Id))
            {
                poco.LeadRolePath = null;
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
