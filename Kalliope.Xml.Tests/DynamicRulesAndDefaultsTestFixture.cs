// -------------------------------------------------------------------------------------------------
// <copyright file="DynamicRulesAndDefaultsTestFixture.cs" company="Starion Group S.A.">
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
    using System.Xml.Linq;

    using Kalliope.Common;
    using Kalliope.Core;
    using Kalliope.Dal;
    using Kalliope.Diagrams;

    using NUnit.Framework;

    using ValueType = Kalliope.Core.ValueType;

    /// <summary>
    /// Suite of tests that verify that dynamic rules, default values, the negation of unary fact types and the display options of the
    /// model are read
    /// </summary>
    [TestFixture]
    public class DynamicRulesAndDefaultsTestFixture
    {
        /// <summary>
        /// Verifies that the dynamic rules of the model are read, in the order of the file
        /// </summary>
        [Test]
        public void Verify_that_dynamic_rules_are_read()
        {
            var cache = Synchronize(new Assembler(), Read("DynamicRulesAndDefaults.orm")).Cache;
            var model = (OrmModel)cache["_Model"].Value;
            var rule = (DynamicRule)cache["_CloseTicket"].Value;

            Assert.That(model.GeneralRules.Select(x => x.Name), Is.EqualTo(new[] { "CloseTicket", "OpenNewTicket", "UndefinedRule" }));
            Assert.That(model.GeneralRules[0], Is.SameAs(rule));
            Assert.That(rule.LeadRolePath, Is.SameAs(cache["_CloseTicket.Path"].Value));
            Assert.That(rule.LeadRolePath.PathRoot.RootObjectType, Is.SameAs(cache["_Ticket"].Value));
            Assert.That(rule.LeadRolePath.SubPaths.Select(x => x.Id), Is.EqualTo(new[] { "_CloseTicket.Closed", "_CloseTicket.WasUrgent", "_CloseTicket.Archive", "_CloseTicket.Release" }));
            Assert.That(((DynamicRule)model.GeneralRules[2]).LeadRolePath, Is.Null);
        }

        /// <summary>
        /// Verifies that the state of a role in a dynamic rule is read, and is the current state when the file does not have it
        /// </summary>
        /// <param name="identifier">
        /// The identifier of the role in the path
        /// </param>
        /// <param name="expected">
        /// The expected state
        /// </param>
        [TestCase("_CloseTicket.Closed.Ticket", DynamicRuleNodeState.Deleted)]
        [TestCase("_CloseTicket.WasUrgent.Ticket", DynamicRuleNodeState.Initial)]
        [TestCase("_CloseTicket.Archive.Ticket", DynamicRuleNodeState.Add)]
        [TestCase("_CloseTicket.Release.Ticket", DynamicRuleNodeState.Delete)]
        [TestCase("_CloseTicket.Release.Employee", DynamicRuleNodeState.Current)]
        public void Verify_that_the_state_of_a_role_in_a_dynamic_rule_is_read(string identifier, DynamicRuleNodeState expected)
        {
            var cache = Synchronize(new Assembler(), Read("DynamicRulesAndDefaults.orm")).Cache;

            Assert.That(((PathedRole)cache[identifier].Value).DynamicRuleState, Is.EqualTo(expected));
        }

        /// <summary>
        /// Verifies that the state of the root of a path in a dynamic rule is read, and is the current state when the file does not have it
        /// </summary>
        [Test]
        public void Verify_that_the_state_of_a_path_root_in_a_dynamic_rule_is_read()
        {
            var cache = Synchronize(new Assembler(), Read("DynamicRulesAndDefaults.orm")).Cache;

            Assert.That(((RolePathObjectTypeRoot)cache["_OpenNewTicket.Ticket"].Value).DynamicRuleState, Is.EqualTo(DynamicRuleNodeState.Added));
            Assert.That(((RolePathObjectTypeRoot)cache["_CloseTicket.Ticket"].Value).DynamicRuleState, Is.EqualTo(DynamicRuleNodeState.Current));
        }

        /// <summary>
        /// Verifies that the default value of a value type is read, and is not set when the file does not have it
        /// </summary>
        /// <param name="identifier">
        /// The identifier of the value type
        /// </param>
        /// <param name="defaultState">
        /// The expected state of the default value
        /// </param>
        /// <param name="defaultValue">
        /// The expected default value
        /// </param>
        [TestCase("_Priority", DefaultValueState.UseValue, "3")]
        [TestCase("_Comment", DefaultValueState.EmptyValue, null)]
        [TestCase("_TicketNr", DefaultValueState.UseValue, null)]
        public void Verify_that_the_default_value_of_a_value_type_is_read(string identifier, DefaultValueState defaultState, string defaultValue)
        {
            var valueType = (ValueType)Synchronize(new Assembler(), Read("DynamicRulesAndDefaults.orm")).Cache[identifier].Value;

            Assert.That(valueType.DefaultState, Is.EqualTo(defaultState));
            Assert.That(valueType.DefaultValue, Is.EqualTo(defaultValue));
            Assert.That(valueType.InvariantDefaultValue, Is.EqualTo(defaultValue));
            Assert.That(valueType.ConceptualDataType, Is.Not.Null);
        }

        /// <summary>
        /// Verifies that the default value of a role is read, and is not set when the file does not have it
        /// </summary>
        /// <param name="identifier">
        /// The identifier of the role
        /// </param>
        /// <param name="defaultState">
        /// The expected state of the default value
        /// </param>
        /// <param name="defaultValue">
        /// The expected default value
        /// </param>
        /// <param name="invariantDefaultValue">
        /// The expected default value that does not depend on the culture
        /// </param>
        [TestCase("_TicketHasPriority.Priority", DefaultValueState.UseValue, "1", "1")]
        [TestCase("_TicketHasResolution.Comment", DefaultValueState.IgnoreContext, null, null)]
        [TestCase("_TicketIsOpen.Ticket", DefaultValueState.UseValue, "True", null)]
        [TestCase("_TicketHasPriority.Ticket", DefaultValueState.UseValue, null, null)]
        public void Verify_that_the_default_value_of_a_role_is_read(string identifier, DefaultValueState defaultState, string defaultValue, string invariantDefaultValue)
        {
            var role = (Role)Synchronize(new Assembler(), Read("DynamicRulesAndDefaults.orm")).Cache[identifier].Value;

            Assert.That(role.DefaultState, Is.EqualTo(defaultState));
            Assert.That(role.DefaultValue, Is.EqualTo(defaultValue));
            Assert.That(role.InvariantDefaultValue, Is.EqualTo(invariantDefaultValue));
            Assert.That(role.RolePlayer, Is.Not.Null);
        }

        /// <summary>
        /// Verifies that the pattern of a unary fact type is read, and that a fact type with more roles does not have one
        /// </summary>
        /// <param name="identifier">
        /// The identifier of the fact type
        /// </param>
        /// <param name="expected">
        /// The expected pattern
        /// </param>
        [TestCase("_TicketIsOpen", UnaryValuePattern.RequiredWithNegationDefaultTrue)]
        [TestCase("_TicketIsNotOpen", UnaryValuePattern.Negation)]
        [TestCase("_TicketIsUrgent", UnaryValuePattern.OptionalWithNegationDefaultFalse)]
        [TestCase("_TicketIsArchived", UnaryValuePattern.OptionalWithoutNegation)]
        [TestCase("_TicketHasPriority", UnaryValuePattern.NotUnary)]
        public void Verify_that_the_pattern_of_a_unary_fact_type_is_read(string identifier, UnaryValuePattern expected)
        {
            var factType = (FactType)Synchronize(new Assembler(), Read("DynamicRulesAndDefaults.orm")).Cache[identifier].Value;

            Assert.That(factType.UnaryPattern, Is.EqualTo(expected));
        }

        /// <summary>
        /// Verifies that a unary fact type has the pattern without a negation when the file does not have a pattern, as in files of an
        /// older version of NORMA, and that other fact types do not get a pattern
        /// </summary>
        /// <param name="fileName">
        /// The name of the file in the Data directory
        /// </param>
        [TestCase("NORMA/Documentation/ORMCoreMetaModel.orm")]
        [TestCase("NotesAndDiagram.orm")]
        public void Verify_that_a_unary_fact_type_without_a_pattern_has_no_negation(string fileName)
        {
            var factTypes = Synchronize(new Assembler(), new OrmXmlReader().Read(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", fileName)))
                .Cache.Values.Select(x => x.Value).OfType<FactType>().ToList();
            var unaryFactTypes = factTypes.Where(x => x.Roles.Count == 1).ToList();

            Assert.That(unaryFactTypes, Is.Not.Empty);
            Assert.That(unaryFactTypes.Select(x => x.UnaryPattern), Is.All.EqualTo(UnaryValuePattern.OptionalWithoutNegation));
            Assert.That(factTypes.Except(unaryFactTypes).Select(x => x.UnaryPattern), Is.All.EqualTo(UnaryValuePattern.NotUnary));
        }

        /// <summary>
        /// Verifies that a query with one role does not get the pattern of a unary fact type
        /// </summary>
        [Test]
        public void Verify_that_a_query_with_one_role_does_not_have_a_unary_pattern()
        {
            var queries = Read("RolePaths.orm").OfType<DTO.Subquery>().Where(x => x.Roles.Count == 1).ToList();

            Assert.That(queries, Is.Not.Empty);
            Assert.That(queries.Select(x => x.UnaryPattern), Is.All.EqualTo(UnaryValuePattern.NotUnary));
        }

        /// <summary>
        /// Verifies that the elements that a unary fact type uses for its negation are read, and that they refer back to the fact type
        /// </summary>
        [Test]
        public void Verify_that_the_negation_of_a_unary_fact_type_is_read()
        {
            var cache = Synchronize(new Assembler(), Read("DynamicRulesAndDefaults.orm")).Cache;
            var open = (FactType)cache["_TicketIsOpen"].Value;
            var urgent = (FactType)cache["_TicketIsUrgent"].Value;
            var archived = (FactType)cache["_TicketIsArchived"].Value;

            Assert.That(open.NegationUnaryFactType, Is.SameAs(cache["_TicketIsNotOpen"].Value));
            Assert.That(open.NegationExclusionConstraint, Is.SameAs(cache["_OpenExclusion"].Value));
            Assert.That(open.NegationMandatoryConstraint, Is.SameAs(cache["_OpenMandatory"].Value));
            Assert.That(open.NegationUnaryFactType.PositiveUnaryFactType, Is.SameAs(open));
            Assert.That(open.NegationExclusionConstraint.ControlledByUnaryFactType, Is.SameAs(open));
            Assert.That(open.NegationMandatoryConstraint.ClosesUnaryFactType, Is.SameAs(open));
            Assert.That(open.PositiveUnaryFactType, Is.Null);

            Assert.That(urgent.NegationUnaryFactType.PositiveUnaryFactType, Is.SameAs(urgent));
            Assert.That(urgent.NegationExclusionConstraint.ControlledByUnaryFactType, Is.SameAs(urgent));
            Assert.That(urgent.NegationMandatoryConstraint, Is.Null);

            Assert.That(archived.NegationUnaryFactType, Is.Null);
            Assert.That(archived.NegationExclusionConstraint, Is.Null);
            Assert.That(((MandatoryConstraint)cache["_MC_TicketNr"].Value).ClosesUnaryFactType, Is.Null);
        }

        /// <summary>
        /// Verifies that the display options of the model are read
        /// </summary>
        [Test]
        public void Verify_that_the_display_options_of_the_model_are_read()
        {
            var cache = Synchronize(new Assembler(), Read("DynamicRulesAndDefaults.orm")).Cache;
            var displayState = (DisplayState)cache["_DisplayState"].Value;
            var displayOptions = (OrmDiagramDisplayOptions)displayState.DisplaySettings.Single();

            Assert.That(displayState.Model, Is.SameAs(cache["_Model"].Value));
            Assert.That(displayOptions, Is.SameAs(cache["_DisplayOptions"].Value));
            Assert.That(displayOptions.DisplayRoleNames, Is.EqualTo(RoleNameDisplay.Off));
            Assert.That(displayOptions.DisplayReverseReadings, Is.EqualTo(BinaryFactTypeReadingDisplay.OnlyOneReading));
            Assert.That(displayOptions.DisplayReadingDirection, Is.EqualTo(ReadingDirectionIndicatorDisplay.Always));
            Assert.That(displayOptions.HideNewShapeRefMode, Is.True);
        }

        /// <summary>
        /// Verifies that display options have the default value for the attributes that are not in the file. NORMA does not write an
        /// attribute that has its default value
        /// </summary>
        [Test]
        public void Verify_that_display_options_with_some_attributes_have_default_values_for_the_others()
        {
            var displayOptions = (OrmDiagramDisplayOptions)Synchronize(new Assembler(), Read("NotesAndDiagram.orm")).Cache["_DisplayOptions"].Value;

            Assert.That(displayOptions.DisplayRoleNames, Is.EqualTo(RoleNameDisplay.Off));
            Assert.That(displayOptions.DisplayReverseReadings, Is.EqualTo(BinaryFactTypeReadingDisplay.ShowReverseReading));
            Assert.That(displayOptions.DisplayReadingDirection, Is.EqualTo(ReadingDirectionIndicatorDisplay.Reversed));
            Assert.That(displayOptions.HideNewShapeRefMode, Is.False);
        }

        /// <summary>
        /// Verifies that display options without attributes have the values that NORMA uses by default
        /// </summary>
        [Test]
        public void Verify_that_the_display_options_have_default_values()
        {
            var displayOptions = new OrmDiagramDisplayOptions();

            Assert.That(displayOptions.DisplayRoleNames, Is.EqualTo(RoleNameDisplay.On));
            Assert.That(displayOptions.DisplayReverseReadings, Is.EqualTo(BinaryFactTypeReadingDisplay.ShowReverseReading));
            Assert.That(displayOptions.DisplayReadingDirection, Is.EqualTo(ReadingDirectionIndicatorDisplay.Reversed));
            Assert.That(displayOptions.HideNewShapeRefMode, Is.False);
        }

        /// <summary>
        /// Verifies that the literals of an enumeration are the same as in the ORM2 schema, so that every value in a file is read
        /// </summary>
        /// <param name="type">
        /// The type of the enumeration
        /// </param>
        /// <param name="schema">
        /// The name of the schema
        /// </param>
        /// <param name="names">
        /// The names of the nested schema components that contain the literals
        /// </param>
        [TestCase(typeof(UnaryValuePattern), "ORM2Core.xsd", "UnaryValuePattern")]
        [TestCase(typeof(DefaultValueState), "ORM2Core.xsd", "DefaultValueState")]
        [TestCase(typeof(DynamicRuleNodeState), "ORM2Core.xsd", "DynamicRuleNodeState")]
        [TestCase(typeof(RoleNameDisplay), "ORM2Diagram.xsd", "DisplayOptionsType", "DisplayRoleNames")]
        [TestCase(typeof(BinaryFactTypeReadingDisplay), "ORM2Diagram.xsd", "DisplayOptionsType", "DisplayReverseReadings")]
        [TestCase(typeof(ReadingDirectionIndicatorDisplay), "ORM2Diagram.xsd", "DisplayOptionsType", "DisplayReadingDirection")]
        public void Verify_that_an_enumeration_has_the_literals_of_the_schema(Type type, string schema, params string[] names)
        {
            using (var stream = typeof(OrmXmlReader).Assembly.GetManifestResourceStream($"Kalliope.Xml.Resources.{schema}"))
            {
                var component = names.Aggregate(XDocument.Load(stream).Root, (parent, name) => parent.Descendants().Single(x => x.Name.LocalName != "element" && x.Attribute("name")?.Value == name));
                var literals = component.Descendants().Where(x => x.Name.LocalName == "enumeration").Select(x => x.Attribute("value").Value).ToList();

                Assert.That(literals, Is.Not.Empty);
                Assert.That(Enum.GetNames(type), Is.EquivalentTo(literals));
            }
        }

        /// <summary>
        /// Verifies that the elements of a negation no longer refer to a unary fact type that does not use them anymore, when only the
        /// fact type is synchronized
        /// </summary>
        [Test]
        public void Verify_that_a_negation_is_removed_when_only_the_fact_type_is_synchronized()
        {
            var modelThings = Read("DynamicRulesAndDefaults.orm");
            var assembler = Synchronize(new Assembler(), modelThings);

            var open = modelThings.OfType<DTO.FactType>().Single(x => x.Id == "_TicketIsOpen");
            open.NegationUnaryFactType = null;
            open.NegationExclusionConstraint = null;
            open.NegationMandatoryConstraint = null;

            var cache = Synchronize(assembler, new[] { open }).Cache;
            var urgent = (FactType)cache["_TicketIsUrgent"].Value;

            Assert.That(((FactType)cache["_TicketIsNotOpen"].Value).PositiveUnaryFactType, Is.Null);
            Assert.That(((ExclusionConstraint)cache["_OpenExclusion"].Value).ControlledByUnaryFactType, Is.Null);
            Assert.That(((MandatoryConstraint)cache["_OpenMandatory"].Value).ClosesUnaryFactType, Is.Null);
            Assert.That(urgent.NegationUnaryFactType.PositiveUnaryFactType, Is.SameAs(urgent));
            Assert.That(urgent.NegationExclusionConstraint.ControlledByUnaryFactType, Is.SameAs(urgent));
        }

        /// <summary>
        /// Verifies that changed values and removed references are synchronized to a cache that already contains the model
        /// </summary>
        [Test]
        public void Verify_that_changes_are_synchronized()
        {
            var assembler = Synchronize(new Assembler(), Read("DynamicRulesAndDefaults.orm"));
            var modelThings = Read("DynamicRulesAndDefaults.orm");

            var open = modelThings.OfType<DTO.FactType>().Single(x => x.Id == "_TicketIsOpen");
            open.UnaryPattern = UnaryValuePattern.OptionalWithoutNegation;
            open.NegationUnaryFactType = null;
            open.NegationExclusionConstraint = null;
            open.NegationMandatoryConstraint = null;

            modelThings.OfType<DTO.ValueType>().Single(x => x.Id == "_Priority").DefaultValue = "2";
            modelThings.OfType<DTO.PathedRole>().Single(x => x.Id == "_CloseTicket.Closed.Ticket").DynamicRuleState = DynamicRuleNodeState.Initial;
            modelThings.OfType<DTO.OrmDiagramDisplayOptions>().Single().DisplayRoleNames = RoleNameDisplay.On;
            modelThings.OfType<DTO.OrmModel>().Single().GeneralRules.Remove("_UndefinedRule");
            modelThings.RemoveAll(x => x.Id == "_UndefinedRule");

            var cache = Synchronize(assembler, modelThings).Cache;
            var factType = (FactType)cache["_TicketIsOpen"].Value;

            Assert.That(factType.UnaryPattern, Is.EqualTo(UnaryValuePattern.OptionalWithoutNegation));
            Assert.That(factType.NegationUnaryFactType, Is.Null);
            Assert.That(((FactType)cache["_TicketIsNotOpen"].Value).PositiveUnaryFactType, Is.Null);
            Assert.That(((ExclusionConstraint)cache["_OpenExclusion"].Value).ControlledByUnaryFactType, Is.Null);
            Assert.That(((MandatoryConstraint)cache["_OpenMandatory"].Value).ClosesUnaryFactType, Is.Null);
            Assert.That(((FactType)cache["_TicketIsNotUrgent"].Value).PositiveUnaryFactType, Is.SameAs(cache["_TicketIsUrgent"].Value));
            Assert.That(((ValueType)cache["_Priority"].Value).DefaultValue, Is.EqualTo("2"));
            Assert.That(((PathedRole)cache["_CloseTicket.Closed.Ticket"].Value).DynamicRuleState, Is.EqualTo(DynamicRuleNodeState.Initial));
            Assert.That(((OrmDiagramDisplayOptions)cache["_DisplayOptions"].Value).DisplayRoleNames, Is.EqualTo(RoleNameDisplay.On));
            Assert.That(((OrmModel)cache["_Model"].Value).GeneralRules.Select(x => x.Id), Is.EquivalentTo(new[] { "_CloseTicket", "_OpenNewTicket" }));
            Assert.That(cache.ContainsKey("_UndefinedRule"), Is.False);
        }

        /// <summary>
        /// Synchronizes DTOs with an <see cref="Assembler"/>
        /// </summary>
        /// <param name="assembler">
        /// The <see cref="Assembler"/> that contains the object graph
        /// </param>
        /// <param name="modelThings">
        /// The DTOs
        /// </param>
        /// <returns>
        /// The <see cref="Assembler"/>
        /// </returns>
        private static Assembler Synchronize(Assembler assembler, IEnumerable<DTO.ModelThing> modelThings)
        {
            assembler.Synchronize(modelThings);

            return assembler;
        }

        /// <summary>
        /// Reads an .orm file, and fails on content that is not supported
        /// </summary>
        /// <param name="fileName">
        /// The name of the file in the Data directory
        /// </param>
        /// <returns>
        /// The DTOs that are read
        /// </returns>
        private static List<DTO.ModelThing> Read(string fileName)
        {
            return new OrmXmlReader { Strict = true }.Read(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", fileName)).ToList();
        }
    }
}
