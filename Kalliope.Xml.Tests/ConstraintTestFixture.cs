// -------------------------------------------------------------------------------------------------
// <copyright file="ConstraintTestFixture.cs" company="Starion Group S.A.">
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
    using System.Collections.Generic;
    using System.Linq;

    using Kalliope.Common;
    using Kalliope.Core;
    using Kalliope.CustomProperties;
    using Kalliope.Dal;

    using NUnit.Framework;

    using ValueType = Kalliope.Core.ValueType;

    /// <summary>
    /// Suite of tests that verify that the constraints are read
    /// </summary>
    [TestFixture]
    public class ConstraintTestFixture
    {
        /// <summary>
        /// The names of the XML elements of the constraints that have a single role sequence
        /// </summary>
        private static readonly string[] SetConstraints =
        {
            "FrequencyConstraint", "MandatoryConstraint", "RingConstraint", "UniquenessConstraint", "ValueComparisonConstraint"
        };

        /// <summary>
        /// The names of the XML elements of the constraints that compare role sequences
        /// </summary>
        private static readonly string[] SetComparisonConstraints =
        {
            "EqualityConstraint", "ExclusionConstraint", "SubsetConstraint"
        };

        /// <summary>
        /// The XML elements that every constraint can contain
        /// </summary>
        private const string CommonElements = "<orm:Definitions><orm:Definition id='_D'><orm:Text>A definition</orm:Text></orm:Definition></orm:Definitions>"
                                              + "<orm:Notes><orm:Note id='_N'><orm:Text>A note</orm:Text></orm:Note></orm:Notes>";

        /// <summary>
        /// The XML element with a custom property, which every constraint can contain
        /// </summary>
        private const string Extensions = "<orm:Extensions><cp:CustomProperty id='_P' value='A value'><cp:Definition ref='_PD'/></cp:CustomProperty></orm:Extensions>";

        /// <summary>
        /// Verifies that the modality, definition, note and custom properties of a constraint in the model are read
        /// </summary>
        /// <param name="element">
        /// The name of the XML element of the constraint
        /// </param>
        [TestCaseSource(nameof(SetConstraints))]
        [TestCaseSource(nameof(SetComparisonConstraints))]
        public void Verify_that_the_common_properties_of_a_constraint_are_read(string element)
        {
            var assembler = ReadConstraints($"<orm:{element} id='_C' Name='Constraint1' Modality='Deontic'>{CommonElements}{Extensions}</orm:{element}>");

            var constraint = assembler.Cache["_C"].Value;

            Assert.That(constraint.GetType().Name, Is.EqualTo(element));
            VerifyCommonProperties((dynamic)constraint);
        }

        /// <summary>
        /// Verifies that a constraint in the model is alethic when the file does not contain a modality
        /// </summary>
        /// <param name="element">
        /// The name of the XML element of the constraint
        /// </param>
        [TestCaseSource(nameof(SetConstraints))]
        [TestCaseSource(nameof(SetComparisonConstraints))]
        public void Verify_that_a_constraint_is_alethic_by_default(string element)
        {
            var assembler = ReadConstraints($"<orm:{element} id='_C' Name='Constraint1'/>");

            Assert.That(((dynamic)assembler.Cache["_C"].Value).Modality, Is.EqualTo(ConstraintModality.Alethic));
        }

        /// <summary>
        /// Verifies that the modality, definition, note and custom properties of a value constraint are read
        /// </summary>
        [Test]
        public void Verify_that_the_common_properties_of_a_value_constraint_are_read()
        {
            var assembler = OrmContentReader.Read("<orm:ORMModel id='_M'><orm:Objects><orm:ValueType id='_V' Name='Code'><orm:ValueRestriction>"
                                                  + $"<orm:ValueConstraint id='_C' Name='ValueConstraint1' Modality='Deontic'>{CommonElements}{Extensions}</orm:ValueConstraint>"
                                                  + "</orm:ValueRestriction></orm:ValueType></orm:Objects></orm:ORMModel>");

            var valueConstraint = (ValueConstraint)assembler.Cache["_C"].Value;

            VerifyCommonProperties(valueConstraint);
        }

        /// <summary>
        /// Verifies that the bounds of a value range are read, both as they were entered and in the culture-invariant form
        /// </summary>
        [Test]
        public void Verify_that_a_value_range_is_read()
        {
            var assembler = OrmContentReader.Read("<orm:ORMModel id='_M'><orm:Objects><orm:ValueType id='_V' Name='Code'><orm:ValueRestriction>"
                                                  + "<orm:ValueConstraint id='_C' Name='ValueConstraint1'><orm:ValueRanges>"
                                                  + "<orm:ValueRange id='_R1' MinValue='1,5' MaxValue='2,5' MinInclusion='Open' MaxInclusion='Closed' InvariantMinValue='1.5' InvariantMaxValue='2.5'/>"
                                                  + "<orm:ValueRange id='_R2' MinValue='A' MaxValue='A'/>"
                                                  + "</orm:ValueRanges></orm:ValueConstraint></orm:ValueRestriction></orm:ValueType></orm:Objects></orm:ORMModel>");

            var valueType = (ValueType)assembler.Cache["_V"].Value;
            var valueRanges = valueType.ValueConstraint.ValueRanges;

            Assert.That(valueRanges.Select(x => x.Id), Is.EqualTo(new[] { "_R1", "_R2" }));

            Assert.That(valueRanges[0].MinValue, Is.EqualTo("1,5"));
            Assert.That(valueRanges[0].MaxValue, Is.EqualTo("2,5"));
            Assert.That(valueRanges[0].MinInclusion, Is.EqualTo(RangeInclusion.Open));
            Assert.That(valueRanges[0].MaxInclusion, Is.EqualTo(RangeInclusion.Closed));
            Assert.That(valueRanges[0].InvariantMinValue, Is.EqualTo("1.5"));
            Assert.That(valueRanges[0].InvariantMaxValue, Is.EqualTo("2.5"));

            Assert.That(valueRanges[1].MinInclusion, Is.EqualTo(RangeInclusion.NotSet));
            Assert.That(valueRanges[1].MaxInclusion, Is.EqualTo(RangeInclusion.NotSet));
            Assert.That(valueRanges[1].InvariantMinValue, Is.Null.Or.Empty);
            Assert.That(valueRanges[1].InvariantMaxValue, Is.Null.Or.Empty);
        }

        /// <summary>
        /// Verifies that the cardinality constraint of an object type is read
        /// </summary>
        [Test]
        public void Verify_that_the_cardinality_constraint_of_an_object_type_is_read()
        {
            var assembler = OrmContentReader.Read("<orm:ORMModel id='_M'><orm:Objects><orm:EntityType id='_E' Name='Person'><orm:CardinalityRestriction>"
                                                  + $"<orm:CardinalityConstraint id='_C' Name='CardinalityConstraint1' Modality='Deontic'>{CommonElements}"
                                                  + $"<orm:Ranges><orm:CardinalityRange id='_R' From='1' To='10'/></orm:Ranges>{Extensions}</orm:CardinalityConstraint>"
                                                  + "</orm:CardinalityRestriction></orm:EntityType></orm:Objects></orm:ORMModel>");

            var cardinalityConstraint = (ObjectTypeCardinalityConstraint)assembler.Cache["_C"].Value;

            VerifyCommonProperties(cardinalityConstraint);
            Assert.That(cardinalityConstraint.Ranges.Single().Id, Is.EqualTo("_R"));
        }

        /// <summary>
        /// Verifies that the cardinality constraint of a unary role is read, and that its custom properties are not mixed up with
        /// those of the role
        /// </summary>
        [Test]
        public void Verify_that_the_cardinality_constraint_of_a_unary_role_is_read()
        {
            var assembler = OrmContentReader.Read("<orm:ORMModel id='_M'><orm:Facts><orm:Fact id='_F' _Name='PersonSmokes'><orm:FactRoles><orm:Role id='_R1' Name=''><orm:CardinalityRestriction>"
                                                  + $"<orm:UnaryRoleCardinalityConstraint id='_C' Name='CardinalityConstraint1' Modality='Deontic'>{CommonElements}"
                                                  + $"<orm:Ranges><orm:CardinalityRange id='_R' From='1' To='10'/></orm:Ranges>{Extensions}</orm:UnaryRoleCardinalityConstraint>"
                                                  + "</orm:CardinalityRestriction><orm:Extensions><cp:CustomProperty id='_RP' value='A value'><cp:Definition ref='_PD'/></cp:CustomProperty></orm:Extensions>"
                                                  + "</orm:Role></orm:FactRoles></orm:Fact></orm:Facts></orm:ORMModel>");

            var role = (Role)assembler.Cache["_R1"].Value;

            Assert.That(role.Cardinality.Id, Is.EqualTo("_C"));
            Assert.That(role.Extensions.Single().Id, Is.EqualTo("_RP"));
            VerifyCommonProperties(role.Cardinality);
            Assert.That(role.Cardinality.Ranges.Single().LowerBound, Is.EqualTo(1));
            Assert.That(role.Cardinality.Ranges.Single().UpperBound, Is.EqualTo(10));
        }

        /// <summary>
        /// Verifies that the frequencies of a frequency constraint are read
        /// </summary>
        /// <param name="attributes">
        /// The XML attributes that contain the frequencies
        /// </param>
        /// <param name="minFrequency">
        /// The expected minimum
        /// </param>
        /// <param name="maxFrequency">
        /// The expected maximum, which is 0 when the frequency is unbounded
        /// </param>
        [TestCase("MinFrequency='3' MaxFrequency='5'", 3, 5)]
        [TestCase("MinFrequency='2' MaxFrequency='0'", 2, 0)]
        [TestCase("", 1, 2)]
        public void Verify_that_a_frequency_constraint_is_read(string attributes, int minFrequency, int maxFrequency)
        {
            var assembler = ReadConstraints($"<orm:FrequencyConstraint id='_C' Name='FrequencyConstraint1' {attributes}/>");

            var frequencyConstraint = (FrequencyConstraint)assembler.Cache["_C"].Value;

            Assert.That(frequencyConstraint.MinFrequency, Is.EqualTo(minFrequency));
            Assert.That(frequencyConstraint.MaxFrequency, Is.EqualTo(maxFrequency));
        }

        /// <summary>
        /// Verifies that the type of a ring constraint is read
        /// </summary>
        /// <param name="ringType">
        /// The type of the ring constraint
        /// </param>
        [Test]
        public void Verify_that_the_type_of_a_ring_constraint_is_read([Values] RingConstraintType ringType)
        {
            var assembler = ReadConstraints($"<orm:RingConstraint id='_C' Name='RingConstraint1' Type='{ringType}'/>");

            Assert.That(((RingConstraint)assembler.Cache["_C"].Value).RingType, Is.EqualTo(ringType));
        }

        /// <summary>
        /// Verifies that the operator of a value comparison constraint is read
        /// </summary>
        /// <param name="comparisonOperator">
        /// The operator of the value comparison constraint
        /// </param>
        [Test]
        public void Verify_that_the_operator_of_a_value_comparison_constraint_is_read([Values] ValueComparisonOperator comparisonOperator)
        {
            var assembler = ReadConstraints($"<orm:ValueComparisonConstraint id='_C' Name='ValueComparisonConstraint1' Operator='{comparisonOperator}'/>");

            Assert.That(((ValueComparisonConstraint)assembler.Cache["_C"].Value).Operator, Is.EqualTo(comparisonOperator));
        }

        /// <summary>
        /// Verifies that a uniqueness constraint is preferred when it is the preferred identifier of an object type. The file
        /// contains the reference only
        /// </summary>
        /// <param name="content">
        /// The content of the XML element of the constraint
        /// </param>
        /// <param name="expected">
        /// The expected value
        /// </param>
        [TestCase("<orm:PreferredIdentifierFor ref='_E1'/>", true)]
        [TestCase("", false)]
        public void Verify_that_a_preferred_uniqueness_constraint_is_recognized(string content, bool expected)
        {
            var assembler = ReadConstraints($"<orm:UniquenessConstraint id='_C' Name='UniquenessConstraint1' IsInternal='true'>{content}</orm:UniquenessConstraint>");

            var uniquenessConstraint = (UniquenessConstraint)assembler.Cache["_C"].Value;

            Assert.That(uniquenessConstraint.IsPreferred, Is.EqualTo(expected));
            Assert.That(uniquenessConstraint.PreferredIdentifierFor?.Id, Is.EqualTo(expected ? "_E1" : null));
            Assert.That(uniquenessConstraint.IsInternal, Is.True);
        }

        /// <summary>
        /// Verifies that the roles and the join path of a constraint with a single role sequence are read
        /// </summary>
        /// <param name="element">
        /// The name of the XML element of the constraint
        /// </param>
        [TestCaseSource(nameof(SetConstraints))]
        public void Verify_that_the_role_sequence_of_a_set_constraint_is_read(string element)
        {
            var assembler = ReadConstraints($"<orm:{element} id='_C' Name='Constraint1'><orm:RoleSequence><orm:Role id='_CR2' ref='_R2'/><orm:Role ref='_R1'/>"
                                            + $"<orm:JoinRule><orm:JoinPath id='_J'/></orm:JoinRule></orm:RoleSequence></orm:{element}>");

            var constraint = (SetConstraint)assembler.Cache["_C"].Value;

            Assert.That(constraint.Roles.Select(x => x.Id), Is.EqualTo(new[] { "_CR2", "_C:1:_R1" }));
            Assert.That(constraint.Roles.Cast<RoleProxy>().Select(x => x.TargetRole.Id), Is.EqualTo(new[] { "_R2", "_R1" }));
            Assert.That(constraint.JoinPath.Id, Is.EqualTo("_J"));
        }

        /// <summary>
        /// Verifies that the role sequences of a constraint that compares them are read in the order of the file, which gives
        /// the subset and the superset of a subset constraint
        /// </summary>
        /// <param name="element">
        /// The name of the XML element of the constraint
        /// </param>
        [TestCaseSource(nameof(SetComparisonConstraints))]
        public void Verify_that_the_role_sequences_of_a_set_comparison_constraint_are_read(string element)
        {
            var assembler = ReadConstraints($"<orm:{element} id='_C' Name='Constraint1'><orm:RoleSequences>"
                                            + "<orm:RoleSequence id='_S2'><orm:Role id='_CR3' ref='_R3'/><orm:Role ref='_R4'/><orm:JoinRule><orm:JoinPath id='_J'/></orm:JoinRule></orm:RoleSequence>"
                                            + "<orm:RoleSequence id='_S1'><orm:Role id='_CR1' ref='_R1'/><orm:Role ref='_R2'/></orm:RoleSequence>"
                                            + $"</orm:RoleSequences></orm:{element}>");

            var constraint = (SetComparisonConstraint)assembler.Cache["_C"].Value;

            Assert.That(constraint.RoleSequences.Select(x => x.Id), Is.EqualTo(new[] { "_S2", "_S1" }));

            Assert.That(constraint.RoleSequences[0].Roles.Select(x => x.Id), Is.EqualTo(new[] { "_CR3", "_S2:1:_R4" }));
            Assert.That(constraint.RoleSequences[0].Roles.Cast<RoleProxy>().Select(x => x.TargetRole.Id), Is.EqualTo(new[] { "_R3", "_R4" }));
            Assert.That(constraint.RoleSequences[0].JoinPath.Id, Is.EqualTo("_J"));

            Assert.That(constraint.RoleSequences[1].Roles.Select(x => x.Id), Is.EqualTo(new[] { "_CR1", "_S1:1:_R2" }));
            Assert.That(constraint.RoleSequences[1].Roles.Cast<RoleProxy>().Select(x => x.TargetRole.Id), Is.EqualTo(new[] { "_R1", "_R2" }));
            Assert.That(constraint.RoleSequences[1].JoinPath, Is.Null);
        }

        /// <summary>
        /// Verifies that both constraints of an exclusive-or constraint refer to each other
        /// </summary>
        [Test]
        public void Verify_that_the_constraints_of_an_exclusive_or_constraint_refer_to_each_other()
        {
            var assembler = ReadConstraints("<orm:MandatoryConstraint id='_C1' Name='InclusiveOrConstraint1'><orm:ExclusiveOrExclusionConstraint ref='_C2'/></orm:MandatoryConstraint>"
                                            + "<orm:ExclusionConstraint id='_C2' Name='ExclusionConstraint1'><orm:ExclusiveOrMandatoryConstraint ref='_C1'/></orm:ExclusionConstraint>");

            var mandatoryConstraint = (MandatoryConstraint)assembler.Cache["_C1"].Value;
            var exclusionConstraint = (ExclusionConstraint)assembler.Cache["_C2"].Value;

            Assert.That(mandatoryConstraint.ExclusiveOrExclusionConstraint, Is.SameAs(exclusionConstraint));
            Assert.That(exclusionConstraint.ExclusiveOrMandatoryConstraint, Is.SameAs(mandatoryConstraint));
        }

        /// <summary>
        /// Verifies that an unknown element in a constraint is not ignored, also when the constraint has elements of its own
        /// </summary>
        /// <param name="element">
        /// The name of the XML element of the constraint
        /// </param>
        [TestCaseSource(nameof(SetConstraints))]
        [TestCaseSource(nameof(SetComparisonConstraints))]
        public void Verify_that_an_unknown_element_in_a_constraint_is_reported(string element)
        {
            Assert.That(() => ReadConstraints($"<orm:{element} id='_C' Name='Constraint1'><orm:Unknown/></orm:{element}>"), Throws.TypeOf<NotSupportedException>());
        }

        /// <summary>
        /// Verifies that an unknown element in the cardinality restriction of a unary role is not ignored
        /// </summary>
        [Test]
        public void Verify_that_an_unknown_element_in_the_cardinality_restriction_of_a_role_is_reported()
        {
            Assert.That(() => OrmContentReader.Read("<orm:ORMModel id='_M'><orm:Facts><orm:Fact id='_F' _Name='PersonSmokes'><orm:FactRoles><orm:Role id='_R1' Name=''>"
                                                    + "<orm:CardinalityRestriction><orm:Unknown/></orm:CardinalityRestriction></orm:Role></orm:FactRoles></orm:Fact></orm:Facts></orm:ORMModel>"),
                Throws.TypeOf<NotSupportedException>());
        }

        /// <summary>
        /// Verifies that the references of a mandatory constraint to an object type are not mixed up
        /// </summary>
        [Test]
        public void Verify_that_the_object_types_of_a_mandatory_constraint_are_read()
        {
            var assembler = ReadConstraints("<orm:MandatoryConstraint id='_C' Name='MandatoryConstraint1'><orm:ImpliedByObjectType ref='_E1'/><orm:InherentForObjectType ref='_E2'/></orm:MandatoryConstraint>");

            var mandatoryConstraint = (MandatoryConstraint)assembler.Cache["_C"].Value;

            Assert.That(mandatoryConstraint.ImpliedByObjectType.Id, Is.EqualTo("_E1"));
            Assert.That(mandatoryConstraint.InherentForObjectType.Id, Is.EqualTo("_E2"));
        }

        /// <summary>
        /// Verifies that a uniqueness constraint is external when the file does not state that it is internal
        /// </summary>
        [Test]
        public void Verify_that_a_uniqueness_constraint_is_external_by_default()
        {
            var assembler = ReadConstraints("<orm:UniquenessConstraint id='_C' Name='UniquenessConstraint1'/>");

            Assert.That(((UniquenessConstraint)assembler.Cache["_C"].Value).IsInternal, Is.False);
        }

        /// <summary>
        /// Verifies that the definition, note and custom properties of object types and fact types are read
        /// </summary>
        /// <param name="container">
        /// The name of the XML element that contains the element
        /// </param>
        /// <param name="element">
        /// The name of the XML element
        /// </param>
        [TestCase("Objects", "EntityType")]
        [TestCase("Objects", "ValueType")]
        [TestCase("Objects", "ObjectifiedType")]
        [TestCase("Facts", "Fact")]
        public void Verify_that_the_common_properties_of_an_object_type_or_fact_type_are_read(string container, string element)
        {
            var assembler = OrmContentReader.Read($"<orm:ORMModel id='_M'><orm:{container}><orm:{element} id='_X' Name='X'>{CommonElements}{Extensions}</orm:{element}></orm:{container}></orm:ORMModel>");

            VerifyDefinitionNoteAndExtension(assembler.Cache["_X"].Value);
        }

        /// <summary>
        /// Verifies that all ranges of a cardinality constraint are read in the order of the file
        /// </summary>
        [Test]
        public void Verify_that_all_ranges_of_a_cardinality_constraint_are_read()
        {
            var assembler = OrmContentReader.Read("<orm:ORMModel id='_M'><orm:Objects><orm:EntityType id='_E' Name='Person'><orm:CardinalityRestriction>"
                                                  + "<orm:CardinalityConstraint id='_C' Name='CardinalityConstraint1'><orm:Ranges><orm:CardinalityRange id='_R2' From='0' To='0'/><orm:CardinalityRange id='_R1' From='3'/></orm:Ranges></orm:CardinalityConstraint>"
                                                  + "</orm:CardinalityRestriction></orm:EntityType></orm:Objects></orm:ORMModel>");

            var ranges = ((ObjectTypeCardinalityConstraint)assembler.Cache["_C"].Value).Ranges;

            Assert.That(ranges.Select(x => (x.Id, x.LowerBound, x.UpperBound)), Is.EqualTo(new[] { ("_R2", 0, 0), ("_R1", 3, -1) }));
        }

        /// <summary>
        /// Verifies that the roles of an exclusion constraint between subtypes, which are the roles of the supertypes, are read
        /// </summary>
        [Test]
        public void Verify_that_an_exclusion_constraint_between_subtypes_is_read()
        {
            string SubtypeFact(int number)
            {
                return $"<orm:SubtypeFact id='_F{number}' _Name='SubtypeFact{number}'><orm:FactRoles><orm:SubtypeMetaRole id='_Sub{number}' Name=''/><orm:SupertypeMetaRole id='_Super{number}' Name=''/></orm:FactRoles></orm:SubtypeFact>";
            }

            var assembler = OrmContentReader.Read($"<orm:ORMModel id='_M'><orm:Facts>{SubtypeFact(1)}{SubtypeFact(2)}</orm:Facts><orm:Constraints><orm:ExclusionConstraint id='_C' Name='ExclusionConstraint1'><orm:RoleSequences>"
                                                  + "<orm:RoleSequence id='_S1'><orm:Role id='_CR1' ref='_Super1'/></orm:RoleSequence><orm:RoleSequence id='_S2'><orm:Role id='_CR2' ref='_Super2'/></orm:RoleSequence>"
                                                  + "</orm:RoleSequences></orm:ExclusionConstraint></orm:Constraints></orm:ORMModel>");

            var targetRoles = ((ExclusionConstraint)assembler.Cache["_C"].Value).RoleSequences.Select(x => ((RoleProxy)x.Roles.Single()).TargetRole).ToList();

            Assert.That(targetRoles, Is.All.TypeOf<SupertypeMetaRole>());
            Assert.That(targetRoles.Select(x => x.Id), Is.EqualTo(new[] { "_Super1", "_Super2" }));
        }

        /// <summary>
        /// Verifies that the contents of a constraint refer to the element that contains them
        /// </summary>
        [Test]
        public void Verify_that_the_contents_of_a_constraint_refer_to_their_container()
        {
            var modelThings = OrmContentReader.ReadModelThings("<orm:ORMModel id='_M'><orm:Objects><orm:ValueType id='_V' Name='Code'><orm:ValueRestriction>"
                                                               + "<orm:ValueConstraint id='_VC' Name='ValueConstraint1'><orm:ValueRanges><orm:ValueRange id='_VR' MinValue='1' MaxValue='2'/></orm:ValueRanges></orm:ValueConstraint></orm:ValueRestriction></orm:ValueType></orm:Objects>"
                                                               + "<orm:Facts><orm:Fact id='_F' _Name='PersonSmokes'><orm:FactRoles><orm:Role id='_R' Name=''><orm:CardinalityRestriction>"
                                                               + "<orm:UnaryRoleCardinalityConstraint id='_CC' Name='CardinalityConstraint1'><orm:Ranges><orm:CardinalityRange id='_CCR' From='1'/></orm:Ranges></orm:UnaryRoleCardinalityConstraint></orm:CardinalityRestriction></orm:Role></orm:FactRoles></orm:Fact></orm:Facts>"
                                                               + $"<orm:Constraints><orm:ExclusionConstraint id='_C' Name='ExclusionConstraint1'>{CommonElements}<orm:RoleSequences><orm:RoleSequence id='_S1'><orm:Role id='_CR1' ref='_R'/><orm:JoinRule><orm:JoinPath id='_J'/></orm:JoinRule></orm:RoleSequence></orm:RoleSequences>{Extensions}</orm:ExclusionConstraint>"
                                                               + "<orm:RingConstraint id='_C2' Name='RingConstraint1' Type='Acyclic'><orm:RoleSequence><orm:Role id='_CR2' ref='_R'/><orm:JoinRule><orm:JoinPath id='_J2'/></orm:JoinRule></orm:RoleSequence></orm:RingConstraint></orm:Constraints></orm:ORMModel>");

            var expected = new Dictionary<string, string>
            {
                { "_VC", "_V" }, { "_VR", "_VC" },
                { "_CC", "_R" }, { "_CCR", "_CC" },
                { "_C", "_M" }, { "_D", "_C" }, { "_N", "_C" }, { "_P", "_C" }, { "_S1", "_C" }, { "_CR1", "_S1" }, { "_J", "_S1" },
                { "_C2", "_M" }, { "_CR2", "_C2" }, { "_J2", "_C2" }
            };

            var actual = modelThings.Where(x => x.Id != null && expected.ContainsKey(x.Id)).ToDictionary(x => x.Id, x => (string)x.GetType().GetProperty("Container").GetValue(x));

            Assert.That(actual, Is.EquivalentTo(expected));
        }

        /// <summary>
        /// Verifies that the value for all constraints is the combination of the values of the separate constraints
        /// </summary>
        [Test]
        public void Verify_that_the_ORM_type_for_all_constraints_combines_the_separate_constraints()
        {
            var constraints = Enum.GetValues<ORMType>().Where(x => x != ORMType.AllConstraints && x.ToString().EndsWith("Constraint")).ToList();

            Assert.That(constraints, Has.Count.EqualTo(10));
            Assert.That(constraints.Aggregate(0, (x, y) => x | (int)y), Is.EqualTo((int)ORMType.AllConstraints));
        }

        /// <summary>
        /// Verifies the properties that every constraint has, for a deontic constraint
        /// </summary>
        /// <param name="constraint">
        /// The constraint
        /// </param>
        private static void VerifyCommonProperties(dynamic constraint)
        {
            Assert.That((ConstraintModality)constraint.Modality, Is.EqualTo(ConstraintModality.Deontic));
            VerifyDefinitionNoteAndExtension(constraint);
        }

        /// <summary>
        /// Verifies that an element has the contents of <see cref="CommonElements"/> and <see cref="Extensions"/>
        /// </summary>
        /// <param name="element">
        /// The element
        /// </param>
        private static void VerifyDefinitionNoteAndExtension(dynamic element)
        {
            Assert.That(((Definition)element.Definition)?.Text, Is.EqualTo("A definition"));
            Assert.That(((Note)element.Note)?.Text, Is.EqualTo("A note"));

            var customProperty = (CustomProperty)((OrmModelElement)element).Extensions.Single();
            Assert.That(customProperty.Id, Is.EqualTo("_P"));
        }

        /// <summary>
        /// Reads constraints of a model with the entity types _E1 and _E2 and two fact types, of which the roles are _R1 to _R4
        /// </summary>
        /// <param name="constraints">
        /// The XML elements of the constraints
        /// </param>
        /// <returns>
        /// The <see cref="Assembler"/> that contains the object graph
        /// </returns>
        private static Assembler ReadConstraints(string constraints)
        {
            return OrmContentReader.Read("<orm:ORMModel id='_M'><orm:Objects><orm:EntityType id='_E1' Name='Person'/><orm:EntityType id='_E2' Name='Company'/></orm:Objects><orm:Facts>"
                                         + "<orm:Fact id='_F1' _Name='Fact1'><orm:FactRoles><orm:Role id='_R1' Name=''/><orm:Role id='_R2' Name=''/></orm:FactRoles></orm:Fact>"
                                         + "<orm:Fact id='_F2' _Name='Fact2'><orm:FactRoles><orm:Role id='_R3' Name=''/><orm:Role id='_R4' Name=''/></orm:FactRoles></orm:Fact>"
                                         + $"</orm:Facts><orm:Constraints>{constraints}</orm:Constraints></orm:ORMModel>");
        }
    }
}
