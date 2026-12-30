// -------------------------------------------------------------------------------------------------
// <copyright file="LeadRolePathExtensions.cs" company="Starion Group S.A.">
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
    /// A static class that provides extension methods for the <see cref="LeadRolePath"/> class
    /// </summary>
    public static class LeadRolePathExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="LeadRolePath"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="LeadRolePath"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="LeadRolePath"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Core.LeadRolePath poco, Kalliope.DTO.LeadRolePath dto)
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

            var calculatedConditionsToDelete = poco.CalculatedConditions.Select(x => x.Id).Except(dto.CalculatedConditions).ToList();
            foreach (var identifier in calculatedConditionsToDelete)
            {
                var calculatedPathValue = poco.CalculatedConditions.Single(x => x.Id == identifier);
                poco.CalculatedConditions.Remove(calculatedPathValue);
            }

            var calculatedValuesToDelete = poco.CalculatedValues.Select(x => x.Id).Except(dto.CalculatedValues).ToList();
            identifiersOfObjectsToDelete.AddRange(calculatedValuesToDelete);
            foreach (var identifier in calculatedValuesToDelete)
            {
                var calculatedPathValue = poco.CalculatedValues.Single(x => x.Id == identifier);
                poco.CalculatedValues.Remove(calculatedPathValue);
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

            if (poco.Note != null && poco.Note.Id != dto.Note)
            {
                identifiersOfObjectsToDelete.Add(poco.Note.Id);
                poco.Note = null;
            }

            var objectUnifiersToDelete = poco.ObjectUnifiers.Select(x => x.Id).Except(dto.ObjectUnifiers).ToList();
            identifiersOfObjectsToDelete.AddRange(objectUnifiersToDelete);
            foreach (var identifier in objectUnifiersToDelete)
            {
                var pathObjectUnifier = poco.ObjectUnifiers.Single(x => x.Id == identifier);
                poco.ObjectUnifiers.Remove(pathObjectUnifier);
            }

            var pathedRolesToDelete = poco.PathedRoles.Select(x => x.Id).Except(dto.PathedRoles).ToList();
            identifiersOfObjectsToDelete.AddRange(pathedRolesToDelete);
            foreach (var identifier in pathedRolesToDelete)
            {
                var pathedRole = poco.PathedRoles.Single(x => x.Id == identifier);
                poco.PathedRoles.Remove(pathedRole);
            }

            if (poco.PathRoot != null && poco.PathRoot.Id != dto.PathRoot)
            {
                identifiersOfObjectsToDelete.Add(poco.PathRoot.Id);
                poco.PathRoot = null;
            }

            if (poco.RootObjectType != null && poco.RootObjectType.Id != dto.RootObjectType)
            {
                poco.RootObjectType = null;
            }

            if (poco.RootObjectTypeRequiredError != null && poco.RootObjectTypeRequiredError.Id != dto.RootObjectTypeRequiredError)
            {
                identifiersOfObjectsToDelete.Add(poco.RootObjectTypeRequiredError.Id);
                poco.RootObjectTypeRequiredError = null;
            }

            poco.SplitCombinationOperator = dto.SplitCombinationOperator;

            poco.SplitIsNegated = dto.SplitIsNegated;

            var subPathsToDelete = poco.SubPaths.Select(x => x.Id).Except(dto.SubPaths).ToList();
            identifiersOfObjectsToDelete.AddRange(subPathsToDelete);
            foreach (var identifier in subPathsToDelete)
            {
                var roleSubPath = poco.SubPaths.Single(x => x.Id == identifier);
                poco.SubPaths.Remove(roleSubPath);
            }

            var subqueryParameterInputsToDelete = poco.SubqueryParameterInputs.Select(x => x.Id).Except(dto.SubqueryParameterInputs).ToList();
            identifiersOfObjectsToDelete.AddRange(subqueryParameterInputsToDelete);
            foreach (var identifier in subqueryParameterInputsToDelete)
            {
                var subqueryParameterInputs = poco.SubqueryParameterInputs.Single(x => x.Id == identifier);
                poco.SubqueryParameterInputs.Remove(subqueryParameterInputs);
            }

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="LeadRolePath"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="LeadRolePath"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="LeadRolePath"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Core.LeadRolePath poco, Kalliope.DTO.LeadRolePath dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            poco.CalculatedConditions.UpdateReferences(dto.CalculatedConditions, cache);

            poco.CalculatedValues.UpdateReferences(dto.CalculatedValues, cache);

            poco.ExtensionModelErrors.UpdateReferences(dto.ExtensionModelErrors, cache);

            poco.Extensions.UpdateReferences(dto.Extensions, cache);

            if (poco.Note == null && !string.IsNullOrEmpty(dto.Note) && cache.TryGetValue(dto.Note, out var lazyNote))
            {
                poco.Note = (Note)lazyNote.Value;
            }

            poco.ObjectUnifiers.UpdateReferences(dto.ObjectUnifiers, cache);

            poco.PathedRoles.UpdateReferences(dto.PathedRoles, cache);

            if (poco.PathRoot == null && !string.IsNullOrEmpty(dto.PathRoot) && cache.TryGetValue(dto.PathRoot, out var lazyPathRoot))
            {
                poco.PathRoot = (RolePathObjectTypeRoot)lazyPathRoot.Value;
            }

            if (poco.RootObjectType == null && !string.IsNullOrEmpty(dto.RootObjectType) && cache.TryGetValue(dto.RootObjectType, out var lazyRootObjectType))
            {
                poco.RootObjectType = (ObjectType)lazyRootObjectType.Value;
            }

            if (poco.RootObjectTypeRequiredError == null && !string.IsNullOrEmpty(dto.RootObjectTypeRequiredError) && cache.TryGetValue(dto.RootObjectTypeRequiredError, out var lazyRootObjectTypeRequiredError))
            {
                poco.RootObjectTypeRequiredError = (PathRequiresRootObjectTypeError)lazyRootObjectTypeRequiredError.Value;
            }

            poco.SubPaths.UpdateReferences(dto.SubPaths, cache);

            poco.SubqueryParameterInputs.UpdateReferences(dto.SubqueryParameterInputs, cache);
        }

        /// <summary>
        /// Queries the objects that are contained by the <see cref="LeadRolePath"/>, which are the values of its
        /// <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="LeadRolePath"/> that is the container
        /// </param>
        /// <returns>
        /// The contained objects
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> is null
        /// </exception>
        public static IEnumerable<Kalliope.Core.ModelThing> QueryContainedModelThings(this Kalliope.Core.LeadRolePath poco)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            var modelThings = new List<Kalliope.Core.ModelThing>();

            modelThings.AddRange(poco.CalculatedValues);

            modelThings.AddRange(poco.Extensions);

            if (poco.Note != null)
            {
                modelThings.Add(poco.Note);
            }

            modelThings.AddRange(poco.ObjectUnifiers);

            modelThings.AddRange(poco.PathedRoles);

            if (poco.PathRoot != null)
            {
                modelThings.Add(poco.PathRoot);
            }

            if (poco.RootObjectTypeRequiredError != null)
            {
                modelThings.Add(poco.RootObjectTypeRequiredError);
            }

            modelThings.AddRange(poco.SubPaths);

            modelThings.AddRange(poco.SubqueryParameterInputs);

            return modelThings;
        }

        /// <summary>
        /// Removes objects from the <see cref="AggregationKind.Composite"/> properties of the <see cref="LeadRolePath"/>, because they
        /// have been moved to another container. A <see cref="Kalliope.Core.ModelError"/> is not removed, as it is contained by every object that has the error
        /// </summary>
        /// <param name="poco">
        /// The <see cref="LeadRolePath"/> that is the previous container
        /// </param>
        /// <param name="identifiers">
        /// The unique identifiers of the objects that have been moved
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="identifiers"/> is null
        /// </exception>
        public static void RemoveContainedModelThings(this Kalliope.Core.LeadRolePath poco, HashSet<string> identifiers)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            if (identifiers == null)
            {
                throw new ArgumentNullException(nameof(identifiers), $"the {nameof(identifiers)} may not be null");
            }

            poco.CalculatedValues.RemoveAll(x => identifiers.Contains(x.Id));

            poco.Extensions.RemoveAll(x => identifiers.Contains(x.Id));

            if (poco.Note != null && identifiers.Contains(poco.Note.Id))
            {
                poco.Note = null;
            }

            poco.ObjectUnifiers.RemoveAll(x => identifiers.Contains(x.Id));

            poco.PathedRoles.RemoveAll(x => identifiers.Contains(x.Id));

            if (poco.PathRoot != null && identifiers.Contains(poco.PathRoot.Id))
            {
                poco.PathRoot = null;
            }

            poco.SubPaths.RemoveAll(x => identifiers.Contains(x.Id));

            poco.SubqueryParameterInputs.RemoveAll(x => identifiers.Contains(x.Id));
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
