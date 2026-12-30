// -------------------------------------------------------------------------------------------------
// <copyright file="ValueTypeExtensions.cs" company="Starion Group S.A.">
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
    /// A static class that provides extension methods for the <see cref="ValueType"/> class
    /// </summary>
    public static class ValueTypeExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="ValueType"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ValueType"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="ValueType"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Core.ValueType poco, Kalliope.DTO.ValueType dto)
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

            var abbreviationsToDelete = poco.Abbreviations.Select(x => x.Id).Except(dto.Abbreviations).ToList();
            identifiersOfObjectsToDelete.AddRange(abbreviationsToDelete);
            foreach (var identifier in abbreviationsToDelete)
            {
                var nameAlias = poco.Abbreviations.Single(x => x.Id == identifier);
                poco.Abbreviations.Remove(nameAlias);
            }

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

            if (poco.CompatibleSupertypesError != null && poco.CompatibleSupertypesError.Id != dto.CompatibleSupertypesError)
            {
                identifiersOfObjectsToDelete.Add(poco.CompatibleSupertypesError.Id);
                poco.CompatibleSupertypesError = null;
            }

            if (poco.ConceptualDataType != null && poco.ConceptualDataType.Id != dto.ConceptualDataType)
            {
                identifiersOfObjectsToDelete.Add(poco.ConceptualDataType.Id);
                poco.ConceptualDataType = null;
            }

            if (poco.DataType != null && poco.DataType.Id != dto.DataType)
            {
                poco.DataType = null;
            }

            poco.DataTypeAutoGenerated = dto.DataTypeAutoGenerated;

            poco.DataTypeLength = dto.DataTypeLength;

            poco.DataTypeScale = dto.DataTypeScale;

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

            if (poco.DuplicateNameError != null && poco.DuplicateNameError.Id != dto.DuplicateNameError)
            {
                poco.DuplicateNameError = null;
            }

            var entityTypeInstancesToDelete = poco.EntityTypeInstances.Select(x => x.Id).Except(dto.EntityTypeInstances).ToList();
            identifiersOfObjectsToDelete.AddRange(entityTypeInstancesToDelete);
            foreach (var identifier in entityTypeInstancesToDelete)
            {
                var entityTypeInstance = poco.EntityTypeInstances.Single(x => x.Id == identifier);
                poco.EntityTypeInstances.Remove(entityTypeInstance);
            }

            var entityTypeSubtypeInstancesToDelete = poco.EntityTypeSubtypeInstances.Select(x => x.Id).Except(dto.EntityTypeSubtypeInstances).ToList();
            identifiersOfObjectsToDelete.AddRange(entityTypeSubtypeInstancesToDelete);
            foreach (var identifier in entityTypeSubtypeInstancesToDelete)
            {
                var entityTypeSubtypeInstance = poco.EntityTypeSubtypeInstances.Single(x => x.Id == identifier);
                poco.EntityTypeSubtypeInstances.Remove(entityTypeSubtypeInstance);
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

            if (poco.FactType != null && poco.FactType.Id != dto.FactType)
            {
                poco.FactType = null;
            }

            if (poco.ImpliedMandatoryConstraint != null && poco.ImpliedMandatoryConstraint.Id != dto.ImpliedMandatoryConstraint)
            {
                identifiersOfObjectsToDelete.Add(poco.ImpliedMandatoryConstraint.Id);
                poco.ImpliedMandatoryConstraint = null;
            }

            if (poco.InherentMandatoryConstraint != null && poco.InherentMandatoryConstraint.Id != dto.InherentMandatoryConstraint)
            {
                poco.InherentMandatoryConstraint = null;
            }

            poco.InvariantDefaultValue = dto.InvariantDefaultValue;

            poco.IsExternal = dto.IsExternal;

            poco.IsImplicitBooleanValue = dto.IsImplicitBooleanValue;

            poco.IsIndependent = dto.IsIndependent;

            poco.IsPersonal = dto.IsPersonal;

            poco.IsSupertypePersonal = dto.IsSupertypePersonal;

            poco.Name = dto.Name;

            if (poco.Note != null && poco.Note.Id != dto.Note)
            {
                identifiersOfObjectsToDelete.Add(poco.Note.Id);
                poco.Note = null;
            }

            var playedRolesToDelete = poco.PlayedRoles.Select(x => x.Id).Except(dto.PlayedRoles).ToList();
            foreach (var identifier in playedRolesToDelete)
            {
                var role = poco.PlayedRoles.Single(x => x.Id == identifier);
                poco.PlayedRoles.Remove(role);
            }

            if (poco.PreferredIdentifierRequiresMandatoryError != null && poco.PreferredIdentifierRequiresMandatoryError.Id != dto.PreferredIdentifierRequiresMandatoryError)
            {
                identifiersOfObjectsToDelete.Add(poco.PreferredIdentifierRequiresMandatoryError.Id);
                poco.PreferredIdentifierRequiresMandatoryError = null;
            }

            poco.ReferenceMode = dto.ReferenceMode;

            poco.ReferenceModeDecoratedString = dto.ReferenceModeDecoratedString;

            if (poco.ReferenceSchemeError != null && poco.ReferenceSchemeError.Id != dto.ReferenceSchemeError)
            {
                identifiersOfObjectsToDelete.Add(poco.ReferenceSchemeError.Id);
                poco.ReferenceSchemeError = null;
            }

            poco.TreatAsPersonal = dto.TreatAsPersonal;

            if (poco.ValueConstraint != null && poco.ValueConstraint.Id != dto.ValueConstraint)
            {
                identifiersOfObjectsToDelete.Add(poco.ValueConstraint.Id);
                poco.ValueConstraint = null;
            }

            poco.ValueRangeText = dto.ValueRangeText;

            var valueTypeInstancesToDelete = poco.ValueTypeInstances.Select(x => x.Id).Except(dto.ValueTypeInstances).ToList();
            identifiersOfObjectsToDelete.AddRange(valueTypeInstancesToDelete);
            foreach (var identifier in valueTypeInstancesToDelete)
            {
                var valueTypeInstance = poco.ValueTypeInstances.Single(x => x.Id == identifier);
                poco.ValueTypeInstances.Remove(valueTypeInstance);
            }

            poco.ValueTypeValueRangeText = dto.ValueTypeValueRangeText;

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="ValueType"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ValueType"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="ValueType"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Core.ValueType poco, Kalliope.DTO.ValueType dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            poco.Abbreviations.UpdateReferences(dto.Abbreviations, cache);

            poco.AssociatedModelErrors.UpdateReferences(dto.AssociatedModelErrors, cache);

            if (poco.Cardinality == null && !string.IsNullOrEmpty(dto.Cardinality) && cache.TryGetValue(dto.Cardinality, out var lazyCardinality))
            {
                poco.Cardinality = (ObjectTypeCardinalityRestriction)lazyCardinality.Value;
            }

            if (poco.CompatibleSupertypesError == null && !string.IsNullOrEmpty(dto.CompatibleSupertypesError) && cache.TryGetValue(dto.CompatibleSupertypesError, out var lazyCompatibleSupertypesError))
            {
                poco.CompatibleSupertypesError = (CompatibleSupertypesError)lazyCompatibleSupertypesError.Value;
            }

            if (poco.ConceptualDataType == null && !string.IsNullOrEmpty(dto.ConceptualDataType) && cache.TryGetValue(dto.ConceptualDataType, out var lazyConceptualDataType))
            {
                poco.ConceptualDataType = (DataTypeUse)lazyConceptualDataType.Value;
            }

            if (poco.DataType == null && !string.IsNullOrEmpty(dto.DataType) && cache.TryGetValue(dto.DataType, out var lazyDataType))
            {
                poco.DataType = (DataType)lazyDataType.Value;
            }

            if (poco.DefaultValueMismatchError == null && !string.IsNullOrEmpty(dto.DefaultValueMismatchError) && cache.TryGetValue(dto.DefaultValueMismatchError, out var lazyDefaultValueMismatchError))
            {
                poco.DefaultValueMismatchError = (DefaultValueMismatchError)lazyDefaultValueMismatchError.Value;
            }

            if (poco.DefaultValueOutOfRangeError == null && !string.IsNullOrEmpty(dto.DefaultValueOutOfRangeError) && cache.TryGetValue(dto.DefaultValueOutOfRangeError, out var lazyDefaultValueOutOfRangeError))
            {
                poco.DefaultValueOutOfRangeError = (DefaultValueOutOfRangeError)lazyDefaultValueOutOfRangeError.Value;
            }

            if (poco.Definition == null && !string.IsNullOrEmpty(dto.Definition) && cache.TryGetValue(dto.Definition, out var lazyDefinition))
            {
                poco.Definition = (Definition)lazyDefinition.Value;
            }

            if (poco.DerivationExpression == null && !string.IsNullOrEmpty(dto.DerivationExpression) && cache.TryGetValue(dto.DerivationExpression, out var lazyDerivationExpression))
            {
                poco.DerivationExpression = (SubtypeDerivationExpression)lazyDerivationExpression.Value;
            }

            if (poco.DerivationRule == null && !string.IsNullOrEmpty(dto.DerivationRule) && cache.TryGetValue(dto.DerivationRule, out var lazyDerivationRule))
            {
                poco.DerivationRule = (SubtypeDerivationRule)lazyDerivationRule.Value;
            }

            if (poco.DuplicateNameError == null && !string.IsNullOrEmpty(dto.DuplicateNameError) && cache.TryGetValue(dto.DuplicateNameError, out var lazyDuplicateNameError))
            {
                poco.DuplicateNameError = (ObjectTypeDuplicateNameError)lazyDuplicateNameError.Value;
            }

            poco.EntityTypeInstances.UpdateReferences(dto.EntityTypeInstances, cache);

            poco.EntityTypeSubtypeInstances.UpdateReferences(dto.EntityTypeSubtypeInstances, cache);

            poco.ExtensionModelErrors.UpdateReferences(dto.ExtensionModelErrors, cache);

            poco.Extensions.UpdateReferences(dto.Extensions, cache);

            if (poco.FactType == null && !string.IsNullOrEmpty(dto.FactType) && cache.TryGetValue(dto.FactType, out var lazyFactType))
            {
                poco.FactType = (FactType)lazyFactType.Value;
            }

            if (poco.ImpliedMandatoryConstraint == null && !string.IsNullOrEmpty(dto.ImpliedMandatoryConstraint) && cache.TryGetValue(dto.ImpliedMandatoryConstraint, out var lazyImpliedMandatoryConstraint))
            {
                poco.ImpliedMandatoryConstraint = (MandatoryConstraint)lazyImpliedMandatoryConstraint.Value;
            }

            if (poco.InherentMandatoryConstraint == null && !string.IsNullOrEmpty(dto.InherentMandatoryConstraint) && cache.TryGetValue(dto.InherentMandatoryConstraint, out var lazyInherentMandatoryConstraint))
            {
                poco.InherentMandatoryConstraint = (MandatoryConstraint)lazyInherentMandatoryConstraint.Value;
            }

            if (poco.Note == null && !string.IsNullOrEmpty(dto.Note) && cache.TryGetValue(dto.Note, out var lazyNote))
            {
                poco.Note = (Note)lazyNote.Value;
            }

            poco.PlayedRoles.UpdateReferences(dto.PlayedRoles, cache);

            if (poco.PreferredIdentifierRequiresMandatoryError == null && !string.IsNullOrEmpty(dto.PreferredIdentifierRequiresMandatoryError) && cache.TryGetValue(dto.PreferredIdentifierRequiresMandatoryError, out var lazyPreferredIdentifierRequiresMandatoryError))
            {
                poco.PreferredIdentifierRequiresMandatoryError = (PreferredIdentifierRequiresMandatoryError)lazyPreferredIdentifierRequiresMandatoryError.Value;
            }

            if (poco.ReferenceSchemeError == null && !string.IsNullOrEmpty(dto.ReferenceSchemeError) && cache.TryGetValue(dto.ReferenceSchemeError, out var lazyReferenceSchemeError))
            {
                poco.ReferenceSchemeError = (EntityTypeRequiresReferenceSchemeError)lazyReferenceSchemeError.Value;
            }

            if (poco.ValueConstraint == null && !string.IsNullOrEmpty(dto.ValueConstraint) && cache.TryGetValue(dto.ValueConstraint, out var lazyValueConstraint))
            {
                poco.ValueConstraint = (ValueTypeValueConstraint)lazyValueConstraint.Value;
            }

            poco.ValueTypeInstances.UpdateReferences(dto.ValueTypeInstances, cache);
        }

        /// <summary>
        /// Queries the objects that are contained by the <see cref="ValueType"/>, which are the values of its
        /// <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ValueType"/> that is the container
        /// </param>
        /// <returns>
        /// The contained objects
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> is null
        /// </exception>
        public static IEnumerable<Kalliope.Core.ModelThing> QueryContainedModelThings(this Kalliope.Core.ValueType poco)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            var modelThings = new List<Kalliope.Core.ModelThing>();

            modelThings.AddRange(poco.Abbreviations);

            if (poco.Cardinality != null)
            {
                modelThings.Add(poco.Cardinality);
            }

            if (poco.CompatibleSupertypesError != null)
            {
                modelThings.Add(poco.CompatibleSupertypesError);
            }

            if (poco.ConceptualDataType != null)
            {
                modelThings.Add(poco.ConceptualDataType);
            }

            if (poco.DefaultValueMismatchError != null)
            {
                modelThings.Add(poco.DefaultValueMismatchError);
            }

            if (poco.DefaultValueOutOfRangeError != null)
            {
                modelThings.Add(poco.DefaultValueOutOfRangeError);
            }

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

            modelThings.AddRange(poco.EntityTypeInstances);

            modelThings.AddRange(poco.EntityTypeSubtypeInstances);

            modelThings.AddRange(poco.Extensions);

            if (poco.ImpliedMandatoryConstraint != null)
            {
                modelThings.Add(poco.ImpliedMandatoryConstraint);
            }

            if (poco.Note != null)
            {
                modelThings.Add(poco.Note);
            }

            if (poco.PreferredIdentifierRequiresMandatoryError != null)
            {
                modelThings.Add(poco.PreferredIdentifierRequiresMandatoryError);
            }

            if (poco.ReferenceSchemeError != null)
            {
                modelThings.Add(poco.ReferenceSchemeError);
            }

            if (poco.ValueConstraint != null)
            {
                modelThings.Add(poco.ValueConstraint);
            }

            modelThings.AddRange(poco.ValueTypeInstances);

            return modelThings;
        }

        /// <summary>
        /// Removes objects from the <see cref="AggregationKind.Composite"/> properties of the <see cref="ValueType"/>, because they
        /// have been moved to another container. A <see cref="Kalliope.Core.ModelError"/> is not removed, as it is contained by every object that has the error
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ValueType"/> that is the previous container
        /// </param>
        /// <param name="identifiers">
        /// The unique identifiers of the objects that have been moved
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="identifiers"/> is null
        /// </exception>
        public static void RemoveContainedModelThings(this Kalliope.Core.ValueType poco, HashSet<string> identifiers)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            if (identifiers == null)
            {
                throw new ArgumentNullException(nameof(identifiers), $"the {nameof(identifiers)} may not be null");
            }

            poco.Abbreviations.RemoveAll(x => identifiers.Contains(x.Id));

            if (poco.Cardinality != null && identifiers.Contains(poco.Cardinality.Id))
            {
                poco.Cardinality = null;
            }

            if (poco.ConceptualDataType != null && identifiers.Contains(poco.ConceptualDataType.Id))
            {
                poco.ConceptualDataType = null;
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

            poco.EntityTypeInstances.RemoveAll(x => identifiers.Contains(x.Id));

            poco.EntityTypeSubtypeInstances.RemoveAll(x => identifiers.Contains(x.Id));

            poco.Extensions.RemoveAll(x => identifiers.Contains(x.Id));

            if (poco.ImpliedMandatoryConstraint != null && identifiers.Contains(poco.ImpliedMandatoryConstraint.Id))
            {
                poco.ImpliedMandatoryConstraint = null;
            }

            if (poco.Note != null && identifiers.Contains(poco.Note.Id))
            {
                poco.Note = null;
            }

            if (poco.ValueConstraint != null && identifiers.Contains(poco.ValueConstraint.Id))
            {
                poco.ValueConstraint = null;
            }

            poco.ValueTypeInstances.RemoveAll(x => identifiers.Contains(x.Id));
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
