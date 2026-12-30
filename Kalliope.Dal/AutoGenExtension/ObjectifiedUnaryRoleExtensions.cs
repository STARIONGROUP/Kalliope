// -------------------------------------------------------------------------------------------------
// <copyright file="ObjectifiedUnaryRoleExtensions.cs" company="Starion Group S.A.">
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
    /// A static class that provides extension methods for the <see cref="ObjectifiedUnaryRole"/> class
    /// </summary>
    public static class ObjectifiedUnaryRoleExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="ObjectifiedUnaryRole"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ObjectifiedUnaryRole"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="ObjectifiedUnaryRole"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Core.ObjectifiedUnaryRole poco, Kalliope.DTO.ObjectifiedUnaryRole dto)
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

            if (poco.Cardinality != null && poco.Cardinality.Id != dto.Cardinality)
            {
                identifiersOfObjectsToDelete.Add(poco.Cardinality.Id);
                poco.Cardinality = null;
            }

            poco.DefaultState = dto.DefaultState;

            poco.DefaultValue = dto.DefaultValue;

            if (poco.DefaultValueMismatchError != null && poco.DefaultValueMismatchError.Id != dto.DefaultValueMismatchError)
            {
                identifiersOfObjectsToDelete.Add(poco.DefaultValueMismatchError.Id);
                poco.DefaultValueMismatchError = null;
            }

            if (poco.DefaultValueOutOfRangeError != null && poco.DefaultValueOutOfRangeError.Id != dto.DefaultValueOutOfRangeError)
            {
                identifiersOfObjectsToDelete.Add(poco.DefaultValueOutOfRangeError.Id);
                poco.DefaultValueOutOfRangeError = null;
            }

            if (poco.DefaultValueValueTypeDetachedError != null && poco.DefaultValueValueTypeDetachedError.Id != dto.DefaultValueValueTypeDetachedError)
            {
                identifiersOfObjectsToDelete.Add(poco.DefaultValueValueTypeDetachedError.Id);
                poco.DefaultValueValueTypeDetachedError = null;
            }

            if (poco.DerivedFromCalculatedValue != null && poco.DerivedFromCalculatedValue.Id != dto.DerivedFromCalculatedValue)
            {
                poco.DerivedFromCalculatedValue = null;
            }

            if (poco.DerivedFromConstant != null && poco.DerivedFromConstant.Id != dto.DerivedFromConstant)
            {
                identifiersOfObjectsToDelete.Add(poco.DerivedFromConstant.Id);
                poco.DerivedFromConstant = null;
            }

            if (poco.DerivedFromPathedRole != null && poco.DerivedFromPathedRole.Id != dto.DerivedFromPathedRole)
            {
                poco.DerivedFromPathedRole = null;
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

            poco.InvariantDefaultValue = dto.InvariantDefaultValue;

            poco.IsMandatory = dto.IsMandatory;

            poco.MandatoryConstraintModality = dto.MandatoryConstraintModality;

            poco.MandatoryConstraintName = dto.MandatoryConstraintName;

            poco.Multiplicity = dto.Multiplicity;

            poco.Name = dto.Name;

            poco.ObjectificationOppositeRoleName = dto.ObjectificationOppositeRoleName;

            var roleInstancesToDelete = poco.RoleInstances.Select(x => x.Id).Except(dto.RoleInstances).ToList();
            identifiersOfObjectsToDelete.AddRange(roleInstancesToDelete);
            foreach (var identifier in roleInstancesToDelete)
            {
                var roleInstance = poco.RoleInstances.Single(x => x.Id == identifier);
                poco.RoleInstances.Remove(roleInstance);
            }

            if (poco.RolePlayer != null && poco.RolePlayer.Id != dto.RolePlayer)
            {
                poco.RolePlayer = null;
            }

            if (poco.RolePlayerRequiredError != null && poco.RolePlayerRequiredError.Id != dto.RolePlayerRequiredError)
            {
                identifiersOfObjectsToDelete.Add(poco.RolePlayerRequiredError.Id);
                poco.RolePlayerRequiredError = null;
            }

            if (poco.TargetRole != null && poco.TargetRole.Id != dto.TargetRole)
            {
                poco.TargetRole = null;
            }

            if (poco.ValueConstraint != null && poco.ValueConstraint.Id != dto.ValueConstraint)
            {
                identifiersOfObjectsToDelete.Add(poco.ValueConstraint.Id);
                poco.ValueConstraint = null;
            }

            poco.ValueRangeText = dto.ValueRangeText;

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="ObjectifiedUnaryRole"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ObjectifiedUnaryRole"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="ObjectifiedUnaryRole"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Core.ObjectifiedUnaryRole poco, Kalliope.DTO.ObjectifiedUnaryRole dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            if (poco.Cardinality == null && !string.IsNullOrEmpty(dto.Cardinality) && cache.TryGetValue(dto.Cardinality, out var lazyCardinality))
            {
                poco.Cardinality = (UnaryRoleCardinalityConstraint)lazyCardinality.Value;
            }

            if (poco.DefaultValueMismatchError == null && !string.IsNullOrEmpty(dto.DefaultValueMismatchError) && cache.TryGetValue(dto.DefaultValueMismatchError, out var lazyDefaultValueMismatchError))
            {
                poco.DefaultValueMismatchError = (DefaultValueMismatchError)lazyDefaultValueMismatchError.Value;
            }

            if (poco.DefaultValueOutOfRangeError == null && !string.IsNullOrEmpty(dto.DefaultValueOutOfRangeError) && cache.TryGetValue(dto.DefaultValueOutOfRangeError, out var lazyDefaultValueOutOfRangeError))
            {
                poco.DefaultValueOutOfRangeError = (DefaultValueOutOfRangeError)lazyDefaultValueOutOfRangeError.Value;
            }

            if (poco.DefaultValueValueTypeDetachedError == null && !string.IsNullOrEmpty(dto.DefaultValueValueTypeDetachedError) && cache.TryGetValue(dto.DefaultValueValueTypeDetachedError, out var lazyDefaultValueValueTypeDetachedError))
            {
                poco.DefaultValueValueTypeDetachedError = (DefaultValueValueTypeDetachedError)lazyDefaultValueValueTypeDetachedError.Value;
            }

            if (poco.DerivedFromCalculatedValue == null && !string.IsNullOrEmpty(dto.DerivedFromCalculatedValue) && cache.TryGetValue(dto.DerivedFromCalculatedValue, out var lazyDerivedFromCalculatedValue))
            {
                poco.DerivedFromCalculatedValue = (CalculatedPathValue)lazyDerivedFromCalculatedValue.Value;
            }

            if (poco.DerivedFromConstant == null && !string.IsNullOrEmpty(dto.DerivedFromConstant) && cache.TryGetValue(dto.DerivedFromConstant, out var lazyDerivedFromConstant))
            {
                poco.DerivedFromConstant = (PathConstant)lazyDerivedFromConstant.Value;
            }

            if (poco.DerivedFromPathedRole == null && !string.IsNullOrEmpty(dto.DerivedFromPathedRole) && cache.TryGetValue(dto.DerivedFromPathedRole, out var lazyDerivedFromPathedRole))
            {
                poco.DerivedFromPathedRole = (PathedRole)lazyDerivedFromPathedRole.Value;
            }

            poco.ExtensionModelErrors.UpdateReferences(dto.ExtensionModelErrors, cache);

            poco.Extensions.UpdateReferences(dto.Extensions, cache);

            poco.RoleInstances.UpdateReferences(dto.RoleInstances, cache);

            if (poco.RolePlayer == null && !string.IsNullOrEmpty(dto.RolePlayer) && cache.TryGetValue(dto.RolePlayer, out var lazyRolePlayer))
            {
                poco.RolePlayer = (ObjectType)lazyRolePlayer.Value;
            }

            if (poco.RolePlayerRequiredError == null && !string.IsNullOrEmpty(dto.RolePlayerRequiredError) && cache.TryGetValue(dto.RolePlayerRequiredError, out var lazyRolePlayerRequiredError))
            {
                poco.RolePlayerRequiredError = (RolePlayerRequiredError)lazyRolePlayerRequiredError.Value;
            }

            if (poco.TargetRole == null && !string.IsNullOrEmpty(dto.TargetRole) && cache.TryGetValue(dto.TargetRole, out var lazyTargetRole))
            {
                poco.TargetRole = (Role)lazyTargetRole.Value;
            }

            if (poco.ValueConstraint == null && !string.IsNullOrEmpty(dto.ValueConstraint) && cache.TryGetValue(dto.ValueConstraint, out var lazyValueConstraint))
            {
                poco.ValueConstraint = (RoleValueConstraint)lazyValueConstraint.Value;
            }
        }

        /// <summary>
        /// Queries the objects that are contained by the <see cref="ObjectifiedUnaryRole"/>, which are the values of its
        /// <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ObjectifiedUnaryRole"/> that is the container
        /// </param>
        /// <returns>
        /// The contained objects
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> is null
        /// </exception>
        public static IEnumerable<Kalliope.Core.ModelThing> QueryContainedModelThings(this Kalliope.Core.ObjectifiedUnaryRole poco)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            var modelThings = new List<Kalliope.Core.ModelThing>();

            if (poco.Cardinality != null)
            {
                modelThings.Add(poco.Cardinality);
            }

            if (poco.DefaultValueMismatchError != null)
            {
                modelThings.Add(poco.DefaultValueMismatchError);
            }

            if (poco.DefaultValueOutOfRangeError != null)
            {
                modelThings.Add(poco.DefaultValueOutOfRangeError);
            }

            if (poco.DefaultValueValueTypeDetachedError != null)
            {
                modelThings.Add(poco.DefaultValueValueTypeDetachedError);
            }

            if (poco.DerivedFromConstant != null)
            {
                modelThings.Add(poco.DerivedFromConstant);
            }

            modelThings.AddRange(poco.Extensions);

            modelThings.AddRange(poco.RoleInstances);

            if (poco.RolePlayerRequiredError != null)
            {
                modelThings.Add(poco.RolePlayerRequiredError);
            }

            if (poco.ValueConstraint != null)
            {
                modelThings.Add(poco.ValueConstraint);
            }

            return modelThings;
        }

        /// <summary>
        /// Removes objects from the <see cref="AggregationKind.Composite"/> properties of the <see cref="ObjectifiedUnaryRole"/>, because they
        /// have been moved to another container. A <see cref="Kalliope.Core.ModelError"/> is not removed, as it is contained by every object that has the error
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ObjectifiedUnaryRole"/> that is the previous container
        /// </param>
        /// <param name="identifiers">
        /// The unique identifiers of the objects that have been moved
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="identifiers"/> is null
        /// </exception>
        public static void RemoveContainedModelThings(this Kalliope.Core.ObjectifiedUnaryRole poco, HashSet<string> identifiers)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            if (identifiers == null)
            {
                throw new ArgumentNullException(nameof(identifiers), $"the {nameof(identifiers)} may not be null");
            }

            if (poco.Cardinality != null && identifiers.Contains(poco.Cardinality.Id))
            {
                poco.Cardinality = null;
            }

            if (poco.DerivedFromConstant != null && identifiers.Contains(poco.DerivedFromConstant.Id))
            {
                poco.DerivedFromConstant = null;
            }

            poco.Extensions.RemoveAll(x => identifiers.Contains(x.Id));

            poco.RoleInstances.RemoveAll(x => identifiers.Contains(x.Id));

            if (poco.ValueConstraint != null && identifiers.Contains(poco.ValueConstraint.Id))
            {
                poco.ValueConstraint = null;
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
