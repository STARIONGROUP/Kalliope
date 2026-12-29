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

            var calculatedConditionsIndex = 0;
            foreach (var identifier in dto.CalculatedConditions)
            {
                if (calculatedConditionsIndex < poco.CalculatedConditions.Count && poco.CalculatedConditions[calculatedConditionsIndex].Id == identifier)
                {
                    calculatedConditionsIndex++;
                    continue;
                }

                var existingIndex = poco.CalculatedConditions.FindIndex(calculatedConditionsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var calculatedPathValue = poco.CalculatedConditions[existingIndex];
                    poco.CalculatedConditions.RemoveAt(existingIndex);
                    poco.CalculatedConditions.Insert(calculatedConditionsIndex, calculatedPathValue);
                    calculatedConditionsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var calculatedPathValue = (CalculatedPathValue)lazyPoco.Value;
                    poco.CalculatedConditions.Insert(calculatedConditionsIndex, calculatedPathValue);
                    calculatedConditionsIndex++;
                }
            }

            var calculatedValuesIndex = 0;
            foreach (var identifier in dto.CalculatedValues)
            {
                if (calculatedValuesIndex < poco.CalculatedValues.Count && poco.CalculatedValues[calculatedValuesIndex].Id == identifier)
                {
                    calculatedValuesIndex++;
                    continue;
                }

                var existingIndex = poco.CalculatedValues.FindIndex(calculatedValuesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var calculatedPathValue = poco.CalculatedValues[existingIndex];
                    poco.CalculatedValues.RemoveAt(existingIndex);
                    poco.CalculatedValues.Insert(calculatedValuesIndex, calculatedPathValue);
                    calculatedValuesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var calculatedPathValue = (CalculatedPathValue)lazyPoco.Value;
                    poco.CalculatedValues.Insert(calculatedValuesIndex, calculatedPathValue);
                    calculatedValuesIndex++;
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

            if (poco.Note == null && !string.IsNullOrEmpty(dto.Note) && cache.TryGetValue(dto.Note, out lazyPoco))
            {
                poco.Note = (Note)lazyPoco.Value;
            }

            var objectUnifiersIndex = 0;
            foreach (var identifier in dto.ObjectUnifiers)
            {
                if (objectUnifiersIndex < poco.ObjectUnifiers.Count && poco.ObjectUnifiers[objectUnifiersIndex].Id == identifier)
                {
                    objectUnifiersIndex++;
                    continue;
                }

                var existingIndex = poco.ObjectUnifiers.FindIndex(objectUnifiersIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var pathObjectUnifier = poco.ObjectUnifiers[existingIndex];
                    poco.ObjectUnifiers.RemoveAt(existingIndex);
                    poco.ObjectUnifiers.Insert(objectUnifiersIndex, pathObjectUnifier);
                    objectUnifiersIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var pathObjectUnifier = (PathObjectUnifier)lazyPoco.Value;
                    poco.ObjectUnifiers.Insert(objectUnifiersIndex, pathObjectUnifier);
                    objectUnifiersIndex++;
                }
            }

            var pathedRolesIndex = 0;
            foreach (var identifier in dto.PathedRoles)
            {
                if (pathedRolesIndex < poco.PathedRoles.Count && poco.PathedRoles[pathedRolesIndex].Id == identifier)
                {
                    pathedRolesIndex++;
                    continue;
                }

                var existingIndex = poco.PathedRoles.FindIndex(pathedRolesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var pathedRole = poco.PathedRoles[existingIndex];
                    poco.PathedRoles.RemoveAt(existingIndex);
                    poco.PathedRoles.Insert(pathedRolesIndex, pathedRole);
                    pathedRolesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var pathedRole = (PathedRole)lazyPoco.Value;
                    poco.PathedRoles.Insert(pathedRolesIndex, pathedRole);
                    pathedRolesIndex++;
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

            var subPathsIndex = 0;
            foreach (var identifier in dto.SubPaths)
            {
                if (subPathsIndex < poco.SubPaths.Count && poco.SubPaths[subPathsIndex].Id == identifier)
                {
                    subPathsIndex++;
                    continue;
                }

                var existingIndex = poco.SubPaths.FindIndex(subPathsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var roleSubPath = poco.SubPaths[existingIndex];
                    poco.SubPaths.RemoveAt(existingIndex);
                    poco.SubPaths.Insert(subPathsIndex, roleSubPath);
                    subPathsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var roleSubPath = (RoleSubPath)lazyPoco.Value;
                    poco.SubPaths.Insert(subPathsIndex, roleSubPath);
                    subPathsIndex++;
                }
            }

            var subqueryParameterInputsIndex = 0;
            foreach (var identifier in dto.SubqueryParameterInputs)
            {
                if (subqueryParameterInputsIndex < poco.SubqueryParameterInputs.Count && poco.SubqueryParameterInputs[subqueryParameterInputsIndex].Id == identifier)
                {
                    subqueryParameterInputsIndex++;
                    continue;
                }

                var existingIndex = poco.SubqueryParameterInputs.FindIndex(subqueryParameterInputsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var subqueryParameterInputs = poco.SubqueryParameterInputs[existingIndex];
                    poco.SubqueryParameterInputs.RemoveAt(existingIndex);
                    poco.SubqueryParameterInputs.Insert(subqueryParameterInputsIndex, subqueryParameterInputs);
                    subqueryParameterInputsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var subqueryParameterInputs = (SubqueryParameterInputs)lazyPoco.Value;
                    poco.SubqueryParameterInputs.Insert(subqueryParameterInputsIndex, subqueryParameterInputs);
                    subqueryParameterInputsIndex++;
                }
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
