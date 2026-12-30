// -------------------------------------------------------------------------------------------------
// <copyright file="ModelErrorXmlReaderFactory.cs" company="Starion Group S.A.">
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

namespace Kalliope.Xml.Readers
{
    /// <summary>
    /// The purpose of the <see cref="ModelErrorXmlReaderFactory"/> is to create the reader for the XML element of a model error
    /// </summary>
    public static class ModelErrorXmlReaderFactory
    {
        /// <summary>
        /// Creates the reader for the XML element of a model error
        /// </summary>
        /// <param name="elementName">
        /// The local name of the XML element
        /// </param>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        /// <returns>
        /// The <see cref="ModelErrorXmlReader"/>, or null when the element is not supported
        /// </returns>
        public static ModelErrorXmlReader Create(string elementName, UnknownContentHandler unknownContentHandler)
        {
            switch (elementName)
            {
                case "CalculatedPathValueMustBeConsumedError":
                    return new CalculatedPathValueMustBeConsumedErrorXmlReader(unknownContentHandler);
                case "CalculatedPathValueParameterBindingError":
                    return new CalculatedPathValueParameterBindingErrorXmlReader(unknownContentHandler);
                case "CalculatedPathValueRequiresAggregationContextError":
                    return new CalculatedPathValueRequiresAggregationContextErrorXmlReader(unknownContentHandler);
                case "CalculatedPathValueRequiresFunctionError":
                    return new CalculatedPathValueRequiresFunctionErrorXmlReader(unknownContentHandler);
                case "CardinalityRangeOverlapError":
                    return new CardinalityRangeOverlapErrorXmlReader(unknownContentHandler);
                case "CompatibleRolePlayerTypeError":
                    return new CompatibleRolePlayerTypeErrorXmlReader(unknownContentHandler);
                case "CompatibleSupertypesError":
                    return new CompatibleSupertypesErrorXmlReader(unknownContentHandler);
                case "CompatibleValueTypeInstanceValueError":
                    return new CompatibleValueTypeInstanceValueErrorXmlReader(unknownContentHandler);
                case "ConstraintDuplicateNameError":
                    return new ConstraintDuplicateNameErrorXmlReader(unknownContentHandler);
                case "JoinedConstraintRoleProjectionCompatibilityError":
                    return new ConstraintRoleRequiresCompatibleJoinPathProjectionErrorXmlReader(unknownContentHandler);
                case "JoinPathRequiresProjectionError":
                    return new ConstraintRoleSequenceJoinPathRequiresProjectionErrorXmlReader(unknownContentHandler);
                case "CorrelatedPathRoleRequiresCompatibleRolePlayerError":
                    return new CorrelatedPathRoleRequiresCompatibleRolePlayerErrorXmlReader(unknownContentHandler);
                case "DataTypeNotSpecifiedError":
                    return new DataTypeNotSpecifiedErrorXmlReader(unknownContentHandler);
                case "DefaultValueMismatchError":
                    return new DefaultValueMismatchErrorXmlReader(unknownContentHandler);
                case "DefaultValueOutOfRangeError":
                    return new DefaultValueOutOfRangeErrorXmlReader(unknownContentHandler);
                case "DefaultValueValueTypeDetachedError":
                    return new DefaultValueValueTypeDetachedErrorXmlReader(unknownContentHandler);
                case "DerivedFactTypeRoleProjectionCompatibilityError":
                case "QueryRoleProjectionCompatibilityError":
                    return new DerivedRoleRequiresCompatibleProjectionErrorXmlReader(unknownContentHandler);
                case "DuplicateReadingSignatureError":
                    return new DuplicateReadingSignatureErrorXmlReader(unknownContentHandler);
                case "DynamicActionRoleUndeclaredObjectError":
                    return new DynamicActionRoleUndeclaredObjectErrorXmlReader(unknownContentHandler);
                case "DynamicAddFactTypeUnboundRolesError":
                    return new DynamicAddFactTypeUnboundRolesErrorXmlReader(unknownContentHandler);
                case "DynamicObjectAddPartialIdentifierError":
                    return new DynamicObjectAddPartialIdentifierErrorXmlReader(unknownContentHandler);
                case "DynamicObjectificationAddRequiresLinkFactTypesError":
                    return new DynamicObjectificationAddRequiresLinkFactTypesErrorXmlReader(unknownContentHandler);
                case "DynamicRuleDisjunctionRequiresPositiveEventError":
                    return new DynamicRuleDisjunctionRequiresPositiveEventErrorXmlReader(unknownContentHandler);
                case "DynamicRuleNoDisjunctiveOrNegatedActionError":
                    return new DynamicRuleNoDisjunctiveOrNegatedActionErrorXmlReader(unknownContentHandler);
                case "DynamicRuleRequiresEventAndActionError":
                    return new DynamicRuleRequiresEventAndActionErrorXmlReader(unknownContentHandler);
                case "GroupDuplicateNameError":
                    return new ElementGroupingDuplicateNameErrorXmlReader(unknownContentHandler);
                case "GroupMembershipContradictionError":
                    return new ElementGroupingMembershipContradictionErrorXmlReader(unknownContentHandler);
                case "EntityTypeRequiresReferenceSchemeError":
                    return new EntityTypeRequiresReferenceSchemeErrorXmlReader(unknownContentHandler);
                case "EqualityConstraintImpliedByMandatoryConstraintsError":
                case "EqualityImpliedByMandatoryError":
                case "SubsetConstraintImpliedByMandatoryConstraintsError":
                    return new EqualityOrSubsetImpliedByMandatoryErrorXmlReader(unknownContentHandler);
                case "ExclusionContradictsEqualityError":
                    return new ExclusionContradictsEqualityErrorXmlReader(unknownContentHandler);
                case "ExclusionContradictsMandatoryError":
                    return new ExclusionContradictsMandatoryErrorXmlReader(unknownContentHandler);
                case "ExclusionContradictsSubsetError":
                    return new ExclusionContradictsSubsetErrorXmlReader(unknownContentHandler);
                case "ExternalConstraintRoleSequenceArityMismatchError":
                    return new ExternalConstraintRoleSequenceArityMismatchErrorXmlReader(unknownContentHandler);
                case "FactTypeRequiresInternalUniquenessConstraintError":
                    return new FactTypeRequiresInternalUniquenessConstraintErrorXmlReader(unknownContentHandler);
                case "FactTypeRequiresReadingError":
                    return new FactTypeRequiresReadingErrorXmlReader(unknownContentHandler);
                case "FrequencyConstraintContradictsInternalUniquenessConstraintError":
                    return new FrequencyConstraintContradictsInternalUniquenessConstraintErrorXmlReader(unknownContentHandler);
                case "FrequencyConstraintExactlyOneError":
                    return new FrequencyConstraintExactlyOneErrorXmlReader(unknownContentHandler);
                case "FrequencyConstraintMinMaxError":
                    return new FrequencyConstraintMinMaxErrorXmlReader(unknownContentHandler);
                case "FrequencyConstraintNonRestrictiveRangeError":
                    return new FrequencyConstraintNonRestrictiveRangeErrorXmlReader(unknownContentHandler);
                case "FrequencyConstraintViolatedByUniquenessConstraintError":
                    return new FrequencyConstraintViolatedByUniquenessConstraintErrorXmlReader(unknownContentHandler);
                case "FunctionDuplicateNameError":
                    return new FunctionDuplicateNameErrorXmlReader(unknownContentHandler);
                case "GeneralRuleDuplicateNameError":
                    return new GeneralRuleDuplicateNameErrorXmlReader(unknownContentHandler);
                case "ImplicationError":
                    return new ImplicationErrorXmlReader(unknownContentHandler);
                case "ImpliedInternalUniquenessConstraintError":
                    return new ImpliedInternalUniquenessConstraintErrorXmlReader(unknownContentHandler);
                case "JoinedPathRoleRequiresCompatibleRolePlayerError":
                    return new JoinedPathRoleRequiresCompatibleRolePlayerErrorXmlReader(unknownContentHandler);
                case "JoinPathRequiredError":
                    return new JoinPathRequiredErrorXmlReader(unknownContentHandler);
                case "MaxValueMismatchError":
                    return new MaxValueMismatchErrorXmlReader(unknownContentHandler);
                case "MinValueMismatchError":
                    return new MinValueMismatchErrorXmlReader(unknownContentHandler);
                case "MismatchedJoinDynamicStateError":
                    return new MismatchedJoinDynamicStateErrorXmlReader(unknownContentHandler);
                case "MismatchedRolePlayerDynamicStateError":
                    return new MismatchedRolePlayerDynamicStateErrorXmlReader(unknownContentHandler);
                case "NMinusOneError":
                    return new NMinusOneErrorXmlReader(unknownContentHandler);
                case "NotWellModeledSubsetAndMandatoryError":
                    return new NotWellModeledSubsetAndMandatoryErrorXmlReader(unknownContentHandler);
                case "ObjectifiedInstanceRequiredError":
                    return new ObjectifiedInstanceRequiredErrorXmlReader(unknownContentHandler);
                case "ObjectifyingInstanceRequiredError":
                    return new ObjectifyingInstanceRequiredErrorXmlReader(unknownContentHandler);
                case "ObjectTypeDuplicateNameError":
                    return new ObjectTypeDuplicateNameErrorXmlReader(unknownContentHandler);
                case "ObjectTypeRequiresPrimarySupertypeError":
                    return new ObjectTypeRequiresPrimarySupertypeErrorXmlReader(unknownContentHandler);
                case "ObjectUnifierMismatchedDynamicStateError":
                    return new ObjectUnifierMismatchedDynamicStateErrorXmlReader(unknownContentHandler);
                case "PartialJoinPathProjectionError":
                    return new PartialConstraintRoleSequenceJoinPathProjectionErrorXmlReader(unknownContentHandler);
                case "PartialFactTypeDerivationProjectionError":
                case "PartialQueryDerivationProjectionError":
                    return new PartialRoleSetDerivationProjectionErrorXmlReader(unknownContentHandler);
                case "PartialSubqueryParameterInputsError":
                    return new PartialSubqueryParameterInputsErrorXmlReader(unknownContentHandler);
                case "ObjectUnifierRequiresCompatibleObjectTypesError":
                    return new PathObjectUnifierRequiresCompatibleObjectTypesErrorXmlReader(unknownContentHandler);
                case "PathOuterJoinRequiresOptionalRoleError":
                    return new PathOuterJoinRequiresOptionalRoleErrorXmlReader(unknownContentHandler);
                case "PathRequiresRootObjectTypeError":
                    return new PathRequiresRootObjectTypeErrorXmlReader(unknownContentHandler);
                case "PathSameFactTypeRoleFollowsJoinError":
                    return new PathSameFactTypeRoleFollowsJoinErrorXmlReader(unknownContentHandler);
                case "PathStartRoleFollowsRootObjectTypeError":
                    return new PathStartRoleFollowsRootObjectTypeErrorXmlReader(unknownContentHandler);
                case "PopulationMandatoryError":
                    return new PopulationMandatoryErrorXmlReader(unknownContentHandler);
                case "PopulationUniquenessError":
                    return new PopulationUniquenessErrorXmlReader(unknownContentHandler);
                case "PreferredIdentifierRequiresMandatoryError":
                    return new PreferredIdentifierRequiresMandatoryErrorXmlReader(unknownContentHandler);
                case "ReadingRequiresUserModificationError":
                    return new ReadingRequiresUserModificationErrorXmlReader(unknownContentHandler);
                case "RecognizedPhraseDuplicateNameError":
                    return new RecognizedPhraseDuplicateNameErrorXmlReader(unknownContentHandler);
                case "RingConstraintTypeNotSpecifiedError":
                    return new RingConstraintTypeNotSpecifiedErrorXmlReader(unknownContentHandler);
                case "RolePlayerRequiredError":
                    return new RolePlayerRequiredErrorXmlReader(unknownContentHandler);
                case "FactTypeDerivationRequiresProjectionError":
                case "QueryDerivationRequiresProjectionError":
                    return new RoleProjectedDerivationRequiresProjectionErrorXmlReader(unknownContentHandler);
                case "SubqueryParameterInputCompatibilityError":
                    return new SubqueryParameterInputCompatibilityErrorXmlReader(unknownContentHandler);
                case "SupersetRoleOfSubtypeSubsetConstraintNotSubtypeError":
                    return new SupersetRoleOfSubtypeSubsetConstraintNotSubtypeErrorXmlReader(unknownContentHandler);
                case "TooFewEntityTypeRoleInstancesError":
                    return new TooFewEntityTypeRoleInstancesErrorXmlReader(unknownContentHandler);
                case "TooFewFactTypeRoleInstancesError":
                    return new TooFewFactTypeRoleInstancesErrorXmlReader(unknownContentHandler);
                case "TooFewReadingRolesError":
                    return new TooFewReadingRolesErrorXmlReader(unknownContentHandler);
                case "TooFewRoleSequencesError":
                    return new TooFewRoleSequencesErrorXmlReader(unknownContentHandler);
                case "TooManyReadingRolesError":
                    return new TooManyReadingRolesErrorXmlReader(unknownContentHandler);
                case "TooManyRoleSequencesError":
                    return new TooManyRoleSequencesErrorXmlReader(unknownContentHandler);
                case "ValueComparisonConstraintOperatorNotSpecifiedError":
                    return new ValueComparisonConstraintOperatorNotSpecifiedErrorXmlReader(unknownContentHandler);
                case "ValueComparisonRolesNotComparableError":
                    return new ValueComparisonRolesNotComparableErrorXmlReader(unknownContentHandler);
                case "ValueTypeDetachedError":
                    return new ValueConstraintValueTypeDetachedErrorXmlReader(unknownContentHandler);
                case "ValueRangeOutOfRangeError":
                    return new ValueRangeOutOfRangeErrorXmlReader(unknownContentHandler);
                case "ValueRangeOverlapError":
                    return new ValueRangeOverlapErrorXmlReader(unknownContentHandler);
                default:
                    return null;
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
