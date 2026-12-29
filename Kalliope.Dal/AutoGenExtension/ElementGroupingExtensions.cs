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

            var excludedChildGroupingsToDelete = poco.ExcludedChildGroupings.Select(x => x.Id).Except(dto.ExcludedChildGroupings).ToList();
            foreach (var identifier in excludedChildGroupingsToDelete)
            {
                var elementGrouping = poco.ExcludedChildGroupings.Single(x => x.Id == identifier);
                poco.ExcludedChildGroupings.Remove(elementGrouping);
            }

            var excludedElementsToDelete = poco.ExcludedElements.Select(x => x.Id).Except(dto.ExcludedElements).ToList();
            foreach (var identifier in excludedElementsToDelete)
            {
                var ormModelElement = poco.ExcludedElements.Single(x => x.Id == identifier);
                poco.ExcludedElements.Remove(ormModelElement);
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
                var ormModelElement = poco.IncludedElements.Single(x => x.Id == identifier);
                poco.IncludedElements.Remove(ormModelElement);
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

            Lazy<Kalliope.Core.ModelThing> lazyPoco;

            var associatedModelErrorsIndex = 0;
            foreach (var identifier in dto.AssociatedModelErrors)
            {
                if (associatedModelErrorsIndex < poco.AssociatedModelErrors.Count && poco.AssociatedModelErrors[associatedModelErrorsIndex].Id == identifier)
                {
                    associatedModelErrorsIndex++;
                    continue;
                }

                var existingIndex = poco.AssociatedModelErrors.FindIndex(associatedModelErrorsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var modelError = poco.AssociatedModelErrors[existingIndex];
                    poco.AssociatedModelErrors.RemoveAt(existingIndex);
                    poco.AssociatedModelErrors.Insert(associatedModelErrorsIndex, modelError);
                    associatedModelErrorsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var modelError = (ModelError)lazyPoco.Value;
                    poco.AssociatedModelErrors.Insert(associatedModelErrorsIndex, modelError);
                    associatedModelErrorsIndex++;
                }
            }

            var childGroupingsIndex = 0;
            foreach (var identifier in dto.ChildGroupings)
            {
                if (childGroupingsIndex < poco.ChildGroupings.Count && poco.ChildGroupings[childGroupingsIndex].Id == identifier)
                {
                    childGroupingsIndex++;
                    continue;
                }

                var existingIndex = poco.ChildGroupings.FindIndex(childGroupingsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var elementGrouping = poco.ChildGroupings[existingIndex];
                    poco.ChildGroupings.RemoveAt(existingIndex);
                    poco.ChildGroupings.Insert(childGroupingsIndex, elementGrouping);
                    childGroupingsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var elementGrouping = (ElementGrouping)lazyPoco.Value;
                    poco.ChildGroupings.Insert(childGroupingsIndex, elementGrouping);
                    childGroupingsIndex++;
                }
            }

            if (poco.Definition == null && !string.IsNullOrEmpty(dto.Definition) && cache.TryGetValue(dto.Definition, out lazyPoco))
            {
                poco.Definition = (Definition)lazyPoco.Value;
            }

            if (poco.DuplicateNameError == null && !string.IsNullOrEmpty(dto.DuplicateNameError) && cache.TryGetValue(dto.DuplicateNameError, out lazyPoco))
            {
                poco.DuplicateNameError = (ElementGroupingDuplicateNameError)lazyPoco.Value;
            }

            var excludedChildGroupingsIndex = 0;
            foreach (var identifier in dto.ExcludedChildGroupings)
            {
                if (excludedChildGroupingsIndex < poco.ExcludedChildGroupings.Count && poco.ExcludedChildGroupings[excludedChildGroupingsIndex].Id == identifier)
                {
                    excludedChildGroupingsIndex++;
                    continue;
                }

                var existingIndex = poco.ExcludedChildGroupings.FindIndex(excludedChildGroupingsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var elementGrouping = poco.ExcludedChildGroupings[existingIndex];
                    poco.ExcludedChildGroupings.RemoveAt(existingIndex);
                    poco.ExcludedChildGroupings.Insert(excludedChildGroupingsIndex, elementGrouping);
                    excludedChildGroupingsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var elementGrouping = (ElementGrouping)lazyPoco.Value;
                    poco.ExcludedChildGroupings.Insert(excludedChildGroupingsIndex, elementGrouping);
                    excludedChildGroupingsIndex++;
                }
            }

            var excludedElementsIndex = 0;
            foreach (var identifier in dto.ExcludedElements)
            {
                if (excludedElementsIndex < poco.ExcludedElements.Count && poco.ExcludedElements[excludedElementsIndex].Id == identifier)
                {
                    excludedElementsIndex++;
                    continue;
                }

                var existingIndex = poco.ExcludedElements.FindIndex(excludedElementsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var ormModelElement = poco.ExcludedElements[existingIndex];
                    poco.ExcludedElements.RemoveAt(existingIndex);
                    poco.ExcludedElements.Insert(excludedElementsIndex, ormModelElement);
                    excludedElementsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var ormModelElement = (OrmModelElement)lazyPoco.Value;
                    poco.ExcludedElements.Insert(excludedElementsIndex, ormModelElement);
                    excludedElementsIndex++;
                }
            }

            var extensionModelErrorsIndex = 0;
            foreach (var identifier in dto.ExtensionModelErrors)
            {
                if (extensionModelErrorsIndex < poco.ExtensionModelErrors.Count && poco.ExtensionModelErrors[extensionModelErrorsIndex].Id == identifier)
                {
                    extensionModelErrorsIndex++;
                    continue;
                }

                var existingIndex = poco.ExtensionModelErrors.FindIndex(extensionModelErrorsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var modelError = poco.ExtensionModelErrors[existingIndex];
                    poco.ExtensionModelErrors.RemoveAt(existingIndex);
                    poco.ExtensionModelErrors.Insert(extensionModelErrorsIndex, modelError);
                    extensionModelErrorsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var modelError = (ModelError)lazyPoco.Value;
                    poco.ExtensionModelErrors.Insert(extensionModelErrorsIndex, modelError);
                    extensionModelErrorsIndex++;
                }
            }

            var extensionsIndex = 0;
            foreach (var identifier in dto.Extensions)
            {
                if (extensionsIndex < poco.Extensions.Count && poco.Extensions[extensionsIndex].Id == identifier)
                {
                    extensionsIndex++;
                    continue;
                }

                var existingIndex = poco.Extensions.FindIndex(extensionsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var extension = poco.Extensions[existingIndex];
                    poco.Extensions.RemoveAt(existingIndex);
                    poco.Extensions.Insert(extensionsIndex, extension);
                    extensionsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var extension = (Extension)lazyPoco.Value;
                    poco.Extensions.Insert(extensionsIndex, extension);
                    extensionsIndex++;
                }
            }

            var includedChildGroupingsIndex = 0;
            foreach (var identifier in dto.IncludedChildGroupings)
            {
                if (includedChildGroupingsIndex < poco.IncludedChildGroupings.Count && poco.IncludedChildGroupings[includedChildGroupingsIndex].Id == identifier)
                {
                    includedChildGroupingsIndex++;
                    continue;
                }

                var existingIndex = poco.IncludedChildGroupings.FindIndex(includedChildGroupingsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var elementGrouping = poco.IncludedChildGroupings[existingIndex];
                    poco.IncludedChildGroupings.RemoveAt(existingIndex);
                    poco.IncludedChildGroupings.Insert(includedChildGroupingsIndex, elementGrouping);
                    includedChildGroupingsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var elementGrouping = (ElementGrouping)lazyPoco.Value;
                    poco.IncludedChildGroupings.Insert(includedChildGroupingsIndex, elementGrouping);
                    includedChildGroupingsIndex++;
                }
            }

            var includedElementsIndex = 0;
            foreach (var identifier in dto.IncludedElements)
            {
                if (includedElementsIndex < poco.IncludedElements.Count && poco.IncludedElements[includedElementsIndex].Id == identifier)
                {
                    includedElementsIndex++;
                    continue;
                }

                var existingIndex = poco.IncludedElements.FindIndex(includedElementsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var ormModelElement = poco.IncludedElements[existingIndex];
                    poco.IncludedElements.RemoveAt(existingIndex);
                    poco.IncludedElements.Insert(includedElementsIndex, ormModelElement);
                    includedElementsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var ormModelElement = (OrmModelElement)lazyPoco.Value;
                    poco.IncludedElements.Insert(includedElementsIndex, ormModelElement);
                    includedElementsIndex++;
                }
            }

            var membershipContradictionErrorsIndex = 0;
            foreach (var identifier in dto.MembershipContradictionErrors)
            {
                if (membershipContradictionErrorsIndex < poco.MembershipContradictionErrors.Count && poco.MembershipContradictionErrors[membershipContradictionErrorsIndex].Id == identifier)
                {
                    membershipContradictionErrorsIndex++;
                    continue;
                }

                var existingIndex = poco.MembershipContradictionErrors.FindIndex(membershipContradictionErrorsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var elementGroupingMembershipContradictionError = poco.MembershipContradictionErrors[existingIndex];
                    poco.MembershipContradictionErrors.RemoveAt(existingIndex);
                    poco.MembershipContradictionErrors.Insert(membershipContradictionErrorsIndex, elementGroupingMembershipContradictionError);
                    membershipContradictionErrorsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var elementGroupingMembershipContradictionError = (ElementGroupingMembershipContradictionError)lazyPoco.Value;
                    poco.MembershipContradictionErrors.Insert(membershipContradictionErrorsIndex, elementGroupingMembershipContradictionError);
                    membershipContradictionErrorsIndex++;
                }
            }

            if (poco.Note == null && !string.IsNullOrEmpty(dto.Note) && cache.TryGetValue(dto.Note, out lazyPoco))
            {
                poco.Note = (Note)lazyPoco.Value;
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
