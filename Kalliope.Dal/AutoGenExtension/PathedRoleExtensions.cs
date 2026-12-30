// -------------------------------------------------------------------------------------------------
// <copyright file="PathedRoleExtensions.cs" company="Starion Group S.A.">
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
    /// A static class that provides extension methods for the <see cref="PathedRole"/> class
    /// </summary>
    public static class PathedRoleExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="PathedRole"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="PathedRole"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="PathedRole"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Core.PathedRole poco, Kalliope.DTO.PathedRole dto)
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

            if (poco.CorrelatingParent != null && poco.CorrelatingParent.Id != dto.CorrelatingParent)
            {
                poco.CorrelatingParent = null;
            }

            if (poco.DynamicActionRoleUndeclaredObjectError != null && poco.DynamicActionRoleUndeclaredObjectError.Id != dto.DynamicActionRoleUndeclaredObjectError)
            {
                identifiersOfObjectsToDelete.Add(poco.DynamicActionRoleUndeclaredObjectError.Id);
                poco.DynamicActionRoleUndeclaredObjectError = null;
            }

            if (poco.DynamicAddFactTypeUnboundRolesError != null && poco.DynamicAddFactTypeUnboundRolesError.Id != dto.DynamicAddFactTypeUnboundRolesError)
            {
                identifiersOfObjectsToDelete.Add(poco.DynamicAddFactTypeUnboundRolesError.Id);
                poco.DynamicAddFactTypeUnboundRolesError = null;
            }

            if (poco.DynamicObjectAddPartialIdentifierError != null && poco.DynamicObjectAddPartialIdentifierError.Id != dto.DynamicObjectAddPartialIdentifierError)
            {
                identifiersOfObjectsToDelete.Add(poco.DynamicObjectAddPartialIdentifierError.Id);
                poco.DynamicObjectAddPartialIdentifierError = null;
            }

            if (poco.DynamicObjectificationAddRequiresLinkFactTypesError != null && poco.DynamicObjectificationAddRequiresLinkFactTypesError.Id != dto.DynamicObjectificationAddRequiresLinkFactTypesError)
            {
                identifiersOfObjectsToDelete.Add(poco.DynamicObjectificationAddRequiresLinkFactTypesError.Id);
                poco.DynamicObjectificationAddRequiresLinkFactTypesError = null;
            }

            poco.DynamicRuleState = dto.DynamicRuleState;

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

            poco.IsNegated = dto.IsNegated;

            if (poco.JoinCompatibilityError != null && poco.JoinCompatibilityError.Id != dto.JoinCompatibilityError)
            {
                identifiersOfObjectsToDelete.Add(poco.JoinCompatibilityError.Id);
                poco.JoinCompatibilityError = null;
            }

            if (poco.MandatoryOuterJoinError != null && poco.MandatoryOuterJoinError.Id != dto.MandatoryOuterJoinError)
            {
                identifiersOfObjectsToDelete.Add(poco.MandatoryOuterJoinError.Id);
                poco.MandatoryOuterJoinError = null;
            }

            if (poco.MismatchedJoinDynamicStateError != null && poco.MismatchedJoinDynamicStateError.Id != dto.MismatchedJoinDynamicStateError)
            {
                identifiersOfObjectsToDelete.Add(poco.MismatchedJoinDynamicStateError.Id);
                poco.MismatchedJoinDynamicStateError = null;
            }

            if (poco.MismatchedRolePlayerDynamicStateError != null && poco.MismatchedRolePlayerDynamicStateError.Id != dto.MismatchedRolePlayerDynamicStateError)
            {
                identifiersOfObjectsToDelete.Add(poco.MismatchedRolePlayerDynamicStateError.Id);
                poco.MismatchedRolePlayerDynamicStateError = null;
            }

            if (poco.PartialSubqueryInputsError != null && poco.PartialSubqueryInputsError.Id != dto.PartialSubqueryInputsError)
            {
                identifiersOfObjectsToDelete.Add(poco.PartialSubqueryInputsError.Id);
                poco.PartialSubqueryInputsError = null;
            }

            poco.Purpose = dto.Purpose;

            if (poco.Role != null && poco.Role.Id != dto.Role)
            {
                poco.Role = null;
            }

            if (poco.SameFactTypeRoleWithoutJoinError != null && poco.SameFactTypeRoleWithoutJoinError.Id != dto.SameFactTypeRoleWithoutJoinError)
            {
                identifiersOfObjectsToDelete.Add(poco.SameFactTypeRoleWithoutJoinError.Id);
                poco.SameFactTypeRoleWithoutJoinError = null;
            }

            if (poco.ValueConstraint != null && poco.ValueConstraint.Id != dto.ValueConstraint)
            {
                identifiersOfObjectsToDelete.Add(poco.ValueConstraint.Id);
                poco.ValueConstraint = null;
            }

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="PathedRole"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="PathedRole"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="PathedRole"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Core.PathedRole poco, Kalliope.DTO.PathedRole dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            if (poco.CorrelatingParent == null && !string.IsNullOrEmpty(dto.CorrelatingParent) && cache.TryGetValue(dto.CorrelatingParent, out lazyPoco))
            {
                poco.CorrelatingParent = (PathedRole)lazyPoco.Value;
            }

            if (poco.DynamicActionRoleUndeclaredObjectError == null && !string.IsNullOrEmpty(dto.DynamicActionRoleUndeclaredObjectError) && cache.TryGetValue(dto.DynamicActionRoleUndeclaredObjectError, out lazyPoco))
            {
                poco.DynamicActionRoleUndeclaredObjectError = (DynamicActionRoleUndeclaredObjectError)lazyPoco.Value;
            }

            if (poco.DynamicAddFactTypeUnboundRolesError == null && !string.IsNullOrEmpty(dto.DynamicAddFactTypeUnboundRolesError) && cache.TryGetValue(dto.DynamicAddFactTypeUnboundRolesError, out lazyPoco))
            {
                poco.DynamicAddFactTypeUnboundRolesError = (DynamicAddFactTypeUnboundRolesError)lazyPoco.Value;
            }

            if (poco.DynamicObjectAddPartialIdentifierError == null && !string.IsNullOrEmpty(dto.DynamicObjectAddPartialIdentifierError) && cache.TryGetValue(dto.DynamicObjectAddPartialIdentifierError, out lazyPoco))
            {
                poco.DynamicObjectAddPartialIdentifierError = (DynamicObjectAddPartialIdentifierError)lazyPoco.Value;
            }

            if (poco.DynamicObjectificationAddRequiresLinkFactTypesError == null && !string.IsNullOrEmpty(dto.DynamicObjectificationAddRequiresLinkFactTypesError) && cache.TryGetValue(dto.DynamicObjectificationAddRequiresLinkFactTypesError, out lazyPoco))
            {
                poco.DynamicObjectificationAddRequiresLinkFactTypesError = (DynamicObjectificationAddRequiresLinkFactTypesError)lazyPoco.Value;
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

            if (poco.JoinCompatibilityError == null && !string.IsNullOrEmpty(dto.JoinCompatibilityError) && cache.TryGetValue(dto.JoinCompatibilityError, out lazyPoco))
            {
                poco.JoinCompatibilityError = (JoinedPathRoleRequiresCompatibleRolePlayerError)lazyPoco.Value;
            }

            if (poco.MandatoryOuterJoinError == null && !string.IsNullOrEmpty(dto.MandatoryOuterJoinError) && cache.TryGetValue(dto.MandatoryOuterJoinError, out lazyPoco))
            {
                poco.MandatoryOuterJoinError = (PathOuterJoinRequiresOptionalRoleError)lazyPoco.Value;
            }

            if (poco.MismatchedJoinDynamicStateError == null && !string.IsNullOrEmpty(dto.MismatchedJoinDynamicStateError) && cache.TryGetValue(dto.MismatchedJoinDynamicStateError, out lazyPoco))
            {
                poco.MismatchedJoinDynamicStateError = (MismatchedJoinDynamicStateError)lazyPoco.Value;
            }

            if (poco.MismatchedRolePlayerDynamicStateError == null && !string.IsNullOrEmpty(dto.MismatchedRolePlayerDynamicStateError) && cache.TryGetValue(dto.MismatchedRolePlayerDynamicStateError, out lazyPoco))
            {
                poco.MismatchedRolePlayerDynamicStateError = (MismatchedRolePlayerDynamicStateError)lazyPoco.Value;
            }

            if (poco.PartialSubqueryInputsError == null && !string.IsNullOrEmpty(dto.PartialSubqueryInputsError) && cache.TryGetValue(dto.PartialSubqueryInputsError, out lazyPoco))
            {
                poco.PartialSubqueryInputsError = (PartialSubqueryParameterInputsError)lazyPoco.Value;
            }

            if (poco.Role == null && !string.IsNullOrEmpty(dto.Role) && cache.TryGetValue(dto.Role, out lazyPoco))
            {
                poco.Role = (Role)lazyPoco.Value;
            }

            if (poco.SameFactTypeRoleWithoutJoinError == null && !string.IsNullOrEmpty(dto.SameFactTypeRoleWithoutJoinError) && cache.TryGetValue(dto.SameFactTypeRoleWithoutJoinError, out lazyPoco))
            {
                poco.SameFactTypeRoleWithoutJoinError = (PathSameFactTypeRoleFollowsJoinError)lazyPoco.Value;
            }

            if (poco.ValueConstraint == null && !string.IsNullOrEmpty(dto.ValueConstraint) && cache.TryGetValue(dto.ValueConstraint, out lazyPoco))
            {
                poco.ValueConstraint = (PathConditionRoleValueConstraint)lazyPoco.Value;
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
