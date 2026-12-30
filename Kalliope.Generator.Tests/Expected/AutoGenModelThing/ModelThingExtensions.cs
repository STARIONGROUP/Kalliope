// -------------------------------------------------------------------------------------------------
// <copyright file="ModelThingExtensions.cs" company="Starion Group S.A.">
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

    using Kalliope.Common;

    /// <summary>
    /// A static class that provides extension methods for the <see cref="ModelThingExtensions"/> class
    /// </summary>
    public static class ModelThingExtensionsExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="Kalliope.Core.ModelThing"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="Kalliope.Core.ModelThing"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="Kalliope.Core.ModelThing"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Core.ModelThing poco, Kalliope.DTO.ModelThing dto)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), $"the {nameof(dto)} may not be null");
            }

            var typeName = poco.GetType().Name;

            switch (typeName)
            {
                case "AbsorbedFactType":
                    var absorbedFactType = poco as Kalliope.Absorption.AbsorbedFactType;
                    return absorbedFactType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.AbsorbedFactType)dto);
                case "AbsorbedObjectType":
                    var absorbedObjectType = poco as Kalliope.Absorption.AbsorbedObjectType;
                    return absorbedObjectType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.AbsorbedObjectType)dto);
                case "AbsorbedRole":
                    var absorbedRole = poco as Kalliope.Absorption.AbsorbedRole;
                    return absorbedRole.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.AbsorbedRole)dto);
                case "AutoCounterNumericDataType":
                    var autoCounterNumericDataType = poco as Kalliope.Core.AutoCounterNumericDataType;
                    return autoCounterNumericDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.AutoCounterNumericDataType)dto);
                case "AutoTimestampTemporalDataType":
                    var autoTimestampTemporalDataType = poco as Kalliope.Core.AutoTimestampTemporalDataType;
                    return autoTimestampTemporalDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.AutoTimestampTemporalDataType)dto);
                case "CalculatedPathValue":
                    var calculatedPathValue = poco as Kalliope.Core.CalculatedPathValue;
                    return calculatedPathValue.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.CalculatedPathValue)dto);
                case "CalculatedPathValueInput":
                    var calculatedPathValueInput = poco as Kalliope.Core.CalculatedPathValueInput;
                    return calculatedPathValueInput.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.CalculatedPathValueInput)dto);
                case "CalculatedPathValueMustBeConsumedError":
                    var calculatedPathValueMustBeConsumedError = poco as Kalliope.Core.CalculatedPathValueMustBeConsumedError;
                    return calculatedPathValueMustBeConsumedError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.CalculatedPathValueMustBeConsumedError)dto);
                case "CalculatedPathValueParameterBindingError":
                    var calculatedPathValueParameterBindingError = poco as Kalliope.Core.CalculatedPathValueParameterBindingError;
                    return calculatedPathValueParameterBindingError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.CalculatedPathValueParameterBindingError)dto);
                case "CalculatedPathValueRequiresAggregationContextError":
                    var calculatedPathValueRequiresAggregationContextError = poco as Kalliope.Core.CalculatedPathValueRequiresAggregationContextError;
                    return calculatedPathValueRequiresAggregationContextError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.CalculatedPathValueRequiresAggregationContextError)dto);
                case "CalculatedPathValueRequiresFunctionError":
                    var calculatedPathValueRequiresFunctionError = poco as Kalliope.Core.CalculatedPathValueRequiresFunctionError;
                    return calculatedPathValueRequiresFunctionError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.CalculatedPathValueRequiresFunctionError)dto);
                case "CardinalityConstraintShape":
                    var cardinalityConstraintShape = poco as Kalliope.Diagrams.CardinalityConstraintShape;
                    return cardinalityConstraintShape.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.CardinalityConstraintShape)dto);
                case "CardinalityRange":
                    var cardinalityRange = poco as Kalliope.Core.CardinalityRange;
                    return cardinalityRange.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.CardinalityRange)dto);
                case "CardinalityRangeOverlapError":
                    var cardinalityRangeOverlapError = poco as Kalliope.Core.CardinalityRangeOverlapError;
                    return cardinalityRangeOverlapError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.CardinalityRangeOverlapError)dto);
                case "ChildRole":
                    var childRole = poco as Kalliope.Absorption.ChildRole;
                    return childRole.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ChildRole)dto);
                case "CompatibleRolePlayerTypeError":
                    var compatibleRolePlayerTypeError = poco as Kalliope.Core.CompatibleRolePlayerTypeError;
                    return compatibleRolePlayerTypeError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.CompatibleRolePlayerTypeError)dto);
                case "CompatibleSupertypesError":
                    var compatibleSupertypesError = poco as Kalliope.Core.CompatibleSupertypesError;
                    return compatibleSupertypesError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.CompatibleSupertypesError)dto);
                case "CompatibleValueTypeInstanceValueError":
                    var compatibleValueTypeInstanceValueError = poco as Kalliope.Core.CompatibleValueTypeInstanceValueError;
                    return compatibleValueTypeInstanceValueError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.CompatibleValueTypeInstanceValueError)dto);
                case "ConstraintDuplicateNameError":
                    var constraintDuplicateNameError = poco as Kalliope.Core.ConstraintDuplicateNameError;
                    return constraintDuplicateNameError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ConstraintDuplicateNameError)dto);
                case "ConstraintRoleProjection":
                    var constraintRoleProjection = poco as Kalliope.Core.ConstraintRoleProjection;
                    return constraintRoleProjection.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ConstraintRoleProjection)dto);
                case "ConstraintRoleRequiresCompatibleJoinPathProjectionError":
                    var constraintRoleRequiresCompatibleJoinPathProjectionError = poco as Kalliope.Core.ConstraintRoleRequiresCompatibleJoinPathProjectionError;
                    return constraintRoleRequiresCompatibleJoinPathProjectionError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ConstraintRoleRequiresCompatibleJoinPathProjectionError)dto);
                case "ConstraintRoleSequenceJoinPath":
                    var constraintRoleSequenceJoinPath = poco as Kalliope.Core.ConstraintRoleSequenceJoinPath;
                    return constraintRoleSequenceJoinPath.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ConstraintRoleSequenceJoinPath)dto);
                case "ConstraintRoleSequenceJoinPathProjection":
                    var constraintRoleSequenceJoinPathProjection = poco as Kalliope.Core.ConstraintRoleSequenceJoinPathProjection;
                    return constraintRoleSequenceJoinPathProjection.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ConstraintRoleSequenceJoinPathProjection)dto);
                case "ConstraintRoleSequenceJoinPathRequiresProjectionError":
                    var constraintRoleSequenceJoinPathRequiresProjectionError = poco as Kalliope.Core.ConstraintRoleSequenceJoinPathRequiresProjectionError;
                    return constraintRoleSequenceJoinPathRequiresProjectionError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ConstraintRoleSequenceJoinPathRequiresProjectionError)dto);
                case "CorrelatedPathRoleRequiresCompatibleRolePlayerError":
                    var correlatedPathRoleRequiresCompatibleRolePlayerError = poco as Kalliope.Core.CorrelatedPathRoleRequiresCompatibleRolePlayerError;
                    return correlatedPathRoleRequiresCompatibleRolePlayerError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.CorrelatedPathRoleRequiresCompatibleRolePlayerError)dto);
                case "CustomProperty":
                    var customProperty = poco as Kalliope.CustomProperties.CustomProperty;
                    return customProperty.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.CustomProperty)dto);
                case "CustomPropertyDefinition":
                    var customPropertyDefinition = poco as Kalliope.CustomProperties.CustomPropertyDefinition;
                    return customPropertyDefinition.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.CustomPropertyDefinition)dto);
                case "CustomPropertyGroup":
                    var customPropertyGroup = poco as Kalliope.CustomProperties.CustomPropertyGroup;
                    return customPropertyGroup.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.CustomPropertyGroup)dto);
                case "CustomReferenceMode":
                    var customReferenceMode = poco as Kalliope.Core.CustomReferenceMode;
                    return customReferenceMode.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.CustomReferenceMode)dto);
                case "DataTypeNotSpecifiedError":
                    var dataTypeNotSpecifiedError = poco as Kalliope.Core.DataTypeNotSpecifiedError;
                    return dataTypeNotSpecifiedError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DataTypeNotSpecifiedError)dto);
                case "DataTypeUse":
                    var dataTypeUse = poco as Kalliope.Core.DataTypeUse;
                    return dataTypeUse.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DataTypeUse)dto);
                case "DateAndTimeTemporalDataType":
                    var dateAndTimeTemporalDataType = poco as Kalliope.Core.DateAndTimeTemporalDataType;
                    return dateAndTimeTemporalDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DateAndTimeTemporalDataType)dto);
                case "DateTemporalDataType":
                    var dateTemporalDataType = poco as Kalliope.Core.DateTemporalDataType;
                    return dateTemporalDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DateTemporalDataType)dto);
                case "DecimalNumericDataType":
                    var decimalNumericDataType = poco as Kalliope.Core.DecimalNumericDataType;
                    return decimalNumericDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DecimalNumericDataType)dto);
                case "DefaultValueMismatchError":
                    var defaultValueMismatchError = poco as Kalliope.Core.DefaultValueMismatchError;
                    return defaultValueMismatchError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DefaultValueMismatchError)dto);
                case "DefaultValueOutOfRangeError":
                    var defaultValueOutOfRangeError = poco as Kalliope.Core.DefaultValueOutOfRangeError;
                    return defaultValueOutOfRangeError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DefaultValueOutOfRangeError)dto);
                case "DefaultValueValueTypeDetachedError":
                    var defaultValueValueTypeDetachedError = poco as Kalliope.Core.DefaultValueValueTypeDetachedError;
                    return defaultValueValueTypeDetachedError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DefaultValueValueTypeDetachedError)dto);
                case "Definition":
                    var definition = poco as Kalliope.Core.Definition;
                    return definition.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.Definition)dto);
                case "DerivationNote":
                    var derivationNote = poco as Kalliope.Core.DerivationNote;
                    return derivationNote.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DerivationNote)dto);
                case "DerivedRoleProjection":
                    var derivedRoleProjection = poco as Kalliope.Core.DerivedRoleProjection;
                    return derivedRoleProjection.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DerivedRoleProjection)dto);
                case "DerivedRoleRequiresCompatibleProjectionError":
                    var derivedRoleRequiresCompatibleProjectionError = poco as Kalliope.Core.DerivedRoleRequiresCompatibleProjectionError;
                    return derivedRoleRequiresCompatibleProjectionError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DerivedRoleRequiresCompatibleProjectionError)dto);
                case "DiagramDynamicColor":
                    var diagramDynamicColor = poco as Kalliope.Diagrams.DiagramDynamicColor;
                    return diagramDynamicColor.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DiagramDynamicColor)dto);
                case "DisplaySettingPlaceholder":
                    var displaySettingPlaceholder = poco as Kalliope.Core.DisplaySettingPlaceholder;
                    return displaySettingPlaceholder.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DisplaySettingPlaceholder)dto);
                case "DisplayState":
                    var displayState = poco as Kalliope.Core.DisplayState;
                    return displayState.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DisplayState)dto);
                case "DoublePrecisionFloatingPointNumericDataType":
                    var doublePrecisionFloatingPointNumericDataType = poco as Kalliope.Core.DoublePrecisionFloatingPointNumericDataType;
                    return doublePrecisionFloatingPointNumericDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DoublePrecisionFloatingPointNumericDataType)dto);
                case "DuplicateReadingSignatureError":
                    var duplicateReadingSignatureError = poco as Kalliope.Core.DuplicateReadingSignatureError;
                    return duplicateReadingSignatureError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DuplicateReadingSignatureError)dto);
                case "DynamicActionRoleUndeclaredObjectError":
                    var dynamicActionRoleUndeclaredObjectError = poco as Kalliope.Core.DynamicActionRoleUndeclaredObjectError;
                    return dynamicActionRoleUndeclaredObjectError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DynamicActionRoleUndeclaredObjectError)dto);
                case "DynamicAddFactTypeUnboundRolesError":
                    var dynamicAddFactTypeUnboundRolesError = poco as Kalliope.Core.DynamicAddFactTypeUnboundRolesError;
                    return dynamicAddFactTypeUnboundRolesError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DynamicAddFactTypeUnboundRolesError)dto);
                case "DynamicObjectAddPartialIdentifierError":
                    var dynamicObjectAddPartialIdentifierError = poco as Kalliope.Core.DynamicObjectAddPartialIdentifierError;
                    return dynamicObjectAddPartialIdentifierError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DynamicObjectAddPartialIdentifierError)dto);
                case "DynamicObjectificationAddRequiresLinkFactTypesError":
                    var dynamicObjectificationAddRequiresLinkFactTypesError = poco as Kalliope.Core.DynamicObjectificationAddRequiresLinkFactTypesError;
                    return dynamicObjectificationAddRequiresLinkFactTypesError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DynamicObjectificationAddRequiresLinkFactTypesError)dto);
                case "DynamicRule":
                    var dynamicRule = poco as Kalliope.Core.DynamicRule;
                    return dynamicRule.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DynamicRule)dto);
                case "DynamicRuleDisjunctionRequiresPositiveEventError":
                    var dynamicRuleDisjunctionRequiresPositiveEventError = poco as Kalliope.Core.DynamicRuleDisjunctionRequiresPositiveEventError;
                    return dynamicRuleDisjunctionRequiresPositiveEventError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DynamicRuleDisjunctionRequiresPositiveEventError)dto);
                case "DynamicRuleNoDisjunctiveOrNegatedActionError":
                    var dynamicRuleNoDisjunctiveOrNegatedActionError = poco as Kalliope.Core.DynamicRuleNoDisjunctiveOrNegatedActionError;
                    return dynamicRuleNoDisjunctiveOrNegatedActionError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DynamicRuleNoDisjunctiveOrNegatedActionError)dto);
                case "DynamicRuleRequiresEventAndActionError":
                    var dynamicRuleRequiresEventAndActionError = poco as Kalliope.Core.DynamicRuleRequiresEventAndActionError;
                    return dynamicRuleRequiresEventAndActionError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.DynamicRuleRequiresEventAndActionError)dto);
                case "ElementGrouping":
                    var elementGrouping = poco as Kalliope.Core.ElementGrouping;
                    return elementGrouping.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ElementGrouping)dto);
                case "ElementGroupingDuplicateNameError":
                    var elementGroupingDuplicateNameError = poco as Kalliope.Core.ElementGroupingDuplicateNameError;
                    return elementGroupingDuplicateNameError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ElementGroupingDuplicateNameError)dto);
                case "ElementGroupingMembershipContradictionError":
                    var elementGroupingMembershipContradictionError = poco as Kalliope.Core.ElementGroupingMembershipContradictionError;
                    return elementGroupingMembershipContradictionError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ElementGroupingMembershipContradictionError)dto);
                case "ElementGroupingSet":
                    var elementGroupingSet = poco as Kalliope.Core.ElementGroupingSet;
                    return elementGroupingSet.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ElementGroupingSet)dto);
                case "ElementOrganizations":
                    var elementOrganizations = poco as Kalliope.Absorption.ElementOrganizations;
                    return elementOrganizations.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ElementOrganizations)dto);
                case "ElementsNotOnDiagramError":
                    var elementsNotOnDiagramError = poco as Kalliope.ShapeGrouping.ElementsNotOnDiagramError;
                    return elementsNotOnDiagramError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ElementsNotOnDiagramError)dto);
                case "EntityType":
                    var entityType = poco as Kalliope.Core.EntityType;
                    return entityType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.EntityType)dto);
                case "EntityTypeInstance":
                    var entityTypeInstance = poco as Kalliope.Core.EntityTypeInstance;
                    return entityTypeInstance.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.EntityTypeInstance)dto);
                case "EntityTypeRequiresReferenceSchemeError":
                    var entityTypeRequiresReferenceSchemeError = poco as Kalliope.Core.EntityTypeRequiresReferenceSchemeError;
                    return entityTypeRequiresReferenceSchemeError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.EntityTypeRequiresReferenceSchemeError)dto);
                case "EntityTypeRoleInstance":
                    var entityTypeRoleInstance = poco as Kalliope.Core.EntityTypeRoleInstance;
                    return entityTypeRoleInstance.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.EntityTypeRoleInstance)dto);
                case "EntityTypeSubtypeInstance":
                    var entityTypeSubtypeInstance = poco as Kalliope.Core.EntityTypeSubtypeInstance;
                    return entityTypeSubtypeInstance.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.EntityTypeSubtypeInstance)dto);
                case "EqualityConstraint":
                    var equalityConstraint = poco as Kalliope.Core.EqualityConstraint;
                    return equalityConstraint.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.EqualityConstraint)dto);
                case "EqualityOrSubsetImpliedByMandatoryError":
                    var equalityOrSubsetImpliedByMandatoryError = poco as Kalliope.Core.EqualityOrSubsetImpliedByMandatoryError;
                    return equalityOrSubsetImpliedByMandatoryError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.EqualityOrSubsetImpliedByMandatoryError)dto);
                case "ExclusionConstraint":
                    var exclusionConstraint = poco as Kalliope.Core.ExclusionConstraint;
                    return exclusionConstraint.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ExclusionConstraint)dto);
                case "ExclusionContradictsEqualityError":
                    var exclusionContradictsEqualityError = poco as Kalliope.Core.ExclusionContradictsEqualityError;
                    return exclusionContradictsEqualityError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ExclusionContradictsEqualityError)dto);
                case "ExclusionContradictsMandatoryError":
                    var exclusionContradictsMandatoryError = poco as Kalliope.Core.ExclusionContradictsMandatoryError;
                    return exclusionContradictsMandatoryError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ExclusionContradictsMandatoryError)dto);
                case "ExclusionContradictsSubsetError":
                    var exclusionContradictsSubsetError = poco as Kalliope.Core.ExclusionContradictsSubsetError;
                    return exclusionContradictsSubsetError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ExclusionContradictsSubsetError)dto);
                case "ExtensionModelError":
                    var extensionModelError = poco as Kalliope.Core.ExtensionModelError;
                    return extensionModelError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ExtensionModelError)dto);
                case "ExternalConstraintRoleSequenceArityMismatchError":
                    var externalConstraintRoleSequenceArityMismatchError = poco as Kalliope.Core.ExternalConstraintRoleSequenceArityMismatchError;
                    return externalConstraintRoleSequenceArityMismatchError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ExternalConstraintRoleSequenceArityMismatchError)dto);
                case "ExternalConstraintShape":
                    var externalConstraintShape = poco as Kalliope.Diagrams.ExternalConstraintShape;
                    return externalConstraintShape.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ExternalConstraintShape)dto);
                case "FactType":
                    var factType = poco as Kalliope.Core.FactType;
                    return factType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FactType)dto);
                case "FactTypeDerivationExpression":
                    var factTypeDerivationExpression = poco as Kalliope.Core.FactTypeDerivationExpression;
                    return factTypeDerivationExpression.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FactTypeDerivationExpression)dto);
                case "FactTypeDerivationPath":
                    var factTypeDerivationPath = poco as Kalliope.Core.FactTypeDerivationPath;
                    return factTypeDerivationPath.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FactTypeDerivationPath)dto);
                case "FactTypeDerivationRule":
                    var factTypeDerivationRule = poco as Kalliope.Core.FactTypeDerivationRule;
                    return factTypeDerivationRule.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FactTypeDerivationRule)dto);
                case "FactTypeInstance":
                    var factTypeInstance = poco as Kalliope.Core.FactTypeInstance;
                    return factTypeInstance.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FactTypeInstance)dto);
                case "FactTypeLinkConnectorShape":
                    var factTypeLinkConnectorShape = poco as Kalliope.Diagrams.FactTypeLinkConnectorShape;
                    return factTypeLinkConnectorShape.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FactTypeLinkConnectorShape)dto);
                case "FactTypeRequiresInternalUniquenessConstraintError":
                    var factTypeRequiresInternalUniquenessConstraintError = poco as Kalliope.Core.FactTypeRequiresInternalUniquenessConstraintError;
                    return factTypeRequiresInternalUniquenessConstraintError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FactTypeRequiresInternalUniquenessConstraintError)dto);
                case "FactTypeRequiresReadingError":
                    var factTypeRequiresReadingError = poco as Kalliope.Core.FactTypeRequiresReadingError;
                    return factTypeRequiresReadingError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FactTypeRequiresReadingError)dto);
                case "FactTypeRoleInstance":
                    var factTypeRoleInstance = poco as Kalliope.Core.FactTypeRoleInstance;
                    return factTypeRoleInstance.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FactTypeRoleInstance)dto);
                case "FactTypeShape":
                    var factTypeShape = poco as Kalliope.Diagrams.FactTypeShape;
                    return factTypeShape.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FactTypeShape)dto);
                case "FixedLengthRawDataDataType":
                    var fixedLengthRawDataDataType = poco as Kalliope.Core.FixedLengthRawDataDataType;
                    return fixedLengthRawDataDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FixedLengthRawDataDataType)dto);
                case "FixedLengthTextDataType":
                    var fixedLengthTextDataType = poco as Kalliope.Core.FixedLengthTextDataType;
                    return fixedLengthTextDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FixedLengthTextDataType)dto);
                case "FloatingPointNumericDataType":
                    var floatingPointNumericDataType = poco as Kalliope.Core.FloatingPointNumericDataType;
                    return floatingPointNumericDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FloatingPointNumericDataType)dto);
                case "FrequencyConstraint":
                    var frequencyConstraint = poco as Kalliope.Core.FrequencyConstraint;
                    return frequencyConstraint.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FrequencyConstraint)dto);
                case "FrequencyConstraintContradictsInternalUniquenessConstraintError":
                    var frequencyConstraintContradictsInternalUniquenessConstraintError = poco as Kalliope.Core.FrequencyConstraintContradictsInternalUniquenessConstraintError;
                    return frequencyConstraintContradictsInternalUniquenessConstraintError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FrequencyConstraintContradictsInternalUniquenessConstraintError)dto);
                case "FrequencyConstraintExactlyOneError":
                    var frequencyConstraintExactlyOneError = poco as Kalliope.Core.FrequencyConstraintExactlyOneError;
                    return frequencyConstraintExactlyOneError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FrequencyConstraintExactlyOneError)dto);
                case "FrequencyConstraintMinMaxError":
                    var frequencyConstraintMinMaxError = poco as Kalliope.Core.FrequencyConstraintMinMaxError;
                    return frequencyConstraintMinMaxError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FrequencyConstraintMinMaxError)dto);
                case "FrequencyConstraintNonRestrictiveRangeError":
                    var frequencyConstraintNonRestrictiveRangeError = poco as Kalliope.Core.FrequencyConstraintNonRestrictiveRangeError;
                    return frequencyConstraintNonRestrictiveRangeError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FrequencyConstraintNonRestrictiveRangeError)dto);
                case "FrequencyConstraintShape":
                    var frequencyConstraintShape = poco as Kalliope.Diagrams.FrequencyConstraintShape;
                    return frequencyConstraintShape.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FrequencyConstraintShape)dto);
                case "FrequencyConstraintViolatedByUniquenessConstraintError":
                    var frequencyConstraintViolatedByUniquenessConstraintError = poco as Kalliope.Core.FrequencyConstraintViolatedByUniquenessConstraintError;
                    return frequencyConstraintViolatedByUniquenessConstraintError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FrequencyConstraintViolatedByUniquenessConstraintError)dto);
                case "Function":
                    var function = poco as Kalliope.Core.Function;
                    return function.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.Function)dto);
                case "FunctionDuplicateNameError":
                    var functionDuplicateNameError = poco as Kalliope.Core.FunctionDuplicateNameError;
                    return functionDuplicateNameError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FunctionDuplicateNameError)dto);
                case "FunctionParameter":
                    var functionParameter = poco as Kalliope.Core.FunctionParameter;
                    return functionParameter.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.FunctionParameter)dto);
                case "GeneralRuleDuplicateNameError":
                    var generalRuleDuplicateNameError = poco as Kalliope.Core.GeneralRuleDuplicateNameError;
                    return generalRuleDuplicateNameError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.GeneralRuleDuplicateNameError)dto);
                case "GenerationState":
                    var generationState = poco as Kalliope.Core.GenerationState;
                    return generationState.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.GenerationState)dto);
                case "Hierarchy":
                    var hierarchy = poco as Kalliope.Absorption.Hierarchy;
                    return hierarchy.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.Hierarchy)dto);
                case "HierarchyChild":
                    var hierarchyChild = poco as Kalliope.Absorption.HierarchyChild;
                    return hierarchyChild.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.HierarchyChild)dto);
                case "HierarchyColorScheme":
                    var hierarchyColorScheme = poco as Kalliope.Absorption.HierarchyColorScheme;
                    return hierarchyColorScheme.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.HierarchyColorScheme)dto);
                case "ImplicationError":
                    var implicationError = poco as Kalliope.Core.ImplicationError;
                    return implicationError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ImplicationError)dto);
                case "ImpliedFactType":
                    var impliedFactType = poco as Kalliope.Core.ImpliedFactType;
                    return impliedFactType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ImpliedFactType)dto);
                case "ImpliedInternalUniquenessConstraintError":
                    var impliedInternalUniquenessConstraintError = poco as Kalliope.Core.ImpliedInternalUniquenessConstraintError;
                    return impliedInternalUniquenessConstraintError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ImpliedInternalUniquenessConstraintError)dto);
                case "InformalDerivationRule":
                    var informalDerivationRule = poco as Kalliope.Core.InformalDerivationRule;
                    return informalDerivationRule.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.InformalDerivationRule)dto);
                case "IntrinsicReferenceMode":
                    var intrinsicReferenceMode = poco as Kalliope.Core.IntrinsicReferenceMode;
                    return intrinsicReferenceMode.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.IntrinsicReferenceMode)dto);
                case "JoinedPathRoleRequiresCompatibleRolePlayerError":
                    var joinedPathRoleRequiresCompatibleRolePlayerError = poco as Kalliope.Core.JoinedPathRoleRequiresCompatibleRolePlayerError;
                    return joinedPathRoleRequiresCompatibleRolePlayerError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.JoinedPathRoleRequiresCompatibleRolePlayerError)dto);
                case "JoinPathRequiredError":
                    var joinPathRequiredError = poco as Kalliope.Core.JoinPathRequiredError;
                    return joinPathRequiredError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.JoinPathRequiredError)dto);
                case "LargeLengthRawDataDataType":
                    var largeLengthRawDataDataType = poco as Kalliope.Core.LargeLengthRawDataDataType;
                    return largeLengthRawDataDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.LargeLengthRawDataDataType)dto);
                case "LargeLengthTextDataType":
                    var largeLengthTextDataType = poco as Kalliope.Core.LargeLengthTextDataType;
                    return largeLengthTextDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.LargeLengthTextDataType)dto);
                case "LeadRolePath":
                    var leadRolePath = poco as Kalliope.Core.LeadRolePath;
                    return leadRolePath.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.LeadRolePath)dto);
                case "LinkConnectorShape":
                    var linkConnectorShape = poco as Kalliope.Diagrams.LinkConnectorShape;
                    return linkConnectorShape.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.LinkConnectorShape)dto);
                case "MandatoryConstraint":
                    var mandatoryConstraint = poco as Kalliope.Core.MandatoryConstraint;
                    return mandatoryConstraint.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.MandatoryConstraint)dto);
                case "MaxValueMismatchError":
                    var maxValueMismatchError = poco as Kalliope.Core.MaxValueMismatchError;
                    return maxValueMismatchError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.MaxValueMismatchError)dto);
                case "MinValueMismatchError":
                    var minValueMismatchError = poco as Kalliope.Core.MinValueMismatchError;
                    return minValueMismatchError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.MinValueMismatchError)dto);
                case "MismatchedJoinDynamicStateError":
                    var mismatchedJoinDynamicStateError = poco as Kalliope.Core.MismatchedJoinDynamicStateError;
                    return mismatchedJoinDynamicStateError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.MismatchedJoinDynamicStateError)dto);
                case "MismatchedRolePlayerDynamicStateError":
                    var mismatchedRolePlayerDynamicStateError = poco as Kalliope.Core.MismatchedRolePlayerDynamicStateError;
                    return mismatchedRolePlayerDynamicStateError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.MismatchedRolePlayerDynamicStateError)dto);
                case "ModelBrowserColorGroupType":
                    var modelBrowserColorGroupType = poco as Kalliope.ShapeGrouping.ModelBrowserColorGroupType;
                    return modelBrowserColorGroupType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ModelBrowserColorGroupType)dto);
                case "ModelNote":
                    var modelNote = poco as Kalliope.Core.ModelNote;
                    return modelNote.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ModelNote)dto);
                case "ModelNoteShape":
                    var modelNoteShape = poco as Kalliope.Diagrams.ModelNoteShape;
                    return modelNoteShape.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ModelNoteShape)dto);
                case "MoneyNumericDataType":
                    var moneyNumericDataType = poco as Kalliope.Core.MoneyNumericDataType;
                    return moneyNumericDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.MoneyNumericDataType)dto);
                case "NameAlias":
                    var nameAlias = poco as Kalliope.Core.NameAlias;
                    return nameAlias.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.NameAlias)dto);
                case "NameConsumer":
                    var nameConsumer = poco as Kalliope.Core.NameConsumer;
                    return nameConsumer.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.NameConsumer)dto);
                case "NameGenerator":
                    var nameGenerator = poco as Kalliope.Core.NameGenerator;
                    return nameGenerator.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.NameGenerator)dto);
                case "NMinusOneError":
                    var nMinusOneError = poco as Kalliope.Core.NMinusOneError;
                    return nMinusOneError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.NMinusOneError)dto);
                case "Note":
                    var note = poco as Kalliope.Core.Note;
                    return note.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.Note)dto);
                case "NotWellModeledSubsetAndMandatoryError":
                    var notWellModeledSubsetAndMandatoryError = poco as Kalliope.Core.NotWellModeledSubsetAndMandatoryError;
                    return notWellModeledSubsetAndMandatoryError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.NotWellModeledSubsetAndMandatoryError)dto);
                case "ObjectIdOtherDataType":
                    var objectIdOtherDataType = poco as Kalliope.Core.ObjectIdOtherDataType;
                    return objectIdOtherDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ObjectIdOtherDataType)dto);
                case "Objectification":
                    var objectification = poco as Kalliope.Core.Objectification;
                    return objectification.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.Objectification)dto);
                case "ObjectifiedInstanceRequiredError":
                    var objectifiedInstanceRequiredError = poco as Kalliope.Core.ObjectifiedInstanceRequiredError;
                    return objectifiedInstanceRequiredError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ObjectifiedInstanceRequiredError)dto);
                case "ObjectifiedType":
                    var objectifiedType = poco as Kalliope.Core.ObjectifiedType;
                    return objectifiedType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ObjectifiedType)dto);
                case "ObjectifiedUnaryRole":
                    var objectifiedUnaryRole = poco as Kalliope.Core.ObjectifiedUnaryRole;
                    return objectifiedUnaryRole.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ObjectifiedUnaryRole)dto);
                case "ObjectifyingInstanceRequiredError":
                    var objectifyingInstanceRequiredError = poco as Kalliope.Core.ObjectifyingInstanceRequiredError;
                    return objectifyingInstanceRequiredError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ObjectifyingInstanceRequiredError)dto);
                case "ObjectTypeCardinalityConstraint":
                    var objectTypeCardinalityConstraint = poco as Kalliope.Core.ObjectTypeCardinalityConstraint;
                    return objectTypeCardinalityConstraint.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ObjectTypeCardinalityConstraint)dto);
                case "ObjectTypeCardinalityRestriction":
                    var objectTypeCardinalityRestriction = poco as Kalliope.Core.ObjectTypeCardinalityRestriction;
                    return objectTypeCardinalityRestriction.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ObjectTypeCardinalityRestriction)dto);
                case "ObjectTypeDuplicateNameError":
                    var objectTypeDuplicateNameError = poco as Kalliope.Core.ObjectTypeDuplicateNameError;
                    return objectTypeDuplicateNameError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ObjectTypeDuplicateNameError)dto);
                case "ObjectTypeRequiresPrimarySupertypeError":
                    var objectTypeRequiresPrimarySupertypeError = poco as Kalliope.Core.ObjectTypeRequiresPrimarySupertypeError;
                    return objectTypeRequiresPrimarySupertypeError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ObjectTypeRequiresPrimarySupertypeError)dto);
                case "ObjectTypeShape":
                    var objectTypeShape = poco as Kalliope.Diagrams.ObjectTypeShape;
                    return objectTypeShape.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ObjectTypeShape)dto);
                case "ObjectUnifierMismatchedDynamicStateError":
                    var objectUnifierMismatchedDynamicStateError = poco as Kalliope.Core.ObjectUnifierMismatchedDynamicStateError;
                    return objectUnifierMismatchedDynamicStateError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ObjectUnifierMismatchedDynamicStateError)dto);
                case "OleObjectRawDataDataType":
                    var oleObjectRawDataDataType = poco as Kalliope.Core.OleObjectRawDataDataType;
                    return oleObjectRawDataDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.OleObjectRawDataDataType)dto);
                case "OrmDiagram":
                    var ormDiagram = poco as Kalliope.Diagrams.OrmDiagram;
                    return ormDiagram.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.OrmDiagram)dto);
                case "OrmDiagramDisplayOptions":
                    var ormDiagramDisplayOptions = poco as Kalliope.Diagrams.OrmDiagramDisplayOptions;
                    return ormDiagramDisplayOptions.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.OrmDiagramDisplayOptions)dto);
                case "OrmModel":
                    var ormModel = poco as Kalliope.Core.OrmModel;
                    return ormModel.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.OrmModel)dto);
                case "OrmRoot":
                    var ormRoot = poco as Kalliope.OrmRoot;
                    return ormRoot.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.OrmRoot)dto);
                case "PartialConstraintRoleSequenceJoinPathProjectionError":
                    var partialConstraintRoleSequenceJoinPathProjectionError = poco as Kalliope.Core.PartialConstraintRoleSequenceJoinPathProjectionError;
                    return partialConstraintRoleSequenceJoinPathProjectionError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.PartialConstraintRoleSequenceJoinPathProjectionError)dto);
                case "PartialRoleSetDerivationProjectionError":
                    var partialRoleSetDerivationProjectionError = poco as Kalliope.Core.PartialRoleSetDerivationProjectionError;
                    return partialRoleSetDerivationProjectionError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.PartialRoleSetDerivationProjectionError)dto);
                case "PartialSubqueryParameterInputsError":
                    var partialSubqueryParameterInputsError = poco as Kalliope.Core.PartialSubqueryParameterInputsError;
                    return partialSubqueryParameterInputsError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.PartialSubqueryParameterInputsError)dto);
                case "PathConditionRoleValueConstraint":
                    var pathConditionRoleValueConstraint = poco as Kalliope.Core.PathConditionRoleValueConstraint;
                    return pathConditionRoleValueConstraint.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.PathConditionRoleValueConstraint)dto);
                case "PathConditionRootValueConstraint":
                    var pathConditionRootValueConstraint = poco as Kalliope.Core.PathConditionRootValueConstraint;
                    return pathConditionRootValueConstraint.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.PathConditionRootValueConstraint)dto);
                case "PathConstant":
                    var pathConstant = poco as Kalliope.Core.PathConstant;
                    return pathConstant.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.PathConstant)dto);
                case "PathedRole":
                    var pathedRole = poco as Kalliope.Core.PathedRole;
                    return pathedRole.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.PathedRole)dto);
                case "PathObjectUnifier":
                    var pathObjectUnifier = poco as Kalliope.Core.PathObjectUnifier;
                    return pathObjectUnifier.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.PathObjectUnifier)dto);
                case "PathObjectUnifierRequiresCompatibleObjectTypesError":
                    var pathObjectUnifierRequiresCompatibleObjectTypesError = poco as Kalliope.Core.PathObjectUnifierRequiresCompatibleObjectTypesError;
                    return pathObjectUnifierRequiresCompatibleObjectTypesError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.PathObjectUnifierRequiresCompatibleObjectTypesError)dto);
                case "PathOuterJoinRequiresOptionalRoleError":
                    var pathOuterJoinRequiresOptionalRoleError = poco as Kalliope.Core.PathOuterJoinRequiresOptionalRoleError;
                    return pathOuterJoinRequiresOptionalRoleError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.PathOuterJoinRequiresOptionalRoleError)dto);
                case "PathRequiresRootObjectTypeError":
                    var pathRequiresRootObjectTypeError = poco as Kalliope.Core.PathRequiresRootObjectTypeError;
                    return pathRequiresRootObjectTypeError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.PathRequiresRootObjectTypeError)dto);
                case "PathSameFactTypeRoleFollowsJoinError":
                    var pathSameFactTypeRoleFollowsJoinError = poco as Kalliope.Core.PathSameFactTypeRoleFollowsJoinError;
                    return pathSameFactTypeRoleFollowsJoinError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.PathSameFactTypeRoleFollowsJoinError)dto);
                case "PathStartRoleFollowsRootObjectTypeError":
                    var pathStartRoleFollowsRootObjectTypeError = poco as Kalliope.Core.PathStartRoleFollowsRootObjectTypeError;
                    return pathStartRoleFollowsRootObjectTypeError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.PathStartRoleFollowsRootObjectTypeError)dto);
                case "PictureRawDataDataType":
                    var pictureRawDataDataType = poco as Kalliope.Core.PictureRawDataDataType;
                    return pictureRawDataDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.PictureRawDataDataType)dto);
                case "PopulationMandatoryError":
                    var populationMandatoryError = poco as Kalliope.Core.PopulationMandatoryError;
                    return populationMandatoryError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.PopulationMandatoryError)dto);
                case "PopulationUniquenessError":
                    var populationUniquenessError = poco as Kalliope.Core.PopulationUniquenessError;
                    return populationUniquenessError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.PopulationUniquenessError)dto);
                case "PreferredIdentifierRequiresMandatoryError":
                    var preferredIdentifierRequiresMandatoryError = poco as Kalliope.Core.PreferredIdentifierRequiresMandatoryError;
                    return preferredIdentifierRequiresMandatoryError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.PreferredIdentifierRequiresMandatoryError)dto);
                case "QueryDerivationPath":
                    var queryDerivationPath = poco as Kalliope.Core.QueryDerivationPath;
                    return queryDerivationPath.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.QueryDerivationPath)dto);
                case "QueryDerivationRule":
                    var queryDerivationRule = poco as Kalliope.Core.QueryDerivationRule;
                    return queryDerivationRule.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.QueryDerivationRule)dto);
                case "QueryParameter":
                    var queryParameter = poco as Kalliope.Core.QueryParameter;
                    return queryParameter.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.QueryParameter)dto);
                case "QueryParameterBinding":
                    var queryParameterBinding = poco as Kalliope.Core.QueryParameterBinding;
                    return queryParameterBinding.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.QueryParameterBinding)dto);
                case "Reading":
                    var reading = poco as Kalliope.Core.Reading;
                    return reading.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.Reading)dto);
                case "ReadingOrder":
                    var readingOrder = poco as Kalliope.Core.ReadingOrder;
                    return readingOrder.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ReadingOrder)dto);
                case "ReadingRequiresUserModificationError":
                    var readingRequiresUserModificationError = poco as Kalliope.Core.ReadingRequiresUserModificationError;
                    return readingRequiresUserModificationError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ReadingRequiresUserModificationError)dto);
                case "ReadingShape":
                    var readingShape = poco as Kalliope.Diagrams.ReadingShape;
                    return readingShape.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ReadingShape)dto);
                case "RecognizedPhrase":
                    var recognizedPhrase = poco as Kalliope.Core.RecognizedPhrase;
                    return recognizedPhrase.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.RecognizedPhrase)dto);
                case "RecognizedPhraseDuplicateNameError":
                    var recognizedPhraseDuplicateNameError = poco as Kalliope.Core.RecognizedPhraseDuplicateNameError;
                    return recognizedPhraseDuplicateNameError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.RecognizedPhraseDuplicateNameError)dto);
                case "ReferenceModeKind":
                    var referenceModeKind = poco as Kalliope.Core.ReferenceModeKind;
                    return referenceModeKind.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ReferenceModeKind)dto);
                case "RelationalElementsNotOnDiagramError":
                    var relationalElementsNotOnDiagramError = poco as Kalliope.MultiPageRelationalView.RelationalElementsNotOnDiagramError;
                    return relationalElementsNotOnDiagramError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.RelationalElementsNotOnDiagramError)dto);
                case "RelationalShapeMissingGroupType":
                    var relationalShapeMissingGroupType = poco as Kalliope.MultiPageRelationalView.RelationalShapeMissingGroupType;
                    return relationalShapeMissingGroupType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.RelationalShapeMissingGroupType)dto);
                case "RingConstraint":
                    var ringConstraint = poco as Kalliope.Core.RingConstraint;
                    return ringConstraint.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.RingConstraint)dto);
                case "RingConstraintShape":
                    var ringConstraintShape = poco as Kalliope.Diagrams.RingConstraintShape;
                    return ringConstraintShape.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.RingConstraintShape)dto);
                case "RingConstraintTypeNotSpecifiedError":
                    var ringConstraintTypeNotSpecifiedError = poco as Kalliope.Core.RingConstraintTypeNotSpecifiedError;
                    return ringConstraintTypeNotSpecifiedError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.RingConstraintTypeNotSpecifiedError)dto);
                case "Role":
                    var role = poco as Kalliope.Core.Role;
                    return role.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.Role)dto);
                case "RoleNameShape":
                    var roleNameShape = poco as Kalliope.Diagrams.RoleNameShape;
                    return roleNameShape.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.RoleNameShape)dto);
                case "RolePathObjectTypeRoot":
                    var rolePathObjectTypeRoot = poco as Kalliope.Core.RolePathObjectTypeRoot;
                    return rolePathObjectTypeRoot.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.RolePathObjectTypeRoot)dto);
                case "RolePlayerRequiredError":
                    var rolePlayerRequiredError = poco as Kalliope.Core.RolePlayerRequiredError;
                    return rolePlayerRequiredError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.RolePlayerRequiredError)dto);
                case "RoleProjectedDerivationRequiresProjectionError":
                    var roleProjectedDerivationRequiresProjectionError = poco as Kalliope.Core.RoleProjectedDerivationRequiresProjectionError;
                    return roleProjectedDerivationRequiresProjectionError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.RoleProjectedDerivationRequiresProjectionError)dto);
                case "RoleProxy":
                    var roleProxy = poco as Kalliope.Core.RoleProxy;
                    return roleProxy.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.RoleProxy)dto);
                case "RoleSetDerivationProjection":
                    var roleSetDerivationProjection = poco as Kalliope.Core.RoleSetDerivationProjection;
                    return roleSetDerivationProjection.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.RoleSetDerivationProjection)dto);
                case "RoleSubPath":
                    var roleSubPath = poco as Kalliope.Core.RoleSubPath;
                    return roleSubPath.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.RoleSubPath)dto);
                case "RoleText":
                    var roleText = poco as Kalliope.Core.RoleText;
                    return roleText.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.RoleText)dto);
                case "RoleValueConstraint":
                    var roleValueConstraint = poco as Kalliope.Core.RoleValueConstraint;
                    return roleValueConstraint.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.RoleValueConstraint)dto);
                case "RowIdOtherDataType":
                    var rowIdOtherDataType = poco as Kalliope.Core.RowIdOtherDataType;
                    return rowIdOtherDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.RowIdOtherDataType)dto);
                case "SetComparisonConstraintRoleSequence":
                    var setComparisonConstraintRoleSequence = poco as Kalliope.Core.SetComparisonConstraintRoleSequence;
                    return setComparisonConstraintRoleSequence.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.SetComparisonConstraintRoleSequence)dto);
                case "ShapeColorGroupType":
                    var shapeColorGroupType = poco as Kalliope.ShapeGrouping.ShapeColorGroupType;
                    return shapeColorGroupType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ShapeColorGroupType)dto);
                case "ShapeMissingGroupType":
                    var shapeMissingGroupType = poco as Kalliope.ShapeGrouping.ShapeMissingGroupType;
                    return shapeMissingGroupType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ShapeMissingGroupType)dto);
                case "SignedIntegerNumericDataType":
                    var signedIntegerNumericDataType = poco as Kalliope.Core.SignedIntegerNumericDataType;
                    return signedIntegerNumericDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.SignedIntegerNumericDataType)dto);
                case "SignedLargeIntegerNumericDataType":
                    var signedLargeIntegerNumericDataType = poco as Kalliope.Core.SignedLargeIntegerNumericDataType;
                    return signedLargeIntegerNumericDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.SignedLargeIntegerNumericDataType)dto);
                case "SignedSmallIntegerNumericDataType":
                    var signedSmallIntegerNumericDataType = poco as Kalliope.Core.SignedSmallIntegerNumericDataType;
                    return signedSmallIntegerNumericDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.SignedSmallIntegerNumericDataType)dto);
                case "SinglePrecisionFloatingPointNumericDataType":
                    var singlePrecisionFloatingPointNumericDataType = poco as Kalliope.Core.SinglePrecisionFloatingPointNumericDataType;
                    return singlePrecisionFloatingPointNumericDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.SinglePrecisionFloatingPointNumericDataType)dto);
                case "Subquery":
                    var subquery = poco as Kalliope.Core.Subquery;
                    return subquery.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.Subquery)dto);
                case "SubqueryParameterInput":
                    var subqueryParameterInput = poco as Kalliope.Core.SubqueryParameterInput;
                    return subqueryParameterInput.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.SubqueryParameterInput)dto);
                case "SubqueryParameterInputCompatibilityError":
                    var subqueryParameterInputCompatibilityError = poco as Kalliope.Core.SubqueryParameterInputCompatibilityError;
                    return subqueryParameterInputCompatibilityError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.SubqueryParameterInputCompatibilityError)dto);
                case "SubqueryParameterInputs":
                    var subqueryParameterInputs = poco as Kalliope.Core.SubqueryParameterInputs;
                    return subqueryParameterInputs.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.SubqueryParameterInputs)dto);
                case "SubsetConstraint":
                    var subsetConstraint = poco as Kalliope.Core.SubsetConstraint;
                    return subsetConstraint.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.SubsetConstraint)dto);
                case "SubtypeDerivationExpression":
                    var subtypeDerivationExpression = poco as Kalliope.Core.SubtypeDerivationExpression;
                    return subtypeDerivationExpression.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.SubtypeDerivationExpression)dto);
                case "SubtypeDerivationPath":
                    var subtypeDerivationPath = poco as Kalliope.Core.SubtypeDerivationPath;
                    return subtypeDerivationPath.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.SubtypeDerivationPath)dto);
                case "SubtypeDerivationRule":
                    var subtypeDerivationRule = poco as Kalliope.Core.SubtypeDerivationRule;
                    return subtypeDerivationRule.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.SubtypeDerivationRule)dto);
                case "SubtypeFact":
                    var subtypeFact = poco as Kalliope.Core.SubtypeFact;
                    return subtypeFact.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.SubtypeFact)dto);
                case "SubtypeLink":
                    var subtypeLink = poco as Kalliope.Diagrams.SubtypeLink;
                    return subtypeLink.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.SubtypeLink)dto);
                case "SubtypeMetaRole":
                    var subtypeMetaRole = poco as Kalliope.Core.SubtypeMetaRole;
                    return subtypeMetaRole.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.SubtypeMetaRole)dto);
                case "SupersetRoleOfSubtypeSubsetConstraintNotSubtypeError":
                    var supersetRoleOfSubtypeSubsetConstraintNotSubtypeError = poco as Kalliope.Core.SupersetRoleOfSubtypeSubsetConstraintNotSubtypeError;
                    return supersetRoleOfSubtypeSubsetConstraintNotSubtypeError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.SupersetRoleOfSubtypeSubsetConstraintNotSubtypeError)dto);
                case "SupertypeMetaRole":
                    var supertypeMetaRole = poco as Kalliope.Core.SupertypeMetaRole;
                    return supertypeMetaRole.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.SupertypeMetaRole)dto);
                case "TimeTemporalDataType":
                    var timeTemporalDataType = poco as Kalliope.Core.TimeTemporalDataType;
                    return timeTemporalDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.TimeTemporalDataType)dto);
                case "TooFewEntityTypeRoleInstancesError":
                    var tooFewEntityTypeRoleInstancesError = poco as Kalliope.Core.TooFewEntityTypeRoleInstancesError;
                    return tooFewEntityTypeRoleInstancesError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.TooFewEntityTypeRoleInstancesError)dto);
                case "TooFewFactTypeRoleInstancesError":
                    var tooFewFactTypeRoleInstancesError = poco as Kalliope.Core.TooFewFactTypeRoleInstancesError;
                    return tooFewFactTypeRoleInstancesError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.TooFewFactTypeRoleInstancesError)dto);
                case "TooFewReadingRolesError":
                    var tooFewReadingRolesError = poco as Kalliope.Core.TooFewReadingRolesError;
                    return tooFewReadingRolesError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.TooFewReadingRolesError)dto);
                case "TooFewRoleSequencesError":
                    var tooFewRoleSequencesError = poco as Kalliope.Core.TooFewRoleSequencesError;
                    return tooFewRoleSequencesError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.TooFewRoleSequencesError)dto);
                case "TooManyReadingRolesError":
                    var tooManyReadingRolesError = poco as Kalliope.Core.TooManyReadingRolesError;
                    return tooManyReadingRolesError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.TooManyReadingRolesError)dto);
                case "TooManyRoleSequencesError":
                    var tooManyRoleSequencesError = poco as Kalliope.Core.TooManyRoleSequencesError;
                    return tooManyRoleSequencesError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.TooManyRoleSequencesError)dto);
                case "TrueLogicalDataType":
                    var trueLogicalDataType = poco as Kalliope.Core.TrueLogicalDataType;
                    return trueLogicalDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.TrueLogicalDataType)dto);
                case "TrueOrFalseLogicalDataType":
                    var trueOrFalseLogicalDataType = poco as Kalliope.Core.TrueOrFalseLogicalDataType;
                    return trueOrFalseLogicalDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.TrueOrFalseLogicalDataType)dto);
                case "UnaryRoleCardinalityConstraint":
                    var unaryRoleCardinalityConstraint = poco as Kalliope.Core.UnaryRoleCardinalityConstraint;
                    return unaryRoleCardinalityConstraint.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.UnaryRoleCardinalityConstraint)dto);
                case "UniquenessConstraint":
                    var uniquenessConstraint = poco as Kalliope.Core.UniquenessConstraint;
                    return uniquenessConstraint.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.UniquenessConstraint)dto);
                case "UnsignedIntegerNumericDataType":
                    var unsignedIntegerNumericDataType = poco as Kalliope.Core.UnsignedIntegerNumericDataType;
                    return unsignedIntegerNumericDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.UnsignedIntegerNumericDataType)dto);
                case "UnsignedLargeIntegerNumericDataType":
                    var unsignedLargeIntegerNumericDataType = poco as Kalliope.Core.UnsignedLargeIntegerNumericDataType;
                    return unsignedLargeIntegerNumericDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.UnsignedLargeIntegerNumericDataType)dto);
                case "UnsignedSmallIntegerNumericDataType":
                    var unsignedSmallIntegerNumericDataType = poco as Kalliope.Core.UnsignedSmallIntegerNumericDataType;
                    return unsignedSmallIntegerNumericDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.UnsignedSmallIntegerNumericDataType)dto);
                case "UnsignedTinyIntegerNumericDataType":
                    var unsignedTinyIntegerNumericDataType = poco as Kalliope.Core.UnsignedTinyIntegerNumericDataType;
                    return unsignedTinyIntegerNumericDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.UnsignedTinyIntegerNumericDataType)dto);
                case "UnspecifiedDataType":
                    var unspecifiedDataType = poco as Kalliope.Core.UnspecifiedDataType;
                    return unspecifiedDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.UnspecifiedDataType)dto);
                case "UUIDNumericDataType":
                    var uUIDNumericDataType = poco as Kalliope.Core.UUIDNumericDataType;
                    return uUIDNumericDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.UUIDNumericDataType)dto);
                case "ValueComparisonConstraint":
                    var valueComparisonConstraint = poco as Kalliope.Core.ValueComparisonConstraint;
                    return valueComparisonConstraint.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ValueComparisonConstraint)dto);
                case "ValueComparisonConstraintOperatorNotSpecifiedError":
                    var valueComparisonConstraintOperatorNotSpecifiedError = poco as Kalliope.Core.ValueComparisonConstraintOperatorNotSpecifiedError;
                    return valueComparisonConstraintOperatorNotSpecifiedError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ValueComparisonConstraintOperatorNotSpecifiedError)dto);
                case "ValueComparisonConstraintShape":
                    var valueComparisonConstraintShape = poco as Kalliope.Diagrams.ValueComparisonConstraintShape;
                    return valueComparisonConstraintShape.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ValueComparisonConstraintShape)dto);
                case "ValueComparisonRolesNotComparableError":
                    var valueComparisonRolesNotComparableError = poco as Kalliope.Core.ValueComparisonRolesNotComparableError;
                    return valueComparisonRolesNotComparableError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ValueComparisonRolesNotComparableError)dto);
                case "ValueConstraintShape":
                    var valueConstraintShape = poco as Kalliope.Diagrams.ValueConstraintShape;
                    return valueConstraintShape.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ValueConstraintShape)dto);
                case "ValueConstraintValueTypeDetachedError":
                    var valueConstraintValueTypeDetachedError = poco as Kalliope.Core.ValueConstraintValueTypeDetachedError;
                    return valueConstraintValueTypeDetachedError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ValueConstraintValueTypeDetachedError)dto);
                case "ValueRange":
                    var valueRange = poco as Kalliope.Core.ValueRange;
                    return valueRange.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ValueRange)dto);
                case "ValueRangeOutOfRangeError":
                    var valueRangeOutOfRangeError = poco as Kalliope.Core.ValueRangeOutOfRangeError;
                    return valueRangeOutOfRangeError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ValueRangeOutOfRangeError)dto);
                case "ValueRangeOverlapError":
                    var valueRangeOverlapError = poco as Kalliope.Core.ValueRangeOverlapError;
                    return valueRangeOverlapError.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ValueRangeOverlapError)dto);
                case "ValueType":
                    var valueType = poco as Kalliope.Core.ValueType;
                    return valueType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ValueType)dto);
                case "ValueTypeInstance":
                    var valueTypeInstance = poco as Kalliope.Core.ValueTypeInstance;
                    return valueTypeInstance.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ValueTypeInstance)dto);
                case "ValueTypeValueConstraint":
                    var valueTypeValueConstraint = poco as Kalliope.Core.ValueTypeValueConstraint;
                    return valueTypeValueConstraint.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.ValueTypeValueConstraint)dto);
                case "VariableLengthRawDataDataType":
                    var variableLengthRawDataDataType = poco as Kalliope.Core.VariableLengthRawDataDataType;
                    return variableLengthRawDataDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.VariableLengthRawDataDataType)dto);
                case "VariableLengthTextDataType":
                    var variableLengthTextDataType = poco as Kalliope.Core.VariableLengthTextDataType;
                    return variableLengthTextDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.VariableLengthTextDataType)dto);
                case "YesOrNoLogicalDataType":
                    var yesOrNoLogicalDataType = poco as Kalliope.Core.YesOrNoLogicalDataType;
                    return yesOrNoLogicalDataType.UpdateValueAndRemoveDeletedReferenceProperties((Kalliope.DTO.YesOrNoLogicalDataType)dto);
                default:
                    throw new System.NotSupportedException($"{poco.GetType().Name} not yet supported");
            }
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref=""/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref=""/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref=""/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Core.ModelThing poco, Kalliope.DTO.ModelThing dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            var typeName = poco.GetType().Name;

            switch (typeName)
            {
                case "AbsorbedFactType":
                    var absorbedFactType = poco as Kalliope.Absorption.AbsorbedFactType;
                    absorbedFactType.UpdateReferenceProperties((Kalliope.DTO.AbsorbedFactType)dto, cache);
                    break;
                case "AbsorbedObjectType":
                    var absorbedObjectType = poco as Kalliope.Absorption.AbsorbedObjectType;
                    absorbedObjectType.UpdateReferenceProperties((Kalliope.DTO.AbsorbedObjectType)dto, cache);
                    break;
                case "AbsorbedRole":
                    var absorbedRole = poco as Kalliope.Absorption.AbsorbedRole;
                    absorbedRole.UpdateReferenceProperties((Kalliope.DTO.AbsorbedRole)dto, cache);
                    break;
                case "AutoCounterNumericDataType":
                    var autoCounterNumericDataType = poco as Kalliope.Core.AutoCounterNumericDataType;
                    autoCounterNumericDataType.UpdateReferenceProperties((Kalliope.DTO.AutoCounterNumericDataType)dto, cache);
                    break;
                case "AutoTimestampTemporalDataType":
                    var autoTimestampTemporalDataType = poco as Kalliope.Core.AutoTimestampTemporalDataType;
                    autoTimestampTemporalDataType.UpdateReferenceProperties((Kalliope.DTO.AutoTimestampTemporalDataType)dto, cache);
                    break;
                case "CalculatedPathValue":
                    var calculatedPathValue = poco as Kalliope.Core.CalculatedPathValue;
                    calculatedPathValue.UpdateReferenceProperties((Kalliope.DTO.CalculatedPathValue)dto, cache);
                    break;
                case "CalculatedPathValueInput":
                    var calculatedPathValueInput = poco as Kalliope.Core.CalculatedPathValueInput;
                    calculatedPathValueInput.UpdateReferenceProperties((Kalliope.DTO.CalculatedPathValueInput)dto, cache);
                    break;
                case "CalculatedPathValueMustBeConsumedError":
                    var calculatedPathValueMustBeConsumedError = poco as Kalliope.Core.CalculatedPathValueMustBeConsumedError;
                    calculatedPathValueMustBeConsumedError.UpdateReferenceProperties((Kalliope.DTO.CalculatedPathValueMustBeConsumedError)dto, cache);
                    break;
                case "CalculatedPathValueParameterBindingError":
                    var calculatedPathValueParameterBindingError = poco as Kalliope.Core.CalculatedPathValueParameterBindingError;
                    calculatedPathValueParameterBindingError.UpdateReferenceProperties((Kalliope.DTO.CalculatedPathValueParameterBindingError)dto, cache);
                    break;
                case "CalculatedPathValueRequiresAggregationContextError":
                    var calculatedPathValueRequiresAggregationContextError = poco as Kalliope.Core.CalculatedPathValueRequiresAggregationContextError;
                    calculatedPathValueRequiresAggregationContextError.UpdateReferenceProperties((Kalliope.DTO.CalculatedPathValueRequiresAggregationContextError)dto, cache);
                    break;
                case "CalculatedPathValueRequiresFunctionError":
                    var calculatedPathValueRequiresFunctionError = poco as Kalliope.Core.CalculatedPathValueRequiresFunctionError;
                    calculatedPathValueRequiresFunctionError.UpdateReferenceProperties((Kalliope.DTO.CalculatedPathValueRequiresFunctionError)dto, cache);
                    break;
                case "CardinalityConstraintShape":
                    var cardinalityConstraintShape = poco as Kalliope.Diagrams.CardinalityConstraintShape;
                    cardinalityConstraintShape.UpdateReferenceProperties((Kalliope.DTO.CardinalityConstraintShape)dto, cache);
                    break;
                case "CardinalityRange":
                    var cardinalityRange = poco as Kalliope.Core.CardinalityRange;
                    cardinalityRange.UpdateReferenceProperties((Kalliope.DTO.CardinalityRange)dto, cache);
                    break;
                case "CardinalityRangeOverlapError":
                    var cardinalityRangeOverlapError = poco as Kalliope.Core.CardinalityRangeOverlapError;
                    cardinalityRangeOverlapError.UpdateReferenceProperties((Kalliope.DTO.CardinalityRangeOverlapError)dto, cache);
                    break;
                case "ChildRole":
                    var childRole = poco as Kalliope.Absorption.ChildRole;
                    childRole.UpdateReferenceProperties((Kalliope.DTO.ChildRole)dto, cache);
                    break;
                case "CompatibleRolePlayerTypeError":
                    var compatibleRolePlayerTypeError = poco as Kalliope.Core.CompatibleRolePlayerTypeError;
                    compatibleRolePlayerTypeError.UpdateReferenceProperties((Kalliope.DTO.CompatibleRolePlayerTypeError)dto, cache);
                    break;
                case "CompatibleSupertypesError":
                    var compatibleSupertypesError = poco as Kalliope.Core.CompatibleSupertypesError;
                    compatibleSupertypesError.UpdateReferenceProperties((Kalliope.DTO.CompatibleSupertypesError)dto, cache);
                    break;
                case "CompatibleValueTypeInstanceValueError":
                    var compatibleValueTypeInstanceValueError = poco as Kalliope.Core.CompatibleValueTypeInstanceValueError;
                    compatibleValueTypeInstanceValueError.UpdateReferenceProperties((Kalliope.DTO.CompatibleValueTypeInstanceValueError)dto, cache);
                    break;
                case "ConstraintDuplicateNameError":
                    var constraintDuplicateNameError = poco as Kalliope.Core.ConstraintDuplicateNameError;
                    constraintDuplicateNameError.UpdateReferenceProperties((Kalliope.DTO.ConstraintDuplicateNameError)dto, cache);
                    break;
                case "ConstraintRoleProjection":
                    var constraintRoleProjection = poco as Kalliope.Core.ConstraintRoleProjection;
                    constraintRoleProjection.UpdateReferenceProperties((Kalliope.DTO.ConstraintRoleProjection)dto, cache);
                    break;
                case "ConstraintRoleRequiresCompatibleJoinPathProjectionError":
                    var constraintRoleRequiresCompatibleJoinPathProjectionError = poco as Kalliope.Core.ConstraintRoleRequiresCompatibleJoinPathProjectionError;
                    constraintRoleRequiresCompatibleJoinPathProjectionError.UpdateReferenceProperties((Kalliope.DTO.ConstraintRoleRequiresCompatibleJoinPathProjectionError)dto, cache);
                    break;
                case "ConstraintRoleSequenceJoinPath":
                    var constraintRoleSequenceJoinPath = poco as Kalliope.Core.ConstraintRoleSequenceJoinPath;
                    constraintRoleSequenceJoinPath.UpdateReferenceProperties((Kalliope.DTO.ConstraintRoleSequenceJoinPath)dto, cache);
                    break;
                case "ConstraintRoleSequenceJoinPathProjection":
                    var constraintRoleSequenceJoinPathProjection = poco as Kalliope.Core.ConstraintRoleSequenceJoinPathProjection;
                    constraintRoleSequenceJoinPathProjection.UpdateReferenceProperties((Kalliope.DTO.ConstraintRoleSequenceJoinPathProjection)dto, cache);
                    break;
                case "ConstraintRoleSequenceJoinPathRequiresProjectionError":
                    var constraintRoleSequenceJoinPathRequiresProjectionError = poco as Kalliope.Core.ConstraintRoleSequenceJoinPathRequiresProjectionError;
                    constraintRoleSequenceJoinPathRequiresProjectionError.UpdateReferenceProperties((Kalliope.DTO.ConstraintRoleSequenceJoinPathRequiresProjectionError)dto, cache);
                    break;
                case "CorrelatedPathRoleRequiresCompatibleRolePlayerError":
                    var correlatedPathRoleRequiresCompatibleRolePlayerError = poco as Kalliope.Core.CorrelatedPathRoleRequiresCompatibleRolePlayerError;
                    correlatedPathRoleRequiresCompatibleRolePlayerError.UpdateReferenceProperties((Kalliope.DTO.CorrelatedPathRoleRequiresCompatibleRolePlayerError)dto, cache);
                    break;
                case "CustomProperty":
                    var customProperty = poco as Kalliope.CustomProperties.CustomProperty;
                    customProperty.UpdateReferenceProperties((Kalliope.DTO.CustomProperty)dto, cache);
                    break;
                case "CustomPropertyDefinition":
                    var customPropertyDefinition = poco as Kalliope.CustomProperties.CustomPropertyDefinition;
                    customPropertyDefinition.UpdateReferenceProperties((Kalliope.DTO.CustomPropertyDefinition)dto, cache);
                    break;
                case "CustomPropertyGroup":
                    var customPropertyGroup = poco as Kalliope.CustomProperties.CustomPropertyGroup;
                    customPropertyGroup.UpdateReferenceProperties((Kalliope.DTO.CustomPropertyGroup)dto, cache);
                    break;
                case "CustomReferenceMode":
                    var customReferenceMode = poco as Kalliope.Core.CustomReferenceMode;
                    customReferenceMode.UpdateReferenceProperties((Kalliope.DTO.CustomReferenceMode)dto, cache);
                    break;
                case "DataTypeNotSpecifiedError":
                    var dataTypeNotSpecifiedError = poco as Kalliope.Core.DataTypeNotSpecifiedError;
                    dataTypeNotSpecifiedError.UpdateReferenceProperties((Kalliope.DTO.DataTypeNotSpecifiedError)dto, cache);
                    break;
                case "DataTypeUse":
                    var dataTypeUse = poco as Kalliope.Core.DataTypeUse;
                    dataTypeUse.UpdateReferenceProperties((Kalliope.DTO.DataTypeUse)dto, cache);
                    break;
                case "DateAndTimeTemporalDataType":
                    var dateAndTimeTemporalDataType = poco as Kalliope.Core.DateAndTimeTemporalDataType;
                    dateAndTimeTemporalDataType.UpdateReferenceProperties((Kalliope.DTO.DateAndTimeTemporalDataType)dto, cache);
                    break;
                case "DateTemporalDataType":
                    var dateTemporalDataType = poco as Kalliope.Core.DateTemporalDataType;
                    dateTemporalDataType.UpdateReferenceProperties((Kalliope.DTO.DateTemporalDataType)dto, cache);
                    break;
                case "DecimalNumericDataType":
                    var decimalNumericDataType = poco as Kalliope.Core.DecimalNumericDataType;
                    decimalNumericDataType.UpdateReferenceProperties((Kalliope.DTO.DecimalNumericDataType)dto, cache);
                    break;
                case "DefaultValueMismatchError":
                    var defaultValueMismatchError = poco as Kalliope.Core.DefaultValueMismatchError;
                    defaultValueMismatchError.UpdateReferenceProperties((Kalliope.DTO.DefaultValueMismatchError)dto, cache);
                    break;
                case "DefaultValueOutOfRangeError":
                    var defaultValueOutOfRangeError = poco as Kalliope.Core.DefaultValueOutOfRangeError;
                    defaultValueOutOfRangeError.UpdateReferenceProperties((Kalliope.DTO.DefaultValueOutOfRangeError)dto, cache);
                    break;
                case "DefaultValueValueTypeDetachedError":
                    var defaultValueValueTypeDetachedError = poco as Kalliope.Core.DefaultValueValueTypeDetachedError;
                    defaultValueValueTypeDetachedError.UpdateReferenceProperties((Kalliope.DTO.DefaultValueValueTypeDetachedError)dto, cache);
                    break;
                case "Definition":
                    var definition = poco as Kalliope.Core.Definition;
                    definition.UpdateReferenceProperties((Kalliope.DTO.Definition)dto, cache);
                    break;
                case "DerivationNote":
                    var derivationNote = poco as Kalliope.Core.DerivationNote;
                    derivationNote.UpdateReferenceProperties((Kalliope.DTO.DerivationNote)dto, cache);
                    break;
                case "DerivedRoleProjection":
                    var derivedRoleProjection = poco as Kalliope.Core.DerivedRoleProjection;
                    derivedRoleProjection.UpdateReferenceProperties((Kalliope.DTO.DerivedRoleProjection)dto, cache);
                    break;
                case "DerivedRoleRequiresCompatibleProjectionError":
                    var derivedRoleRequiresCompatibleProjectionError = poco as Kalliope.Core.DerivedRoleRequiresCompatibleProjectionError;
                    derivedRoleRequiresCompatibleProjectionError.UpdateReferenceProperties((Kalliope.DTO.DerivedRoleRequiresCompatibleProjectionError)dto, cache);
                    break;
                case "DiagramDynamicColor":
                    var diagramDynamicColor = poco as Kalliope.Diagrams.DiagramDynamicColor;
                    diagramDynamicColor.UpdateReferenceProperties((Kalliope.DTO.DiagramDynamicColor)dto, cache);
                    break;
                case "DisplaySettingPlaceholder":
                    var displaySettingPlaceholder = poco as Kalliope.Core.DisplaySettingPlaceholder;
                    displaySettingPlaceholder.UpdateReferenceProperties((Kalliope.DTO.DisplaySettingPlaceholder)dto, cache);
                    break;
                case "DisplayState":
                    var displayState = poco as Kalliope.Core.DisplayState;
                    displayState.UpdateReferenceProperties((Kalliope.DTO.DisplayState)dto, cache);
                    break;
                case "DoublePrecisionFloatingPointNumericDataType":
                    var doublePrecisionFloatingPointNumericDataType = poco as Kalliope.Core.DoublePrecisionFloatingPointNumericDataType;
                    doublePrecisionFloatingPointNumericDataType.UpdateReferenceProperties((Kalliope.DTO.DoublePrecisionFloatingPointNumericDataType)dto, cache);
                    break;
                case "DuplicateReadingSignatureError":
                    var duplicateReadingSignatureError = poco as Kalliope.Core.DuplicateReadingSignatureError;
                    duplicateReadingSignatureError.UpdateReferenceProperties((Kalliope.DTO.DuplicateReadingSignatureError)dto, cache);
                    break;
                case "DynamicActionRoleUndeclaredObjectError":
                    var dynamicActionRoleUndeclaredObjectError = poco as Kalliope.Core.DynamicActionRoleUndeclaredObjectError;
                    dynamicActionRoleUndeclaredObjectError.UpdateReferenceProperties((Kalliope.DTO.DynamicActionRoleUndeclaredObjectError)dto, cache);
                    break;
                case "DynamicAddFactTypeUnboundRolesError":
                    var dynamicAddFactTypeUnboundRolesError = poco as Kalliope.Core.DynamicAddFactTypeUnboundRolesError;
                    dynamicAddFactTypeUnboundRolesError.UpdateReferenceProperties((Kalliope.DTO.DynamicAddFactTypeUnboundRolesError)dto, cache);
                    break;
                case "DynamicObjectAddPartialIdentifierError":
                    var dynamicObjectAddPartialIdentifierError = poco as Kalliope.Core.DynamicObjectAddPartialIdentifierError;
                    dynamicObjectAddPartialIdentifierError.UpdateReferenceProperties((Kalliope.DTO.DynamicObjectAddPartialIdentifierError)dto, cache);
                    break;
                case "DynamicObjectificationAddRequiresLinkFactTypesError":
                    var dynamicObjectificationAddRequiresLinkFactTypesError = poco as Kalliope.Core.DynamicObjectificationAddRequiresLinkFactTypesError;
                    dynamicObjectificationAddRequiresLinkFactTypesError.UpdateReferenceProperties((Kalliope.DTO.DynamicObjectificationAddRequiresLinkFactTypesError)dto, cache);
                    break;
                case "DynamicRule":
                    var dynamicRule = poco as Kalliope.Core.DynamicRule;
                    dynamicRule.UpdateReferenceProperties((Kalliope.DTO.DynamicRule)dto, cache);
                    break;
                case "DynamicRuleDisjunctionRequiresPositiveEventError":
                    var dynamicRuleDisjunctionRequiresPositiveEventError = poco as Kalliope.Core.DynamicRuleDisjunctionRequiresPositiveEventError;
                    dynamicRuleDisjunctionRequiresPositiveEventError.UpdateReferenceProperties((Kalliope.DTO.DynamicRuleDisjunctionRequiresPositiveEventError)dto, cache);
                    break;
                case "DynamicRuleNoDisjunctiveOrNegatedActionError":
                    var dynamicRuleNoDisjunctiveOrNegatedActionError = poco as Kalliope.Core.DynamicRuleNoDisjunctiveOrNegatedActionError;
                    dynamicRuleNoDisjunctiveOrNegatedActionError.UpdateReferenceProperties((Kalliope.DTO.DynamicRuleNoDisjunctiveOrNegatedActionError)dto, cache);
                    break;
                case "DynamicRuleRequiresEventAndActionError":
                    var dynamicRuleRequiresEventAndActionError = poco as Kalliope.Core.DynamicRuleRequiresEventAndActionError;
                    dynamicRuleRequiresEventAndActionError.UpdateReferenceProperties((Kalliope.DTO.DynamicRuleRequiresEventAndActionError)dto, cache);
                    break;
                case "ElementGrouping":
                    var elementGrouping = poco as Kalliope.Core.ElementGrouping;
                    elementGrouping.UpdateReferenceProperties((Kalliope.DTO.ElementGrouping)dto, cache);
                    break;
                case "ElementGroupingDuplicateNameError":
                    var elementGroupingDuplicateNameError = poco as Kalliope.Core.ElementGroupingDuplicateNameError;
                    elementGroupingDuplicateNameError.UpdateReferenceProperties((Kalliope.DTO.ElementGroupingDuplicateNameError)dto, cache);
                    break;
                case "ElementGroupingMembershipContradictionError":
                    var elementGroupingMembershipContradictionError = poco as Kalliope.Core.ElementGroupingMembershipContradictionError;
                    elementGroupingMembershipContradictionError.UpdateReferenceProperties((Kalliope.DTO.ElementGroupingMembershipContradictionError)dto, cache);
                    break;
                case "ElementGroupingSet":
                    var elementGroupingSet = poco as Kalliope.Core.ElementGroupingSet;
                    elementGroupingSet.UpdateReferenceProperties((Kalliope.DTO.ElementGroupingSet)dto, cache);
                    break;
                case "ElementOrganizations":
                    var elementOrganizations = poco as Kalliope.Absorption.ElementOrganizations;
                    elementOrganizations.UpdateReferenceProperties((Kalliope.DTO.ElementOrganizations)dto, cache);
                    break;
                case "ElementsNotOnDiagramError":
                    var elementsNotOnDiagramError = poco as Kalliope.ShapeGrouping.ElementsNotOnDiagramError;
                    elementsNotOnDiagramError.UpdateReferenceProperties((Kalliope.DTO.ElementsNotOnDiagramError)dto, cache);
                    break;
                case "EntityType":
                    var entityType = poco as Kalliope.Core.EntityType;
                    entityType.UpdateReferenceProperties((Kalliope.DTO.EntityType)dto, cache);
                    break;
                case "EntityTypeInstance":
                    var entityTypeInstance = poco as Kalliope.Core.EntityTypeInstance;
                    entityTypeInstance.UpdateReferenceProperties((Kalliope.DTO.EntityTypeInstance)dto, cache);
                    break;
                case "EntityTypeRequiresReferenceSchemeError":
                    var entityTypeRequiresReferenceSchemeError = poco as Kalliope.Core.EntityTypeRequiresReferenceSchemeError;
                    entityTypeRequiresReferenceSchemeError.UpdateReferenceProperties((Kalliope.DTO.EntityTypeRequiresReferenceSchemeError)dto, cache);
                    break;
                case "EntityTypeRoleInstance":
                    var entityTypeRoleInstance = poco as Kalliope.Core.EntityTypeRoleInstance;
                    entityTypeRoleInstance.UpdateReferenceProperties((Kalliope.DTO.EntityTypeRoleInstance)dto, cache);
                    break;
                case "EntityTypeSubtypeInstance":
                    var entityTypeSubtypeInstance = poco as Kalliope.Core.EntityTypeSubtypeInstance;
                    entityTypeSubtypeInstance.UpdateReferenceProperties((Kalliope.DTO.EntityTypeSubtypeInstance)dto, cache);
                    break;
                case "EqualityConstraint":
                    var equalityConstraint = poco as Kalliope.Core.EqualityConstraint;
                    equalityConstraint.UpdateReferenceProperties((Kalliope.DTO.EqualityConstraint)dto, cache);
                    break;
                case "EqualityOrSubsetImpliedByMandatoryError":
                    var equalityOrSubsetImpliedByMandatoryError = poco as Kalliope.Core.EqualityOrSubsetImpliedByMandatoryError;
                    equalityOrSubsetImpliedByMandatoryError.UpdateReferenceProperties((Kalliope.DTO.EqualityOrSubsetImpliedByMandatoryError)dto, cache);
                    break;
                case "ExclusionConstraint":
                    var exclusionConstraint = poco as Kalliope.Core.ExclusionConstraint;
                    exclusionConstraint.UpdateReferenceProperties((Kalliope.DTO.ExclusionConstraint)dto, cache);
                    break;
                case "ExclusionContradictsEqualityError":
                    var exclusionContradictsEqualityError = poco as Kalliope.Core.ExclusionContradictsEqualityError;
                    exclusionContradictsEqualityError.UpdateReferenceProperties((Kalliope.DTO.ExclusionContradictsEqualityError)dto, cache);
                    break;
                case "ExclusionContradictsMandatoryError":
                    var exclusionContradictsMandatoryError = poco as Kalliope.Core.ExclusionContradictsMandatoryError;
                    exclusionContradictsMandatoryError.UpdateReferenceProperties((Kalliope.DTO.ExclusionContradictsMandatoryError)dto, cache);
                    break;
                case "ExclusionContradictsSubsetError":
                    var exclusionContradictsSubsetError = poco as Kalliope.Core.ExclusionContradictsSubsetError;
                    exclusionContradictsSubsetError.UpdateReferenceProperties((Kalliope.DTO.ExclusionContradictsSubsetError)dto, cache);
                    break;
                case "ExtensionModelError":
                    var extensionModelError = poco as Kalliope.Core.ExtensionModelError;
                    extensionModelError.UpdateReferenceProperties((Kalliope.DTO.ExtensionModelError)dto, cache);
                    break;
                case "ExternalConstraintRoleSequenceArityMismatchError":
                    var externalConstraintRoleSequenceArityMismatchError = poco as Kalliope.Core.ExternalConstraintRoleSequenceArityMismatchError;
                    externalConstraintRoleSequenceArityMismatchError.UpdateReferenceProperties((Kalliope.DTO.ExternalConstraintRoleSequenceArityMismatchError)dto, cache);
                    break;
                case "ExternalConstraintShape":
                    var externalConstraintShape = poco as Kalliope.Diagrams.ExternalConstraintShape;
                    externalConstraintShape.UpdateReferenceProperties((Kalliope.DTO.ExternalConstraintShape)dto, cache);
                    break;
                case "FactType":
                    var factType = poco as Kalliope.Core.FactType;
                    factType.UpdateReferenceProperties((Kalliope.DTO.FactType)dto, cache);
                    break;
                case "FactTypeDerivationExpression":
                    var factTypeDerivationExpression = poco as Kalliope.Core.FactTypeDerivationExpression;
                    factTypeDerivationExpression.UpdateReferenceProperties((Kalliope.DTO.FactTypeDerivationExpression)dto, cache);
                    break;
                case "FactTypeDerivationPath":
                    var factTypeDerivationPath = poco as Kalliope.Core.FactTypeDerivationPath;
                    factTypeDerivationPath.UpdateReferenceProperties((Kalliope.DTO.FactTypeDerivationPath)dto, cache);
                    break;
                case "FactTypeDerivationRule":
                    var factTypeDerivationRule = poco as Kalliope.Core.FactTypeDerivationRule;
                    factTypeDerivationRule.UpdateReferenceProperties((Kalliope.DTO.FactTypeDerivationRule)dto, cache);
                    break;
                case "FactTypeInstance":
                    var factTypeInstance = poco as Kalliope.Core.FactTypeInstance;
                    factTypeInstance.UpdateReferenceProperties((Kalliope.DTO.FactTypeInstance)dto, cache);
                    break;
                case "FactTypeLinkConnectorShape":
                    var factTypeLinkConnectorShape = poco as Kalliope.Diagrams.FactTypeLinkConnectorShape;
                    factTypeLinkConnectorShape.UpdateReferenceProperties((Kalliope.DTO.FactTypeLinkConnectorShape)dto, cache);
                    break;
                case "FactTypeRequiresInternalUniquenessConstraintError":
                    var factTypeRequiresInternalUniquenessConstraintError = poco as Kalliope.Core.FactTypeRequiresInternalUniquenessConstraintError;
                    factTypeRequiresInternalUniquenessConstraintError.UpdateReferenceProperties((Kalliope.DTO.FactTypeRequiresInternalUniquenessConstraintError)dto, cache);
                    break;
                case "FactTypeRequiresReadingError":
                    var factTypeRequiresReadingError = poco as Kalliope.Core.FactTypeRequiresReadingError;
                    factTypeRequiresReadingError.UpdateReferenceProperties((Kalliope.DTO.FactTypeRequiresReadingError)dto, cache);
                    break;
                case "FactTypeRoleInstance":
                    var factTypeRoleInstance = poco as Kalliope.Core.FactTypeRoleInstance;
                    factTypeRoleInstance.UpdateReferenceProperties((Kalliope.DTO.FactTypeRoleInstance)dto, cache);
                    break;
                case "FactTypeShape":
                    var factTypeShape = poco as Kalliope.Diagrams.FactTypeShape;
                    factTypeShape.UpdateReferenceProperties((Kalliope.DTO.FactTypeShape)dto, cache);
                    break;
                case "FixedLengthRawDataDataType":
                    var fixedLengthRawDataDataType = poco as Kalliope.Core.FixedLengthRawDataDataType;
                    fixedLengthRawDataDataType.UpdateReferenceProperties((Kalliope.DTO.FixedLengthRawDataDataType)dto, cache);
                    break;
                case "FixedLengthTextDataType":
                    var fixedLengthTextDataType = poco as Kalliope.Core.FixedLengthTextDataType;
                    fixedLengthTextDataType.UpdateReferenceProperties((Kalliope.DTO.FixedLengthTextDataType)dto, cache);
                    break;
                case "FloatingPointNumericDataType":
                    var floatingPointNumericDataType = poco as Kalliope.Core.FloatingPointNumericDataType;
                    floatingPointNumericDataType.UpdateReferenceProperties((Kalliope.DTO.FloatingPointNumericDataType)dto, cache);
                    break;
                case "FrequencyConstraint":
                    var frequencyConstraint = poco as Kalliope.Core.FrequencyConstraint;
                    frequencyConstraint.UpdateReferenceProperties((Kalliope.DTO.FrequencyConstraint)dto, cache);
                    break;
                case "FrequencyConstraintContradictsInternalUniquenessConstraintError":
                    var frequencyConstraintContradictsInternalUniquenessConstraintError = poco as Kalliope.Core.FrequencyConstraintContradictsInternalUniquenessConstraintError;
                    frequencyConstraintContradictsInternalUniquenessConstraintError.UpdateReferenceProperties((Kalliope.DTO.FrequencyConstraintContradictsInternalUniquenessConstraintError)dto, cache);
                    break;
                case "FrequencyConstraintExactlyOneError":
                    var frequencyConstraintExactlyOneError = poco as Kalliope.Core.FrequencyConstraintExactlyOneError;
                    frequencyConstraintExactlyOneError.UpdateReferenceProperties((Kalliope.DTO.FrequencyConstraintExactlyOneError)dto, cache);
                    break;
                case "FrequencyConstraintMinMaxError":
                    var frequencyConstraintMinMaxError = poco as Kalliope.Core.FrequencyConstraintMinMaxError;
                    frequencyConstraintMinMaxError.UpdateReferenceProperties((Kalliope.DTO.FrequencyConstraintMinMaxError)dto, cache);
                    break;
                case "FrequencyConstraintNonRestrictiveRangeError":
                    var frequencyConstraintNonRestrictiveRangeError = poco as Kalliope.Core.FrequencyConstraintNonRestrictiveRangeError;
                    frequencyConstraintNonRestrictiveRangeError.UpdateReferenceProperties((Kalliope.DTO.FrequencyConstraintNonRestrictiveRangeError)dto, cache);
                    break;
                case "FrequencyConstraintShape":
                    var frequencyConstraintShape = poco as Kalliope.Diagrams.FrequencyConstraintShape;
                    frequencyConstraintShape.UpdateReferenceProperties((Kalliope.DTO.FrequencyConstraintShape)dto, cache);
                    break;
                case "FrequencyConstraintViolatedByUniquenessConstraintError":
                    var frequencyConstraintViolatedByUniquenessConstraintError = poco as Kalliope.Core.FrequencyConstraintViolatedByUniquenessConstraintError;
                    frequencyConstraintViolatedByUniquenessConstraintError.UpdateReferenceProperties((Kalliope.DTO.FrequencyConstraintViolatedByUniquenessConstraintError)dto, cache);
                    break;
                case "Function":
                    var function = poco as Kalliope.Core.Function;
                    function.UpdateReferenceProperties((Kalliope.DTO.Function)dto, cache);
                    break;
                case "FunctionDuplicateNameError":
                    var functionDuplicateNameError = poco as Kalliope.Core.FunctionDuplicateNameError;
                    functionDuplicateNameError.UpdateReferenceProperties((Kalliope.DTO.FunctionDuplicateNameError)dto, cache);
                    break;
                case "FunctionParameter":
                    var functionParameter = poco as Kalliope.Core.FunctionParameter;
                    functionParameter.UpdateReferenceProperties((Kalliope.DTO.FunctionParameter)dto, cache);
                    break;
                case "GeneralRuleDuplicateNameError":
                    var generalRuleDuplicateNameError = poco as Kalliope.Core.GeneralRuleDuplicateNameError;
                    generalRuleDuplicateNameError.UpdateReferenceProperties((Kalliope.DTO.GeneralRuleDuplicateNameError)dto, cache);
                    break;
                case "GenerationState":
                    var generationState = poco as Kalliope.Core.GenerationState;
                    generationState.UpdateReferenceProperties((Kalliope.DTO.GenerationState)dto, cache);
                    break;
                case "Hierarchy":
                    var hierarchy = poco as Kalliope.Absorption.Hierarchy;
                    hierarchy.UpdateReferenceProperties((Kalliope.DTO.Hierarchy)dto, cache);
                    break;
                case "HierarchyChild":
                    var hierarchyChild = poco as Kalliope.Absorption.HierarchyChild;
                    hierarchyChild.UpdateReferenceProperties((Kalliope.DTO.HierarchyChild)dto, cache);
                    break;
                case "HierarchyColorScheme":
                    var hierarchyColorScheme = poco as Kalliope.Absorption.HierarchyColorScheme;
                    hierarchyColorScheme.UpdateReferenceProperties((Kalliope.DTO.HierarchyColorScheme)dto, cache);
                    break;
                case "ImplicationError":
                    var implicationError = poco as Kalliope.Core.ImplicationError;
                    implicationError.UpdateReferenceProperties((Kalliope.DTO.ImplicationError)dto, cache);
                    break;
                case "ImpliedFactType":
                    var impliedFactType = poco as Kalliope.Core.ImpliedFactType;
                    impliedFactType.UpdateReferenceProperties((Kalliope.DTO.ImpliedFactType)dto, cache);
                    break;
                case "ImpliedInternalUniquenessConstraintError":
                    var impliedInternalUniquenessConstraintError = poco as Kalliope.Core.ImpliedInternalUniquenessConstraintError;
                    impliedInternalUniquenessConstraintError.UpdateReferenceProperties((Kalliope.DTO.ImpliedInternalUniquenessConstraintError)dto, cache);
                    break;
                case "InformalDerivationRule":
                    var informalDerivationRule = poco as Kalliope.Core.InformalDerivationRule;
                    informalDerivationRule.UpdateReferenceProperties((Kalliope.DTO.InformalDerivationRule)dto, cache);
                    break;
                case "IntrinsicReferenceMode":
                    var intrinsicReferenceMode = poco as Kalliope.Core.IntrinsicReferenceMode;
                    intrinsicReferenceMode.UpdateReferenceProperties((Kalliope.DTO.IntrinsicReferenceMode)dto, cache);
                    break;
                case "JoinedPathRoleRequiresCompatibleRolePlayerError":
                    var joinedPathRoleRequiresCompatibleRolePlayerError = poco as Kalliope.Core.JoinedPathRoleRequiresCompatibleRolePlayerError;
                    joinedPathRoleRequiresCompatibleRolePlayerError.UpdateReferenceProperties((Kalliope.DTO.JoinedPathRoleRequiresCompatibleRolePlayerError)dto, cache);
                    break;
                case "JoinPathRequiredError":
                    var joinPathRequiredError = poco as Kalliope.Core.JoinPathRequiredError;
                    joinPathRequiredError.UpdateReferenceProperties((Kalliope.DTO.JoinPathRequiredError)dto, cache);
                    break;
                case "LargeLengthRawDataDataType":
                    var largeLengthRawDataDataType = poco as Kalliope.Core.LargeLengthRawDataDataType;
                    largeLengthRawDataDataType.UpdateReferenceProperties((Kalliope.DTO.LargeLengthRawDataDataType)dto, cache);
                    break;
                case "LargeLengthTextDataType":
                    var largeLengthTextDataType = poco as Kalliope.Core.LargeLengthTextDataType;
                    largeLengthTextDataType.UpdateReferenceProperties((Kalliope.DTO.LargeLengthTextDataType)dto, cache);
                    break;
                case "LeadRolePath":
                    var leadRolePath = poco as Kalliope.Core.LeadRolePath;
                    leadRolePath.UpdateReferenceProperties((Kalliope.DTO.LeadRolePath)dto, cache);
                    break;
                case "LinkConnectorShape":
                    var linkConnectorShape = poco as Kalliope.Diagrams.LinkConnectorShape;
                    linkConnectorShape.UpdateReferenceProperties((Kalliope.DTO.LinkConnectorShape)dto, cache);
                    break;
                case "MandatoryConstraint":
                    var mandatoryConstraint = poco as Kalliope.Core.MandatoryConstraint;
                    mandatoryConstraint.UpdateReferenceProperties((Kalliope.DTO.MandatoryConstraint)dto, cache);
                    break;
                case "MaxValueMismatchError":
                    var maxValueMismatchError = poco as Kalliope.Core.MaxValueMismatchError;
                    maxValueMismatchError.UpdateReferenceProperties((Kalliope.DTO.MaxValueMismatchError)dto, cache);
                    break;
                case "MinValueMismatchError":
                    var minValueMismatchError = poco as Kalliope.Core.MinValueMismatchError;
                    minValueMismatchError.UpdateReferenceProperties((Kalliope.DTO.MinValueMismatchError)dto, cache);
                    break;
                case "MismatchedJoinDynamicStateError":
                    var mismatchedJoinDynamicStateError = poco as Kalliope.Core.MismatchedJoinDynamicStateError;
                    mismatchedJoinDynamicStateError.UpdateReferenceProperties((Kalliope.DTO.MismatchedJoinDynamicStateError)dto, cache);
                    break;
                case "MismatchedRolePlayerDynamicStateError":
                    var mismatchedRolePlayerDynamicStateError = poco as Kalliope.Core.MismatchedRolePlayerDynamicStateError;
                    mismatchedRolePlayerDynamicStateError.UpdateReferenceProperties((Kalliope.DTO.MismatchedRolePlayerDynamicStateError)dto, cache);
                    break;
                case "ModelBrowserColorGroupType":
                    var modelBrowserColorGroupType = poco as Kalliope.ShapeGrouping.ModelBrowserColorGroupType;
                    modelBrowserColorGroupType.UpdateReferenceProperties((Kalliope.DTO.ModelBrowserColorGroupType)dto, cache);
                    break;
                case "ModelNote":
                    var modelNote = poco as Kalliope.Core.ModelNote;
                    modelNote.UpdateReferenceProperties((Kalliope.DTO.ModelNote)dto, cache);
                    break;
                case "ModelNoteShape":
                    var modelNoteShape = poco as Kalliope.Diagrams.ModelNoteShape;
                    modelNoteShape.UpdateReferenceProperties((Kalliope.DTO.ModelNoteShape)dto, cache);
                    break;
                case "MoneyNumericDataType":
                    var moneyNumericDataType = poco as Kalliope.Core.MoneyNumericDataType;
                    moneyNumericDataType.UpdateReferenceProperties((Kalliope.DTO.MoneyNumericDataType)dto, cache);
                    break;
                case "NameAlias":
                    var nameAlias = poco as Kalliope.Core.NameAlias;
                    nameAlias.UpdateReferenceProperties((Kalliope.DTO.NameAlias)dto, cache);
                    break;
                case "NameConsumer":
                    var nameConsumer = poco as Kalliope.Core.NameConsumer;
                    nameConsumer.UpdateReferenceProperties((Kalliope.DTO.NameConsumer)dto, cache);
                    break;
                case "NameGenerator":
                    var nameGenerator = poco as Kalliope.Core.NameGenerator;
                    nameGenerator.UpdateReferenceProperties((Kalliope.DTO.NameGenerator)dto, cache);
                    break;
                case "NMinusOneError":
                    var nMinusOneError = poco as Kalliope.Core.NMinusOneError;
                    nMinusOneError.UpdateReferenceProperties((Kalliope.DTO.NMinusOneError)dto, cache);
                    break;
                case "Note":
                    var note = poco as Kalliope.Core.Note;
                    note.UpdateReferenceProperties((Kalliope.DTO.Note)dto, cache);
                    break;
                case "NotWellModeledSubsetAndMandatoryError":
                    var notWellModeledSubsetAndMandatoryError = poco as Kalliope.Core.NotWellModeledSubsetAndMandatoryError;
                    notWellModeledSubsetAndMandatoryError.UpdateReferenceProperties((Kalliope.DTO.NotWellModeledSubsetAndMandatoryError)dto, cache);
                    break;
                case "ObjectIdOtherDataType":
                    var objectIdOtherDataType = poco as Kalliope.Core.ObjectIdOtherDataType;
                    objectIdOtherDataType.UpdateReferenceProperties((Kalliope.DTO.ObjectIdOtherDataType)dto, cache);
                    break;
                case "Objectification":
                    var objectification = poco as Kalliope.Core.Objectification;
                    objectification.UpdateReferenceProperties((Kalliope.DTO.Objectification)dto, cache);
                    break;
                case "ObjectifiedInstanceRequiredError":
                    var objectifiedInstanceRequiredError = poco as Kalliope.Core.ObjectifiedInstanceRequiredError;
                    objectifiedInstanceRequiredError.UpdateReferenceProperties((Kalliope.DTO.ObjectifiedInstanceRequiredError)dto, cache);
                    break;
                case "ObjectifiedType":
                    var objectifiedType = poco as Kalliope.Core.ObjectifiedType;
                    objectifiedType.UpdateReferenceProperties((Kalliope.DTO.ObjectifiedType)dto, cache);
                    break;
                case "ObjectifiedUnaryRole":
                    var objectifiedUnaryRole = poco as Kalliope.Core.ObjectifiedUnaryRole;
                    objectifiedUnaryRole.UpdateReferenceProperties((Kalliope.DTO.ObjectifiedUnaryRole)dto, cache);
                    break;
                case "ObjectifyingInstanceRequiredError":
                    var objectifyingInstanceRequiredError = poco as Kalliope.Core.ObjectifyingInstanceRequiredError;
                    objectifyingInstanceRequiredError.UpdateReferenceProperties((Kalliope.DTO.ObjectifyingInstanceRequiredError)dto, cache);
                    break;
                case "ObjectTypeCardinalityConstraint":
                    var objectTypeCardinalityConstraint = poco as Kalliope.Core.ObjectTypeCardinalityConstraint;
                    objectTypeCardinalityConstraint.UpdateReferenceProperties((Kalliope.DTO.ObjectTypeCardinalityConstraint)dto, cache);
                    break;
                case "ObjectTypeCardinalityRestriction":
                    var objectTypeCardinalityRestriction = poco as Kalliope.Core.ObjectTypeCardinalityRestriction;
                    objectTypeCardinalityRestriction.UpdateReferenceProperties((Kalliope.DTO.ObjectTypeCardinalityRestriction)dto, cache);
                    break;
                case "ObjectTypeDuplicateNameError":
                    var objectTypeDuplicateNameError = poco as Kalliope.Core.ObjectTypeDuplicateNameError;
                    objectTypeDuplicateNameError.UpdateReferenceProperties((Kalliope.DTO.ObjectTypeDuplicateNameError)dto, cache);
                    break;
                case "ObjectTypeRequiresPrimarySupertypeError":
                    var objectTypeRequiresPrimarySupertypeError = poco as Kalliope.Core.ObjectTypeRequiresPrimarySupertypeError;
                    objectTypeRequiresPrimarySupertypeError.UpdateReferenceProperties((Kalliope.DTO.ObjectTypeRequiresPrimarySupertypeError)dto, cache);
                    break;
                case "ObjectTypeShape":
                    var objectTypeShape = poco as Kalliope.Diagrams.ObjectTypeShape;
                    objectTypeShape.UpdateReferenceProperties((Kalliope.DTO.ObjectTypeShape)dto, cache);
                    break;
                case "ObjectUnifierMismatchedDynamicStateError":
                    var objectUnifierMismatchedDynamicStateError = poco as Kalliope.Core.ObjectUnifierMismatchedDynamicStateError;
                    objectUnifierMismatchedDynamicStateError.UpdateReferenceProperties((Kalliope.DTO.ObjectUnifierMismatchedDynamicStateError)dto, cache);
                    break;
                case "OleObjectRawDataDataType":
                    var oleObjectRawDataDataType = poco as Kalliope.Core.OleObjectRawDataDataType;
                    oleObjectRawDataDataType.UpdateReferenceProperties((Kalliope.DTO.OleObjectRawDataDataType)dto, cache);
                    break;
                case "OrmDiagram":
                    var ormDiagram = poco as Kalliope.Diagrams.OrmDiagram;
                    ormDiagram.UpdateReferenceProperties((Kalliope.DTO.OrmDiagram)dto, cache);
                    break;
                case "OrmDiagramDisplayOptions":
                    var ormDiagramDisplayOptions = poco as Kalliope.Diagrams.OrmDiagramDisplayOptions;
                    ormDiagramDisplayOptions.UpdateReferenceProperties((Kalliope.DTO.OrmDiagramDisplayOptions)dto, cache);
                    break;
                case "OrmModel":
                    var ormModel = poco as Kalliope.Core.OrmModel;
                    ormModel.UpdateReferenceProperties((Kalliope.DTO.OrmModel)dto, cache);
                    break;
                case "OrmRoot":
                    var ormRoot = poco as Kalliope.OrmRoot;
                    ormRoot.UpdateReferenceProperties((Kalliope.DTO.OrmRoot)dto, cache);
                    break;
                case "PartialConstraintRoleSequenceJoinPathProjectionError":
                    var partialConstraintRoleSequenceJoinPathProjectionError = poco as Kalliope.Core.PartialConstraintRoleSequenceJoinPathProjectionError;
                    partialConstraintRoleSequenceJoinPathProjectionError.UpdateReferenceProperties((Kalliope.DTO.PartialConstraintRoleSequenceJoinPathProjectionError)dto, cache);
                    break;
                case "PartialRoleSetDerivationProjectionError":
                    var partialRoleSetDerivationProjectionError = poco as Kalliope.Core.PartialRoleSetDerivationProjectionError;
                    partialRoleSetDerivationProjectionError.UpdateReferenceProperties((Kalliope.DTO.PartialRoleSetDerivationProjectionError)dto, cache);
                    break;
                case "PartialSubqueryParameterInputsError":
                    var partialSubqueryParameterInputsError = poco as Kalliope.Core.PartialSubqueryParameterInputsError;
                    partialSubqueryParameterInputsError.UpdateReferenceProperties((Kalliope.DTO.PartialSubqueryParameterInputsError)dto, cache);
                    break;
                case "PathConditionRoleValueConstraint":
                    var pathConditionRoleValueConstraint = poco as Kalliope.Core.PathConditionRoleValueConstraint;
                    pathConditionRoleValueConstraint.UpdateReferenceProperties((Kalliope.DTO.PathConditionRoleValueConstraint)dto, cache);
                    break;
                case "PathConditionRootValueConstraint":
                    var pathConditionRootValueConstraint = poco as Kalliope.Core.PathConditionRootValueConstraint;
                    pathConditionRootValueConstraint.UpdateReferenceProperties((Kalliope.DTO.PathConditionRootValueConstraint)dto, cache);
                    break;
                case "PathConstant":
                    var pathConstant = poco as Kalliope.Core.PathConstant;
                    pathConstant.UpdateReferenceProperties((Kalliope.DTO.PathConstant)dto, cache);
                    break;
                case "PathedRole":
                    var pathedRole = poco as Kalliope.Core.PathedRole;
                    pathedRole.UpdateReferenceProperties((Kalliope.DTO.PathedRole)dto, cache);
                    break;
                case "PathObjectUnifier":
                    var pathObjectUnifier = poco as Kalliope.Core.PathObjectUnifier;
                    pathObjectUnifier.UpdateReferenceProperties((Kalliope.DTO.PathObjectUnifier)dto, cache);
                    break;
                case "PathObjectUnifierRequiresCompatibleObjectTypesError":
                    var pathObjectUnifierRequiresCompatibleObjectTypesError = poco as Kalliope.Core.PathObjectUnifierRequiresCompatibleObjectTypesError;
                    pathObjectUnifierRequiresCompatibleObjectTypesError.UpdateReferenceProperties((Kalliope.DTO.PathObjectUnifierRequiresCompatibleObjectTypesError)dto, cache);
                    break;
                case "PathOuterJoinRequiresOptionalRoleError":
                    var pathOuterJoinRequiresOptionalRoleError = poco as Kalliope.Core.PathOuterJoinRequiresOptionalRoleError;
                    pathOuterJoinRequiresOptionalRoleError.UpdateReferenceProperties((Kalliope.DTO.PathOuterJoinRequiresOptionalRoleError)dto, cache);
                    break;
                case "PathRequiresRootObjectTypeError":
                    var pathRequiresRootObjectTypeError = poco as Kalliope.Core.PathRequiresRootObjectTypeError;
                    pathRequiresRootObjectTypeError.UpdateReferenceProperties((Kalliope.DTO.PathRequiresRootObjectTypeError)dto, cache);
                    break;
                case "PathSameFactTypeRoleFollowsJoinError":
                    var pathSameFactTypeRoleFollowsJoinError = poco as Kalliope.Core.PathSameFactTypeRoleFollowsJoinError;
                    pathSameFactTypeRoleFollowsJoinError.UpdateReferenceProperties((Kalliope.DTO.PathSameFactTypeRoleFollowsJoinError)dto, cache);
                    break;
                case "PathStartRoleFollowsRootObjectTypeError":
                    var pathStartRoleFollowsRootObjectTypeError = poco as Kalliope.Core.PathStartRoleFollowsRootObjectTypeError;
                    pathStartRoleFollowsRootObjectTypeError.UpdateReferenceProperties((Kalliope.DTO.PathStartRoleFollowsRootObjectTypeError)dto, cache);
                    break;
                case "PictureRawDataDataType":
                    var pictureRawDataDataType = poco as Kalliope.Core.PictureRawDataDataType;
                    pictureRawDataDataType.UpdateReferenceProperties((Kalliope.DTO.PictureRawDataDataType)dto, cache);
                    break;
                case "PopulationMandatoryError":
                    var populationMandatoryError = poco as Kalliope.Core.PopulationMandatoryError;
                    populationMandatoryError.UpdateReferenceProperties((Kalliope.DTO.PopulationMandatoryError)dto, cache);
                    break;
                case "PopulationUniquenessError":
                    var populationUniquenessError = poco as Kalliope.Core.PopulationUniquenessError;
                    populationUniquenessError.UpdateReferenceProperties((Kalliope.DTO.PopulationUniquenessError)dto, cache);
                    break;
                case "PreferredIdentifierRequiresMandatoryError":
                    var preferredIdentifierRequiresMandatoryError = poco as Kalliope.Core.PreferredIdentifierRequiresMandatoryError;
                    preferredIdentifierRequiresMandatoryError.UpdateReferenceProperties((Kalliope.DTO.PreferredIdentifierRequiresMandatoryError)dto, cache);
                    break;
                case "QueryDerivationPath":
                    var queryDerivationPath = poco as Kalliope.Core.QueryDerivationPath;
                    queryDerivationPath.UpdateReferenceProperties((Kalliope.DTO.QueryDerivationPath)dto, cache);
                    break;
                case "QueryDerivationRule":
                    var queryDerivationRule = poco as Kalliope.Core.QueryDerivationRule;
                    queryDerivationRule.UpdateReferenceProperties((Kalliope.DTO.QueryDerivationRule)dto, cache);
                    break;
                case "QueryParameter":
                    var queryParameter = poco as Kalliope.Core.QueryParameter;
                    queryParameter.UpdateReferenceProperties((Kalliope.DTO.QueryParameter)dto, cache);
                    break;
                case "QueryParameterBinding":
                    var queryParameterBinding = poco as Kalliope.Core.QueryParameterBinding;
                    queryParameterBinding.UpdateReferenceProperties((Kalliope.DTO.QueryParameterBinding)dto, cache);
                    break;
                case "Reading":
                    var reading = poco as Kalliope.Core.Reading;
                    reading.UpdateReferenceProperties((Kalliope.DTO.Reading)dto, cache);
                    break;
                case "ReadingOrder":
                    var readingOrder = poco as Kalliope.Core.ReadingOrder;
                    readingOrder.UpdateReferenceProperties((Kalliope.DTO.ReadingOrder)dto, cache);
                    break;
                case "ReadingRequiresUserModificationError":
                    var readingRequiresUserModificationError = poco as Kalliope.Core.ReadingRequiresUserModificationError;
                    readingRequiresUserModificationError.UpdateReferenceProperties((Kalliope.DTO.ReadingRequiresUserModificationError)dto, cache);
                    break;
                case "ReadingShape":
                    var readingShape = poco as Kalliope.Diagrams.ReadingShape;
                    readingShape.UpdateReferenceProperties((Kalliope.DTO.ReadingShape)dto, cache);
                    break;
                case "RecognizedPhrase":
                    var recognizedPhrase = poco as Kalliope.Core.RecognizedPhrase;
                    recognizedPhrase.UpdateReferenceProperties((Kalliope.DTO.RecognizedPhrase)dto, cache);
                    break;
                case "RecognizedPhraseDuplicateNameError":
                    var recognizedPhraseDuplicateNameError = poco as Kalliope.Core.RecognizedPhraseDuplicateNameError;
                    recognizedPhraseDuplicateNameError.UpdateReferenceProperties((Kalliope.DTO.RecognizedPhraseDuplicateNameError)dto, cache);
                    break;
                case "ReferenceModeKind":
                    var referenceModeKind = poco as Kalliope.Core.ReferenceModeKind;
                    referenceModeKind.UpdateReferenceProperties((Kalliope.DTO.ReferenceModeKind)dto, cache);
                    break;
                case "RelationalElementsNotOnDiagramError":
                    var relationalElementsNotOnDiagramError = poco as Kalliope.MultiPageRelationalView.RelationalElementsNotOnDiagramError;
                    relationalElementsNotOnDiagramError.UpdateReferenceProperties((Kalliope.DTO.RelationalElementsNotOnDiagramError)dto, cache);
                    break;
                case "RelationalShapeMissingGroupType":
                    var relationalShapeMissingGroupType = poco as Kalliope.MultiPageRelationalView.RelationalShapeMissingGroupType;
                    relationalShapeMissingGroupType.UpdateReferenceProperties((Kalliope.DTO.RelationalShapeMissingGroupType)dto, cache);
                    break;
                case "RingConstraint":
                    var ringConstraint = poco as Kalliope.Core.RingConstraint;
                    ringConstraint.UpdateReferenceProperties((Kalliope.DTO.RingConstraint)dto, cache);
                    break;
                case "RingConstraintShape":
                    var ringConstraintShape = poco as Kalliope.Diagrams.RingConstraintShape;
                    ringConstraintShape.UpdateReferenceProperties((Kalliope.DTO.RingConstraintShape)dto, cache);
                    break;
                case "RingConstraintTypeNotSpecifiedError":
                    var ringConstraintTypeNotSpecifiedError = poco as Kalliope.Core.RingConstraintTypeNotSpecifiedError;
                    ringConstraintTypeNotSpecifiedError.UpdateReferenceProperties((Kalliope.DTO.RingConstraintTypeNotSpecifiedError)dto, cache);
                    break;
                case "Role":
                    var role = poco as Kalliope.Core.Role;
                    role.UpdateReferenceProperties((Kalliope.DTO.Role)dto, cache);
                    break;
                case "RoleNameShape":
                    var roleNameShape = poco as Kalliope.Diagrams.RoleNameShape;
                    roleNameShape.UpdateReferenceProperties((Kalliope.DTO.RoleNameShape)dto, cache);
                    break;
                case "RolePathObjectTypeRoot":
                    var rolePathObjectTypeRoot = poco as Kalliope.Core.RolePathObjectTypeRoot;
                    rolePathObjectTypeRoot.UpdateReferenceProperties((Kalliope.DTO.RolePathObjectTypeRoot)dto, cache);
                    break;
                case "RolePlayerRequiredError":
                    var rolePlayerRequiredError = poco as Kalliope.Core.RolePlayerRequiredError;
                    rolePlayerRequiredError.UpdateReferenceProperties((Kalliope.DTO.RolePlayerRequiredError)dto, cache);
                    break;
                case "RoleProjectedDerivationRequiresProjectionError":
                    var roleProjectedDerivationRequiresProjectionError = poco as Kalliope.Core.RoleProjectedDerivationRequiresProjectionError;
                    roleProjectedDerivationRequiresProjectionError.UpdateReferenceProperties((Kalliope.DTO.RoleProjectedDerivationRequiresProjectionError)dto, cache);
                    break;
                case "RoleProxy":
                    var roleProxy = poco as Kalliope.Core.RoleProxy;
                    roleProxy.UpdateReferenceProperties((Kalliope.DTO.RoleProxy)dto, cache);
                    break;
                case "RoleSetDerivationProjection":
                    var roleSetDerivationProjection = poco as Kalliope.Core.RoleSetDerivationProjection;
                    roleSetDerivationProjection.UpdateReferenceProperties((Kalliope.DTO.RoleSetDerivationProjection)dto, cache);
                    break;
                case "RoleSubPath":
                    var roleSubPath = poco as Kalliope.Core.RoleSubPath;
                    roleSubPath.UpdateReferenceProperties((Kalliope.DTO.RoleSubPath)dto, cache);
                    break;
                case "RoleText":
                    var roleText = poco as Kalliope.Core.RoleText;
                    roleText.UpdateReferenceProperties((Kalliope.DTO.RoleText)dto, cache);
                    break;
                case "RoleValueConstraint":
                    var roleValueConstraint = poco as Kalliope.Core.RoleValueConstraint;
                    roleValueConstraint.UpdateReferenceProperties((Kalliope.DTO.RoleValueConstraint)dto, cache);
                    break;
                case "RowIdOtherDataType":
                    var rowIdOtherDataType = poco as Kalliope.Core.RowIdOtherDataType;
                    rowIdOtherDataType.UpdateReferenceProperties((Kalliope.DTO.RowIdOtherDataType)dto, cache);
                    break;
                case "SetComparisonConstraintRoleSequence":
                    var setComparisonConstraintRoleSequence = poco as Kalliope.Core.SetComparisonConstraintRoleSequence;
                    setComparisonConstraintRoleSequence.UpdateReferenceProperties((Kalliope.DTO.SetComparisonConstraintRoleSequence)dto, cache);
                    break;
                case "ShapeColorGroupType":
                    var shapeColorGroupType = poco as Kalliope.ShapeGrouping.ShapeColorGroupType;
                    shapeColorGroupType.UpdateReferenceProperties((Kalliope.DTO.ShapeColorGroupType)dto, cache);
                    break;
                case "ShapeMissingGroupType":
                    var shapeMissingGroupType = poco as Kalliope.ShapeGrouping.ShapeMissingGroupType;
                    shapeMissingGroupType.UpdateReferenceProperties((Kalliope.DTO.ShapeMissingGroupType)dto, cache);
                    break;
                case "SignedIntegerNumericDataType":
                    var signedIntegerNumericDataType = poco as Kalliope.Core.SignedIntegerNumericDataType;
                    signedIntegerNumericDataType.UpdateReferenceProperties((Kalliope.DTO.SignedIntegerNumericDataType)dto, cache);
                    break;
                case "SignedLargeIntegerNumericDataType":
                    var signedLargeIntegerNumericDataType = poco as Kalliope.Core.SignedLargeIntegerNumericDataType;
                    signedLargeIntegerNumericDataType.UpdateReferenceProperties((Kalliope.DTO.SignedLargeIntegerNumericDataType)dto, cache);
                    break;
                case "SignedSmallIntegerNumericDataType":
                    var signedSmallIntegerNumericDataType = poco as Kalliope.Core.SignedSmallIntegerNumericDataType;
                    signedSmallIntegerNumericDataType.UpdateReferenceProperties((Kalliope.DTO.SignedSmallIntegerNumericDataType)dto, cache);
                    break;
                case "SinglePrecisionFloatingPointNumericDataType":
                    var singlePrecisionFloatingPointNumericDataType = poco as Kalliope.Core.SinglePrecisionFloatingPointNumericDataType;
                    singlePrecisionFloatingPointNumericDataType.UpdateReferenceProperties((Kalliope.DTO.SinglePrecisionFloatingPointNumericDataType)dto, cache);
                    break;
                case "Subquery":
                    var subquery = poco as Kalliope.Core.Subquery;
                    subquery.UpdateReferenceProperties((Kalliope.DTO.Subquery)dto, cache);
                    break;
                case "SubqueryParameterInput":
                    var subqueryParameterInput = poco as Kalliope.Core.SubqueryParameterInput;
                    subqueryParameterInput.UpdateReferenceProperties((Kalliope.DTO.SubqueryParameterInput)dto, cache);
                    break;
                case "SubqueryParameterInputCompatibilityError":
                    var subqueryParameterInputCompatibilityError = poco as Kalliope.Core.SubqueryParameterInputCompatibilityError;
                    subqueryParameterInputCompatibilityError.UpdateReferenceProperties((Kalliope.DTO.SubqueryParameterInputCompatibilityError)dto, cache);
                    break;
                case "SubqueryParameterInputs":
                    var subqueryParameterInputs = poco as Kalliope.Core.SubqueryParameterInputs;
                    subqueryParameterInputs.UpdateReferenceProperties((Kalliope.DTO.SubqueryParameterInputs)dto, cache);
                    break;
                case "SubsetConstraint":
                    var subsetConstraint = poco as Kalliope.Core.SubsetConstraint;
                    subsetConstraint.UpdateReferenceProperties((Kalliope.DTO.SubsetConstraint)dto, cache);
                    break;
                case "SubtypeDerivationExpression":
                    var subtypeDerivationExpression = poco as Kalliope.Core.SubtypeDerivationExpression;
                    subtypeDerivationExpression.UpdateReferenceProperties((Kalliope.DTO.SubtypeDerivationExpression)dto, cache);
                    break;
                case "SubtypeDerivationPath":
                    var subtypeDerivationPath = poco as Kalliope.Core.SubtypeDerivationPath;
                    subtypeDerivationPath.UpdateReferenceProperties((Kalliope.DTO.SubtypeDerivationPath)dto, cache);
                    break;
                case "SubtypeDerivationRule":
                    var subtypeDerivationRule = poco as Kalliope.Core.SubtypeDerivationRule;
                    subtypeDerivationRule.UpdateReferenceProperties((Kalliope.DTO.SubtypeDerivationRule)dto, cache);
                    break;
                case "SubtypeFact":
                    var subtypeFact = poco as Kalliope.Core.SubtypeFact;
                    subtypeFact.UpdateReferenceProperties((Kalliope.DTO.SubtypeFact)dto, cache);
                    break;
                case "SubtypeLink":
                    var subtypeLink = poco as Kalliope.Diagrams.SubtypeLink;
                    subtypeLink.UpdateReferenceProperties((Kalliope.DTO.SubtypeLink)dto, cache);
                    break;
                case "SubtypeMetaRole":
                    var subtypeMetaRole = poco as Kalliope.Core.SubtypeMetaRole;
                    subtypeMetaRole.UpdateReferenceProperties((Kalliope.DTO.SubtypeMetaRole)dto, cache);
                    break;
                case "SupersetRoleOfSubtypeSubsetConstraintNotSubtypeError":
                    var supersetRoleOfSubtypeSubsetConstraintNotSubtypeError = poco as Kalliope.Core.SupersetRoleOfSubtypeSubsetConstraintNotSubtypeError;
                    supersetRoleOfSubtypeSubsetConstraintNotSubtypeError.UpdateReferenceProperties((Kalliope.DTO.SupersetRoleOfSubtypeSubsetConstraintNotSubtypeError)dto, cache);
                    break;
                case "SupertypeMetaRole":
                    var supertypeMetaRole = poco as Kalliope.Core.SupertypeMetaRole;
                    supertypeMetaRole.UpdateReferenceProperties((Kalliope.DTO.SupertypeMetaRole)dto, cache);
                    break;
                case "TimeTemporalDataType":
                    var timeTemporalDataType = poco as Kalliope.Core.TimeTemporalDataType;
                    timeTemporalDataType.UpdateReferenceProperties((Kalliope.DTO.TimeTemporalDataType)dto, cache);
                    break;
                case "TooFewEntityTypeRoleInstancesError":
                    var tooFewEntityTypeRoleInstancesError = poco as Kalliope.Core.TooFewEntityTypeRoleInstancesError;
                    tooFewEntityTypeRoleInstancesError.UpdateReferenceProperties((Kalliope.DTO.TooFewEntityTypeRoleInstancesError)dto, cache);
                    break;
                case "TooFewFactTypeRoleInstancesError":
                    var tooFewFactTypeRoleInstancesError = poco as Kalliope.Core.TooFewFactTypeRoleInstancesError;
                    tooFewFactTypeRoleInstancesError.UpdateReferenceProperties((Kalliope.DTO.TooFewFactTypeRoleInstancesError)dto, cache);
                    break;
                case "TooFewReadingRolesError":
                    var tooFewReadingRolesError = poco as Kalliope.Core.TooFewReadingRolesError;
                    tooFewReadingRolesError.UpdateReferenceProperties((Kalliope.DTO.TooFewReadingRolesError)dto, cache);
                    break;
                case "TooFewRoleSequencesError":
                    var tooFewRoleSequencesError = poco as Kalliope.Core.TooFewRoleSequencesError;
                    tooFewRoleSequencesError.UpdateReferenceProperties((Kalliope.DTO.TooFewRoleSequencesError)dto, cache);
                    break;
                case "TooManyReadingRolesError":
                    var tooManyReadingRolesError = poco as Kalliope.Core.TooManyReadingRolesError;
                    tooManyReadingRolesError.UpdateReferenceProperties((Kalliope.DTO.TooManyReadingRolesError)dto, cache);
                    break;
                case "TooManyRoleSequencesError":
                    var tooManyRoleSequencesError = poco as Kalliope.Core.TooManyRoleSequencesError;
                    tooManyRoleSequencesError.UpdateReferenceProperties((Kalliope.DTO.TooManyRoleSequencesError)dto, cache);
                    break;
                case "TrueLogicalDataType":
                    var trueLogicalDataType = poco as Kalliope.Core.TrueLogicalDataType;
                    trueLogicalDataType.UpdateReferenceProperties((Kalliope.DTO.TrueLogicalDataType)dto, cache);
                    break;
                case "TrueOrFalseLogicalDataType":
                    var trueOrFalseLogicalDataType = poco as Kalliope.Core.TrueOrFalseLogicalDataType;
                    trueOrFalseLogicalDataType.UpdateReferenceProperties((Kalliope.DTO.TrueOrFalseLogicalDataType)dto, cache);
                    break;
                case "UnaryRoleCardinalityConstraint":
                    var unaryRoleCardinalityConstraint = poco as Kalliope.Core.UnaryRoleCardinalityConstraint;
                    unaryRoleCardinalityConstraint.UpdateReferenceProperties((Kalliope.DTO.UnaryRoleCardinalityConstraint)dto, cache);
                    break;
                case "UniquenessConstraint":
                    var uniquenessConstraint = poco as Kalliope.Core.UniquenessConstraint;
                    uniquenessConstraint.UpdateReferenceProperties((Kalliope.DTO.UniquenessConstraint)dto, cache);
                    break;
                case "UnsignedIntegerNumericDataType":
                    var unsignedIntegerNumericDataType = poco as Kalliope.Core.UnsignedIntegerNumericDataType;
                    unsignedIntegerNumericDataType.UpdateReferenceProperties((Kalliope.DTO.UnsignedIntegerNumericDataType)dto, cache);
                    break;
                case "UnsignedLargeIntegerNumericDataType":
                    var unsignedLargeIntegerNumericDataType = poco as Kalliope.Core.UnsignedLargeIntegerNumericDataType;
                    unsignedLargeIntegerNumericDataType.UpdateReferenceProperties((Kalliope.DTO.UnsignedLargeIntegerNumericDataType)dto, cache);
                    break;
                case "UnsignedSmallIntegerNumericDataType":
                    var unsignedSmallIntegerNumericDataType = poco as Kalliope.Core.UnsignedSmallIntegerNumericDataType;
                    unsignedSmallIntegerNumericDataType.UpdateReferenceProperties((Kalliope.DTO.UnsignedSmallIntegerNumericDataType)dto, cache);
                    break;
                case "UnsignedTinyIntegerNumericDataType":
                    var unsignedTinyIntegerNumericDataType = poco as Kalliope.Core.UnsignedTinyIntegerNumericDataType;
                    unsignedTinyIntegerNumericDataType.UpdateReferenceProperties((Kalliope.DTO.UnsignedTinyIntegerNumericDataType)dto, cache);
                    break;
                case "UnspecifiedDataType":
                    var unspecifiedDataType = poco as Kalliope.Core.UnspecifiedDataType;
                    unspecifiedDataType.UpdateReferenceProperties((Kalliope.DTO.UnspecifiedDataType)dto, cache);
                    break;
                case "UUIDNumericDataType":
                    var uUIDNumericDataType = poco as Kalliope.Core.UUIDNumericDataType;
                    uUIDNumericDataType.UpdateReferenceProperties((Kalliope.DTO.UUIDNumericDataType)dto, cache);
                    break;
                case "ValueComparisonConstraint":
                    var valueComparisonConstraint = poco as Kalliope.Core.ValueComparisonConstraint;
                    valueComparisonConstraint.UpdateReferenceProperties((Kalliope.DTO.ValueComparisonConstraint)dto, cache);
                    break;
                case "ValueComparisonConstraintOperatorNotSpecifiedError":
                    var valueComparisonConstraintOperatorNotSpecifiedError = poco as Kalliope.Core.ValueComparisonConstraintOperatorNotSpecifiedError;
                    valueComparisonConstraintOperatorNotSpecifiedError.UpdateReferenceProperties((Kalliope.DTO.ValueComparisonConstraintOperatorNotSpecifiedError)dto, cache);
                    break;
                case "ValueComparisonConstraintShape":
                    var valueComparisonConstraintShape = poco as Kalliope.Diagrams.ValueComparisonConstraintShape;
                    valueComparisonConstraintShape.UpdateReferenceProperties((Kalliope.DTO.ValueComparisonConstraintShape)dto, cache);
                    break;
                case "ValueComparisonRolesNotComparableError":
                    var valueComparisonRolesNotComparableError = poco as Kalliope.Core.ValueComparisonRolesNotComparableError;
                    valueComparisonRolesNotComparableError.UpdateReferenceProperties((Kalliope.DTO.ValueComparisonRolesNotComparableError)dto, cache);
                    break;
                case "ValueConstraintShape":
                    var valueConstraintShape = poco as Kalliope.Diagrams.ValueConstraintShape;
                    valueConstraintShape.UpdateReferenceProperties((Kalliope.DTO.ValueConstraintShape)dto, cache);
                    break;
                case "ValueConstraintValueTypeDetachedError":
                    var valueConstraintValueTypeDetachedError = poco as Kalliope.Core.ValueConstraintValueTypeDetachedError;
                    valueConstraintValueTypeDetachedError.UpdateReferenceProperties((Kalliope.DTO.ValueConstraintValueTypeDetachedError)dto, cache);
                    break;
                case "ValueRange":
                    var valueRange = poco as Kalliope.Core.ValueRange;
                    valueRange.UpdateReferenceProperties((Kalliope.DTO.ValueRange)dto, cache);
                    break;
                case "ValueRangeOutOfRangeError":
                    var valueRangeOutOfRangeError = poco as Kalliope.Core.ValueRangeOutOfRangeError;
                    valueRangeOutOfRangeError.UpdateReferenceProperties((Kalliope.DTO.ValueRangeOutOfRangeError)dto, cache);
                    break;
                case "ValueRangeOverlapError":
                    var valueRangeOverlapError = poco as Kalliope.Core.ValueRangeOverlapError;
                    valueRangeOverlapError.UpdateReferenceProperties((Kalliope.DTO.ValueRangeOverlapError)dto, cache);
                    break;
                case "ValueType":
                    var valueType = poco as Kalliope.Core.ValueType;
                    valueType.UpdateReferenceProperties((Kalliope.DTO.ValueType)dto, cache);
                    break;
                case "ValueTypeInstance":
                    var valueTypeInstance = poco as Kalliope.Core.ValueTypeInstance;
                    valueTypeInstance.UpdateReferenceProperties((Kalliope.DTO.ValueTypeInstance)dto, cache);
                    break;
                case "ValueTypeValueConstraint":
                    var valueTypeValueConstraint = poco as Kalliope.Core.ValueTypeValueConstraint;
                    valueTypeValueConstraint.UpdateReferenceProperties((Kalliope.DTO.ValueTypeValueConstraint)dto, cache);
                    break;
                case "VariableLengthRawDataDataType":
                    var variableLengthRawDataDataType = poco as Kalliope.Core.VariableLengthRawDataDataType;
                    variableLengthRawDataDataType.UpdateReferenceProperties((Kalliope.DTO.VariableLengthRawDataDataType)dto, cache);
                    break;
                case "VariableLengthTextDataType":
                    var variableLengthTextDataType = poco as Kalliope.Core.VariableLengthTextDataType;
                    variableLengthTextDataType.UpdateReferenceProperties((Kalliope.DTO.VariableLengthTextDataType)dto, cache);
                    break;
                case "YesOrNoLogicalDataType":
                    var yesOrNoLogicalDataType = poco as Kalliope.Core.YesOrNoLogicalDataType;
                    yesOrNoLogicalDataType.UpdateReferenceProperties((Kalliope.DTO.YesOrNoLogicalDataType)dto, cache);
                    break;
                default:
                    throw new System.NotSupportedException($"{poco.GetType().Name} not yet supported");
            }
        }

        /// <summary>
        /// Queries the objects that are contained by the <see cref="Kalliope.Core.ModelThing"/>, which are the values of its
        /// <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="Kalliope.Core.ModelThing"/> that is the container
        /// </param>
        /// <returns>
        /// The contained objects
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> is null
        /// </exception>
        public static IEnumerable<Kalliope.Core.ModelThing> QueryContainedModelThings(this Kalliope.Core.ModelThing poco)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            switch (poco.GetType().Name)
            {
                case "AbsorbedFactType":
                    return ((Kalliope.Absorption.AbsorbedFactType)poco).QueryContainedModelThings();
                case "AbsorbedObjectType":
                    return ((Kalliope.Absorption.AbsorbedObjectType)poco).QueryContainedModelThings();
                case "AbsorbedRole":
                    return ((Kalliope.Absorption.AbsorbedRole)poco).QueryContainedModelThings();
                case "AutoCounterNumericDataType":
                    return ((Kalliope.Core.AutoCounterNumericDataType)poco).QueryContainedModelThings();
                case "AutoTimestampTemporalDataType":
                    return ((Kalliope.Core.AutoTimestampTemporalDataType)poco).QueryContainedModelThings();
                case "CalculatedPathValue":
                    return ((Kalliope.Core.CalculatedPathValue)poco).QueryContainedModelThings();
                case "CalculatedPathValueInput":
                    return ((Kalliope.Core.CalculatedPathValueInput)poco).QueryContainedModelThings();
                case "CalculatedPathValueMustBeConsumedError":
                    return ((Kalliope.Core.CalculatedPathValueMustBeConsumedError)poco).QueryContainedModelThings();
                case "CalculatedPathValueParameterBindingError":
                    return ((Kalliope.Core.CalculatedPathValueParameterBindingError)poco).QueryContainedModelThings();
                case "CalculatedPathValueRequiresAggregationContextError":
                    return ((Kalliope.Core.CalculatedPathValueRequiresAggregationContextError)poco).QueryContainedModelThings();
                case "CalculatedPathValueRequiresFunctionError":
                    return ((Kalliope.Core.CalculatedPathValueRequiresFunctionError)poco).QueryContainedModelThings();
                case "CardinalityConstraintShape":
                    return ((Kalliope.Diagrams.CardinalityConstraintShape)poco).QueryContainedModelThings();
                case "CardinalityRange":
                    return ((Kalliope.Core.CardinalityRange)poco).QueryContainedModelThings();
                case "CardinalityRangeOverlapError":
                    return ((Kalliope.Core.CardinalityRangeOverlapError)poco).QueryContainedModelThings();
                case "ChildRole":
                    return ((Kalliope.Absorption.ChildRole)poco).QueryContainedModelThings();
                case "CompatibleRolePlayerTypeError":
                    return ((Kalliope.Core.CompatibleRolePlayerTypeError)poco).QueryContainedModelThings();
                case "CompatibleSupertypesError":
                    return ((Kalliope.Core.CompatibleSupertypesError)poco).QueryContainedModelThings();
                case "CompatibleValueTypeInstanceValueError":
                    return ((Kalliope.Core.CompatibleValueTypeInstanceValueError)poco).QueryContainedModelThings();
                case "ConstraintDuplicateNameError":
                    return ((Kalliope.Core.ConstraintDuplicateNameError)poco).QueryContainedModelThings();
                case "ConstraintRoleProjection":
                    return ((Kalliope.Core.ConstraintRoleProjection)poco).QueryContainedModelThings();
                case "ConstraintRoleRequiresCompatibleJoinPathProjectionError":
                    return ((Kalliope.Core.ConstraintRoleRequiresCompatibleJoinPathProjectionError)poco).QueryContainedModelThings();
                case "ConstraintRoleSequenceJoinPath":
                    return ((Kalliope.Core.ConstraintRoleSequenceJoinPath)poco).QueryContainedModelThings();
                case "ConstraintRoleSequenceJoinPathProjection":
                    return ((Kalliope.Core.ConstraintRoleSequenceJoinPathProjection)poco).QueryContainedModelThings();
                case "ConstraintRoleSequenceJoinPathRequiresProjectionError":
                    return ((Kalliope.Core.ConstraintRoleSequenceJoinPathRequiresProjectionError)poco).QueryContainedModelThings();
                case "CorrelatedPathRoleRequiresCompatibleRolePlayerError":
                    return ((Kalliope.Core.CorrelatedPathRoleRequiresCompatibleRolePlayerError)poco).QueryContainedModelThings();
                case "CustomProperty":
                    return ((Kalliope.CustomProperties.CustomProperty)poco).QueryContainedModelThings();
                case "CustomPropertyDefinition":
                    return ((Kalliope.CustomProperties.CustomPropertyDefinition)poco).QueryContainedModelThings();
                case "CustomPropertyGroup":
                    return ((Kalliope.CustomProperties.CustomPropertyGroup)poco).QueryContainedModelThings();
                case "CustomReferenceMode":
                    return ((Kalliope.Core.CustomReferenceMode)poco).QueryContainedModelThings();
                case "DataTypeNotSpecifiedError":
                    return ((Kalliope.Core.DataTypeNotSpecifiedError)poco).QueryContainedModelThings();
                case "DataTypeUse":
                    return ((Kalliope.Core.DataTypeUse)poco).QueryContainedModelThings();
                case "DateAndTimeTemporalDataType":
                    return ((Kalliope.Core.DateAndTimeTemporalDataType)poco).QueryContainedModelThings();
                case "DateTemporalDataType":
                    return ((Kalliope.Core.DateTemporalDataType)poco).QueryContainedModelThings();
                case "DecimalNumericDataType":
                    return ((Kalliope.Core.DecimalNumericDataType)poco).QueryContainedModelThings();
                case "DefaultValueMismatchError":
                    return ((Kalliope.Core.DefaultValueMismatchError)poco).QueryContainedModelThings();
                case "DefaultValueOutOfRangeError":
                    return ((Kalliope.Core.DefaultValueOutOfRangeError)poco).QueryContainedModelThings();
                case "DefaultValueValueTypeDetachedError":
                    return ((Kalliope.Core.DefaultValueValueTypeDetachedError)poco).QueryContainedModelThings();
                case "Definition":
                    return ((Kalliope.Core.Definition)poco).QueryContainedModelThings();
                case "DerivationNote":
                    return ((Kalliope.Core.DerivationNote)poco).QueryContainedModelThings();
                case "DerivedRoleProjection":
                    return ((Kalliope.Core.DerivedRoleProjection)poco).QueryContainedModelThings();
                case "DerivedRoleRequiresCompatibleProjectionError":
                    return ((Kalliope.Core.DerivedRoleRequiresCompatibleProjectionError)poco).QueryContainedModelThings();
                case "DiagramDynamicColor":
                    return ((Kalliope.Diagrams.DiagramDynamicColor)poco).QueryContainedModelThings();
                case "DisplaySettingPlaceholder":
                    return ((Kalliope.Core.DisplaySettingPlaceholder)poco).QueryContainedModelThings();
                case "DisplayState":
                    return ((Kalliope.Core.DisplayState)poco).QueryContainedModelThings();
                case "DoublePrecisionFloatingPointNumericDataType":
                    return ((Kalliope.Core.DoublePrecisionFloatingPointNumericDataType)poco).QueryContainedModelThings();
                case "DuplicateReadingSignatureError":
                    return ((Kalliope.Core.DuplicateReadingSignatureError)poco).QueryContainedModelThings();
                case "DynamicActionRoleUndeclaredObjectError":
                    return ((Kalliope.Core.DynamicActionRoleUndeclaredObjectError)poco).QueryContainedModelThings();
                case "DynamicAddFactTypeUnboundRolesError":
                    return ((Kalliope.Core.DynamicAddFactTypeUnboundRolesError)poco).QueryContainedModelThings();
                case "DynamicObjectAddPartialIdentifierError":
                    return ((Kalliope.Core.DynamicObjectAddPartialIdentifierError)poco).QueryContainedModelThings();
                case "DynamicObjectificationAddRequiresLinkFactTypesError":
                    return ((Kalliope.Core.DynamicObjectificationAddRequiresLinkFactTypesError)poco).QueryContainedModelThings();
                case "DynamicRule":
                    return ((Kalliope.Core.DynamicRule)poco).QueryContainedModelThings();
                case "DynamicRuleDisjunctionRequiresPositiveEventError":
                    return ((Kalliope.Core.DynamicRuleDisjunctionRequiresPositiveEventError)poco).QueryContainedModelThings();
                case "DynamicRuleNoDisjunctiveOrNegatedActionError":
                    return ((Kalliope.Core.DynamicRuleNoDisjunctiveOrNegatedActionError)poco).QueryContainedModelThings();
                case "DynamicRuleRequiresEventAndActionError":
                    return ((Kalliope.Core.DynamicRuleRequiresEventAndActionError)poco).QueryContainedModelThings();
                case "ElementGrouping":
                    return ((Kalliope.Core.ElementGrouping)poco).QueryContainedModelThings();
                case "ElementGroupingDuplicateNameError":
                    return ((Kalliope.Core.ElementGroupingDuplicateNameError)poco).QueryContainedModelThings();
                case "ElementGroupingMembershipContradictionError":
                    return ((Kalliope.Core.ElementGroupingMembershipContradictionError)poco).QueryContainedModelThings();
                case "ElementGroupingSet":
                    return ((Kalliope.Core.ElementGroupingSet)poco).QueryContainedModelThings();
                case "ElementOrganizations":
                    return ((Kalliope.Absorption.ElementOrganizations)poco).QueryContainedModelThings();
                case "ElementsNotOnDiagramError":
                    return ((Kalliope.ShapeGrouping.ElementsNotOnDiagramError)poco).QueryContainedModelThings();
                case "EntityType":
                    return ((Kalliope.Core.EntityType)poco).QueryContainedModelThings();
                case "EntityTypeInstance":
                    return ((Kalliope.Core.EntityTypeInstance)poco).QueryContainedModelThings();
                case "EntityTypeRequiresReferenceSchemeError":
                    return ((Kalliope.Core.EntityTypeRequiresReferenceSchemeError)poco).QueryContainedModelThings();
                case "EntityTypeRoleInstance":
                    return ((Kalliope.Core.EntityTypeRoleInstance)poco).QueryContainedModelThings();
                case "EntityTypeSubtypeInstance":
                    return ((Kalliope.Core.EntityTypeSubtypeInstance)poco).QueryContainedModelThings();
                case "EqualityConstraint":
                    return ((Kalliope.Core.EqualityConstraint)poco).QueryContainedModelThings();
                case "EqualityOrSubsetImpliedByMandatoryError":
                    return ((Kalliope.Core.EqualityOrSubsetImpliedByMandatoryError)poco).QueryContainedModelThings();
                case "ExclusionConstraint":
                    return ((Kalliope.Core.ExclusionConstraint)poco).QueryContainedModelThings();
                case "ExclusionContradictsEqualityError":
                    return ((Kalliope.Core.ExclusionContradictsEqualityError)poco).QueryContainedModelThings();
                case "ExclusionContradictsMandatoryError":
                    return ((Kalliope.Core.ExclusionContradictsMandatoryError)poco).QueryContainedModelThings();
                case "ExclusionContradictsSubsetError":
                    return ((Kalliope.Core.ExclusionContradictsSubsetError)poco).QueryContainedModelThings();
                case "ExtensionModelError":
                    return ((Kalliope.Core.ExtensionModelError)poco).QueryContainedModelThings();
                case "ExternalConstraintRoleSequenceArityMismatchError":
                    return ((Kalliope.Core.ExternalConstraintRoleSequenceArityMismatchError)poco).QueryContainedModelThings();
                case "ExternalConstraintShape":
                    return ((Kalliope.Diagrams.ExternalConstraintShape)poco).QueryContainedModelThings();
                case "FactType":
                    return ((Kalliope.Core.FactType)poco).QueryContainedModelThings();
                case "FactTypeDerivationExpression":
                    return ((Kalliope.Core.FactTypeDerivationExpression)poco).QueryContainedModelThings();
                case "FactTypeDerivationPath":
                    return ((Kalliope.Core.FactTypeDerivationPath)poco).QueryContainedModelThings();
                case "FactTypeDerivationRule":
                    return ((Kalliope.Core.FactTypeDerivationRule)poco).QueryContainedModelThings();
                case "FactTypeInstance":
                    return ((Kalliope.Core.FactTypeInstance)poco).QueryContainedModelThings();
                case "FactTypeLinkConnectorShape":
                    return ((Kalliope.Diagrams.FactTypeLinkConnectorShape)poco).QueryContainedModelThings();
                case "FactTypeRequiresInternalUniquenessConstraintError":
                    return ((Kalliope.Core.FactTypeRequiresInternalUniquenessConstraintError)poco).QueryContainedModelThings();
                case "FactTypeRequiresReadingError":
                    return ((Kalliope.Core.FactTypeRequiresReadingError)poco).QueryContainedModelThings();
                case "FactTypeRoleInstance":
                    return ((Kalliope.Core.FactTypeRoleInstance)poco).QueryContainedModelThings();
                case "FactTypeShape":
                    return ((Kalliope.Diagrams.FactTypeShape)poco).QueryContainedModelThings();
                case "FixedLengthRawDataDataType":
                    return ((Kalliope.Core.FixedLengthRawDataDataType)poco).QueryContainedModelThings();
                case "FixedLengthTextDataType":
                    return ((Kalliope.Core.FixedLengthTextDataType)poco).QueryContainedModelThings();
                case "FloatingPointNumericDataType":
                    return ((Kalliope.Core.FloatingPointNumericDataType)poco).QueryContainedModelThings();
                case "FrequencyConstraint":
                    return ((Kalliope.Core.FrequencyConstraint)poco).QueryContainedModelThings();
                case "FrequencyConstraintContradictsInternalUniquenessConstraintError":
                    return ((Kalliope.Core.FrequencyConstraintContradictsInternalUniquenessConstraintError)poco).QueryContainedModelThings();
                case "FrequencyConstraintExactlyOneError":
                    return ((Kalliope.Core.FrequencyConstraintExactlyOneError)poco).QueryContainedModelThings();
                case "FrequencyConstraintMinMaxError":
                    return ((Kalliope.Core.FrequencyConstraintMinMaxError)poco).QueryContainedModelThings();
                case "FrequencyConstraintNonRestrictiveRangeError":
                    return ((Kalliope.Core.FrequencyConstraintNonRestrictiveRangeError)poco).QueryContainedModelThings();
                case "FrequencyConstraintShape":
                    return ((Kalliope.Diagrams.FrequencyConstraintShape)poco).QueryContainedModelThings();
                case "FrequencyConstraintViolatedByUniquenessConstraintError":
                    return ((Kalliope.Core.FrequencyConstraintViolatedByUniquenessConstraintError)poco).QueryContainedModelThings();
                case "Function":
                    return ((Kalliope.Core.Function)poco).QueryContainedModelThings();
                case "FunctionDuplicateNameError":
                    return ((Kalliope.Core.FunctionDuplicateNameError)poco).QueryContainedModelThings();
                case "FunctionParameter":
                    return ((Kalliope.Core.FunctionParameter)poco).QueryContainedModelThings();
                case "GeneralRuleDuplicateNameError":
                    return ((Kalliope.Core.GeneralRuleDuplicateNameError)poco).QueryContainedModelThings();
                case "GenerationState":
                    return ((Kalliope.Core.GenerationState)poco).QueryContainedModelThings();
                case "Hierarchy":
                    return ((Kalliope.Absorption.Hierarchy)poco).QueryContainedModelThings();
                case "HierarchyChild":
                    return ((Kalliope.Absorption.HierarchyChild)poco).QueryContainedModelThings();
                case "HierarchyColorScheme":
                    return ((Kalliope.Absorption.HierarchyColorScheme)poco).QueryContainedModelThings();
                case "ImplicationError":
                    return ((Kalliope.Core.ImplicationError)poco).QueryContainedModelThings();
                case "ImpliedFactType":
                    return ((Kalliope.Core.ImpliedFactType)poco).QueryContainedModelThings();
                case "ImpliedInternalUniquenessConstraintError":
                    return ((Kalliope.Core.ImpliedInternalUniquenessConstraintError)poco).QueryContainedModelThings();
                case "InformalDerivationRule":
                    return ((Kalliope.Core.InformalDerivationRule)poco).QueryContainedModelThings();
                case "IntrinsicReferenceMode":
                    return ((Kalliope.Core.IntrinsicReferenceMode)poco).QueryContainedModelThings();
                case "JoinedPathRoleRequiresCompatibleRolePlayerError":
                    return ((Kalliope.Core.JoinedPathRoleRequiresCompatibleRolePlayerError)poco).QueryContainedModelThings();
                case "JoinPathRequiredError":
                    return ((Kalliope.Core.JoinPathRequiredError)poco).QueryContainedModelThings();
                case "LargeLengthRawDataDataType":
                    return ((Kalliope.Core.LargeLengthRawDataDataType)poco).QueryContainedModelThings();
                case "LargeLengthTextDataType":
                    return ((Kalliope.Core.LargeLengthTextDataType)poco).QueryContainedModelThings();
                case "LeadRolePath":
                    return ((Kalliope.Core.LeadRolePath)poco).QueryContainedModelThings();
                case "LinkConnectorShape":
                    return ((Kalliope.Diagrams.LinkConnectorShape)poco).QueryContainedModelThings();
                case "MandatoryConstraint":
                    return ((Kalliope.Core.MandatoryConstraint)poco).QueryContainedModelThings();
                case "MaxValueMismatchError":
                    return ((Kalliope.Core.MaxValueMismatchError)poco).QueryContainedModelThings();
                case "MinValueMismatchError":
                    return ((Kalliope.Core.MinValueMismatchError)poco).QueryContainedModelThings();
                case "MismatchedJoinDynamicStateError":
                    return ((Kalliope.Core.MismatchedJoinDynamicStateError)poco).QueryContainedModelThings();
                case "MismatchedRolePlayerDynamicStateError":
                    return ((Kalliope.Core.MismatchedRolePlayerDynamicStateError)poco).QueryContainedModelThings();
                case "ModelBrowserColorGroupType":
                    return ((Kalliope.ShapeGrouping.ModelBrowserColorGroupType)poco).QueryContainedModelThings();
                case "ModelNote":
                    return ((Kalliope.Core.ModelNote)poco).QueryContainedModelThings();
                case "ModelNoteShape":
                    return ((Kalliope.Diagrams.ModelNoteShape)poco).QueryContainedModelThings();
                case "MoneyNumericDataType":
                    return ((Kalliope.Core.MoneyNumericDataType)poco).QueryContainedModelThings();
                case "NameAlias":
                    return ((Kalliope.Core.NameAlias)poco).QueryContainedModelThings();
                case "NameConsumer":
                    return ((Kalliope.Core.NameConsumer)poco).QueryContainedModelThings();
                case "NameGenerator":
                    return ((Kalliope.Core.NameGenerator)poco).QueryContainedModelThings();
                case "NMinusOneError":
                    return ((Kalliope.Core.NMinusOneError)poco).QueryContainedModelThings();
                case "Note":
                    return ((Kalliope.Core.Note)poco).QueryContainedModelThings();
                case "NotWellModeledSubsetAndMandatoryError":
                    return ((Kalliope.Core.NotWellModeledSubsetAndMandatoryError)poco).QueryContainedModelThings();
                case "ObjectIdOtherDataType":
                    return ((Kalliope.Core.ObjectIdOtherDataType)poco).QueryContainedModelThings();
                case "Objectification":
                    return ((Kalliope.Core.Objectification)poco).QueryContainedModelThings();
                case "ObjectifiedInstanceRequiredError":
                    return ((Kalliope.Core.ObjectifiedInstanceRequiredError)poco).QueryContainedModelThings();
                case "ObjectifiedType":
                    return ((Kalliope.Core.ObjectifiedType)poco).QueryContainedModelThings();
                case "ObjectifiedUnaryRole":
                    return ((Kalliope.Core.ObjectifiedUnaryRole)poco).QueryContainedModelThings();
                case "ObjectifyingInstanceRequiredError":
                    return ((Kalliope.Core.ObjectifyingInstanceRequiredError)poco).QueryContainedModelThings();
                case "ObjectTypeCardinalityConstraint":
                    return ((Kalliope.Core.ObjectTypeCardinalityConstraint)poco).QueryContainedModelThings();
                case "ObjectTypeCardinalityRestriction":
                    return ((Kalliope.Core.ObjectTypeCardinalityRestriction)poco).QueryContainedModelThings();
                case "ObjectTypeDuplicateNameError":
                    return ((Kalliope.Core.ObjectTypeDuplicateNameError)poco).QueryContainedModelThings();
                case "ObjectTypeRequiresPrimarySupertypeError":
                    return ((Kalliope.Core.ObjectTypeRequiresPrimarySupertypeError)poco).QueryContainedModelThings();
                case "ObjectTypeShape":
                    return ((Kalliope.Diagrams.ObjectTypeShape)poco).QueryContainedModelThings();
                case "ObjectUnifierMismatchedDynamicStateError":
                    return ((Kalliope.Core.ObjectUnifierMismatchedDynamicStateError)poco).QueryContainedModelThings();
                case "OleObjectRawDataDataType":
                    return ((Kalliope.Core.OleObjectRawDataDataType)poco).QueryContainedModelThings();
                case "OrmDiagram":
                    return ((Kalliope.Diagrams.OrmDiagram)poco).QueryContainedModelThings();
                case "OrmDiagramDisplayOptions":
                    return ((Kalliope.Diagrams.OrmDiagramDisplayOptions)poco).QueryContainedModelThings();
                case "OrmModel":
                    return ((Kalliope.Core.OrmModel)poco).QueryContainedModelThings();
                case "OrmRoot":
                    return ((Kalliope.OrmRoot)poco).QueryContainedModelThings();
                case "PartialConstraintRoleSequenceJoinPathProjectionError":
                    return ((Kalliope.Core.PartialConstraintRoleSequenceJoinPathProjectionError)poco).QueryContainedModelThings();
                case "PartialRoleSetDerivationProjectionError":
                    return ((Kalliope.Core.PartialRoleSetDerivationProjectionError)poco).QueryContainedModelThings();
                case "PartialSubqueryParameterInputsError":
                    return ((Kalliope.Core.PartialSubqueryParameterInputsError)poco).QueryContainedModelThings();
                case "PathConditionRoleValueConstraint":
                    return ((Kalliope.Core.PathConditionRoleValueConstraint)poco).QueryContainedModelThings();
                case "PathConditionRootValueConstraint":
                    return ((Kalliope.Core.PathConditionRootValueConstraint)poco).QueryContainedModelThings();
                case "PathConstant":
                    return ((Kalliope.Core.PathConstant)poco).QueryContainedModelThings();
                case "PathedRole":
                    return ((Kalliope.Core.PathedRole)poco).QueryContainedModelThings();
                case "PathObjectUnifier":
                    return ((Kalliope.Core.PathObjectUnifier)poco).QueryContainedModelThings();
                case "PathObjectUnifierRequiresCompatibleObjectTypesError":
                    return ((Kalliope.Core.PathObjectUnifierRequiresCompatibleObjectTypesError)poco).QueryContainedModelThings();
                case "PathOuterJoinRequiresOptionalRoleError":
                    return ((Kalliope.Core.PathOuterJoinRequiresOptionalRoleError)poco).QueryContainedModelThings();
                case "PathRequiresRootObjectTypeError":
                    return ((Kalliope.Core.PathRequiresRootObjectTypeError)poco).QueryContainedModelThings();
                case "PathSameFactTypeRoleFollowsJoinError":
                    return ((Kalliope.Core.PathSameFactTypeRoleFollowsJoinError)poco).QueryContainedModelThings();
                case "PathStartRoleFollowsRootObjectTypeError":
                    return ((Kalliope.Core.PathStartRoleFollowsRootObjectTypeError)poco).QueryContainedModelThings();
                case "PictureRawDataDataType":
                    return ((Kalliope.Core.PictureRawDataDataType)poco).QueryContainedModelThings();
                case "PopulationMandatoryError":
                    return ((Kalliope.Core.PopulationMandatoryError)poco).QueryContainedModelThings();
                case "PopulationUniquenessError":
                    return ((Kalliope.Core.PopulationUniquenessError)poco).QueryContainedModelThings();
                case "PreferredIdentifierRequiresMandatoryError":
                    return ((Kalliope.Core.PreferredIdentifierRequiresMandatoryError)poco).QueryContainedModelThings();
                case "QueryDerivationPath":
                    return ((Kalliope.Core.QueryDerivationPath)poco).QueryContainedModelThings();
                case "QueryDerivationRule":
                    return ((Kalliope.Core.QueryDerivationRule)poco).QueryContainedModelThings();
                case "QueryParameter":
                    return ((Kalliope.Core.QueryParameter)poco).QueryContainedModelThings();
                case "QueryParameterBinding":
                    return ((Kalliope.Core.QueryParameterBinding)poco).QueryContainedModelThings();
                case "Reading":
                    return ((Kalliope.Core.Reading)poco).QueryContainedModelThings();
                case "ReadingOrder":
                    return ((Kalliope.Core.ReadingOrder)poco).QueryContainedModelThings();
                case "ReadingRequiresUserModificationError":
                    return ((Kalliope.Core.ReadingRequiresUserModificationError)poco).QueryContainedModelThings();
                case "ReadingShape":
                    return ((Kalliope.Diagrams.ReadingShape)poco).QueryContainedModelThings();
                case "RecognizedPhrase":
                    return ((Kalliope.Core.RecognizedPhrase)poco).QueryContainedModelThings();
                case "RecognizedPhraseDuplicateNameError":
                    return ((Kalliope.Core.RecognizedPhraseDuplicateNameError)poco).QueryContainedModelThings();
                case "ReferenceModeKind":
                    return ((Kalliope.Core.ReferenceModeKind)poco).QueryContainedModelThings();
                case "RelationalElementsNotOnDiagramError":
                    return ((Kalliope.MultiPageRelationalView.RelationalElementsNotOnDiagramError)poco).QueryContainedModelThings();
                case "RelationalShapeMissingGroupType":
                    return ((Kalliope.MultiPageRelationalView.RelationalShapeMissingGroupType)poco).QueryContainedModelThings();
                case "RingConstraint":
                    return ((Kalliope.Core.RingConstraint)poco).QueryContainedModelThings();
                case "RingConstraintShape":
                    return ((Kalliope.Diagrams.RingConstraintShape)poco).QueryContainedModelThings();
                case "RingConstraintTypeNotSpecifiedError":
                    return ((Kalliope.Core.RingConstraintTypeNotSpecifiedError)poco).QueryContainedModelThings();
                case "Role":
                    return ((Kalliope.Core.Role)poco).QueryContainedModelThings();
                case "RoleNameShape":
                    return ((Kalliope.Diagrams.RoleNameShape)poco).QueryContainedModelThings();
                case "RolePathObjectTypeRoot":
                    return ((Kalliope.Core.RolePathObjectTypeRoot)poco).QueryContainedModelThings();
                case "RolePlayerRequiredError":
                    return ((Kalliope.Core.RolePlayerRequiredError)poco).QueryContainedModelThings();
                case "RoleProjectedDerivationRequiresProjectionError":
                    return ((Kalliope.Core.RoleProjectedDerivationRequiresProjectionError)poco).QueryContainedModelThings();
                case "RoleProxy":
                    return ((Kalliope.Core.RoleProxy)poco).QueryContainedModelThings();
                case "RoleSetDerivationProjection":
                    return ((Kalliope.Core.RoleSetDerivationProjection)poco).QueryContainedModelThings();
                case "RoleSubPath":
                    return ((Kalliope.Core.RoleSubPath)poco).QueryContainedModelThings();
                case "RoleText":
                    return ((Kalliope.Core.RoleText)poco).QueryContainedModelThings();
                case "RoleValueConstraint":
                    return ((Kalliope.Core.RoleValueConstraint)poco).QueryContainedModelThings();
                case "RowIdOtherDataType":
                    return ((Kalliope.Core.RowIdOtherDataType)poco).QueryContainedModelThings();
                case "SetComparisonConstraintRoleSequence":
                    return ((Kalliope.Core.SetComparisonConstraintRoleSequence)poco).QueryContainedModelThings();
                case "ShapeColorGroupType":
                    return ((Kalliope.ShapeGrouping.ShapeColorGroupType)poco).QueryContainedModelThings();
                case "ShapeMissingGroupType":
                    return ((Kalliope.ShapeGrouping.ShapeMissingGroupType)poco).QueryContainedModelThings();
                case "SignedIntegerNumericDataType":
                    return ((Kalliope.Core.SignedIntegerNumericDataType)poco).QueryContainedModelThings();
                case "SignedLargeIntegerNumericDataType":
                    return ((Kalliope.Core.SignedLargeIntegerNumericDataType)poco).QueryContainedModelThings();
                case "SignedSmallIntegerNumericDataType":
                    return ((Kalliope.Core.SignedSmallIntegerNumericDataType)poco).QueryContainedModelThings();
                case "SinglePrecisionFloatingPointNumericDataType":
                    return ((Kalliope.Core.SinglePrecisionFloatingPointNumericDataType)poco).QueryContainedModelThings();
                case "Subquery":
                    return ((Kalliope.Core.Subquery)poco).QueryContainedModelThings();
                case "SubqueryParameterInput":
                    return ((Kalliope.Core.SubqueryParameterInput)poco).QueryContainedModelThings();
                case "SubqueryParameterInputCompatibilityError":
                    return ((Kalliope.Core.SubqueryParameterInputCompatibilityError)poco).QueryContainedModelThings();
                case "SubqueryParameterInputs":
                    return ((Kalliope.Core.SubqueryParameterInputs)poco).QueryContainedModelThings();
                case "SubsetConstraint":
                    return ((Kalliope.Core.SubsetConstraint)poco).QueryContainedModelThings();
                case "SubtypeDerivationExpression":
                    return ((Kalliope.Core.SubtypeDerivationExpression)poco).QueryContainedModelThings();
                case "SubtypeDerivationPath":
                    return ((Kalliope.Core.SubtypeDerivationPath)poco).QueryContainedModelThings();
                case "SubtypeDerivationRule":
                    return ((Kalliope.Core.SubtypeDerivationRule)poco).QueryContainedModelThings();
                case "SubtypeFact":
                    return ((Kalliope.Core.SubtypeFact)poco).QueryContainedModelThings();
                case "SubtypeLink":
                    return ((Kalliope.Diagrams.SubtypeLink)poco).QueryContainedModelThings();
                case "SubtypeMetaRole":
                    return ((Kalliope.Core.SubtypeMetaRole)poco).QueryContainedModelThings();
                case "SupersetRoleOfSubtypeSubsetConstraintNotSubtypeError":
                    return ((Kalliope.Core.SupersetRoleOfSubtypeSubsetConstraintNotSubtypeError)poco).QueryContainedModelThings();
                case "SupertypeMetaRole":
                    return ((Kalliope.Core.SupertypeMetaRole)poco).QueryContainedModelThings();
                case "TimeTemporalDataType":
                    return ((Kalliope.Core.TimeTemporalDataType)poco).QueryContainedModelThings();
                case "TooFewEntityTypeRoleInstancesError":
                    return ((Kalliope.Core.TooFewEntityTypeRoleInstancesError)poco).QueryContainedModelThings();
                case "TooFewFactTypeRoleInstancesError":
                    return ((Kalliope.Core.TooFewFactTypeRoleInstancesError)poco).QueryContainedModelThings();
                case "TooFewReadingRolesError":
                    return ((Kalliope.Core.TooFewReadingRolesError)poco).QueryContainedModelThings();
                case "TooFewRoleSequencesError":
                    return ((Kalliope.Core.TooFewRoleSequencesError)poco).QueryContainedModelThings();
                case "TooManyReadingRolesError":
                    return ((Kalliope.Core.TooManyReadingRolesError)poco).QueryContainedModelThings();
                case "TooManyRoleSequencesError":
                    return ((Kalliope.Core.TooManyRoleSequencesError)poco).QueryContainedModelThings();
                case "TrueLogicalDataType":
                    return ((Kalliope.Core.TrueLogicalDataType)poco).QueryContainedModelThings();
                case "TrueOrFalseLogicalDataType":
                    return ((Kalliope.Core.TrueOrFalseLogicalDataType)poco).QueryContainedModelThings();
                case "UnaryRoleCardinalityConstraint":
                    return ((Kalliope.Core.UnaryRoleCardinalityConstraint)poco).QueryContainedModelThings();
                case "UniquenessConstraint":
                    return ((Kalliope.Core.UniquenessConstraint)poco).QueryContainedModelThings();
                case "UnsignedIntegerNumericDataType":
                    return ((Kalliope.Core.UnsignedIntegerNumericDataType)poco).QueryContainedModelThings();
                case "UnsignedLargeIntegerNumericDataType":
                    return ((Kalliope.Core.UnsignedLargeIntegerNumericDataType)poco).QueryContainedModelThings();
                case "UnsignedSmallIntegerNumericDataType":
                    return ((Kalliope.Core.UnsignedSmallIntegerNumericDataType)poco).QueryContainedModelThings();
                case "UnsignedTinyIntegerNumericDataType":
                    return ((Kalliope.Core.UnsignedTinyIntegerNumericDataType)poco).QueryContainedModelThings();
                case "UnspecifiedDataType":
                    return ((Kalliope.Core.UnspecifiedDataType)poco).QueryContainedModelThings();
                case "UUIDNumericDataType":
                    return ((Kalliope.Core.UUIDNumericDataType)poco).QueryContainedModelThings();
                case "ValueComparisonConstraint":
                    return ((Kalliope.Core.ValueComparisonConstraint)poco).QueryContainedModelThings();
                case "ValueComparisonConstraintOperatorNotSpecifiedError":
                    return ((Kalliope.Core.ValueComparisonConstraintOperatorNotSpecifiedError)poco).QueryContainedModelThings();
                case "ValueComparisonConstraintShape":
                    return ((Kalliope.Diagrams.ValueComparisonConstraintShape)poco).QueryContainedModelThings();
                case "ValueComparisonRolesNotComparableError":
                    return ((Kalliope.Core.ValueComparisonRolesNotComparableError)poco).QueryContainedModelThings();
                case "ValueConstraintShape":
                    return ((Kalliope.Diagrams.ValueConstraintShape)poco).QueryContainedModelThings();
                case "ValueConstraintValueTypeDetachedError":
                    return ((Kalliope.Core.ValueConstraintValueTypeDetachedError)poco).QueryContainedModelThings();
                case "ValueRange":
                    return ((Kalliope.Core.ValueRange)poco).QueryContainedModelThings();
                case "ValueRangeOutOfRangeError":
                    return ((Kalliope.Core.ValueRangeOutOfRangeError)poco).QueryContainedModelThings();
                case "ValueRangeOverlapError":
                    return ((Kalliope.Core.ValueRangeOverlapError)poco).QueryContainedModelThings();
                case "ValueType":
                    return ((Kalliope.Core.ValueType)poco).QueryContainedModelThings();
                case "ValueTypeInstance":
                    return ((Kalliope.Core.ValueTypeInstance)poco).QueryContainedModelThings();
                case "ValueTypeValueConstraint":
                    return ((Kalliope.Core.ValueTypeValueConstraint)poco).QueryContainedModelThings();
                case "VariableLengthRawDataDataType":
                    return ((Kalliope.Core.VariableLengthRawDataDataType)poco).QueryContainedModelThings();
                case "VariableLengthTextDataType":
                    return ((Kalliope.Core.VariableLengthTextDataType)poco).QueryContainedModelThings();
                case "YesOrNoLogicalDataType":
                    return ((Kalliope.Core.YesOrNoLogicalDataType)poco).QueryContainedModelThings();
                default:
                    throw new System.NotSupportedException($"{poco.GetType().Name} not yet supported");
            }
        }

        /// <summary>
        /// Removes objects from the <see cref="AggregationKind.Composite"/> properties of the <see cref="Kalliope.Core.ModelThing"/>, because they
        /// have been moved to another container. A <see cref="Kalliope.Core.ModelError"/> is not removed, as it is contained by every object that has the error
        /// </summary>
        /// <param name="poco">
        /// The <see cref="Kalliope.Core.ModelThing"/> that is the previous container
        /// </param>
        /// <param name="identifiers">
        /// The unique identifiers of the objects that have been moved
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="identifiers"/> is null
        /// </exception>
        public static void RemoveContainedModelThings(this Kalliope.Core.ModelThing poco, HashSet<string> identifiers)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            if (identifiers == null)
            {
                throw new ArgumentNullException(nameof(identifiers), $"the {nameof(identifiers)} may not be null");
            }

            switch (poco.GetType().Name)
            {
                case "AbsorbedFactType":
                    ((Kalliope.Absorption.AbsorbedFactType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "AbsorbedObjectType":
                    ((Kalliope.Absorption.AbsorbedObjectType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "AbsorbedRole":
                    ((Kalliope.Absorption.AbsorbedRole)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "AutoCounterNumericDataType":
                    ((Kalliope.Core.AutoCounterNumericDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "AutoTimestampTemporalDataType":
                    ((Kalliope.Core.AutoTimestampTemporalDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "CalculatedPathValue":
                    ((Kalliope.Core.CalculatedPathValue)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "CalculatedPathValueInput":
                    ((Kalliope.Core.CalculatedPathValueInput)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "CalculatedPathValueMustBeConsumedError":
                    ((Kalliope.Core.CalculatedPathValueMustBeConsumedError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "CalculatedPathValueParameterBindingError":
                    ((Kalliope.Core.CalculatedPathValueParameterBindingError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "CalculatedPathValueRequiresAggregationContextError":
                    ((Kalliope.Core.CalculatedPathValueRequiresAggregationContextError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "CalculatedPathValueRequiresFunctionError":
                    ((Kalliope.Core.CalculatedPathValueRequiresFunctionError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "CardinalityConstraintShape":
                    ((Kalliope.Diagrams.CardinalityConstraintShape)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "CardinalityRange":
                    ((Kalliope.Core.CardinalityRange)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "CardinalityRangeOverlapError":
                    ((Kalliope.Core.CardinalityRangeOverlapError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ChildRole":
                    ((Kalliope.Absorption.ChildRole)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "CompatibleRolePlayerTypeError":
                    ((Kalliope.Core.CompatibleRolePlayerTypeError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "CompatibleSupertypesError":
                    ((Kalliope.Core.CompatibleSupertypesError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "CompatibleValueTypeInstanceValueError":
                    ((Kalliope.Core.CompatibleValueTypeInstanceValueError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ConstraintDuplicateNameError":
                    ((Kalliope.Core.ConstraintDuplicateNameError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ConstraintRoleProjection":
                    ((Kalliope.Core.ConstraintRoleProjection)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ConstraintRoleRequiresCompatibleJoinPathProjectionError":
                    ((Kalliope.Core.ConstraintRoleRequiresCompatibleJoinPathProjectionError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ConstraintRoleSequenceJoinPath":
                    ((Kalliope.Core.ConstraintRoleSequenceJoinPath)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ConstraintRoleSequenceJoinPathProjection":
                    ((Kalliope.Core.ConstraintRoleSequenceJoinPathProjection)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ConstraintRoleSequenceJoinPathRequiresProjectionError":
                    ((Kalliope.Core.ConstraintRoleSequenceJoinPathRequiresProjectionError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "CorrelatedPathRoleRequiresCompatibleRolePlayerError":
                    ((Kalliope.Core.CorrelatedPathRoleRequiresCompatibleRolePlayerError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "CustomProperty":
                    ((Kalliope.CustomProperties.CustomProperty)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "CustomPropertyDefinition":
                    ((Kalliope.CustomProperties.CustomPropertyDefinition)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "CustomPropertyGroup":
                    ((Kalliope.CustomProperties.CustomPropertyGroup)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "CustomReferenceMode":
                    ((Kalliope.Core.CustomReferenceMode)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DataTypeNotSpecifiedError":
                    ((Kalliope.Core.DataTypeNotSpecifiedError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DataTypeUse":
                    ((Kalliope.Core.DataTypeUse)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DateAndTimeTemporalDataType":
                    ((Kalliope.Core.DateAndTimeTemporalDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DateTemporalDataType":
                    ((Kalliope.Core.DateTemporalDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DecimalNumericDataType":
                    ((Kalliope.Core.DecimalNumericDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DefaultValueMismatchError":
                    ((Kalliope.Core.DefaultValueMismatchError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DefaultValueOutOfRangeError":
                    ((Kalliope.Core.DefaultValueOutOfRangeError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DefaultValueValueTypeDetachedError":
                    ((Kalliope.Core.DefaultValueValueTypeDetachedError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "Definition":
                    ((Kalliope.Core.Definition)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DerivationNote":
                    ((Kalliope.Core.DerivationNote)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DerivedRoleProjection":
                    ((Kalliope.Core.DerivedRoleProjection)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DerivedRoleRequiresCompatibleProjectionError":
                    ((Kalliope.Core.DerivedRoleRequiresCompatibleProjectionError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DiagramDynamicColor":
                    ((Kalliope.Diagrams.DiagramDynamicColor)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DisplaySettingPlaceholder":
                    ((Kalliope.Core.DisplaySettingPlaceholder)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DisplayState":
                    ((Kalliope.Core.DisplayState)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DoublePrecisionFloatingPointNumericDataType":
                    ((Kalliope.Core.DoublePrecisionFloatingPointNumericDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DuplicateReadingSignatureError":
                    ((Kalliope.Core.DuplicateReadingSignatureError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DynamicActionRoleUndeclaredObjectError":
                    ((Kalliope.Core.DynamicActionRoleUndeclaredObjectError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DynamicAddFactTypeUnboundRolesError":
                    ((Kalliope.Core.DynamicAddFactTypeUnboundRolesError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DynamicObjectAddPartialIdentifierError":
                    ((Kalliope.Core.DynamicObjectAddPartialIdentifierError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DynamicObjectificationAddRequiresLinkFactTypesError":
                    ((Kalliope.Core.DynamicObjectificationAddRequiresLinkFactTypesError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DynamicRule":
                    ((Kalliope.Core.DynamicRule)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DynamicRuleDisjunctionRequiresPositiveEventError":
                    ((Kalliope.Core.DynamicRuleDisjunctionRequiresPositiveEventError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DynamicRuleNoDisjunctiveOrNegatedActionError":
                    ((Kalliope.Core.DynamicRuleNoDisjunctiveOrNegatedActionError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "DynamicRuleRequiresEventAndActionError":
                    ((Kalliope.Core.DynamicRuleRequiresEventAndActionError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ElementGrouping":
                    ((Kalliope.Core.ElementGrouping)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ElementGroupingDuplicateNameError":
                    ((Kalliope.Core.ElementGroupingDuplicateNameError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ElementGroupingMembershipContradictionError":
                    ((Kalliope.Core.ElementGroupingMembershipContradictionError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ElementGroupingSet":
                    ((Kalliope.Core.ElementGroupingSet)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ElementOrganizations":
                    ((Kalliope.Absorption.ElementOrganizations)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ElementsNotOnDiagramError":
                    ((Kalliope.ShapeGrouping.ElementsNotOnDiagramError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "EntityType":
                    ((Kalliope.Core.EntityType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "EntityTypeInstance":
                    ((Kalliope.Core.EntityTypeInstance)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "EntityTypeRequiresReferenceSchemeError":
                    ((Kalliope.Core.EntityTypeRequiresReferenceSchemeError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "EntityTypeRoleInstance":
                    ((Kalliope.Core.EntityTypeRoleInstance)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "EntityTypeSubtypeInstance":
                    ((Kalliope.Core.EntityTypeSubtypeInstance)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "EqualityConstraint":
                    ((Kalliope.Core.EqualityConstraint)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "EqualityOrSubsetImpliedByMandatoryError":
                    ((Kalliope.Core.EqualityOrSubsetImpliedByMandatoryError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ExclusionConstraint":
                    ((Kalliope.Core.ExclusionConstraint)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ExclusionContradictsEqualityError":
                    ((Kalliope.Core.ExclusionContradictsEqualityError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ExclusionContradictsMandatoryError":
                    ((Kalliope.Core.ExclusionContradictsMandatoryError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ExclusionContradictsSubsetError":
                    ((Kalliope.Core.ExclusionContradictsSubsetError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ExtensionModelError":
                    ((Kalliope.Core.ExtensionModelError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ExternalConstraintRoleSequenceArityMismatchError":
                    ((Kalliope.Core.ExternalConstraintRoleSequenceArityMismatchError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ExternalConstraintShape":
                    ((Kalliope.Diagrams.ExternalConstraintShape)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FactType":
                    ((Kalliope.Core.FactType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FactTypeDerivationExpression":
                    ((Kalliope.Core.FactTypeDerivationExpression)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FactTypeDerivationPath":
                    ((Kalliope.Core.FactTypeDerivationPath)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FactTypeDerivationRule":
                    ((Kalliope.Core.FactTypeDerivationRule)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FactTypeInstance":
                    ((Kalliope.Core.FactTypeInstance)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FactTypeLinkConnectorShape":
                    ((Kalliope.Diagrams.FactTypeLinkConnectorShape)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FactTypeRequiresInternalUniquenessConstraintError":
                    ((Kalliope.Core.FactTypeRequiresInternalUniquenessConstraintError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FactTypeRequiresReadingError":
                    ((Kalliope.Core.FactTypeRequiresReadingError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FactTypeRoleInstance":
                    ((Kalliope.Core.FactTypeRoleInstance)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FactTypeShape":
                    ((Kalliope.Diagrams.FactTypeShape)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FixedLengthRawDataDataType":
                    ((Kalliope.Core.FixedLengthRawDataDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FixedLengthTextDataType":
                    ((Kalliope.Core.FixedLengthTextDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FloatingPointNumericDataType":
                    ((Kalliope.Core.FloatingPointNumericDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FrequencyConstraint":
                    ((Kalliope.Core.FrequencyConstraint)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FrequencyConstraintContradictsInternalUniquenessConstraintError":
                    ((Kalliope.Core.FrequencyConstraintContradictsInternalUniquenessConstraintError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FrequencyConstraintExactlyOneError":
                    ((Kalliope.Core.FrequencyConstraintExactlyOneError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FrequencyConstraintMinMaxError":
                    ((Kalliope.Core.FrequencyConstraintMinMaxError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FrequencyConstraintNonRestrictiveRangeError":
                    ((Kalliope.Core.FrequencyConstraintNonRestrictiveRangeError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FrequencyConstraintShape":
                    ((Kalliope.Diagrams.FrequencyConstraintShape)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FrequencyConstraintViolatedByUniquenessConstraintError":
                    ((Kalliope.Core.FrequencyConstraintViolatedByUniquenessConstraintError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "Function":
                    ((Kalliope.Core.Function)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FunctionDuplicateNameError":
                    ((Kalliope.Core.FunctionDuplicateNameError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "FunctionParameter":
                    ((Kalliope.Core.FunctionParameter)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "GeneralRuleDuplicateNameError":
                    ((Kalliope.Core.GeneralRuleDuplicateNameError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "GenerationState":
                    ((Kalliope.Core.GenerationState)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "Hierarchy":
                    ((Kalliope.Absorption.Hierarchy)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "HierarchyChild":
                    ((Kalliope.Absorption.HierarchyChild)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "HierarchyColorScheme":
                    ((Kalliope.Absorption.HierarchyColorScheme)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ImplicationError":
                    ((Kalliope.Core.ImplicationError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ImpliedFactType":
                    ((Kalliope.Core.ImpliedFactType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ImpliedInternalUniquenessConstraintError":
                    ((Kalliope.Core.ImpliedInternalUniquenessConstraintError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "InformalDerivationRule":
                    ((Kalliope.Core.InformalDerivationRule)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "IntrinsicReferenceMode":
                    ((Kalliope.Core.IntrinsicReferenceMode)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "JoinedPathRoleRequiresCompatibleRolePlayerError":
                    ((Kalliope.Core.JoinedPathRoleRequiresCompatibleRolePlayerError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "JoinPathRequiredError":
                    ((Kalliope.Core.JoinPathRequiredError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "LargeLengthRawDataDataType":
                    ((Kalliope.Core.LargeLengthRawDataDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "LargeLengthTextDataType":
                    ((Kalliope.Core.LargeLengthTextDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "LeadRolePath":
                    ((Kalliope.Core.LeadRolePath)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "LinkConnectorShape":
                    ((Kalliope.Diagrams.LinkConnectorShape)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "MandatoryConstraint":
                    ((Kalliope.Core.MandatoryConstraint)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "MaxValueMismatchError":
                    ((Kalliope.Core.MaxValueMismatchError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "MinValueMismatchError":
                    ((Kalliope.Core.MinValueMismatchError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "MismatchedJoinDynamicStateError":
                    ((Kalliope.Core.MismatchedJoinDynamicStateError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "MismatchedRolePlayerDynamicStateError":
                    ((Kalliope.Core.MismatchedRolePlayerDynamicStateError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ModelBrowserColorGroupType":
                    ((Kalliope.ShapeGrouping.ModelBrowserColorGroupType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ModelNote":
                    ((Kalliope.Core.ModelNote)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ModelNoteShape":
                    ((Kalliope.Diagrams.ModelNoteShape)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "MoneyNumericDataType":
                    ((Kalliope.Core.MoneyNumericDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "NameAlias":
                    ((Kalliope.Core.NameAlias)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "NameConsumer":
                    ((Kalliope.Core.NameConsumer)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "NameGenerator":
                    ((Kalliope.Core.NameGenerator)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "NMinusOneError":
                    ((Kalliope.Core.NMinusOneError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "Note":
                    ((Kalliope.Core.Note)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "NotWellModeledSubsetAndMandatoryError":
                    ((Kalliope.Core.NotWellModeledSubsetAndMandatoryError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ObjectIdOtherDataType":
                    ((Kalliope.Core.ObjectIdOtherDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "Objectification":
                    ((Kalliope.Core.Objectification)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ObjectifiedInstanceRequiredError":
                    ((Kalliope.Core.ObjectifiedInstanceRequiredError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ObjectifiedType":
                    ((Kalliope.Core.ObjectifiedType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ObjectifiedUnaryRole":
                    ((Kalliope.Core.ObjectifiedUnaryRole)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ObjectifyingInstanceRequiredError":
                    ((Kalliope.Core.ObjectifyingInstanceRequiredError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ObjectTypeCardinalityConstraint":
                    ((Kalliope.Core.ObjectTypeCardinalityConstraint)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ObjectTypeCardinalityRestriction":
                    ((Kalliope.Core.ObjectTypeCardinalityRestriction)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ObjectTypeDuplicateNameError":
                    ((Kalliope.Core.ObjectTypeDuplicateNameError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ObjectTypeRequiresPrimarySupertypeError":
                    ((Kalliope.Core.ObjectTypeRequiresPrimarySupertypeError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ObjectTypeShape":
                    ((Kalliope.Diagrams.ObjectTypeShape)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ObjectUnifierMismatchedDynamicStateError":
                    ((Kalliope.Core.ObjectUnifierMismatchedDynamicStateError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "OleObjectRawDataDataType":
                    ((Kalliope.Core.OleObjectRawDataDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "OrmDiagram":
                    ((Kalliope.Diagrams.OrmDiagram)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "OrmDiagramDisplayOptions":
                    ((Kalliope.Diagrams.OrmDiagramDisplayOptions)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "OrmModel":
                    ((Kalliope.Core.OrmModel)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "OrmRoot":
                    ((Kalliope.OrmRoot)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "PartialConstraintRoleSequenceJoinPathProjectionError":
                    ((Kalliope.Core.PartialConstraintRoleSequenceJoinPathProjectionError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "PartialRoleSetDerivationProjectionError":
                    ((Kalliope.Core.PartialRoleSetDerivationProjectionError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "PartialSubqueryParameterInputsError":
                    ((Kalliope.Core.PartialSubqueryParameterInputsError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "PathConditionRoleValueConstraint":
                    ((Kalliope.Core.PathConditionRoleValueConstraint)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "PathConditionRootValueConstraint":
                    ((Kalliope.Core.PathConditionRootValueConstraint)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "PathConstant":
                    ((Kalliope.Core.PathConstant)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "PathedRole":
                    ((Kalliope.Core.PathedRole)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "PathObjectUnifier":
                    ((Kalliope.Core.PathObjectUnifier)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "PathObjectUnifierRequiresCompatibleObjectTypesError":
                    ((Kalliope.Core.PathObjectUnifierRequiresCompatibleObjectTypesError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "PathOuterJoinRequiresOptionalRoleError":
                    ((Kalliope.Core.PathOuterJoinRequiresOptionalRoleError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "PathRequiresRootObjectTypeError":
                    ((Kalliope.Core.PathRequiresRootObjectTypeError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "PathSameFactTypeRoleFollowsJoinError":
                    ((Kalliope.Core.PathSameFactTypeRoleFollowsJoinError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "PathStartRoleFollowsRootObjectTypeError":
                    ((Kalliope.Core.PathStartRoleFollowsRootObjectTypeError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "PictureRawDataDataType":
                    ((Kalliope.Core.PictureRawDataDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "PopulationMandatoryError":
                    ((Kalliope.Core.PopulationMandatoryError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "PopulationUniquenessError":
                    ((Kalliope.Core.PopulationUniquenessError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "PreferredIdentifierRequiresMandatoryError":
                    ((Kalliope.Core.PreferredIdentifierRequiresMandatoryError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "QueryDerivationPath":
                    ((Kalliope.Core.QueryDerivationPath)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "QueryDerivationRule":
                    ((Kalliope.Core.QueryDerivationRule)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "QueryParameter":
                    ((Kalliope.Core.QueryParameter)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "QueryParameterBinding":
                    ((Kalliope.Core.QueryParameterBinding)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "Reading":
                    ((Kalliope.Core.Reading)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ReadingOrder":
                    ((Kalliope.Core.ReadingOrder)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ReadingRequiresUserModificationError":
                    ((Kalliope.Core.ReadingRequiresUserModificationError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ReadingShape":
                    ((Kalliope.Diagrams.ReadingShape)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "RecognizedPhrase":
                    ((Kalliope.Core.RecognizedPhrase)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "RecognizedPhraseDuplicateNameError":
                    ((Kalliope.Core.RecognizedPhraseDuplicateNameError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ReferenceModeKind":
                    ((Kalliope.Core.ReferenceModeKind)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "RelationalElementsNotOnDiagramError":
                    ((Kalliope.MultiPageRelationalView.RelationalElementsNotOnDiagramError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "RelationalShapeMissingGroupType":
                    ((Kalliope.MultiPageRelationalView.RelationalShapeMissingGroupType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "RingConstraint":
                    ((Kalliope.Core.RingConstraint)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "RingConstraintShape":
                    ((Kalliope.Diagrams.RingConstraintShape)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "RingConstraintTypeNotSpecifiedError":
                    ((Kalliope.Core.RingConstraintTypeNotSpecifiedError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "Role":
                    ((Kalliope.Core.Role)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "RoleNameShape":
                    ((Kalliope.Diagrams.RoleNameShape)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "RolePathObjectTypeRoot":
                    ((Kalliope.Core.RolePathObjectTypeRoot)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "RolePlayerRequiredError":
                    ((Kalliope.Core.RolePlayerRequiredError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "RoleProjectedDerivationRequiresProjectionError":
                    ((Kalliope.Core.RoleProjectedDerivationRequiresProjectionError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "RoleProxy":
                    ((Kalliope.Core.RoleProxy)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "RoleSetDerivationProjection":
                    ((Kalliope.Core.RoleSetDerivationProjection)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "RoleSubPath":
                    ((Kalliope.Core.RoleSubPath)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "RoleText":
                    ((Kalliope.Core.RoleText)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "RoleValueConstraint":
                    ((Kalliope.Core.RoleValueConstraint)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "RowIdOtherDataType":
                    ((Kalliope.Core.RowIdOtherDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "SetComparisonConstraintRoleSequence":
                    ((Kalliope.Core.SetComparisonConstraintRoleSequence)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ShapeColorGroupType":
                    ((Kalliope.ShapeGrouping.ShapeColorGroupType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ShapeMissingGroupType":
                    ((Kalliope.ShapeGrouping.ShapeMissingGroupType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "SignedIntegerNumericDataType":
                    ((Kalliope.Core.SignedIntegerNumericDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "SignedLargeIntegerNumericDataType":
                    ((Kalliope.Core.SignedLargeIntegerNumericDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "SignedSmallIntegerNumericDataType":
                    ((Kalliope.Core.SignedSmallIntegerNumericDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "SinglePrecisionFloatingPointNumericDataType":
                    ((Kalliope.Core.SinglePrecisionFloatingPointNumericDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "Subquery":
                    ((Kalliope.Core.Subquery)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "SubqueryParameterInput":
                    ((Kalliope.Core.SubqueryParameterInput)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "SubqueryParameterInputCompatibilityError":
                    ((Kalliope.Core.SubqueryParameterInputCompatibilityError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "SubqueryParameterInputs":
                    ((Kalliope.Core.SubqueryParameterInputs)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "SubsetConstraint":
                    ((Kalliope.Core.SubsetConstraint)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "SubtypeDerivationExpression":
                    ((Kalliope.Core.SubtypeDerivationExpression)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "SubtypeDerivationPath":
                    ((Kalliope.Core.SubtypeDerivationPath)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "SubtypeDerivationRule":
                    ((Kalliope.Core.SubtypeDerivationRule)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "SubtypeFact":
                    ((Kalliope.Core.SubtypeFact)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "SubtypeLink":
                    ((Kalliope.Diagrams.SubtypeLink)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "SubtypeMetaRole":
                    ((Kalliope.Core.SubtypeMetaRole)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "SupersetRoleOfSubtypeSubsetConstraintNotSubtypeError":
                    ((Kalliope.Core.SupersetRoleOfSubtypeSubsetConstraintNotSubtypeError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "SupertypeMetaRole":
                    ((Kalliope.Core.SupertypeMetaRole)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "TimeTemporalDataType":
                    ((Kalliope.Core.TimeTemporalDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "TooFewEntityTypeRoleInstancesError":
                    ((Kalliope.Core.TooFewEntityTypeRoleInstancesError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "TooFewFactTypeRoleInstancesError":
                    ((Kalliope.Core.TooFewFactTypeRoleInstancesError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "TooFewReadingRolesError":
                    ((Kalliope.Core.TooFewReadingRolesError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "TooFewRoleSequencesError":
                    ((Kalliope.Core.TooFewRoleSequencesError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "TooManyReadingRolesError":
                    ((Kalliope.Core.TooManyReadingRolesError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "TooManyRoleSequencesError":
                    ((Kalliope.Core.TooManyRoleSequencesError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "TrueLogicalDataType":
                    ((Kalliope.Core.TrueLogicalDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "TrueOrFalseLogicalDataType":
                    ((Kalliope.Core.TrueOrFalseLogicalDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "UnaryRoleCardinalityConstraint":
                    ((Kalliope.Core.UnaryRoleCardinalityConstraint)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "UniquenessConstraint":
                    ((Kalliope.Core.UniquenessConstraint)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "UnsignedIntegerNumericDataType":
                    ((Kalliope.Core.UnsignedIntegerNumericDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "UnsignedLargeIntegerNumericDataType":
                    ((Kalliope.Core.UnsignedLargeIntegerNumericDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "UnsignedSmallIntegerNumericDataType":
                    ((Kalliope.Core.UnsignedSmallIntegerNumericDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "UnsignedTinyIntegerNumericDataType":
                    ((Kalliope.Core.UnsignedTinyIntegerNumericDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "UnspecifiedDataType":
                    ((Kalliope.Core.UnspecifiedDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "UUIDNumericDataType":
                    ((Kalliope.Core.UUIDNumericDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ValueComparisonConstraint":
                    ((Kalliope.Core.ValueComparisonConstraint)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ValueComparisonConstraintOperatorNotSpecifiedError":
                    ((Kalliope.Core.ValueComparisonConstraintOperatorNotSpecifiedError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ValueComparisonConstraintShape":
                    ((Kalliope.Diagrams.ValueComparisonConstraintShape)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ValueComparisonRolesNotComparableError":
                    ((Kalliope.Core.ValueComparisonRolesNotComparableError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ValueConstraintShape":
                    ((Kalliope.Diagrams.ValueConstraintShape)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ValueConstraintValueTypeDetachedError":
                    ((Kalliope.Core.ValueConstraintValueTypeDetachedError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ValueRange":
                    ((Kalliope.Core.ValueRange)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ValueRangeOutOfRangeError":
                    ((Kalliope.Core.ValueRangeOutOfRangeError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ValueRangeOverlapError":
                    ((Kalliope.Core.ValueRangeOverlapError)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ValueType":
                    ((Kalliope.Core.ValueType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ValueTypeInstance":
                    ((Kalliope.Core.ValueTypeInstance)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "ValueTypeValueConstraint":
                    ((Kalliope.Core.ValueTypeValueConstraint)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "VariableLengthRawDataDataType":
                    ((Kalliope.Core.VariableLengthRawDataDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "VariableLengthTextDataType":
                    ((Kalliope.Core.VariableLengthTextDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                case "YesOrNoLogicalDataType":
                    ((Kalliope.Core.YesOrNoLogicalDataType)poco).RemoveContainedModelThings(identifiers);
                    break;
                default:
                    throw new System.NotSupportedException($"{poco.GetType().Name} not yet supported");
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
