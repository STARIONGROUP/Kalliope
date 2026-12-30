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

            poco.AssociatedModelErrors.UpdateReferences(dto.AssociatedModelErrors, cache);

            if (poco.Definition == null && !string.IsNullOrEmpty(dto.Definition) && cache.TryGetValue(dto.Definition, out var lazyDefinition))
            {
                poco.Definition = (Definition)lazyDefinition.Value;
            }

            if (poco.DerivationExpression == null && !string.IsNullOrEmpty(dto.DerivationExpression) && cache.TryGetValue(dto.DerivationExpression, out var lazyDerivationExpression))
            {
                poco.DerivationExpression = (FactTypeDerivationExpression)lazyDerivationExpression.Value;
            }

            if (poco.DerivationRule == null && !string.IsNullOrEmpty(dto.DerivationRule) && cache.TryGetValue(dto.DerivationRule, out var lazyDerivationRule))
            {
                poco.DerivationRule = (FactTypeDerivationRule)lazyDerivationRule.Value;
            }

            poco.ExtensionModelErrors.UpdateReferences(dto.ExtensionModelErrors, cache);

            poco.Extensions.UpdateReferences(dto.Extensions, cache);

            poco.FactTypeInstances.UpdateReferences(dto.FactTypeInstances, cache);

            if (poco.ImpliedInternalUniquenessConstraintError == null && !string.IsNullOrEmpty(dto.ImpliedInternalUniquenessConstraintError) && cache.TryGetValue(dto.ImpliedInternalUniquenessConstraintError, out var lazyImpliedInternalUniquenessConstraintError))
            {
                poco.ImpliedInternalUniquenessConstraintError = (ImpliedInternalUniquenessConstraintError)lazyImpliedInternalUniquenessConstraintError.Value;
            }

            poco.InternalConstraints.UpdateReferences(dto.InternalConstraints, cache);

            if (poco.InternalUniquenessConstraintRequiredError == null && !string.IsNullOrEmpty(dto.InternalUniquenessConstraintRequiredError) && cache.TryGetValue(dto.InternalUniquenessConstraintRequiredError, out var lazyInternalUniquenessConstraintRequiredError))
            {
                poco.InternalUniquenessConstraintRequiredError = (FactTypeRequiresInternalUniquenessConstraintError)lazyInternalUniquenessConstraintRequiredError.Value;
            }

            if (poco.NegationExclusionConstraint == null && !string.IsNullOrEmpty(dto.NegationExclusionConstraint) && cache.TryGetValue(dto.NegationExclusionConstraint, out var lazyNegationExclusionConstraint))
            {
                poco.NegationExclusionConstraint = (ExclusionConstraint)lazyNegationExclusionConstraint.Value;
            }

            if (poco.NegationMandatoryConstraint == null && !string.IsNullOrEmpty(dto.NegationMandatoryConstraint) && cache.TryGetValue(dto.NegationMandatoryConstraint, out var lazyNegationMandatoryConstraint))
            {
                poco.NegationMandatoryConstraint = (MandatoryConstraint)lazyNegationMandatoryConstraint.Value;
            }

            if (poco.NegationUnaryFactType == null && !string.IsNullOrEmpty(dto.NegationUnaryFactType) && cache.TryGetValue(dto.NegationUnaryFactType, out var lazyNegationUnaryFactType))
            {
                poco.NegationUnaryFactType = (FactType)lazyNegationUnaryFactType.Value;
            }

            if (poco.Note == null && !string.IsNullOrEmpty(dto.Note) && cache.TryGetValue(dto.Note, out var lazyNote))
            {
                poco.Note = (Note)lazyNote.Value;
            }

            poco.Parameters.UpdateReferences(dto.Parameters, cache);

            if (poco.PositiveUnaryFactType == null && !string.IsNullOrEmpty(dto.PositiveUnaryFactType) && cache.TryGetValue(dto.PositiveUnaryFactType, out var lazyPositiveUnaryFactType))
            {
                poco.PositiveUnaryFactType = (FactType)lazyPositiveUnaryFactType.Value;
            }

            if (poco.QueryDerivationRule == null && !string.IsNullOrEmpty(dto.QueryDerivationRule) && cache.TryGetValue(dto.QueryDerivationRule, out var lazyQueryDerivationRule))
            {
                poco.QueryDerivationRule = (QueryDerivationRule)lazyQueryDerivationRule.Value;
            }

            poco.ReadingOrders.UpdateReferences(dto.ReadingOrders, cache);

            if (poco.ReadingRequiredError == null && !string.IsNullOrEmpty(dto.ReadingRequiredError) && cache.TryGetValue(dto.ReadingRequiredError, out var lazyReadingRequiredError))
            {
                poco.ReadingRequiredError = (FactTypeRequiresReadingError)lazyReadingRequiredError.Value;
            }

            poco.Roles.UpdateReferences(dto.Roles, cache);
        }

        /// <summary>
        /// Queries the objects that are contained by the <see cref="Subquery"/>, which are the values of its
        /// <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="Subquery"/> that is the container
        /// </param>
        /// <returns>
        /// The contained objects
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> is null
        /// </exception>
        public static IEnumerable<Kalliope.Core.ModelThing> QueryContainedModelThings(this Kalliope.Core.Subquery poco)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            var modelThings = new List<Kalliope.Core.ModelThing>();

            if (poco.Definition != null)
            {
                modelThings.Add(poco.Definition);
            }

            if (poco.DerivationExpression != null)
            {
                modelThings.Add(poco.DerivationExpression);
            }

            if (poco.DerivationRule != null)
            {
                modelThings.Add(poco.DerivationRule);
            }

            modelThings.AddRange(poco.Extensions);

            modelThings.AddRange(poco.FactTypeInstances);

            if (poco.ImpliedInternalUniquenessConstraintError != null)
            {
                modelThings.Add(poco.ImpliedInternalUniquenessConstraintError);
            }

            if (poco.InternalUniquenessConstraintRequiredError != null)
            {
                modelThings.Add(poco.InternalUniquenessConstraintRequiredError);
            }

            if (poco.Note != null)
            {
                modelThings.Add(poco.Note);
            }

            modelThings.AddRange(poco.Parameters);

            if (poco.QueryDerivationRule != null)
            {
                modelThings.Add(poco.QueryDerivationRule);
            }

            modelThings.AddRange(poco.ReadingOrders);

            if (poco.ReadingRequiredError != null)
            {
                modelThings.Add(poco.ReadingRequiredError);
            }

            modelThings.AddRange(poco.Roles);

            return modelThings;
        }

        /// <summary>
        /// Removes objects from the <see cref="AggregationKind.Composite"/> properties of the <see cref="Subquery"/>, because they
        /// have been moved to another container. A <see cref="Kalliope.Core.ModelError"/> is not removed, as it is contained by every object that has the error
        /// </summary>
        /// <param name="poco">
        /// The <see cref="Subquery"/> that is the previous container
        /// </param>
        /// <param name="identifiers">
        /// The unique identifiers of the objects that have been moved
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="identifiers"/> is null
        /// </exception>
        public static void RemoveContainedModelThings(this Kalliope.Core.Subquery poco, HashSet<string> identifiers)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            if (identifiers == null)
            {
                throw new ArgumentNullException(nameof(identifiers), $"the {nameof(identifiers)} may not be null");
            }

            if (poco.Definition != null && identifiers.Contains(poco.Definition.Id))
            {
                poco.Definition = null;
            }

            if (poco.DerivationExpression != null && identifiers.Contains(poco.DerivationExpression.Id))
            {
                poco.DerivationExpression = null;
            }

            if (poco.DerivationRule != null && identifiers.Contains(poco.DerivationRule.Id))
            {
                poco.DerivationRule = null;
            }

            poco.Extensions.RemoveAll(x => identifiers.Contains(x.Id));

            poco.FactTypeInstances.RemoveAll(x => identifiers.Contains(x.Id));

            if (poco.Note != null && identifiers.Contains(poco.Note.Id))
            {
                poco.Note = null;
            }

            poco.Parameters.RemoveAll(x => identifiers.Contains(x.Id));

            if (poco.QueryDerivationRule != null && identifiers.Contains(poco.QueryDerivationRule.Id))
            {
                poco.QueryDerivationRule = null;
            }

            poco.ReadingOrders.RemoveAll(x => identifiers.Contains(x.Id));

            poco.Roles.RemoveAll(x => identifiers.Contains(x.Id));
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
