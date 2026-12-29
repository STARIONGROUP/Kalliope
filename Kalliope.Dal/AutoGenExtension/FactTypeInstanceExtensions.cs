// -------------------------------------------------------------------------------------------------
// <copyright file="FactTypeInstanceExtensions.cs" company="Starion Group S.A.">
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
    /// A static class that provides extension methods for the <see cref="FactTypeInstance"/> class
    /// </summary>
    public static class FactTypeInstanceExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="FactTypeInstance"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="FactTypeInstance"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="FactTypeInstance"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Core.FactTypeInstance poco, Kalliope.DTO.FactTypeInstance dto)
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

            poco.Name = dto.Name;

            if (poco.ObjectifyingInstance != null && poco.ObjectifyingInstance.Id != dto.ObjectifyingInstance)
            {
                poco.ObjectifyingInstance = null;
            }

            if (poco.ObjectifyingInstanceRequiredError != null && poco.ObjectifyingInstanceRequiredError.Id != dto.ObjectifyingInstanceRequiredError)
            {
                identifiersOfObjectsToDelete.Add(poco.ObjectifyingInstanceRequiredError.Id);
                poco.ObjectifyingInstanceRequiredError = null;
            }

            var roleInstancesToDelete = poco.RoleInstances.Select(x => x.Id).Except(dto.RoleInstances).ToList();
            foreach (var identifier in roleInstancesToDelete)
            {
                var factTypeRoleInstance = poco.RoleInstances.Single(x => x.Id == identifier);
                poco.RoleInstances.Remove(factTypeRoleInstance);
            }

            if (poco.TooFewFactTypeRoleInstancesError != null && poco.TooFewFactTypeRoleInstancesError.Id != dto.TooFewFactTypeRoleInstancesError)
            {
                identifiersOfObjectsToDelete.Add(poco.TooFewFactTypeRoleInstancesError.Id);
                poco.TooFewFactTypeRoleInstancesError = null;
            }

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="FactTypeInstance"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="FactTypeInstance"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="FactTypeInstance"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Core.FactTypeInstance poco, Kalliope.DTO.FactTypeInstance dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            if (poco.ObjectifyingInstance == null && !string.IsNullOrEmpty(dto.ObjectifyingInstance) && cache.TryGetValue(dto.ObjectifyingInstance, out lazyPoco))
            {
                poco.ObjectifyingInstance = (ObjectTypeInstance)lazyPoco.Value;
            }

            if (poco.ObjectifyingInstanceRequiredError == null && !string.IsNullOrEmpty(dto.ObjectifyingInstanceRequiredError) && cache.TryGetValue(dto.ObjectifyingInstanceRequiredError, out lazyPoco))
            {
                poco.ObjectifyingInstanceRequiredError = (ObjectifyingInstanceRequiredError)lazyPoco.Value;
            }

            var roleInstancesIndex = 0;
            foreach (var identifier in dto.RoleInstances)
            {
                if (roleInstancesIndex < poco.RoleInstances.Count && poco.RoleInstances[roleInstancesIndex].Id == identifier)
                {
                    roleInstancesIndex++;
                    continue;
                }

                var existingIndex = poco.RoleInstances.FindIndex(roleInstancesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var factTypeRoleInstance = poco.RoleInstances[existingIndex];
                    poco.RoleInstances.RemoveAt(existingIndex);
                    poco.RoleInstances.Insert(roleInstancesIndex, factTypeRoleInstance);
                    roleInstancesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var factTypeRoleInstance = (FactTypeRoleInstance)lazyPoco.Value;
                    poco.RoleInstances.Insert(roleInstancesIndex, factTypeRoleInstance);
                    roleInstancesIndex++;
                }
            }

            if (poco.TooFewFactTypeRoleInstancesError == null && !string.IsNullOrEmpty(dto.TooFewFactTypeRoleInstancesError) && cache.TryGetValue(dto.TooFewFactTypeRoleInstancesError, out lazyPoco))
            {
                poco.TooFewFactTypeRoleInstancesError = (TooFewFactTypeRoleInstancesError)lazyPoco.Value;
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
