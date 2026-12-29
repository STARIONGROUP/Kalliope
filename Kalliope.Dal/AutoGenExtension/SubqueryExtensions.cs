// -------------------------------------------------------------------------------------------------
// <copyright file="SubqueryExtensions.cs" company="Starion Group S.A.">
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
    /// A static class that provides extension methods for the <see cref="Subquery"/> class
    /// </summary>
    public static class SubqueryExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="Subquery"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="Subquery"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="Subquery"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Core.Subquery poco, Kalliope.DTO.Subquery dto)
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

            if (poco.Definition != null && poco.Definition.Id != dto.Definition)
            {
                identifiersOfObjectsToDelete.Add(poco.Definition.Id);
                poco.Definition = null;
            }

            if (poco.DerivationExpression != null && poco.DerivationExpression.Id != dto.DerivationExpression)
            {
                identifiersOfObjectsToDelete.Add(poco.DerivationExpression.Id);
                poco.DerivationExpression = null;
            }

            poco.DerivationNoteDisplay = dto.DerivationNoteDisplay;

            if (poco.DerivationRule != null && poco.DerivationRule.Id != dto.DerivationRule)
            {
                identifiersOfObjectsToDelete.Add(poco.DerivationRule.Id);
                poco.DerivationRule = null;
            }

            poco.DerivationStorageDisplay = dto.DerivationStorageDisplay;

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

            var factTypeInstancesToDelete = poco.FactTypeInstances.Select(x => x.Id).Except(dto.FactTypeInstances).ToList();
            identifiersOfObjectsToDelete.AddRange(factTypeInstancesToDelete);
            foreach (var identifier in factTypeInstancesToDelete)
            {
                var factTypeInstance = poco.FactTypeInstances.Single(x => x.Id == identifier);
                poco.FactTypeInstances.Remove(factTypeInstance);
            }

            if (poco.ImpliedInternalUniquenessConstraintError != null && poco.ImpliedInternalUniquenessConstraintError.Id != dto.ImpliedInternalUniquenessConstraintError)
            {
                identifiersOfObjectsToDelete.Add(poco.ImpliedInternalUniquenessConstraintError.Id);
                poco.ImpliedInternalUniquenessConstraintError = null;
            }

            var internalConstraintsToDelete = poco.InternalConstraints.Select(x => x.Id).Except(dto.InternalConstraints).ToList();
            foreach (var identifier in internalConstraintsToDelete)
            {
                var setConstraint = poco.InternalConstraints.Single(x => x.Id == identifier);
                poco.InternalConstraints.Remove(setConstraint);
            }

            if (poco.InternalUniquenessConstraintRequiredError != null && poco.InternalUniquenessConstraintRequiredError.Id != dto.InternalUniquenessConstraintRequiredError)
            {
                identifiersOfObjectsToDelete.Add(poco.InternalUniquenessConstraintRequiredError.Id);
                poco.InternalUniquenessConstraintRequiredError = null;
            }

            poco.IsExternal = dto.IsExternal;

            poco.Name = dto.Name;

            if (poco.NegationExclusionConstraint != null && poco.NegationExclusionConstraint.Id != dto.NegationExclusionConstraint)
            {
                poco.NegationExclusionConstraint = null;
            }

            if (poco.NegationMandatoryConstraint != null && poco.NegationMandatoryConstraint.Id != dto.NegationMandatoryConstraint)
            {
                poco.NegationMandatoryConstraint = null;
            }

            if (poco.NegationUnaryFactType != null && poco.NegationUnaryFactType.Id != dto.NegationUnaryFactType)
            {
                poco.NegationUnaryFactType = null;
            }

            if (poco.Note != null && poco.Note.Id != dto.Note)
            {
                identifiersOfObjectsToDelete.Add(poco.Note.Id);
                poco.Note = null;
            }

            var parametersToDelete = poco.Parameters.Select(x => x.Id).Except(dto.Parameters).ToList();
            identifiersOfObjectsToDelete.AddRange(parametersToDelete);
            foreach (var identifier in parametersToDelete)
            {
                var queryParameter = poco.Parameters.Single(x => x.Id == identifier);
                poco.Parameters.Remove(queryParameter);
            }

            if (poco.PositiveUnaryFactType != null && poco.PositiveUnaryFactType.Id != dto.PositiveUnaryFactType)
            {
                poco.PositiveUnaryFactType = null;
            }

            if (poco.QueryDerivationRule != null && poco.QueryDerivationRule.Id != dto.QueryDerivationRule)
            {
                identifiersOfObjectsToDelete.Add(poco.QueryDerivationRule.Id);
                poco.QueryDerivationRule = null;
            }

            var readingOrdersToDelete = poco.ReadingOrders.Select(x => x.Id).Except(dto.ReadingOrders).ToList();
            identifiersOfObjectsToDelete.AddRange(readingOrdersToDelete);
            foreach (var identifier in readingOrdersToDelete)
            {
                var readingOrder = poco.ReadingOrders.Single(x => x.Id == identifier);
                poco.ReadingOrders.Remove(readingOrder);
            }

            if (poco.ReadingRequiredError != null && poco.ReadingRequiredError.Id != dto.ReadingRequiredError)
            {
                identifiersOfObjectsToDelete.Add(poco.ReadingRequiredError.Id);
                poco.ReadingRequiredError = null;
            }

            var rolesToDelete = poco.Roles.Select(x => x.Id).Except(dto.Roles).ToList();
            identifiersOfObjectsToDelete.AddRange(rolesToDelete);
            foreach (var identifier in rolesToDelete)
            {
                var roleBase = poco.Roles.Single(x => x.Id == identifier);
                poco.Roles.Remove(roleBase);
            }

            poco.UnaryPattern = dto.UnaryPattern;

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="Subquery"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="Subquery"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="Subquery"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Core.Subquery poco, Kalliope.DTO.Subquery dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            if (poco.Definition == null && !string.IsNullOrEmpty(dto.Definition) && cache.TryGetValue(dto.Definition, out lazyPoco))
            {
                poco.Definition = (Definition)lazyPoco.Value;
            }

            if (poco.DerivationExpression == null && !string.IsNullOrEmpty(dto.DerivationExpression) && cache.TryGetValue(dto.DerivationExpression, out lazyPoco))
            {
                poco.DerivationExpression = (FactTypeDerivationExpression)lazyPoco.Value;
            }

            if (poco.DerivationRule == null && !string.IsNullOrEmpty(dto.DerivationRule) && cache.TryGetValue(dto.DerivationRule, out lazyPoco))
            {
                poco.DerivationRule = (FactTypeDerivationRule)lazyPoco.Value;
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

            var factTypeInstancesIndex = 0;
            foreach (var identifier in dto.FactTypeInstances)
            {
                if (factTypeInstancesIndex < poco.FactTypeInstances.Count && poco.FactTypeInstances[factTypeInstancesIndex].Id == identifier)
                {
                    factTypeInstancesIndex++;
                    continue;
                }

                var existingIndex = poco.FactTypeInstances.FindIndex(factTypeInstancesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var factTypeInstance = poco.FactTypeInstances[existingIndex];
                    poco.FactTypeInstances.RemoveAt(existingIndex);
                    poco.FactTypeInstances.Insert(factTypeInstancesIndex, factTypeInstance);
                    factTypeInstancesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var factTypeInstance = (FactTypeInstance)lazyPoco.Value;
                    poco.FactTypeInstances.Insert(factTypeInstancesIndex, factTypeInstance);
                    factTypeInstancesIndex++;
                }
            }

            if (poco.ImpliedInternalUniquenessConstraintError == null && !string.IsNullOrEmpty(dto.ImpliedInternalUniquenessConstraintError) && cache.TryGetValue(dto.ImpliedInternalUniquenessConstraintError, out lazyPoco))
            {
                poco.ImpliedInternalUniquenessConstraintError = (ImpliedInternalUniquenessConstraintError)lazyPoco.Value;
            }

            var internalConstraintsIndex = 0;
            foreach (var identifier in dto.InternalConstraints)
            {
                if (internalConstraintsIndex < poco.InternalConstraints.Count && poco.InternalConstraints[internalConstraintsIndex].Id == identifier)
                {
                    internalConstraintsIndex++;
                    continue;
                }

                var existingIndex = poco.InternalConstraints.FindIndex(internalConstraintsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var setConstraint = poco.InternalConstraints[existingIndex];
                    poco.InternalConstraints.RemoveAt(existingIndex);
                    poco.InternalConstraints.Insert(internalConstraintsIndex, setConstraint);
                    internalConstraintsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var setConstraint = (SetConstraint)lazyPoco.Value;
                    poco.InternalConstraints.Insert(internalConstraintsIndex, setConstraint);
                    internalConstraintsIndex++;
                }
            }

            if (poco.InternalUniquenessConstraintRequiredError == null && !string.IsNullOrEmpty(dto.InternalUniquenessConstraintRequiredError) && cache.TryGetValue(dto.InternalUniquenessConstraintRequiredError, out lazyPoco))
            {
                poco.InternalUniquenessConstraintRequiredError = (FactTypeRequiresInternalUniquenessConstraintError)lazyPoco.Value;
            }

            if (poco.NegationExclusionConstraint == null && !string.IsNullOrEmpty(dto.NegationExclusionConstraint) && cache.TryGetValue(dto.NegationExclusionConstraint, out lazyPoco))
            {
                poco.NegationExclusionConstraint = (ExclusionConstraint)lazyPoco.Value;
            }

            if (poco.NegationMandatoryConstraint == null && !string.IsNullOrEmpty(dto.NegationMandatoryConstraint) && cache.TryGetValue(dto.NegationMandatoryConstraint, out lazyPoco))
            {
                poco.NegationMandatoryConstraint = (MandatoryConstraint)lazyPoco.Value;
            }

            if (poco.NegationUnaryFactType == null && !string.IsNullOrEmpty(dto.NegationUnaryFactType) && cache.TryGetValue(dto.NegationUnaryFactType, out lazyPoco))
            {
                poco.NegationUnaryFactType = (FactType)lazyPoco.Value;
            }

            if (poco.Note == null && !string.IsNullOrEmpty(dto.Note) && cache.TryGetValue(dto.Note, out lazyPoco))
            {
                poco.Note = (Note)lazyPoco.Value;
            }

            var parametersIndex = 0;
            foreach (var identifier in dto.Parameters)
            {
                if (parametersIndex < poco.Parameters.Count && poco.Parameters[parametersIndex].Id == identifier)
                {
                    parametersIndex++;
                    continue;
                }

                var existingIndex = poco.Parameters.FindIndex(parametersIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var queryParameter = poco.Parameters[existingIndex];
                    poco.Parameters.RemoveAt(existingIndex);
                    poco.Parameters.Insert(parametersIndex, queryParameter);
                    parametersIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var queryParameter = (QueryParameter)lazyPoco.Value;
                    poco.Parameters.Insert(parametersIndex, queryParameter);
                    parametersIndex++;
                }
            }

            if (poco.PositiveUnaryFactType == null && !string.IsNullOrEmpty(dto.PositiveUnaryFactType) && cache.TryGetValue(dto.PositiveUnaryFactType, out lazyPoco))
            {
                poco.PositiveUnaryFactType = (FactType)lazyPoco.Value;
            }

            if (poco.QueryDerivationRule == null && !string.IsNullOrEmpty(dto.QueryDerivationRule) && cache.TryGetValue(dto.QueryDerivationRule, out lazyPoco))
            {
                poco.QueryDerivationRule = (QueryDerivationRule)lazyPoco.Value;
            }

            var readingOrdersIndex = 0;
            foreach (var identifier in dto.ReadingOrders)
            {
                if (readingOrdersIndex < poco.ReadingOrders.Count && poco.ReadingOrders[readingOrdersIndex].Id == identifier)
                {
                    readingOrdersIndex++;
                    continue;
                }

                var existingIndex = poco.ReadingOrders.FindIndex(readingOrdersIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var readingOrder = poco.ReadingOrders[existingIndex];
                    poco.ReadingOrders.RemoveAt(existingIndex);
                    poco.ReadingOrders.Insert(readingOrdersIndex, readingOrder);
                    readingOrdersIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var readingOrder = (ReadingOrder)lazyPoco.Value;
                    poco.ReadingOrders.Insert(readingOrdersIndex, readingOrder);
                    readingOrdersIndex++;
                }
            }

            if (poco.ReadingRequiredError == null && !string.IsNullOrEmpty(dto.ReadingRequiredError) && cache.TryGetValue(dto.ReadingRequiredError, out lazyPoco))
            {
                poco.ReadingRequiredError = (FactTypeRequiresReadingError)lazyPoco.Value;
            }

            var rolesIndex = 0;
            foreach (var identifier in dto.Roles)
            {
                if (rolesIndex < poco.Roles.Count && poco.Roles[rolesIndex].Id == identifier)
                {
                    rolesIndex++;
                    continue;
                }

                var existingIndex = poco.Roles.FindIndex(rolesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var roleBase = poco.Roles[existingIndex];
                    poco.Roles.RemoveAt(existingIndex);
                    poco.Roles.Insert(rolesIndex, roleBase);
                    rolesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var roleBase = (RoleBase)lazyPoco.Value;
                    poco.Roles.Insert(rolesIndex, roleBase);
                    rolesIndex++;
                }
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
