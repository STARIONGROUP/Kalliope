// -------------------------------------------------------------------------------------------------
// <copyright file="RolePathTestFixture.cs" company="Starion Group S.A.">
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
    using System.IO;
    using System.Linq;
    using System.Reflection;

    using Kalliope.Common;
    using Kalliope.Core;
    using Kalliope.Dal;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests that verify that role paths are read, using a hand-made model that contains every element of a role path
    /// </summary>
    [TestFixture]
    public class RolePathTestFixture
    {
        /// <summary>
        /// A model with the deprecated forms of role paths and projections, of which the constrained role has no id
        /// </summary>
        private const string DeprecatedContent = "<orm:ORMModel id='_M'><orm:Facts><orm:Fact id='_F'><orm:FactRoles>"
                                                 + "<orm:Role id='_R1'><orm:DerivationSource><orm:PathedRole ref='_P1'/></orm:DerivationSource></orm:Role>"
                                                 + "<orm:Role id='_R2'><orm:DerivationSource><orm:CalculatedValue ref='_V'/></orm:DerivationSource></orm:Role>"
                                                 + "<orm:Role id='_R3'><orm:DerivationSource><orm:Constant id='_K1'><orm:Value>1</orm:Value></orm:Constant></orm:DerivationSource></orm:Role>"
                                                 + "</orm:FactRoles><orm:DerivationRule>"
                                                 + "<orm:DerivationExpression id='_E1' DerivationStorage='PartiallyDerivedAndStored'><orm:Body>A derived fact type</orm:Body></orm:DerivationExpression>"
                                                 + "<orm:FactTypeDerivationPath id='_D'><orm:PathComponent><orm:RolePath id='_L'>"
                                                 + "<orm:PathedRoles><orm:PathedRole id='_P1' ref='_R1' Purpose='StartRole'/>"
                                                 + "<orm:PathedRole id='_P2' ref='_R2' Purpose='SameFactType'><orm:CorrelatedWith ref='_P1'/></orm:PathedRole></orm:PathedRoles>"
                                                 + "<orm:RootObjectType ref='_T'/></orm:RolePath></orm:PathComponent>"
                                                 + "<orm:CalculatedValues><orm:CalculatedValue id='_V'><orm:Scope ref='_P2'/></orm:CalculatedValue></orm:CalculatedValues>"
                                                 + "</orm:FactTypeDerivationPath></orm:DerivationRule></orm:Fact></orm:Facts>"
                                                 + "<orm:Objects><orm:EntityType id='_T' Name='Person'><orm:SubtypeDerivationRule>"
                                                 + "<orm:SubtypeDerivationExpression id='_E2'><orm:Body>A derived subtype</orm:Body></orm:SubtypeDerivationExpression>"
                                                 + "</orm:SubtypeDerivationRule></orm:EntityType></orm:Objects>"
                                                 + "<orm:Constraints><orm:UniquenessConstraint id='_C' Name='C'><orm:RoleSequence>"
                                                 + "<orm:Role ref='_R1'><orm:ProjectedFrom><orm:PathedRole ref='_P1'/></orm:ProjectedFrom></orm:Role>"
                                                 + "<orm:Role ref='_R2'><orm:ProjectedFrom><orm:CalculatedValue ref='_V'/></orm:ProjectedFrom></orm:Role>"
                                                 + "<orm:Role ref='_R3'><orm:ProjectedFrom><orm:Constant id='_K2'><orm:Value>2</orm:Value></orm:Constant></orm:ProjectedFrom></orm:Role>"
                                                 + "</orm:RoleSequence></orm:UniquenessConstraint></orm:Constraints></orm:ORMModel>";

        /// <summary>
        /// The <see cref="Assembler"/> that contains the model
        /// </summary>
        private Assembler assembler;

        /// <summary>
        /// Reads the model
        /// </summary>
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var fileReader = new OrmFileReader { OrmXmlReader = new OrmXmlReader { Strict = true } };
            fileReader.Read(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "RolePaths.orm"));

            this.assembler = (Assembler)fileReader.Assembler;
        }

        /// <summary>
        /// Verifies that the attributes of a <see cref="FactTypeDerivationPath"/> are read
        /// </summary>
        [Test]
        public void Verify_that_the_attributes_of_a_fact_type_derivation_path_are_read()
        {
            var derivationPath = this.Get<FactTypeDerivationPath>("_AveragePath");

            Assert.That(derivationPath.Name, Is.EqualTo("CountryHasAverageAge"));
            Assert.That(derivationPath.SetProjection, Is.True);
            Assert.That(derivationPath.ExternalDerivation, Is.False);
            Assert.That(derivationPath.DerivationCompleteness, Is.EqualTo(DerivationCompleteness.FullyDerived));
            Assert.That(derivationPath.DerivationStorage, Is.EqualTo(DerivationStorage.NotStored));
            Assert.That(this.Get<FactType>("_AverageAge").DerivationRule.FactTypeDerivationPath, Is.SameAs(derivationPath));

            var otherDerivationPath = this.Get<FactTypeDerivationPath>("_FixedPath");

            Assert.That(otherDerivationPath.SetProjection, Is.False);
            Assert.That(otherDerivationPath.DerivationCompleteness, Is.EqualTo(DerivationCompleteness.PartiallyDerived));
            Assert.That(otherDerivationPath.DerivationStorage, Is.EqualTo(DerivationStorage.Stored));
        }

        /// <summary>
        /// Verifies that the informal rule of a derivation path is read, for a fact type and for a subtype
        /// </summary>
        [Test]
        public void Verify_that_the_informal_rule_of_a_derivation_path_is_read()
        {
            var factTypeNote = this.Get<FactTypeDerivationPath>("_AveragePath").InformalRule.DerivationNote;
            var subtypeNote = this.Get<EntityType>("_Adult").DerivationRule.SubtypeDerivationPath.InformalRule.DerivationNote;

            Assert.That(factTypeNote.Id, Is.EqualTo("_AverageNote"));
            Assert.That(factTypeNote.Body, Is.EqualTo("The average age of the inhabitants"));
            Assert.That(subtypeNote.Id, Is.EqualTo("_AdultNote"));
            Assert.That(subtypeNote.Body, Is.EqualTo("Each Adult is a Person who has an Age of at least 18"));
        }

        /// <summary>
        /// Verifies that the derivation path of a subtype is read
        /// </summary>
        [Test]
        public void Verify_that_a_subtype_derivation_path_is_read()
        {
            var derivationPath = this.Get<EntityType>("_Adult").DerivationRule.SubtypeDerivationPath;

            Assert.That(derivationPath.Id, Is.EqualTo("_AdultPath"));
            Assert.That(derivationPath.DerivationCompleteness, Is.EqualTo(DerivationCompleteness.PartiallyDerived));
            Assert.That(derivationPath.DerivationStorage, Is.EqualTo(DerivationStorage.Stored));
            Assert.That(derivationPath.SingleOwnedLeadRolePath.PathedRoles.Single().Role.Id, Is.EqualTo("_HasAge.Person"));
        }

        /// <summary>
        /// Verifies that a derived object type with a cardinality restriction can be read, both elements have no id in the file
        /// </summary>
        [Test]
        public void Verify_that_an_object_type_can_have_a_derivation_rule_and_a_cardinality_restriction()
        {
            const string content = "<orm:ORMModel id='_M'><orm:Objects><orm:EntityType id='_T'>"
                                   + "<orm:SubtypeDerivationRule><orm:SubtypeDerivationPath id='_D'/></orm:SubtypeDerivationRule>"
                                   + "<orm:CardinalityRestriction><orm:CardinalityConstraint id='_C'><orm:Ranges><orm:CardinalityRange id='_R' From='0' To='5'/></orm:Ranges></orm:CardinalityConstraint></orm:CardinalityRestriction>"
                                   + "</orm:EntityType></orm:Objects></orm:ORMModel>";

            var entityType = (EntityType)OrmContentReader.Read(content).Cache["_T"].Value;

            Assert.That(entityType.DerivationRule.SubtypeDerivationPath.Id, Is.EqualTo("_D"));
            Assert.That(entityType.Cardinality.Id, Is.EqualTo("_T:CardinalityRestriction"));
            Assert.That(entityType.Cardinality.CardinalityConstraint.Id, Is.EqualTo("_C"));

            VerifyContainers(OrmContentReader.ReadModelThings(content));
        }

        /// <summary>
        /// Verifies that the attributes, the root and the note of a <see cref="LeadRolePath"/> are read
        /// </summary>
        [Test]
        public void Verify_that_a_lead_role_path_is_read()
        {
            var rolePath = this.Get<LeadRolePath>("_RolePath");

            Assert.That(rolePath.SplitIsNegated, Is.True);
            Assert.That(rolePath.SplitCombinationOperator, Is.EqualTo(LogicalCombinationOperator.Or));
            Assert.That(rolePath.Note.Text, Is.EqualTo("A note on a role path"));

            Assert.That(rolePath.RootObjectType.Id, Is.EqualTo("_Country"));
            Assert.That(rolePath.PathRoot.Id, Is.EqualTo("_Root"));
            Assert.That(rolePath.PathRoot.RootObjectType, Is.SameAs(rolePath.RootObjectType));
            Assert.That(rolePath.PathRoot.IsNegated, Is.True);
            Assert.That(rolePath.PathRoot.ValueConstraint.ValueRanges.Single().MinValue, Is.EqualTo("NL"));

            var otherRolePath = this.Get<LeadRolePath>("_FixedRolePath");

            Assert.That(otherRolePath.SplitIsNegated, Is.False);
            Assert.That(otherRolePath.SplitCombinationOperator, Is.EqualTo(LogicalCombinationOperator.And));
            Assert.That(otherRolePath.PathRoot.IsNegated, Is.False);
        }

        /// <summary>
        /// Verifies that the roles of a role path are read in the order of the file, also when the path uses a role more than once
        /// </summary>
        [Test]
        public void Verify_that_the_pathed_roles_are_read()
        {
            var pathedRoles = this.Get<LeadRolePath>("_RolePath").PathedRoles;

            Assert.That(pathedRoles.Select(x => x.Role.Id), Is.EqualTo(new[] { "_LivesIn.Country", "_LivesIn.Person", "_LivesIn.Person", "_LivesIn.Country" }));
            Assert.That(pathedRoles.Select(x => x.Purpose), Is.EqualTo(new[] { PathedRolePurpose.PostInnerJoin, PathedRolePurpose.SameFactType, PathedRolePurpose.PostInnerJoin, PathedRolePurpose.SameFactType }));
            Assert.That(pathedRoles.Select(x => x.IsNegated), Has.None.True);
            Assert.That(pathedRoles.Select(x => x.ValueConstraint), Has.All.Null);
        }

        /// <summary>
        /// Verifies that the sub paths of a role path are read at every level
        /// </summary>
        [Test]
        public void Verify_that_the_sub_paths_are_read()
        {
            var subPaths = this.Get<LeadRolePath>("_RolePath").SubPaths;

            Assert.That(subPaths.Select(x => x.Id), Is.EqualTo(new[] { "_SubPath1", "_SubPath2" }));

            Assert.That(subPaths[0].PathRoot, Is.Null);
            Assert.That(subPaths[0].RootObjectType, Is.Null);
            Assert.That(subPaths[0].PathedRoles[0].Purpose, Is.EqualTo(PathedRolePurpose.PostOuterJoin));
            Assert.That(subPaths[0].PathedRoles[0].IsNegated, Is.True);
            Assert.That(subPaths[0].PathedRoles[1].ValueConstraint.Id, Is.EqualTo("_RoleCondition"));
            Assert.That(subPaths[0].PathedRoles[1].ValueConstraint.ValueRanges.Single().MinValue, Is.EqualTo("18"));

            Assert.That(subPaths[1].RootObjectType.Id, Is.EqualTo("_Person"));
            Assert.That(subPaths[1].SubPaths.Single().Id, Is.EqualTo("_SubSubPath"));
        }

        /// <summary>
        /// Verifies that the path nodes of a <see cref="PathObjectUnifier"/> are read
        /// </summary>
        [Test]
        public void Verify_that_an_object_unifier_is_read()
        {
            var objectUnifier = this.Get<LeadRolePath>("_RolePath").ObjectUnifiers.Single();

            Assert.That(objectUnifier.PathRoots, Is.EqualTo(new[] { this.Get<RolePathObjectTypeRoot>("_SubRoot") }));
            Assert.That(objectUnifier.PathedRoles, Is.EqualTo(new[] { this.Get<PathedRole>("_Path2"), this.Get<PathedRole>("_Path5") }));
        }

        /// <summary>
        /// Verifies that the calculated values and conditions of a role path are read
        /// </summary>
        [Test]
        public void Verify_that_the_calculated_values_are_read()
        {
            var rolePath = this.Get<LeadRolePath>("_RolePath");
            var average = this.Get<CalculatedPathValue>("_Average");
            var total = this.Get<CalculatedPathValue>("_Total");
            var isGreater = this.Get<CalculatedPathValue>("_IsGreater");

            Assert.That(rolePath.CalculatedValues, Is.EqualTo(new[] { average, total, isGreater }));
            Assert.That(rolePath.CalculatedConditions, Is.EqualTo(new[] { isGreater }));

            Assert.That(average.Function.Name, Is.EqualTo("avg"));
            Assert.That(average.UniversalAggregationContext, Is.False);
            Assert.That(average.AggregationContextPathRoots.Single(), Is.SameAs(rolePath.PathRoot));
            Assert.That(average.AggregationContextPathedRoles.Single(), Is.SameAs(rolePath.PathedRoles[0]));
            Assert.That(average.Inputs.Single().DistinctValues, Is.True);
            Assert.That(average.Inputs.Single().Parameter, Is.SameAs(average.Function.Parameters.Single()));
            Assert.That(average.Inputs.Single().SourcePathedRole, Is.SameAs(this.Get<PathedRole>("_Path6")));

            Assert.That(total.UniversalAggregationContext, Is.True);
            Assert.That(total.Inputs.Single().DistinctValues, Is.False);
            Assert.That(total.Inputs.Single().SourcePathRoot, Is.SameAs(rolePath.PathRoot));

            Assert.That(isGreater.Inputs.Select(x => x.Parameter.Name), Is.EqualTo(new[] { "left", "right" }));
            Assert.That(isGreater.Inputs[0].SourceCalculatedValue, Is.SameAs(average));
            Assert.That(isGreater.Inputs[0].SourceConstant, Is.Null);
            Assert.That(isGreater.Inputs[1].SourceCalculatedValue, Is.Null);
            Assert.That(isGreater.Inputs[1].SourceConstant.LexicalValue, Is.EqualTo("40"));
        }

        /// <summary>
        /// Verifies that the functions of the model are read with their parameters
        /// </summary>
        [Test]
        public void Verify_that_the_functions_are_read()
        {
            var average = this.Get<Function>("_AverageFunction");
            var greater = this.Get<Function>("_GreaterFunction");

            Assert.That(average.IsAggregate, Is.True);
            Assert.That(average.IsBoolean, Is.False);
            Assert.That(average.Parameters.Single().BagInput, Is.True);

            Assert.That(greater.IsAggregate, Is.False);
            Assert.That(greater.IsBoolean, Is.True);
            Assert.That(greater.OperatorSymbol, Is.EqualTo(">"));
            Assert.That(greater.Parameters.Select(x => x.BagInput), Has.None.True);
        }

        /// <summary>
        /// Verifies that a <see cref="Subquery"/> is read with its roles, parameters and derivation rule
        /// </summary>
        [Test]
        public void Verify_that_a_subquery_is_read()
        {
            var derivationPath = this.Get<FactTypeDerivationPath>("_AveragePath");
            var subquery = derivationPath.OwnedSubqueries.Single();

            Assert.That(derivationPath.Subqueries, Is.EqualTo(new[] { subquery }));
            Assert.That(derivationPath.SharedSubqueries, Is.Empty);
            Assert.That(subquery.Name, Is.EqualTo("Query(Country, Age):Person"));
            Assert.That(subquery.Definition.Text, Is.EqualTo("A definition of a query"));
            Assert.That(subquery.DerivationRule, Is.Null);
            Assert.That(this.Get<PathedRole>("_Path7").Role, Is.SameAs(subquery.Roles.Single()));

            var queryPath = subquery.QueryDerivationRule.QueryDerivationPath;
            var projection = queryPath.DerivationProjections.Single();

            Assert.That(projection.RolePath, Is.SameAs(queryPath.SingleOwnedLeadRolePath));
            Assert.That(projection.RoleProjections.Single().ProjectedRole, Is.SameAs(subquery.Roles.Single()));
            Assert.That(projection.RoleProjections.Single().ProjectedFromPathedRole, Is.SameAs(this.Get<PathedRole>("_QueryPath2")));

            Assert.That(subquery.Parameters.Select(x => x.Name), Is.EqualTo(new[] { "country", "age" }));
            Assert.That(subquery.Parameters.Select(x => x.ParameterType.Id), Is.EqualTo(new[] { "_Country", "_Age" }));
            Assert.That(subquery.Parameters.Select(x => x.PathBindings.Single().RolePath), Has.All.SameAs(queryPath.SingleOwnedLeadRolePath));
            Assert.That(subquery.Parameters[0].PathBindings.Single().BoundToPathRoot, Is.SameAs(this.Get<RolePathObjectTypeRoot>("_QueryRoot")));
            Assert.That(subquery.Parameters[0].PathBindings.Single().BoundToPathedRole, Is.Null);
            Assert.That(subquery.Parameters[1].PathBindings.Single().BoundToPathedRole, Is.SameAs(this.Get<PathedRole>("_QueryPath1")));
        }

        /// <summary>
        /// Verifies that the inputs that a role path passes to a subquery are read
        /// </summary>
        [Test]
        public void Verify_that_the_inputs_of_a_subquery_are_read()
        {
            var parameterInputs = this.Get<LeadRolePath>("_RolePath").SubqueryParameterInputs.Single();

            Assert.That(parameterInputs.PathedEntryRole, Is.SameAs(this.Get<PathedRole>("_Path7")));
            Assert.That(parameterInputs.Inputs.Select(x => x.Parameter.Id), Is.EqualTo(new[] { "_Parameter1", "_Parameter2", "_Parameter2", "_Parameter2" }));

            Assert.That(parameterInputs.Inputs[0].InputFromPathRoot, Is.SameAs(this.Get<RolePathObjectTypeRoot>("_Root")));
            Assert.That(parameterInputs.Inputs[1].InputFromPathedRole, Is.SameAs(this.Get<PathedRole>("_Path6")));
            Assert.That(parameterInputs.Inputs[2].InputFromCalculatedValue, Is.SameAs(this.Get<CalculatedPathValue>("_Average")));
            Assert.That(parameterInputs.Inputs[3].InputFromConstant.LexicalValue, Is.EqualTo("65"));
        }

        /// <summary>
        /// Verifies that the projections onto the roles of a derived fact type are read
        /// </summary>
        [Test]
        public void Verify_that_the_projections_of_a_derived_fact_type_are_read()
        {
            var projection = this.Get<FactTypeDerivationPath>("_AveragePath").DerivationProjections.Single();

            Assert.That(projection.RolePath, Is.SameAs(this.Get<LeadRolePath>("_RolePath")));
            Assert.That(projection.RoleProjections.Select(x => x.ProjectedRole.Id), Is.EqualTo(new[] { "_AverageAge.Country", "_AverageAge.Age" }));
            Assert.That(projection.RoleProjections.Select(x => x.IsAutomatic), Is.EqualTo(new[] { true, false }));
            Assert.That(projection.RoleProjections[0].ProjectedFromPathRoot, Is.SameAs(this.Get<RolePathObjectTypeRoot>("_Root")));
            Assert.That(projection.RoleProjections[0].ProjectedFromCalculatedValue, Is.Null);
            Assert.That(projection.RoleProjections[1].ProjectedFromCalculatedValue, Is.SameAs(this.Get<CalculatedPathValue>("_Average")));

            var constantProjection = this.Get<DerivedRoleProjection>("_FixedAgeProjection");

            Assert.That(constantProjection.ProjectedFromConstant.LexicalValue, Is.EqualTo("21"));
        }

        /// <summary>
        /// Verifies that a role path and a subquery that are owned by another derivation path are referenced
        /// </summary>
        [Test]
        public void Verify_that_shared_role_paths_and_subqueries_are_read()
        {
            var derivationPath = this.Get<FactTypeDerivationPath>("_FixedPath");
            var ownedRolePath = this.Get<LeadRolePath>("_FixedRolePath");
            var sharedRolePath = this.Get<LeadRolePath>("_RolePath");
            var sharedSubquery = this.Get<Subquery>("_Query");

            Assert.That(derivationPath.OwnedLeadRolePaths, Is.EqualTo(new[] { ownedRolePath }));
            Assert.That(derivationPath.SharedLeadRolePaths, Is.EqualTo(new[] { sharedRolePath }));
            Assert.That(derivationPath.LeadRolePaths, Is.EqualTo(new[] { ownedRolePath, sharedRolePath }));
            Assert.That(derivationPath.SingleLeadRolePath, Is.Null);
            Assert.That(derivationPath.SingleOwnedLeadRolePath, Is.Null);

            Assert.That(derivationPath.OwnedSubqueries, Is.Empty);
            Assert.That(derivationPath.SharedSubqueries, Is.EqualTo(new[] { sharedSubquery }));
            Assert.That(derivationPath.Subqueries, Is.EqualTo(new[] { sharedSubquery }));
        }

        /// <summary>
        /// Verifies that the role paths of an owner are in the order of their RenderAt attributes, which differs from the order in the file
        /// when a shared role path comes before an owned one, and that they are in the order of the file when a position is missing
        /// </summary>
        /// <param name="content">
        /// The XML of the role paths
        /// </param>
        /// <param name="expected">
        /// The identifiers of the role paths in the expected order
        /// </param>
        [TestCase("<orm:RolePath id='_A' RenderAt='1'/><orm:RolePath id='_B' RenderAt='2'/><orm:SharedRolePath ref='_C' RenderAt='0'/>", new[] { "_C", "_A", "_B" })]
        [TestCase("<orm:RolePath id='_A'/><orm:RolePath id='_B'/><orm:SharedRolePath ref='_C'/>", new[] { "_A", "_B", "_C" })]
        [TestCase("<orm:RolePath id='_A' RenderAt='1'/><orm:RolePath id='_B'/><orm:SharedRolePath ref='_C' RenderAt='0'/>", new[] { "_A", "_B", "_C" })]
        [TestCase("<orm:RolePath id='_A' RenderAt='1'/><orm:RolePath id='_B' RenderAt='0'/><orm:SharedRolePath RenderAt='2'/>", new[] { "_B", "_A" })]
        public void Verify_that_the_role_paths_are_in_rendering_order(string content, string[] expected)
        {
            var modelThings = OrmContentReader.ReadModelThings($"<orm:ORMModel id='_M'><orm:Facts><orm:Fact id='_F'><orm:DerivationRule><orm:FactTypeDerivationPath id='_D'><orm:PathComponents>{content}</orm:PathComponents></orm:FactTypeDerivationPath></orm:DerivationRule></orm:Fact></orm:Facts></orm:ORMModel>");
            var derivationPath = modelThings.OfType<DTO.FactTypeDerivationPath>().Single();

            Assert.That(derivationPath.LeadRolePaths, Is.EqualTo(expected));
            Assert.That(derivationPath.OwnedLeadRolePaths, Is.EqualTo(new[] { "_A", "_B" }));
        }

        /// <summary>
        /// Verifies that the join path of a constraint is read with its projections onto the constrained roles
        /// </summary>
        [Test]
        public void Verify_that_a_join_path_is_read()
        {
            var constraint = this.Get<UniquenessConstraint>("_Unique");
            var joinPath = constraint.JoinPath;

            Assert.That(joinPath.IsAutomatic, Is.True);
            Assert.That(joinPath.SingleLeadRolePath.Id, Is.EqualTo("_JoinRolePath"));
            Assert.That(joinPath.SingleOwnedLeadRolePath, Is.SameAs(joinPath.SingleLeadRolePath));

            var projection = joinPath.JoinPathProjections.Single();

            Assert.That(projection.RolePath, Is.SameAs(joinPath.SingleLeadRolePath));
            Assert.That(projection.ConstraintRoleProjections.Select(x => x.ProjectedConstraintRole), Is.EqualTo(constraint.Roles));
            Assert.That(projection.ConstraintRoleProjections.Select(x => x.IsAutomatic), Is.EqualTo(new[] { true, false, false, false }));
            Assert.That(projection.ConstraintRoleProjections[0].ProjectedFromPathedRole, Is.SameAs(this.Get<PathedRole>("_JoinPath2")));
            Assert.That(projection.ConstraintRoleProjections[1].ProjectedFromPathRoot, Is.SameAs(joinPath.SingleLeadRolePath.PathRoot));
            Assert.That(projection.ConstraintRoleProjections[2].ProjectedFromCalculatedValue, Is.SameAs(this.Get<CalculatedPathValue>("_JoinValue")));
            Assert.That(projection.ConstraintRoleProjections[3].ProjectedFromConstant.LexicalValue, Is.EqualTo("1"));
        }

        /// <summary>
        /// Verifies that every element of a derivation rule or role path has the identifier of the element that contains it
        /// </summary>
        [Test]
        public void Verify_that_the_containers_are_set()
        {
            using (var stream = File.OpenRead(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "RolePaths.orm")))
            {
                VerifyContainers(new OrmXmlReader { Strict = true }.Read(stream).ToList());
            }

            VerifyContainers(OrmContentReader.ReadModelThings(DeprecatedContent));
        }

        /// <summary>
        /// Verifies that the deprecated forms of a role path are read, which are the same as the current forms with a single role path
        /// </summary>
        [Test]
        public void Verify_that_the_deprecated_forms_of_a_role_path_are_read()
        {
            var cache = OrmContentReader.Read(DeprecatedContent).Cache;
            var rolePath = ((FactTypeDerivationPath)cache["_D"].Value).SingleOwnedLeadRolePath;
            var calculatedValue = (CalculatedPathValue)cache["_V"].Value;

            Assert.That(rolePath.Id, Is.EqualTo("_L"));
            Assert.That(rolePath.RootObjectType.Id, Is.EqualTo("_T"));
            Assert.That(rolePath.PathRoot.Id, Is.EqualTo("_L:PathRoot"));
            Assert.That((int)rolePath.PathedRoles[0].Purpose, Is.EqualTo(-2), "StartRole");
            Assert.That(rolePath.PathedRoles[1].CorrelatingParent, Is.SameAs(rolePath.PathedRoles[0]));
            Assert.That(rolePath.CalculatedValues, Is.EqualTo(new[] { calculatedValue }));
            Assert.That(calculatedValue.AggregationContextPathedRoles, Is.EqualTo(new[] { rolePath.PathedRoles[1] }));
        }

        /// <summary>
        /// Verifies that the deprecated projections onto the roles of a fact type and of a constraint are read
        /// </summary>
        [Test]
        public void Verify_that_the_deprecated_forms_of_a_projection_are_read()
        {
            var cache = OrmContentReader.Read(DeprecatedContent).Cache;
            var roles = ((FactType)cache["_F"].Value).Roles.Cast<Role>().ToList();
            var constraintRoles = ((UniquenessConstraint)cache["_C"].Value).Roles.Cast<RoleProxy>().ToList();

            Assert.That(roles[0].DerivedFromPathedRole.Id, Is.EqualTo("_P1"));
            Assert.That(roles[1].DerivedFromCalculatedValue.Id, Is.EqualTo("_V"));
            Assert.That(roles[2].DerivedFromConstant.LexicalValue, Is.EqualTo("1"));

            Assert.That(constraintRoles[0].ProjectedFromPathedRole.Id, Is.EqualTo("_P1"));
            Assert.That(constraintRoles[1].ProjectedFromCalculatedValue.Id, Is.EqualTo("_V"));
            Assert.That(constraintRoles[2].ProjectedFromConstant.LexicalValue, Is.EqualTo("2"));
        }

        /// <summary>
        /// Verifies that the deprecated derivation expressions of a fact type and of a subtype are read
        /// </summary>
        [Test]
        public void Verify_that_the_derivation_expressions_are_read()
        {
            var cache = OrmContentReader.Read(DeprecatedContent).Cache;
            var factTypeExpression = ((FactType)cache["_F"].Value).DerivationExpression;
            var subtypeExpression = ((EntityType)cache["_T"].Value).DerivationExpression;

            Assert.That(factTypeExpression.Body, Is.EqualTo("A derived fact type"));
            Assert.That(factTypeExpression.DerivationStorage, Is.EqualTo(DerivationExpressionStorageType.PartiallyDerivedAndStored));
            Assert.That(subtypeExpression.Body, Is.EqualTo("A derived subtype"));
        }

        /// <summary>
        /// Verifies that content that has no place in the model is not ignored silently
        /// </summary>
        /// <param name="content">
        /// The XML inside a derivation path
        /// </param>
        /// <param name="element">
        /// The name of the element that is not supported
        /// </param>
        [TestCase("<orm:CalculatedValues/>", "orm:CalculatedValues", Description = "calculated values without a role path to which they belong")]
        [TestCase("<orm:PathComponents><orm:RolePath id='_L'><orm:Conditions><orm:Other/></orm:Conditions></orm:RolePath></orm:PathComponents>", "orm:Other", Description = "an unknown element in a list")]
        [TestCase("<orm:PathComponents><orm:RolePath id='_L'><orm:RootObjectType ref='_T'><orm:Other/></orm:RootObjectType></orm:RolePath></orm:PathComponents>", "orm:Other", Description = "an unknown element in a reference")]
        public void Verify_that_content_that_is_not_supported_is_reported(string content, string element)
        {
            Assert.That(() => OrmContentReader.ReadModelThings($"<orm:ORMModel id='_M'><orm:Facts><orm:Fact id='_F'><orm:DerivationRule><orm:FactTypeDerivationPath id='_D'>{content}</orm:FactTypeDerivationPath></orm:DerivationRule></orm:Fact></orm:Facts></orm:ORMModel>"),
                Throws.TypeOf<NotSupportedException>().With.Message.Contains($"The {element} element"));
        }

        /// <summary>
        /// Verifies that a role of a constraint cannot be projected from a path root, which only the current form of a projection supports
        /// </summary>
        [Test]
        public void Verify_that_a_path_root_is_reported_in_the_deprecated_form_of_a_projection()
        {
            Assert.That(() => OrmContentReader.ReadModelThings(DeprecatedContent.Replace("<orm:PathedRole ref='_P1'/></orm:ProjectedFrom>", "<orm:PathRoot ref='_L'/></orm:ProjectedFrom>")),
                Throws.TypeOf<NotSupportedException>().With.Message.Contains("The orm:PathRoot element"));
        }

        /// <summary>
        /// Verifies that a derivation path can be removed from the model by a second synchronization, together with everything it
        /// contains, while the role path that it shares with another owner is kept
        /// </summary>
        [Test]
        public void Verify_that_a_shared_role_path_is_kept_when_a_derivation_path_is_removed()
        {
            List<DTO.ModelThing> dtos;

            using (var stream = File.OpenRead(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "RolePaths.orm")))
            {
                dtos = new OrmXmlReader().Read(stream).ToList();
            }

            var synchronizedAssembler = new Assembler();
            synchronizedAssembler.Synchronize(dtos);

            var factType = dtos.OfType<DTO.FactType>().Single(x => x.Id == "_FixedAge");
            factType.DerivationRule = null;
            synchronizedAssembler.Synchronize(new[] { factType });

            var cache = synchronizedAssembler.Cache;

            Assert.That(new[] { "_FixedPath", "_FixedRolePath", "_FixedRoot", "_FixedProjection", "_FixedAgeProjection", "_FixedConstant" }.Where(x => cache.ContainsKey(x)), Is.Empty);
            Assert.That(new[] { "_RolePath", "_Root", "_Query" }.Where(x => cache.ContainsKey(x)).Count(), Is.EqualTo(3));
        }

        /// <summary>
        /// Verifies that every reference from an element of a role path in the sample models of NORMA is a reference to an element that is read
        /// </summary>
        [Test]
        public void Verify_that_the_references_of_the_role_paths_in_the_sample_models_resolve()
        {
            var unresolved = new List<string>();
            var numberOfReferences = 0;

            foreach (var path in Directory.GetFiles(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "NORMA"), "*.orm", SearchOption.AllDirectories))
            {
                List<DTO.ModelThing> modelThings;

                try
                {
                    using (var stream = File.OpenRead(path))
                    {
                        modelThings = new OrmXmlReader().Read(stream).ToList();
                    }
                }
                catch (UnsupportedOrmFormatException)
                {
                    continue;
                }

                var identifiers = new HashSet<string>(modelThings.Select(x => x.Id));

                foreach (var modelThing in modelThings.Where(IsPartOfRolePath))
                {
                    foreach (var property in modelThing.GetType().GetProperties())
                    {
                        var value = property.GetValue(modelThing);
                        var references = (value as IEnumerable<string> ?? new[] { value as string }).Where(x => x != null && x.StartsWith("_")).ToList();

                        numberOfReferences += references.Count;
                        unresolved.AddRange(references.Where(x => !identifiers.Contains(x)).Select(x => $"{Path.GetFileName(path)} {modelThing.GetType().Name}.{property.Name} {x}"));
                    }
                }
            }

            Assert.That(numberOfReferences, Is.GreaterThan(500));
            Assert.That(unresolved, Is.Empty);
        }

        /// <summary>
        /// Asserts whether an element is an owner of role paths, or is contained by one
        /// </summary>
        /// <param name="modelThing">
        /// The element
        /// </param>
        /// <returns>
        /// true when the element is a part of a role path or of its owner
        /// </returns>
        private static bool IsPartOfRolePath(DTO.ModelThing modelThing)
        {
            return modelThing is DTO.RolePathOwner
                || modelThing is DTO.RolePath
                || modelThing is DTO.PathedRole
                || modelThing is DTO.RolePathObjectTypeRoot
                || modelThing is DTO.ConstraintRoleSequenceJoinPathProjection
                || modelThing is DTO.ConstraintRoleProjection
                || modelThing is DTO.RoleSetDerivationProjection
                || modelThing is DTO.DerivedRoleProjection;
        }

        /// <summary>
        /// Verifies that the container of the elements that have one is the element of which a composite property contains them
        /// </summary>
        /// <param name="modelThings">
        /// The elements that are read
        /// </param>
        private static void VerifyContainers(IReadOnlyCollection<DTO.ModelThing> modelThings)
        {
            var modelThingsById = modelThings.ToDictionary(x => x.Id);
            var withoutContainer = new List<string>();

            foreach (var modelThing in modelThings.Where(x => x.GetType().GetProperty("Container") != null))
            {
                var identifier = (string)modelThing.GetType().GetProperty("Container").GetValue(modelThing) ?? string.Empty;

                if (!modelThingsById.TryGetValue(identifier, out var container) || !ContainedIdentifiers(container).Contains(modelThing.Id))
                {
                    withoutContainer.Add($"{modelThing.GetType().Name} {modelThing.Id} in {identifier}");
                }
            }

            Assert.That(withoutContainer, Is.Empty);
        }

        /// <summary>
        /// Gets the unique identifiers in the composite properties of an element
        /// </summary>
        /// <param name="container">
        /// The element that contains other elements
        /// </param>
        /// <returns>
        /// The unique identifiers of the elements that it contains
        /// </returns>
        private static IEnumerable<string> ContainedIdentifiers(DTO.ModelThing container)
        {
            return container.GetType().GetProperties()
                .Where(x => x.GetCustomAttribute<Common.PropertyAttribute>()?.Aggregation == AggregationKind.Composite)
                .Select(x => x.GetValue(container))
                .SelectMany(x => x as IEnumerable<string> ?? new[] { x as string });
        }

        /// <summary>
        /// Gets an element of the model
        /// </summary>
        /// <typeparam name="T">
        /// The type of the element
        /// </typeparam>
        /// <param name="id">
        /// The unique identifier of the element
        /// </param>
        /// <returns>
        /// The element
        /// </returns>
        private T Get<T>(string id) where T : ModelThing
        {
            return (T)this.assembler.Cache[id].Value;
        }
    }
}
