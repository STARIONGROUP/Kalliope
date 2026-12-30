// -------------------------------------------------------------------------------------------------
// <copyright file="ModelErrorTestFixture.cs" company="Starion Group S.A.">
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

namespace Kalliope.Xml.Tests
{
    using System;
    using System.Collections;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Xml.Linq;

    using Kalliope.Common;
    using Kalliope.Core;
    using Kalliope.Dal;
    using Kalliope.Xml.Readers;

    using Microsoft.Extensions.Logging;

    using Moq;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests that verify that the model errors are read, and that they are registered on the elements that have the error
    /// </summary>
    [TestFixture]
    public class ModelErrorTestFixture
    {
        /// <summary>
        /// The namespace of the ORM core schema
        /// </summary>
        private static readonly XNamespace Orm = "http://schemas.neumont.edu/ORM/2006-04/ORMCore";

        /// <summary>
        /// The namespace of an XML schema
        /// </summary>
        private static readonly XNamespace Xs = "http://www.w3.org/2001/XMLSchema";

        /// <summary>
        /// The <see cref="ILogger"/> that collects the content that is not supported
        /// </summary>
        private SkippedElementLogger logger;

        /// <summary>
        /// The cache that contains the ModelErrors model
        /// </summary>
        private ConcurrentDictionary<string, Lazy<ModelThing>> cache;

        /// <summary>
        /// Reads the ModelErrors model, which is not changed by the tests
        /// </summary>
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            this.logger = new SkippedElementLogger();
            this.cache = Synchronize(new Assembler(), Read("ModelErrors.orm", this.logger)).Cache;
        }

        /// <summary>
        /// Verifies that the ModelErrors model has every model error of the schema, with every element to which it can refer. The
        /// other tests are only complete when it does
        /// </summary>
        [Test]
        public void Verify_that_the_test_model_contains_every_error_of_the_schema()
        {
            var schema = LoadSchema();
            var complexTypes = schema.Elements(Xs + "complexType").ToDictionary(x => (string)x.Attribute("name"));

            var expected = complexTypes["ModelErrorsType"]
                .Descendants(Xs + "element")
                .Where(x => x.Attribute("name") != null)
                .SelectMany(x => complexTypes[(string)x.Attribute("type")]
                    .Descendants(Xs + "element")
                    .Select(y => $"{(string)x.Attribute("name")}/{(string)y.Attribute("name")}"));

            var actual = XDocument.Load(QueryPath("ModelErrors.orm"))
                .Descendants(Orm + "ModelErrors")
                .Elements()
                .SelectMany(x => x.Descendants().Select(y => $"{x.Name.LocalName}/{y.Name.LocalName}"));

            Assert.That(actual.Distinct(), Is.EquivalentTo(expected.Distinct()));
        }

        /// <summary>
        /// Verifies that every error is read and contained by the model
        /// </summary>
        [Test]
        public void Verify_that_every_error_is_contained_by_the_model()
        {
            var expected = XDocument.Load(QueryPath("ModelErrors.orm"))
                .Descendants(Orm + "ModelErrors")
                .Elements()
                .Select(x => ((string)x.Attribute("id"), (string)x.Attribute("Name")));

            var model = this.cache.Values.Select(x => x.Value).OfType<OrmModel>().Single();

            Assert.That(model.Errors.Select(x => (x.Id, x.ErrorText)), Is.EqualTo(expected));
            Assert.That(model.Errors.Select(x => x.ErrorState), Is.All.EqualTo(ModelErrorState.Error));
        }

        /// <summary>
        /// Verifies that an error has the expected type and is registered on the element that has the error. The expected properties are
        /// those of the relationships in the NORMA model
        /// </summary>
        /// <param name="errorIdentifier">
        /// The identifier of the error
        /// </param>
        /// <param name="errorType">
        /// The expected type of the error
        /// </param>
        /// <param name="ownerIdentifier">
        /// The identifier of the element that has the error
        /// </param>
        /// <param name="propertyName">
        /// The name of the property of the element that refers to the error, or null when NORMA no longer uses the error
        /// </param>
#pragma warning disable CS0618 // an existing file can contain the errors that NORMA no longer uses
        [TestCase("_ConstraintDuplicateNameError", typeof(ConstraintDuplicateNameError), "_Exclusion", "DuplicateNameError")]
        [TestCase("_ConstraintDuplicateNameError", typeof(ConstraintDuplicateNameError), "_Equality", "DuplicateNameError")]
        [TestCase("_ConstraintDuplicateNameError", typeof(ConstraintDuplicateNameError), "_Unique", "DuplicateNameError")]
        [TestCase("_ConstraintDuplicateNameError", typeof(ConstraintDuplicateNameError), "_Mandatory", "DuplicateNameError")]
        [TestCase("_ConstraintDuplicateNameError", typeof(ConstraintDuplicateNameError), "_AgeValues", "DuplicateNameError")]
        [TestCase("_ConstraintDuplicateNameError", typeof(ConstraintDuplicateNameError), "_Cardinality", "DuplicateNameError")]
        [TestCase("_ObjectTypeDuplicateNameError", typeof(ObjectTypeDuplicateNameError), "_Person", "DuplicateNameError")]
        [TestCase("_ObjectTypeDuplicateNameError", typeof(ObjectTypeDuplicateNameError), "_Country", "DuplicateNameError")]
        [TestCase("_RecognizedPhraseDuplicateNameError", typeof(RecognizedPhraseDuplicateNameError), "_Phrase1", "DuplicateNameError")]
        [TestCase("_RecognizedPhraseDuplicateNameError", typeof(RecognizedPhraseDuplicateNameError), "_Phrase2", "DuplicateNameError")]
        [TestCase("_GeneralRuleDuplicateNameError", typeof(GeneralRuleDuplicateNameError), "_Rule1", "DuplicateNameError")]
        [TestCase("_GeneralRuleDuplicateNameError", typeof(GeneralRuleDuplicateNameError), "_Rule2", "DuplicateNameError")]
        [TestCase("_FunctionDuplicateNameError", typeof(FunctionDuplicateNameError), "_AverageFunction", "DuplicateNameError")]
        [TestCase("_FunctionDuplicateNameError", typeof(FunctionDuplicateNameError), "_GreaterFunction", "DuplicateNameError")]
        [TestCase("_GroupDuplicateNameError", typeof(ElementGroupingDuplicateNameError), "_Group1", "DuplicateNameError")]
        [TestCase("_GroupDuplicateNameError", typeof(ElementGroupingDuplicateNameError), "_Group2", "DuplicateNameError")]
        [TestCase("_GroupMembershipContradictionError", typeof(ElementGroupingMembershipContradictionError), "_Group1", "MembershipContradictionErrors")]
        [TestCase("_DuplicateReadingSignatureError", typeof(DuplicateReadingSignatureError), "_Reading1", "DuplicateSignatureError")]
        [TestCase("_DuplicateReadingSignatureError", typeof(DuplicateReadingSignatureError), "_Reading2", "DuplicateSignatureError")]
        [TestCase("_ExternalConstraintRoleSequenceArityMismatchError", typeof(ExternalConstraintRoleSequenceArityMismatchError), "_Exclusion", "ArityMismatchError")]
        [TestCase("_FactTypeRequiresInternalUniquenessConstraintError", typeof(FactTypeRequiresInternalUniquenessConstraintError), "_HasAge", "InternalUniquenessConstraintRequiredError")]
        [TestCase("_FactTypeRequiresReadingError", typeof(FactTypeRequiresReadingError), "_HasAge", "ReadingRequiredError")]
        [TestCase("_TooFewEntityTypeRoleInstancesError", typeof(TooFewEntityTypeRoleInstancesError), "_Netherlands", "TooFewEntityTypeRoleInstancesError")]
        [TestCase("_TooFewFactTypeRoleInstancesError", typeof(TooFewFactTypeRoleInstancesError), "_AgeInstance", "TooFewFactTypeRoleInstancesError")]
        [TestCase("_TooFewReadingRolesError", typeof(TooFewReadingRolesError), "_Reading1", "TooFewRolesError")]
        [TestCase("_ReadingRequiresUserModificationError", typeof(ReadingRequiresUserModificationError), "_Reading1", "RequiresUserModificationError")]
        [TestCase("_TooFewRoleSequencesError.SetComparisonConstraint", typeof(TooFewRoleSequencesError), "_Exclusion", "TooFewRoleSequencesError")]
        [TestCase("_TooFewRoleSequencesError.SetConstraint", typeof(TooFewRoleSequencesError), "_Unique", "TooFewRoleSequencesError")]
        [TestCase("_TooManyReadingRolesError", typeof(TooManyReadingRolesError), "_Reading1", "TooManyRolesError")]
        [TestCase("_TooManyRoleSequencesError.SetComparisonConstraint", typeof(TooManyRoleSequencesError), "_Exclusion", "TooManyRoleSequencesError")]
        [TestCase("_TooManyRoleSequencesError.SetConstraint", typeof(TooManyRoleSequencesError), "_Unique", "TooManyRoleSequencesError")]
        [TestCase("_DataTypeNotSpecifiedError", typeof(DataTypeNotSpecifiedError), "_AgeDataType", "DataTypeNotSpecifiedError")]
        [TestCase("_NMinusOneError", typeof(NMinusOneError), "_Unique", "NMinusOneError")]
        [TestCase("_CompatibleRolePlayerTypeError.SetComparisonConstraint", typeof(CompatibleRolePlayerTypeError), "_Exclusion", "CompatibleRolePlayerTypeErrors")]
        [TestCase("_CompatibleRolePlayerTypeError.SetConstraint", typeof(CompatibleRolePlayerTypeError), "_Unique", "CompatibleRolePlayerTypeError")]
        [TestCase("_SupersetRoleOfSubtypeSubsetConstraintNotSubtypeError", typeof(SupersetRoleOfSubtypeSubsetConstraintNotSubtypeError), "_Subset", "SupersetRoleOfSubtypeSubsetConstraintNotSubtypeError")]
        [TestCase("_JoinPathRequiredError", typeof(JoinPathRequiredError), "_Exclusion.Sequence1", "JoinPathRequiredError")]
        [TestCase("_RolePlayerRequiredError", typeof(RolePlayerRequiredError), "_HasAge.Age", "RolePlayerRequiredError")]
        [TestCase("_EqualityImpliedByMandatoryError", typeof(EqualityOrSubsetImpliedByMandatoryError), "_OtherEquality", "EqualityOrSubsetImpliedByMandatoryError")]
        [TestCase("_EntityTypeRequiresReferenceSchemeError", typeof(EntityTypeRequiresReferenceSchemeError), "_Country", "ReferenceSchemeError")]
        [TestCase("_FrequencyConstraintMinMaxError", typeof(FrequencyConstraintMinMaxError), "_Frequency", "FrequencyConstraintMinMaxError")]
        [TestCase("_FrequencyConstraintExactlyOneError", typeof(FrequencyConstraintExactlyOneError), "_Frequency", "FrequencyConstraintExactlyOneError")]
        [TestCase("_FrequencyConstraintNonRestrictiveRangeError", typeof(FrequencyConstraintNonRestrictiveRangeError), "_Frequency", "FrequencyConstraintNonRestrictiveRangeError")]
        [TestCase("_FrequencyConstraintContradictsInternalUniquenessConstraintError", typeof(FrequencyConstraintContradictsInternalUniquenessConstraintError), "_Frequency", null)]
        [TestCase("_FrequencyConstraintContradictsInternalUniquenessConstraintError", typeof(FrequencyConstraintContradictsInternalUniquenessConstraintError), "_HasAge", null)]
        [TestCase("_FrequencyConstraintViolatedByUniquenessConstraintError", typeof(FrequencyConstraintViolatedByUniquenessConstraintError), "_Frequency", "FrequencyConstraintViolatedByUniquenessConstraintError")]
        [TestCase("_MinValueMismatchError", typeof(MinValueMismatchError), "_AgeRange", "MinValueMismatchError")]
        [TestCase("_MaxValueMismatchError", typeof(MaxValueMismatchError), "_AgeRange", "MaxValueMismatchError")]
        [TestCase("_ValueRangeOutOfRangeError", typeof(ValueRangeOutOfRangeError), "_AgeRange", "OutOfRangeError")]
        [TestCase("_CardinalityRangeOverlapError", typeof(CardinalityRangeOverlapError), "_Cardinality", "CardinalityRangeOverlapError")]
        [TestCase("_ValueRangeOverlapError", typeof(ValueRangeOverlapError), "_AgeValues", "ValueRangeOverlapError")]
        [TestCase("_ValueTypeDetachedError", typeof(ValueConstraintValueTypeDetachedError), "_AgeValues", "ValueTypeDetachedError")]
        [TestCase("_RingConstraintTypeNotSpecifiedError", typeof(RingConstraintTypeNotSpecifiedError), "_Ring", "RingConstraintTypeNotSpecifiedError")]
        [TestCase("_ValueComparisonConstraintOperatorNotSpecifiedError", typeof(ValueComparisonConstraintOperatorNotSpecifiedError), "_ValueComparison", "OperatorNotSpecifiedError")]
        [TestCase("_ValueComparisonRolesNotComparableError", typeof(ValueComparisonRolesNotComparableError), "_ValueComparison", "RolesNotComparableError")]
        [TestCase("_ImplicationError.SetComparisonConstraint", typeof(ImplicationError), "_Exclusion", "ImplicationError")]
        [TestCase("_ImplicationError.SetConstraint", typeof(ImplicationError), "_Unique", "ImplicationError")]
        [TestCase("_SubsetConstraintImpliedByMandatoryConstraintsError", typeof(EqualityOrSubsetImpliedByMandatoryError), "_Subset", "EqualityOrSubsetImpliedByMandatoryError")]
        [TestCase("_EqualityConstraintImpliedByMandatoryConstraintsError", typeof(EqualityOrSubsetImpliedByMandatoryError), "_Equality", "EqualityOrSubsetImpliedByMandatoryError")]
        [TestCase("_ExclusionContradictsMandatoryError", typeof(ExclusionContradictsMandatoryError), "_Mandatory", "ExclusionContradictsMandatoryError")]
        [TestCase("_ExclusionContradictsMandatoryError", typeof(ExclusionContradictsMandatoryError), "_Exclusion", "ExclusionContradictsMandatoryError")]
        [TestCase("_NotWellModeledSubsetAndMandatoryError", typeof(NotWellModeledSubsetAndMandatoryError), "_Mandatory", "NotWellModeledSubsetAndMandatoryError")]
        [TestCase("_NotWellModeledSubsetAndMandatoryError", typeof(NotWellModeledSubsetAndMandatoryError), "_Subset", "NotWellModeledSubsetAndMandatoryError")]
        [TestCase("_ImpliedInternalUniquenessConstraintError", typeof(ImpliedInternalUniquenessConstraintError), "_HasAge", "ImpliedInternalUniquenessConstraintError")]
        [TestCase("_ObjectTypeRequiresPrimarySupertypeError", typeof(ObjectTypeRequiresPrimarySupertypeError), "_Person", null)]
        [TestCase("_PreferredIdentifierRequiresMandatoryError", typeof(PreferredIdentifierRequiresMandatoryError), "_Person", "PreferredIdentifierRequiresMandatoryError")]
        [TestCase("_CompatibleSupertypesError", typeof(CompatibleSupertypesError), "_Person", "CompatibleSupertypesError")]
        [TestCase("_ObjectifyingInstanceRequiredError", typeof(ObjectifyingInstanceRequiredError), "_AgeInstance", "ObjectifyingInstanceRequiredError")]
        [TestCase("_ObjectifiedInstanceRequiredError.EntityTypeInstance", typeof(ObjectifiedInstanceRequiredError), "_Netherlands", "ObjectifiedInstanceRequiredError")]
        [TestCase("_ObjectifiedInstanceRequiredError.EntityTypeSubtypeInstance", typeof(ObjectifiedInstanceRequiredError), "_AdultInstance", "ObjectifiedInstanceRequiredError")]
        [TestCase("_CompatibleValueTypeInstanceValueError", typeof(CompatibleValueTypeInstanceValueError), "_Eighty", "CompatibleValueTypeInstanceValueError")]
        [TestCase("_PopulationMandatoryError", typeof(PopulationMandatoryError), "_Netherlands", "PopulationMandatoryErrors")]
        [TestCase("_PopulationMandatoryError", typeof(PopulationMandatoryError), "_Mandatory", "PopulationMandatoryErrors")]
        [TestCase("_PopulationUniquenessError", typeof(PopulationUniquenessError), "_AgeInstance.Age", "PopulationUniquenessError")]
        [TestCase("_PopulationUniquenessError", typeof(PopulationUniquenessError), "_Netherlands.Age", "PopulationUniquenessError")]
        [TestCase("_ExclusionContradictsEqualityError", typeof(ExclusionContradictsEqualityError), "_Exclusion", "ContradictionError")]
        [TestCase("_ExclusionContradictsEqualityError", typeof(ExclusionContradictsEqualityError), "_Exclusion", "ExclusionContradictsEqualityError")]
        [TestCase("_ExclusionContradictsEqualityError", typeof(ExclusionContradictsEqualityError), "_Equality", "ContradictionError")]
        [TestCase("_ExclusionContradictsEqualityError", typeof(ExclusionContradictsEqualityError), "_Equality", "ExclusionContradictsEqualityError")]
        [TestCase("_ExclusionContradictsSubsetError", typeof(ExclusionContradictsSubsetError), "_Exclusion", "ContradictionError")]
        [TestCase("_ExclusionContradictsSubsetError", typeof(ExclusionContradictsSubsetError), "_Exclusion", "ExclusionContradictsSubsetError")]
        [TestCase("_ExclusionContradictsSubsetError", typeof(ExclusionContradictsSubsetError), "_Subset", "ContradictionError")]
        [TestCase("_ExclusionContradictsSubsetError", typeof(ExclusionContradictsSubsetError), "_Subset", "ExclusionContradictsSubsetError")]
        [TestCase("_PathRequiresRootObjectTypeError.RolePath", typeof(PathRequiresRootObjectTypeError), "_RolePath", "RootObjectTypeRequiredError")]
        [TestCase("_PathRequiresRootObjectTypeError.SubPath", typeof(PathRequiresRootObjectTypeError), "_SubPath1", "RootObjectTypeRequiredError")]
        [TestCase("_PathStartRoleFollowsRootObjectTypeError", typeof(PathStartRoleFollowsRootObjectTypeError), "_Path1", null)]
        [TestCase("_JoinedPathRoleRequiresCompatibleRolePlayerError", typeof(JoinedPathRoleRequiresCompatibleRolePlayerError), "_Path1", "JoinCompatibilityError")]
        [TestCase("_CorrelatedPathRoleRequiresCompatibleRolePlayerError", typeof(CorrelatedPathRoleRequiresCompatibleRolePlayerError), "_Path1", null)]
        [TestCase("_ObjectUnifierRequiresCompatibleObjectTypesError", typeof(PathObjectUnifierRequiresCompatibleObjectTypesError), "_Unifier", "CompatibilityError")]
        [TestCase("_PathSameFactTypeRoleFollowsJoinError", typeof(PathSameFactTypeRoleFollowsJoinError), "_Path1", "SameFactTypeRoleWithoutJoinError")]
        [TestCase("_PathOuterJoinRequiresOptionalRoleError", typeof(PathOuterJoinRequiresOptionalRoleError), "_Path1", "MandatoryOuterJoinError")]
        [TestCase("_PartialSubqueryParameterInputsError", typeof(PartialSubqueryParameterInputsError), "_Path1", "PartialSubqueryInputsError")]
        [TestCase("_SubqueryParameterInputCompatibilityError", typeof(SubqueryParameterInputCompatibilityError), "_InputFromRoot", "IncompatibleInputError")]
        [TestCase("_CalculatedPathValueRequiresAggregationContextError", typeof(CalculatedPathValueRequiresAggregationContextError), "_Average", "AggregationContextRequiredError")]
        [TestCase("_CalculatedPathValueRequiresFunctionError", typeof(CalculatedPathValueRequiresFunctionError), "_Average", "FunctionRequiredError")]
        [TestCase("_CalculatedPathValueMustBeConsumedError", typeof(CalculatedPathValueMustBeConsumedError), "_Average", "ConsumptionRequiredError")]
        [TestCase("_CalculatedPathValueParameterBindingError", typeof(CalculatedPathValueParameterBindingError), "_Average", "ParameterBindingErrors")]
        [TestCase("_FactTypeDerivationRequiresProjectionError", typeof(RoleProjectedDerivationRequiresProjectionError), "_AveragePath", "ProjectionRequiredError")]
        [TestCase("_QueryDerivationRequiresProjectionError", typeof(RoleProjectedDerivationRequiresProjectionError), "_QueryPath", "ProjectionRequiredError")]
        [TestCase("_PartialFactTypeDerivationProjectionError", typeof(PartialRoleSetDerivationProjectionError), "_Projection", "PartialProjectionError")]
        [TestCase("_PartialQueryDerivationProjectionError", typeof(PartialRoleSetDerivationProjectionError), "_QueryProjection", "PartialProjectionError")]
        [TestCase("_JoinPathRequiresProjectionError", typeof(ConstraintRoleSequenceJoinPathRequiresProjectionError), "_JoinPath", "ProjectionRequiredError")]
        [TestCase("_PartialJoinPathProjectionError", typeof(PartialConstraintRoleSequenceJoinPathProjectionError), "_JoinProjection", "PartialProjectionError")]
        [TestCase("_DerivedFactTypeRoleProjectionCompatibilityError", typeof(DerivedRoleRequiresCompatibleProjectionError), "_AgeProjection", "IncompatibleProjectionError")]
        [TestCase("_QueryRoleProjectionCompatibilityError", typeof(DerivedRoleRequiresCompatibleProjectionError), "_QueryRoleProjection", "IncompatibleProjectionError")]
        [TestCase("_JoinedConstraintRoleProjectionCompatibilityError", typeof(ConstraintRoleRequiresCompatibleJoinPathProjectionError), "_JoinProjection1", "IncompatibleProjectionError")]
        [TestCase("_DynamicRuleRequiresEventAndActionError", typeof(DynamicRuleRequiresEventAndActionError), "_Rule1", "RequiresEventAndActionError")]
        [TestCase("_DynamicRuleNoDisjunctiveOrNegatedActionError", typeof(DynamicRuleNoDisjunctiveOrNegatedActionError), "_Rule1", "NoDisjunctiveOrNegatedActionError")]
        [TestCase("_DynamicRuleDisjunctionRequiresPositiveEventError", typeof(DynamicRuleDisjunctionRequiresPositiveEventError), "_Rule1", "DisjunctionRequiresPositiveEventError")]
        [TestCase("_MismatchedJoinDynamicStateError", typeof(MismatchedJoinDynamicStateError), "_Path1", "MismatchedJoinDynamicStateError")]
        [TestCase("_MismatchedRolePlayerDynamicStateError", typeof(MismatchedRolePlayerDynamicStateError), "_Path1", "MismatchedRolePlayerDynamicStateError")]
        [TestCase("_DynamicAddFactTypeUnboundRolesError", typeof(DynamicAddFactTypeUnboundRolesError), "_Path1", "DynamicAddFactTypeUnboundRolesError")]
        [TestCase("_DynamicActionRoleUndeclaredObjectError", typeof(DynamicActionRoleUndeclaredObjectError), "_Path1", "DynamicActionRoleUndeclaredObjectError")]
        [TestCase("_ObjectUnifierMismatchedDynamicStateError", typeof(ObjectUnifierMismatchedDynamicStateError), "_Unifier", "MismatchedDynamicStateError")]
        [TestCase("_DynamicObjectAddPartialIdentifierError.PathedRole", typeof(DynamicObjectAddPartialIdentifierError), "_Path1", "DynamicObjectAddPartialIdentifierError")]
        [TestCase("_DynamicObjectAddPartialIdentifierError.PathRoot", typeof(DynamicObjectAddPartialIdentifierError), "_Root", "DynamicObjectAddPartialIdentifierError")]
        [TestCase("_DynamicObjectAddPartialIdentifierError.ObjectUnifier", typeof(DynamicObjectAddPartialIdentifierError), "_Unifier", "DynamicObjectAddPartialIdentifierError")]
        [TestCase("_DynamicObjectificationAddRequiresLinkFactTypesError", typeof(DynamicObjectificationAddRequiresLinkFactTypesError), "_Path1", "DynamicObjectificationAddRequiresLinkFactTypesError")]
        [TestCase("_DefaultValueMismatchError.Role", typeof(DefaultValueMismatchError), "_HasAge.Age", "DefaultValueMismatchError")]
        [TestCase("_DefaultValueMismatchError.ValueType", typeof(DefaultValueMismatchError), "_Age", "DefaultValueMismatchError")]
        [TestCase("_DefaultValueOutOfRangeError.Role", typeof(DefaultValueOutOfRangeError), "_HasAge.Age", "DefaultValueOutOfRangeError")]
        [TestCase("_DefaultValueOutOfRangeError.ValueType", typeof(DefaultValueOutOfRangeError), "_Age", "DefaultValueOutOfRangeError")]
        [TestCase("_DefaultValueValueTypeDetachedError", typeof(DefaultValueValueTypeDetachedError), "_HasAge.Age", "DefaultValueValueTypeDetachedError")]
#pragma warning restore CS0618
        public void Verify_that_an_error_is_registered_on_the_element_that_has_it(string errorIdentifier, Type errorType, string ownerIdentifier, string propertyName)
        {
            var error = this.cache[errorIdentifier].Value;
            var owner = (OrmModelElement)this.cache[ownerIdentifier].Value;

            Assert.That(error, Is.TypeOf(errorType));
            Assert.That(owner.AssociatedModelErrors.Count(x => x == error), Is.EqualTo(1));

            if (propertyName == null)
            {
                return;
            }

            var value = owner.GetType().GetProperty(propertyName)?.GetValue(owner);

            Assert.That(value is IEnumerable values ? values.Cast<object>() : new[] { value }, Has.Member(error));
        }

        /// <summary>
        /// Verifies that the properties of the errors themselves are read
        /// </summary>
        [Test]
        public void Verify_that_the_properties_of_an_error_are_read()
        {
            var bindingError = (CalculatedPathValueParameterBindingError)this.cache["_CalculatedPathValueParameterBindingError"].Value;
            var contradictionError = (ElementGroupingMembershipContradictionError)this.cache["_GroupMembershipContradictionError"].Value;

            Assert.That(((CompatibleRolePlayerTypeError)this.cache["_CompatibleRolePlayerTypeError.SetComparisonConstraint"].Value).Column, Is.EqualTo(1));
            Assert.That(((CompatibleRolePlayerTypeError)this.cache["_CompatibleRolePlayerTypeError.SetConstraint"].Value).Column, Is.EqualTo(0));
            Assert.That(bindingError.Parameter, Is.SameAs(this.cache["_AverageParameter"].Value));
            Assert.That(contradictionError.Element, Is.SameAs(this.cache["_Person"].Value));
        }

        /// <summary>
        /// Verifies that all errors and all references to the elements that have them are supported
        /// </summary>
        [Test]
        public void Verify_that_the_model_has_no_unsupported_content()
        {
            Assert.That(this.logger.SkippedElements, Is.Empty);
        }

        /// <summary>
        /// Verifies that an error in a file that is written by NORMA is read
        /// </summary>
        [Test]
        public void Verify_that_the_errors_of_a_sample_model_are_read()
        {
            var fileName = Path.Combine("NORMA", "TestSuites", "TestSample", "ConstraintContradictionTests", "ConstraintContradictionTests.ConstContradictTests_1a.Load.orm");
            var modelThings = Synchronize(new Assembler(), Read(fileName, new SkippedElementLogger())).Cache.Values.Select(x => x.Value).ToList();

            var error = modelThings.OfType<ExclusionContradictsEqualityError>().Single();

            Assert.That(error.ErrorText, Is.EqualTo("Constraints 'ExclusionConstraint1' and 'EqualityConstraint1' in model 'ORMModel1' are in a state of contradiction."));
            Assert.That(modelThings.OfType<ExclusionConstraint>().Single().ExclusionContradictsEqualityError, Is.SameAs(error));
            Assert.That(modelThings.OfType<EqualityConstraint>().Single().ContradictionError, Is.EqualTo(new[] { error }));
        }

        /// <summary>
        /// Verifies that the references of a recognized phrase error are also read from the element that NORMA writes, which is not
        /// the element in the schema
        /// </summary>
        [Test]
        public void Verify_that_the_element_that_NORMA_writes_for_recognized_phrases_is_read()
        {
            var modelThings = ReadModel(
                "<orm:ModelErrors><orm:RecognizedPhraseDuplicateNameError id=\"_E\" Name=\"\"><orm:Objects><orm:RecognizedPhrase ref=\"_P\"/></orm:Objects></orm:RecognizedPhraseDuplicateNameError></orm:ModelErrors>"
                + "<orm:RecognizedPhrases><orm:RecognizedPhrase id=\"_P\" Name=\"\"/></orm:RecognizedPhrases>",
                true);

            Assert.That(modelThings.OfType<DTO.RecognizedPhrase>().Single().DuplicateNameError, Is.EqualTo("_E"));
        }

        /// <summary>
        /// Verifies that an error that refers to the same element twice is registered once
        /// </summary>
        [Test]
        public void Verify_that_an_error_is_registered_once_on_an_element()
        {
            var modelThings = ReadModel(
                "<orm:Facts><orm:Fact id=\"_F\"/></orm:Facts>"
                + "<orm:ModelErrors><orm:FactTypeRequiresReadingError id=\"_E\" Name=\"\"><orm:Fact ref=\"_F\"/><orm:Fact ref=\"_F\"/></orm:FactTypeRequiresReadingError></orm:ModelErrors>",
                true);

            Assert.That(modelThings.OfType<DTO.FactType>().Single().AssociatedModelErrors, Is.EqualTo(new[] { "_E" }));
        }

        /// <summary>
        /// Verifies that a reference to an element that does not exist or that cannot have the error, and an element that is not part of
        /// an error, are reported, and that the error itself is read
        /// </summary>
        /// <param name="content">
        /// The XML content of the error
        /// </param>
        /// <param name="expected">
        /// The name of the element that is expected to be reported
        /// </param>
        [TestCase("<orm:Fact ref=\"_Unknown\"/>", "orm:Fact")]
        [TestCase("<orm:Fact/>", "orm:Fact")]
        [TestCase("<orm:Fact ref=\"_P\"/>", "orm:Fact")]
        [TestCase("<orm:Role ref=\"_P\"/>", "orm:Role")]
        [TestCase("<orm:Constraints/>", "orm:Constraints")]
        [TestCase("<orm:Fact ref=\"_F\"><orm:Parameter ref=\"_P\"/></orm:Fact>", "orm:Parameter")]
        public void Verify_that_content_of_an_error_that_is_not_supported_is_reported(string content, string expected)
        {
            var xml = "<orm:Facts><orm:Fact id=\"_F\"/></orm:Facts>"
                + $"<orm:ModelErrors><orm:FactTypeRequiresReadingError id=\"_E\" Name=\"text\">{content}</orm:FactTypeRequiresReadingError></orm:ModelErrors>"
                + "<orm:RecognizedPhrases><orm:RecognizedPhrase id=\"_P\" Name=\"\"/></orm:RecognizedPhrases>";

            var skippedElementLogger = new SkippedElementLogger();
            var modelThings = ReadModel(xml, false, skippedElementLogger);

            Assert.That(skippedElementLogger.SkippedElements.Select(x => x.Name), Is.EqualTo(new[] { expected }));
            Assert.That(modelThings.OfType<DTO.FactTypeRequiresReadingError>().Single().ErrorText, Is.EqualTo("text"));
            Assert.That(modelThings.OfType<DTO.OrmModel>().Single().Errors, Is.EqualTo(new[] { "_E" }));
            Assert.That(() => ReadModel(xml, true), Throws.TypeOf<NotSupportedException>().With.Message.Contains(expected));
        }

        /// <summary>
        /// Verifies that an error that is resolved is deleted when the model is synchronized again
        /// </summary>
        [Test]
        public void Verify_that_an_error_that_is_resolved_is_deleted()
        {
            var assembler = Synchronize(new Assembler(), Read("ModelErrors.orm", new SkippedElementLogger()));
            var modelThings = Read("ModelErrors.orm", new SkippedElementLogger());

            var factType = modelThings.OfType<DTO.FactType>().Single(x => x.Id == "_HasAge");
            factType.ReadingRequiredError = null;
            factType.AssociatedModelErrors.Remove("_FactTypeRequiresReadingError");
            modelThings.OfType<DTO.OrmModel>().Single().Errors.Remove("_FactTypeRequiresReadingError");
            modelThings.RemoveAll(x => x.Id == "_FactTypeRequiresReadingError");

            var synchronizedCache = Synchronize(assembler, modelThings).Cache;
            var synchronizedFactType = (FactType)synchronizedCache["_HasAge"].Value;

            Assert.That(synchronizedCache.ContainsKey("_FactTypeRequiresReadingError"), Is.False);
            Assert.That(synchronizedFactType.ReadingRequiredError, Is.Null);
            Assert.That(synchronizedFactType.InternalUniquenessConstraintRequiredError, Is.Not.Null);
            Assert.That(synchronizedFactType.AssociatedModelErrors.Select(x => x.Id), Has.No.Member("_FactTypeRequiresReadingError"));
        }

        /// <summary>
        /// Loads the schema that is used to validate the core of an ORM model
        /// </summary>
        /// <returns>
        /// The root element of the schema
        /// </returns>
        private static XElement LoadSchema()
        {
            var assembly = typeof(OrmXmlReader).Assembly;
            var name = assembly.GetManifestResourceNames().Single(x => x.EndsWith("ORM2Core.xsd", StringComparison.Ordinal));

            using (var stream = assembly.GetManifestResourceStream(name))
            {
                return XDocument.Load(stream).Root;
            }
        }

        /// <summary>
        /// Queries the path of a test model
        /// </summary>
        /// <param name="fileName">
        /// The path of the file in the Data directory
        /// </param>
        /// <returns>
        /// The full path
        /// </returns>
        private static string QueryPath(string fileName)
        {
            return Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", fileName);
        }

        /// <summary>
        /// Reads a test model
        /// </summary>
        /// <param name="fileName">
        /// The path of the file in the Data directory
        /// </param>
        /// <param name="logger">
        /// The <see cref="ILogger"/> that is used by the reader
        /// </param>
        /// <returns>
        /// The DTOs
        /// </returns>
        private static List<DTO.ModelThing> Read(string fileName, ILogger logger)
        {
            return new OrmXmlReader(CreateLoggerFactory(logger)).Read(QueryPath(fileName)).ToList();
        }

        /// <summary>
        /// Reads a model that has the provided content
        /// </summary>
        /// <param name="content">
        /// The XML content of the ORMModel element
        /// </param>
        /// <param name="strict">
        /// a value indicating whether content that is not supported causes an exception
        /// </param>
        /// <param name="logger">
        /// The <see cref="ILogger"/> that is used by the reader
        /// </param>
        /// <returns>
        /// The DTOs
        /// </returns>
        private static List<DTO.ModelThing> ReadModel(string content, bool strict, ILogger logger = null)
        {
            var xml = "<ormRoot:ORM2 xmlns:orm=\"http://schemas.neumont.edu/ORM/2006-04/ORMCore\" xmlns:ormRoot=\"http://schemas.neumont.edu/ORM/2006-04/ORMRoot\">"
                + $"<orm:ORMModel id=\"_M\" Name=\"\">{content}</orm:ORMModel></ormRoot:ORM2>";

            var reader = new OrmXmlReader(CreateLoggerFactory(logger ?? new SkippedElementLogger())) { Strict = strict };

            using (var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(xml)))
            {
                return reader.Read(stream).ToList();
            }
        }

        /// <summary>
        /// Creates an <see cref="ILoggerFactory"/> that provides the <paramref name="logger"/>
        /// </summary>
        /// <param name="logger">
        /// The <see cref="ILogger"/> that is provided
        /// </param>
        /// <returns>
        /// The <see cref="ILoggerFactory"/>
        /// </returns>
        private static ILoggerFactory CreateLoggerFactory(ILogger logger)
        {
            var loggerFactory = new Mock<ILoggerFactory>();
            loggerFactory.Setup(x => x.CreateLogger(It.IsAny<string>())).Returns(logger);

            return loggerFactory.Object;
        }

        /// <summary>
        /// Synchronizes the cache of an <see cref="Assembler"/>
        /// </summary>
        /// <param name="assembler">
        /// The <see cref="Assembler"/>
        /// </param>
        /// <param name="modelThings">
        /// The DTOs
        /// </param>
        /// <returns>
        /// The <paramref name="assembler"/>
        /// </returns>
        private static Assembler Synchronize(Assembler assembler, IEnumerable<DTO.ModelThing> modelThings)
        {
            assembler.Synchronize(modelThings);

            return assembler;
        }
    }
}
