// -------------------------------------------------------------------------------------------------
// <copyright file="EntityTypeInstanceExtensions.cs" company="Starion Group S.A.">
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
    /// A static class that provides extension methods for the <see cref="EntityTypeInstance"/> class
    /// </summary>
    public static class EntityTypeInstanceExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="EntityTypeInstance"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="EntityTypeInstance"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="EntityTypeInstance"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Core.EntityTypeInstance poco, Kalliope.DTO.EntityTypeInstance dto)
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

            poco.IdentifierName = dto.IdentifierName;

            if (poco.ObjectifiedInstance != null && poco.ObjectifiedInstance.Id != dto.ObjectifiedInstance)
            {
                poco.ObjectifiedInstance = null;
            }

            if (poco.ObjectifiedInstanceRequiredError != null && poco.ObjectifiedInstanceRequiredError.Id != dto.ObjectifiedInstanceRequiredError)
            {
                identifiersOfObjectsToDelete.Add(poco.ObjectifiedInstanceRequiredError.Id);
                poco.ObjectifiedInstanceRequiredError = null;
            }

            var populationMandatoryErrorsToDelete = poco.PopulationMandatoryErrors.Select(x => x.Id).Except(dto.PopulationMandatoryErrors).ToList();
            identifiersOfObjectsToDelete.AddRange(populationMandatoryErrorsToDelete);
            foreach (var identifier in populationMandatoryErrorsToDelete)
            {
                var populationMandatoryError = poco.PopulationMandatoryErrors.Single(x => x.Id == identifier);
                poco.PopulationMandatoryErrors.Remove(populationMandatoryError);
            }

            var roleInstancesToDelete = poco.RoleInstances.Select(x => x.Id).Except(dto.RoleInstances).ToList();
            foreach (var identifier in roleInstancesToDelete)
            {
                var entityTypeRoleInstance = poco.RoleInstances.Single(x => x.Id == identifier);
                poco.RoleInstances.Remove(entityTypeRoleInstance);
            }

            if (poco.TooFewEntityTypeRoleInstancesError != null && poco.TooFewEntityTypeRoleInstancesError.Id != dto.TooFewEntityTypeRoleInstancesError)
            {
                identifiersOfObjectsToDelete.Add(poco.TooFewEntityTypeRoleInstancesError.Id);
                poco.TooFewEntityTypeRoleInstancesError = null;
            }

            var unaryRoleInstancesToDelete = poco.UnaryRoleInstances.Select(x => x.Id).Except(dto.UnaryRoleInstances).ToList();
            foreach (var identifier in unaryRoleInstancesToDelete)
            {
                var role = poco.UnaryRoleInstances.Single(x => x.Id == identifier);
                poco.UnaryRoleInstances.Remove(role);
            }

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="EntityTypeInstance"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="EntityTypeInstance"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="EntityTypeInstance"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Core.EntityTypeInstance poco, Kalliope.DTO.EntityTypeInstance dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            poco.ExtensionModelErrors.UpdateReferences(dto.ExtensionModelErrors, cache);

            poco.Extensions.UpdateReferences(dto.Extensions, cache);

            if (poco.ObjectifiedInstance == null && !string.IsNullOrEmpty(dto.ObjectifiedInstance) && cache.TryGetValue(dto.ObjectifiedInstance, out var lazyObjectifiedInstance))
            {
                poco.ObjectifiedInstance = (FactTypeInstance)lazyObjectifiedInstance.Value;
            }

            if (poco.ObjectifiedInstanceRequiredError == null && !string.IsNullOrEmpty(dto.ObjectifiedInstanceRequiredError) && cache.TryGetValue(dto.ObjectifiedInstanceRequiredError, out var lazyObjectifiedInstanceRequiredError))
            {
                poco.ObjectifiedInstanceRequiredError = (ObjectifiedInstanceRequiredError)lazyObjectifiedInstanceRequiredError.Value;
            }

            poco.PopulationMandatoryErrors.UpdateReferences(dto.PopulationMandatoryErrors, cache);

            poco.RoleInstances.UpdateReferences(dto.RoleInstances, cache);

            if (poco.TooFewEntityTypeRoleInstancesError == null && !string.IsNullOrEmpty(dto.TooFewEntityTypeRoleInstancesError) && cache.TryGetValue(dto.TooFewEntityTypeRoleInstancesError, out var lazyTooFewEntityTypeRoleInstancesError))
            {
                poco.TooFewEntityTypeRoleInstancesError = (TooFewEntityTypeRoleInstancesError)lazyTooFewEntityTypeRoleInstancesError.Value;
            }

            poco.UnaryRoleInstances.UpdateReferences(dto.UnaryRoleInstances, cache);
        }

        /// <summary>
        /// Queries the objects that are contained by the <see cref="EntityTypeInstance"/>, which are the values of its
        /// <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="EntityTypeInstance"/> that is the container
        /// </param>
        /// <returns>
        /// The contained objects
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> is null
        /// </exception>
        public static IEnumerable<Kalliope.Core.ModelThing> QueryContainedModelThings(this Kalliope.Core.EntityTypeInstance poco)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            var modelThings = new List<Kalliope.Core.ModelThing>();

            modelThings.AddRange(poco.Extensions);

            if (poco.ObjectifiedInstanceRequiredError != null)
            {
                modelThings.Add(poco.ObjectifiedInstanceRequiredError);
            }

            modelThings.AddRange(poco.PopulationMandatoryErrors);

            if (poco.TooFewEntityTypeRoleInstancesError != null)
            {
                modelThings.Add(poco.TooFewEntityTypeRoleInstancesError);
            }

            return modelThings;
        }

        /// <summary>
        /// Removes objects from the <see cref="AggregationKind.Composite"/> properties of the <see cref="EntityTypeInstance"/>, because they
        /// have been moved to another container. A <see cref="Kalliope.Core.ModelError"/> is not removed, as it is contained by every object that has the error
        /// </summary>
        /// <param name="poco">
        /// The <see cref="EntityTypeInstance"/> that is the previous container
        /// </param>
        /// <param name="identifiers">
        /// The unique identifiers of the objects that have been moved
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="identifiers"/> is null
        /// </exception>
        public static void RemoveContainedModelThings(this Kalliope.Core.EntityTypeInstance poco, HashSet<string> identifiers)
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
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
