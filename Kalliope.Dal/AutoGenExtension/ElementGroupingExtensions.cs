// -------------------------------------------------------------------------------------------------
// <copyright file="ElementGroupingExtensions.cs" company="Starion Group S.A.">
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
    /// A static class that provides extension methods for the <see cref="ElementGrouping"/> class
    /// </summary>
    public static class ElementGroupingExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="ElementGrouping"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ElementGrouping"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="ElementGrouping"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Core.ElementGrouping poco, Kalliope.DTO.ElementGrouping dto)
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

            var childGroupingsToDelete = poco.ChildGroupings.Select(x => x.Id).Except(dto.ChildGroupings).ToList();
            foreach (var identifier in childGroupingsToDelete)
            {
                var elementGrouping = poco.ChildGroupings.Single(x => x.Id == identifier);
                poco.ChildGroupings.Remove(elementGrouping);
            }

            if (poco.Definition != null && poco.Definition.Id != dto.Definition)
            {
                identifiersOfObjectsToDelete.Add(poco.Definition.Id);
                poco.Definition = null;
            }

            if (poco.DuplicateNameError != null && poco.DuplicateNameError.Id != dto.DuplicateNameError)
            {
                poco.DuplicateNameError = null;
            }

            var elementsToDelete = poco.Elements.Select(x => x.Id).Except(dto.Elements).ToList();
            foreach (var identifier in elementsToDelete)
            {
                var modelThing = poco.Elements.Single(x => x.Id == identifier);
                poco.Elements.Remove(modelThing);
            }

            var excludedChildGroupingsToDelete = poco.ExcludedChildGroupings.Select(x => x.Id).Except(dto.ExcludedChildGroupings).ToList();
            foreach (var identifier in excludedChildGroupingsToDelete)
            {
                var elementGrouping = poco.ExcludedChildGroupings.Single(x => x.Id == identifier);
                poco.ExcludedChildGroupings.Remove(elementGrouping);
            }

            var excludedElementsToDelete = poco.ExcludedElements.Select(x => x.Id).Except(dto.ExcludedElements).ToList();
            foreach (var identifier in excludedElementsToDelete)
            {
                var modelThing = poco.ExcludedElements.Single(x => x.Id == identifier);
                poco.ExcludedElements.Remove(modelThing);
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

            var includedChildGroupingsToDelete = poco.IncludedChildGroupings.Select(x => x.Id).Except(dto.IncludedChildGroupings).ToList();
            foreach (var identifier in includedChildGroupingsToDelete)
            {
                var elementGrouping = poco.IncludedChildGroupings.Single(x => x.Id == identifier);
                poco.IncludedChildGroupings.Remove(elementGrouping);
            }

            var includedElementsToDelete = poco.IncludedElements.Select(x => x.Id).Except(dto.IncludedElements).ToList();
            foreach (var identifier in includedElementsToDelete)
            {
                var modelThing = poco.IncludedElements.Single(x => x.Id == identifier);
                poco.IncludedElements.Remove(modelThing);
            }

            var membershipContradictionErrorsToDelete = poco.MembershipContradictionErrors.Select(x => x.Id).Except(dto.MembershipContradictionErrors).ToList();
            identifiersOfObjectsToDelete.AddRange(membershipContradictionErrorsToDelete);
            foreach (var identifier in membershipContradictionErrorsToDelete)
            {
                var elementGroupingMembershipContradictionError = poco.MembershipContradictionErrors.Single(x => x.Id == identifier);
                poco.MembershipContradictionErrors.Remove(elementGroupingMembershipContradictionError);
            }

            poco.Name = dto.Name;

            if (poco.Note != null && poco.Note.Id != dto.Note)
            {
                identifiersOfObjectsToDelete.Add(poco.Note.Id);
                poco.Note = null;
            }

            poco.Priority = dto.Priority;

            poco.TypeCompliance = dto.TypeCompliance;

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="ElementGrouping"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ElementGrouping"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="ElementGrouping"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Core.ElementGrouping poco, Kalliope.DTO.ElementGrouping dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            poco.ChildGroupings.UpdateReferences(dto.ChildGroupings, cache);

            if (poco.Definition == null && !string.IsNullOrEmpty(dto.Definition) && cache.TryGetValue(dto.Definition, out var lazyDefinition))
            {
                poco.Definition = (Definition)lazyDefinition.Value;
            }

            if (poco.DuplicateNameError == null && !string.IsNullOrEmpty(dto.DuplicateNameError) && cache.TryGetValue(dto.DuplicateNameError, out var lazyDuplicateNameError))
            {
                poco.DuplicateNameError = (ElementGroupingDuplicateNameError)lazyDuplicateNameError.Value;
            }

            poco.Elements.UpdateReferences(dto.Elements, cache);

            poco.ExcludedChildGroupings.UpdateReferences(dto.ExcludedChildGroupings, cache);

            poco.ExcludedElements.UpdateReferences(dto.ExcludedElements, cache);

            poco.ExtensionModelErrors.UpdateReferences(dto.ExtensionModelErrors, cache);

            poco.Extensions.UpdateReferences(dto.Extensions, cache);

            poco.IncludedChildGroupings.UpdateReferences(dto.IncludedChildGroupings, cache);

            poco.IncludedElements.UpdateReferences(dto.IncludedElements, cache);

            poco.MembershipContradictionErrors.UpdateReferences(dto.MembershipContradictionErrors, cache);

            if (poco.Note == null && !string.IsNullOrEmpty(dto.Note) && cache.TryGetValue(dto.Note, out var lazyNote))
            {
                poco.Note = (Note)lazyNote.Value;
            }
        }

        /// <summary>
        /// Queries the objects that are contained by the <see cref="ElementGrouping"/>, which are the values of its
        /// <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ElementGrouping"/> that is the container
        /// </param>
        /// <returns>
        /// The contained objects
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> is null
        /// </exception>
        public static IEnumerable<Kalliope.Core.ModelThing> QueryContainedModelThings(this Kalliope.Core.ElementGrouping poco)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            var modelThings = new List<Kalliope.Core.ModelThing>();

            if (poco.Definition != null)
            {
                modelThings.Add(poco.Definition);
            }

            modelThings.AddRange(poco.Extensions);

            modelThings.AddRange(poco.MembershipContradictionErrors);

            if (poco.Note != null)
            {
                modelThings.Add(poco.Note);
            }

            return modelThings;
        }

        /// <summary>
        /// Removes objects from the <see cref="AggregationKind.Composite"/> properties of the <see cref="ElementGrouping"/>, because they
        /// have been moved to another container. A <see cref="Kalliope.Core.ModelError"/> is not removed, as it is contained by every object that has the error
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ElementGrouping"/> that is the previous container
        /// </param>
        /// <param name="identifiers">
        /// The unique identifiers of the objects that have been moved
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="identifiers"/> is null
        /// </exception>
        public static void RemoveContainedModelThings(this Kalliope.Core.ElementGrouping poco, HashSet<string> identifiers)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            if (identifiers == null)
            {
                throw new ArgumentNullException(nameof(identifiers), $"the {nameof(identifiers)} may not be null");
            }

            if (poco.Definition != null && identifiers.Contains(poco.Definition.Id))
            {
                poco.Definition = null;
            }

            poco.Extensions.RemoveAll(x => identifiers.Contains(x.Id));

            if (poco.Note != null && identifiers.Contains(poco.Note.Id))
            {
                poco.Note = null;
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
