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

            if (poco.Cardinality == null && !string.IsNullOrEmpty(dto.Cardinality) && cache.TryGetValue(dto.Cardinality, out lazyPoco))
            {
                poco.Cardinality = (UnaryRoleCardinalityConstraint)lazyPoco.Value;
            }

            if (poco.DefaultValueMismatchError == null && !string.IsNullOrEmpty(dto.DefaultValueMismatchError) && cache.TryGetValue(dto.DefaultValueMismatchError, out lazyPoco))
            {
                poco.DefaultValueMismatchError = (DefaultValueMismatchError)lazyPoco.Value;
            }

            if (poco.DefaultValueOutOfRangeError == null && !string.IsNullOrEmpty(dto.DefaultValueOutOfRangeError) && cache.TryGetValue(dto.DefaultValueOutOfRangeError, out lazyPoco))
            {
                poco.DefaultValueOutOfRangeError = (DefaultValueOutOfRangeError)lazyPoco.Value;
            }

            if (poco.DefaultValueValueTypeDetachedError == null && !string.IsNullOrEmpty(dto.DefaultValueValueTypeDetachedError) && cache.TryGetValue(dto.DefaultValueValueTypeDetachedError, out lazyPoco))
            {
                poco.DefaultValueValueTypeDetachedError = (DefaultValueValueTypeDetachedError)lazyPoco.Value;
            }

            if (poco.DerivedFromCalculatedValue == null && !string.IsNullOrEmpty(dto.DerivedFromCalculatedValue) && cache.TryGetValue(dto.DerivedFromCalculatedValue, out lazyPoco))
            {
                poco.DerivedFromCalculatedValue = (CalculatedPathValue)lazyPoco.Value;
            }

            if (poco.DerivedFromConstant == null && !string.IsNullOrEmpty(dto.DerivedFromConstant) && cache.TryGetValue(dto.DerivedFromConstant, out lazyPoco))
            {
                poco.DerivedFromConstant = (PathConstant)lazyPoco.Value;
            }

            if (poco.DerivedFromPathedRole == null && !string.IsNullOrEmpty(dto.DerivedFromPathedRole) && cache.TryGetValue(dto.DerivedFromPathedRole, out lazyPoco))
            {
                poco.DerivedFromPathedRole = (PathedRole)lazyPoco.Value;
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
                    var roleInstance = poco.RoleInstances[existingIndex];
                    poco.RoleInstances.RemoveAt(existingIndex);
                    poco.RoleInstances.Insert(roleInstancesIndex, roleInstance);
                    roleInstancesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var roleInstance = (RoleInstance)lazyPoco.Value;
                    poco.RoleInstances.Insert(roleInstancesIndex, roleInstance);
                    roleInstancesIndex++;
                }
            }

            if (poco.RolePlayer == null && !string.IsNullOrEmpty(dto.RolePlayer) && cache.TryGetValue(dto.RolePlayer, out lazyPoco))
            {
                poco.RolePlayer = (ObjectType)lazyPoco.Value;
            }

            if (poco.RolePlayerRequiredError == null && !string.IsNullOrEmpty(dto.RolePlayerRequiredError) && cache.TryGetValue(dto.RolePlayerRequiredError, out lazyPoco))
            {
                poco.RolePlayerRequiredError = (RolePlayerRequiredError)lazyPoco.Value;
            }

            if (poco.TargetRole == null && !string.IsNullOrEmpty(dto.TargetRole) && cache.TryGetValue(dto.TargetRole, out lazyPoco))
            {
                poco.TargetRole = (Role)lazyPoco.Value;
            }

            if (poco.ValueConstraint == null && !string.IsNullOrEmpty(dto.ValueConstraint) && cache.TryGetValue(dto.ValueConstraint, out lazyPoco))
            {
                poco.ValueConstraint = (RoleValueConstraint)lazyPoco.Value;
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
