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

            Lazy<Kalliope.Core.ModelThing> lazyPoco;

            var associatedModelErrorsToAdd = dto.AssociatedModelErrors.Except(poco.AssociatedModelErrors.Select(x => x.Id));
            foreach (var identifier in associatedModelErrorsToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var modelError = (ModelError)lazyPoco.Value;
                    poco.AssociatedModelErrors.Add(modelError);
                }
            }

            var calculatedConditionsToAdd = dto.CalculatedConditions.Except(poco.CalculatedConditions.Select(x => x.Id));
            foreach (var identifier in calculatedConditionsToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var calculatedPathValue = (CalculatedPathValue)lazyPoco.Value;
                    poco.CalculatedConditions.Add(calculatedPathValue);
                }
            }

            var calculatedValuesToAdd = dto.CalculatedValues.Except(poco.CalculatedValues.Select(x => x.Id));
            foreach (var identifier in calculatedValuesToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var calculatedPathValue = (CalculatedPathValue)lazyPoco.Value;
                    poco.CalculatedValues.Add(calculatedPathValue);
                }
            }

            var extensionModelErrorsToAdd = dto.ExtensionModelErrors.Except(poco.ExtensionModelErrors.Select(x => x.Id));
            foreach (var identifier in extensionModelErrorsToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var modelError = (ModelError)lazyPoco.Value;
                    poco.ExtensionModelErrors.Add(modelError);
                }
            }

            var extensionsToAdd = dto.Extensions.Except(poco.Extensions.Select(x => x.Id));
            foreach (var identifier in extensionsToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var extension = (Extension)lazyPoco.Value;
                    poco.Extensions.Add(extension);
                }
            }

            if (poco.Note == null && !string.IsNullOrEmpty(dto.Note) && cache.TryGetValue(dto.Note, out lazyPoco))
            {
                poco.Note = (Note)lazyPoco.Value;
            }

            var objectUnifiersToAdd = dto.ObjectUnifiers.Except(poco.ObjectUnifiers.Select(x => x.Id));
            foreach (var identifier in objectUnifiersToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var pathObjectUnifier = (PathObjectUnifier)lazyPoco.Value;
                    poco.ObjectUnifiers.Add(pathObjectUnifier);
                }
            }

            var pathedRolesToAdd = dto.PathedRoles.Except(poco.PathedRoles.Select(x => x.Id));
            foreach (var identifier in pathedRolesToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var pathedRole = (PathedRole)lazyPoco.Value;
                    poco.PathedRoles.Add(pathedRole);
                }
            }

            if (poco.PathRoot == null && !string.IsNullOrEmpty(dto.PathRoot) && cache.TryGetValue(dto.PathRoot, out lazyPoco))
            {
                poco.PathRoot = (RolePathObjectTypeRoot)lazyPoco.Value;
            }

            if (poco.RootObjectType == null && !string.IsNullOrEmpty(dto.RootObjectType) && cache.TryGetValue(dto.RootObjectType, out lazyPoco))
            {
                poco.RootObjectType = (ObjectType)lazyPoco.Value;
            }

            if (poco.RootObjectTypeRequiredError == null && !string.IsNullOrEmpty(dto.RootObjectTypeRequiredError) && cache.TryGetValue(dto.RootObjectTypeRequiredError, out lazyPoco))
            {
                poco.RootObjectTypeRequiredError = (PathRequiresRootObjectTypeError)lazyPoco.Value;
            }

            var subPathsToAdd = dto.SubPaths.Except(poco.SubPaths.Select(x => x.Id));
            foreach (var identifier in subPathsToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var roleSubPath = (RoleSubPath)lazyPoco.Value;
                    poco.SubPaths.Add(roleSubPath);
                }
            }

            var subqueryParameterInputsToAdd = dto.SubqueryParameterInputs.Except(poco.SubqueryParameterInputs.Select(x => x.Id));
            foreach (var identifier in subqueryParameterInputsToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var subqueryParameterInputs = (SubqueryParameterInputs)lazyPoco.Value;
                    poco.SubqueryParameterInputs.Add(subqueryParameterInputs);
                }
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
