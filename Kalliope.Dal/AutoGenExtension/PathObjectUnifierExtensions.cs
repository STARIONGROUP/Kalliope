// -------------------------------------------------------------------------------------------------
// <copyright file="PathObjectUnifierExtensions.cs" company="Starion Group S.A.">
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
    /// A static class that provides extension methods for the <see cref="PathObjectUnifier"/> class
    /// </summary>
    public static class PathObjectUnifierExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="PathObjectUnifier"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="PathObjectUnifier"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="PathObjectUnifier"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Core.PathObjectUnifier poco, Kalliope.DTO.PathObjectUnifier dto)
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

            if (poco.CompatibilityError != null && poco.CompatibilityError.Id != dto.CompatibilityError)
            {
                identifiersOfObjectsToDelete.Add(poco.CompatibilityError.Id);
                poco.CompatibilityError = null;
            }

            if (poco.DynamicObjectAddPartialIdentifierError != null && poco.DynamicObjectAddPartialIdentifierError.Id != dto.DynamicObjectAddPartialIdentifierError)
            {
                identifiersOfObjectsToDelete.Add(poco.DynamicObjectAddPartialIdentifierError.Id);
                poco.DynamicObjectAddPartialIdentifierError = null;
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

            if (poco.MismatchedDynamicStateError != null && poco.MismatchedDynamicStateError.Id != dto.MismatchedDynamicStateError)
            {
                identifiersOfObjectsToDelete.Add(poco.MismatchedDynamicStateError.Id);
                poco.MismatchedDynamicStateError = null;
            }

            var pathedRolesToDelete = poco.PathedRoles.Select(x => x.Id).Except(dto.PathedRoles).ToList();
            foreach (var identifier in pathedRolesToDelete)
            {
                var pathedRole = poco.PathedRoles.Single(x => x.Id == identifier);
                poco.PathedRoles.Remove(pathedRole);
            }

            var pathRootsToDelete = poco.PathRoots.Select(x => x.Id).Except(dto.PathRoots).ToList();
            foreach (var identifier in pathRootsToDelete)
            {
                var rolePathObjectTypeRoot = poco.PathRoots.Single(x => x.Id == identifier);
                poco.PathRoots.Remove(rolePathObjectTypeRoot);
            }

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="PathObjectUnifier"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="PathObjectUnifier"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="PathObjectUnifier"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Core.PathObjectUnifier poco, Kalliope.DTO.PathObjectUnifier dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            if (poco.CompatibilityError == null && !string.IsNullOrEmpty(dto.CompatibilityError) && cache.TryGetValue(dto.CompatibilityError, out lazyPoco))
            {
                poco.CompatibilityError = (PathObjectUnifierRequiresCompatibleObjectTypesError)lazyPoco.Value;
            }

            if (poco.DynamicObjectAddPartialIdentifierError == null && !string.IsNullOrEmpty(dto.DynamicObjectAddPartialIdentifierError) && cache.TryGetValue(dto.DynamicObjectAddPartialIdentifierError, out lazyPoco))
            {
                poco.DynamicObjectAddPartialIdentifierError = (DynamicObjectAddPartialIdentifierError)lazyPoco.Value;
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

            if (poco.MismatchedDynamicStateError == null && !string.IsNullOrEmpty(dto.MismatchedDynamicStateError) && cache.TryGetValue(dto.MismatchedDynamicStateError, out lazyPoco))
            {
                poco.MismatchedDynamicStateError = (ObjectUnifierMismatchedDynamicStateError)lazyPoco.Value;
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

            var pathRootsIndex = 0;
            foreach (var identifier in dto.PathRoots)
            {
                if (pathRootsIndex < poco.PathRoots.Count && poco.PathRoots[pathRootsIndex].Id == identifier)
                {
                    pathRootsIndex++;
                    continue;
                }

                var existingIndex = poco.PathRoots.FindIndex(pathRootsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var rolePathObjectTypeRoot = poco.PathRoots[existingIndex];
                    poco.PathRoots.RemoveAt(existingIndex);
                    poco.PathRoots.Insert(pathRootsIndex, rolePathObjectTypeRoot);
                    pathRootsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var rolePathObjectTypeRoot = (RolePathObjectTypeRoot)lazyPoco.Value;
                    poco.PathRoots.Insert(pathRootsIndex, rolePathObjectTypeRoot);
                    pathRootsIndex++;
                }
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
