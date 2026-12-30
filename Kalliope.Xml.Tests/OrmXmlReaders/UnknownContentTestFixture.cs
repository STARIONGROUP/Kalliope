// -------------------------------------------------------------------------------------------------
// <copyright file="UnknownContentTestFixture.cs" company="Starion Group S.A.">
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
    using System.Text;
    using System.Xml;

    using Kalliope.Common;
    using Kalliope.DTO;
    using Kalliope.Xml.Readers;

    using Microsoft.Extensions.Logging;

    using Moq;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests to verify that XML elements that are not supported are skipped and logged, or that an
    /// exception is thrown when the <see cref="OrmXmlReader"/> is strict
    /// </summary>
    [TestFixture]
    public class UnknownContentTestFixture
    {
        /// <summary>
        /// The <see cref="SkippedElementLogger"/> that collects the elements that are skipped
        /// </summary>
        private SkippedElementLogger logger;

        /// <summary>
        /// The <see cref="OrmXmlReader"/> that is tested
        /// </summary>
        private OrmXmlReader ormXmlReader;

        /// <summary>
        /// Creates the <see cref="OrmXmlReader"/> and its logger
        /// </summary>
        [SetUp]
        public void Setup()
        {
            this.logger = new SkippedElementLogger();

            var loggerFactory = new Mock<ILoggerFactory>();
            loggerFactory.Setup(x => x.CreateLogger(It.IsAny<string>())).Returns(this.logger);

            this.ormXmlReader = new OrmXmlReader(loggerFactory.Object);
        }

        /// <summary>
        /// Verifies that an unknown element is skipped with all its content, and that the content after it is read
        /// </summary>
        [Test]
        public void Verify_that_an_unknown_element_is_skipped_and_logged_and_that_the_content_after_it_is_read()
        {
            var modelThings = this.Read("<orm:Unknown id=\"_U\"><orm:EntityType id=\"_NOT\"/><orm:Nested><orm:Deep/></orm:Nested></orm:Unknown><orm:EntityType id=\"_E\" Name=\"Person\"/>");

            Assert.That(modelThings.OfType<EntityType>().Select(x => x.Id), Is.EqualTo(new[] { "_E" }));

            // the elements inside a skipped element are not logged
            Assert.That(this.logger.SkippedElements, Is.EqualTo(new[] { ("orm:Unknown", 4, 2) }));
        }

        /// <summary>
        /// Verifies that the element after an empty unknown element is read
        /// </summary>
        [Test]
        public void Verify_that_an_unknown_element_without_content_does_not_cause_the_next_element_to_be_skipped()
        {
            var modelThings = this.Read("<orm:Unknown/><orm:EntityType id=\"_E\" Name=\"Person\"/>");

            Assert.That(modelThings.OfType<EntityType>().Select(x => x.Id), Is.EqualTo(new[] { "_E" }));
            Assert.That(this.logger.SkippedElements.Select(x => x.Name), Is.EqualTo(new[] { "orm:Unknown" }));
        }

        /// <summary>
        /// Verifies that an unknown child is logged for an element of which only the attributes are read
        /// </summary>
        [Test]
        public void Verify_that_an_unknown_child_of_an_element_of_which_only_attributes_are_read_is_logged()
        {
            var modelThings = this.Read("<orm:ValueType id=\"_V\" Name=\"Code\"><orm:ConceptualDataType id=\"_D\" ref=\"_T\" Length=\"5\"><orm:Unknown/></orm:ConceptualDataType></orm:ValueType><orm:EntityType id=\"_E\" Name=\"Person\"/>");

            Assert.That(modelThings.OfType<DataTypeUse>().Single().Length, Is.EqualTo(5));
            Assert.That(modelThings.OfType<EntityType>().Count(), Is.EqualTo(1));
            Assert.That(this.logger.SkippedElements.Select(x => x.Name), Is.EqualTo(new[] { "orm:Unknown" }));
        }

        /// <summary>
        /// Verifies that supported content is neither logged nor rejected
        /// </summary>
        [Test]
        public void Verify_that_nothing_is_logged_when_all_content_is_supported()
        {
            this.ormXmlReader.Strict = true;

            Assert.That(() => this.Read("<orm:EntityType id=\"_E\" Name=\"Person\"/>"), Throws.Nothing);
            Assert.That(this.logger.SkippedElements, Is.Empty);
        }

        /// <summary>
        /// Verifies that an unknown element causes an exception that names the element and its line when the reader is strict
        /// </summary>
        /// <param name="objects">
        /// The XML content of the Objects element
        /// </param>
        [TestCase("<orm:Unknown/>")]
        [TestCase("<orm:EntityType id=\"_E\" Name=\"Person\"><orm:Notes><orm:Note id=\"_N\"><orm:Text>x</orm:Text><orm:Unknown/></orm:Note></orm:Notes></orm:EntityType>")]
        [TestCase("<orm:EntityType id=\"_E\" Name=\"Person\"><orm:PreferredIdentifier ref=\"_U\"><orm:Unknown/></orm:PreferredIdentifier></orm:EntityType>")]
        [TestCase("<orm:EntityType id=\"_E\" Name=\"Person\"><orm:Unknown/></orm:EntityType>")]
        [TestCase("<orm:EntityType id=\"_E\" Name=\"Person\"><orm:Notes><orm:Note id=\"_N\"><orm:Unknown/></orm:Note></orm:Notes></orm:EntityType>")]
        [TestCase("<orm:ValueType id=\"_V\" Name=\"Code\"><orm:ValueRestriction><orm:Unknown/></orm:ValueRestriction></orm:ValueType>")]
        [TestCase("<orm:ValueType id=\"_V\" Name=\"Code\"><orm:ConceptualDataType id=\"_D\" ref=\"_T\"><orm:Unknown/></orm:ConceptualDataType></orm:ValueType>")]
        public void Verify_that_an_unknown_element_causes_an_exception_when_the_reader_is_strict(string objects)
        {
            this.ormXmlReader.Strict = true;

            Assert.That(() => this.Read(objects), Throws.TypeOf<NotSupportedException>().With.Message.Contains("orm:Unknown").And.Message.Contains("line 4"));
            Assert.That(this.logger.SkippedElements, Is.Empty);
        }

        /// <summary>
        /// Verifies that the sections that NORMA derives from the ORM model are skipped with all their content, without a warning and
        /// also when the reader is strict, and that the content after them is read
        /// </summary>
        /// <param name="content">
        /// The XML content of the root element that is placed before an ORM diagram, in which x is the prefix of the section
        /// </param>
        /// <param name="namespaceUri">
        /// The XML namespace of the section
        /// </param>
        [TestCase("<x:model xmlns:x=\"{0}\"><x:conceptTypes/></x:model>", "http://schemas.neumont.edu/ORM/Abstraction/2007-06/Core")]
        [TestCase("<x:Bridge xmlns:x=\"{0}\"/>", "http://schemas.neumont.edu/ORM/Bridge/2007-06/ORMToORMAbstraction")]
        [TestCase("<x:MappingCustomization xmlns:x=\"{0}\"/>", "http://schemas.neumont.edu/ORM/Bridge/2007-06/ORMAbstractionToConceptualDatabase")]
        [TestCase("<x:Catalog xmlns:x=\"{0}\"><Unknown/></x:Catalog>", "http://schemas.neumont.edu/ORM/Relational/2007-06/ConceptualDatabase")]
        [TestCase("<x:RelationalDiagram xmlns:x=\"{0}\"/>", "http://schemas.neumont.edu/ORM/2007-11/RelationalView")]
        [TestCase("<x:DiagramDisplay xmlns:x=\"{0}\"/>", "http://schemas.neumont.edu/ORM/2008-11/DiagramDisplay")]
        [TestCase("<orm:GenerationState id=\"_G\"><orm:GenerationSettings><x:SchemaGenerationSetting xmlns:x=\"{0}\"/></orm:GenerationSettings></orm:GenerationState>", "http://schemas.neumont.edu/ORM/Bridge/2007-06/ORMAbstractionToConceptualDatabase")]
        [TestCase("<orm:NameGenerator id=\"_N\"><orm:Refinements><x:RelationalNameGenerator xmlns:x=\"{0}\"/></orm:Refinements></orm:NameGenerator>", "http://schemas.neumont.edu/ORM/Bridge/2007-06/ORMAbstractionToConceptualDatabase")]
        public void Verify_that_a_section_that_is_not_in_scope_is_skipped_without_a_warning(string content, string namespaceUri)
        {
            this.ormXmlReader.Strict = true;

            var modelThings = this.ReadRoot(content.Replace("{0}", namespaceUri) + "<orm:ORMDiagram id=\"_DIAGRAM\"/>");

            Assert.That(modelThings.OfType<OrmDiagram>().Single().Id, Is.EqualTo("_DIAGRAM"));
            Assert.That(this.logger.SkippedElements, Is.Empty);
            Assert.That(this.logger.OutOfScopeElements, Has.Count.EqualTo(1));
        }

        /// <summary>
        /// Verifies that a model with a relational model, as NORMA saves it, can be read when the reader is strict
        /// </summary>
        [Test]
        public void Verify_that_a_file_with_a_relational_model_is_read_when_the_reader_is_strict()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "NORMA", "TestSuites", "RelationalTests", "FullRegeneration", "Tests.Test5.Compare.orm");
            this.ormXmlReader.Strict = true;

            var modelThings = this.ormXmlReader.Read(path).ToList();

            Assert.That(modelThings.OfType<EntityType>(), Is.Not.Empty);
            Assert.That(this.logger.SkippedElements, Is.Empty);
            Assert.That(this.logger.OutOfScopeElements.Select(x => x.Name), Does.Contain("rcd:Catalog"));
        }

        /// <summary>
        /// Verifies that an unknown element is logged when it directly follows a text element, without whitespace
        /// </summary>
        [Test]
        public void Verify_that_an_unknown_element_directly_after_a_text_element_is_logged()
        {
            var modelThings = this.Read("<orm:EntityType id=\"_E\" Name=\"Person\"><orm:Definitions><orm:Definition id=\"_D\"><orm:Text>d</orm:Text><orm:Unknown/></orm:Definition></orm:Definitions><orm:Notes><orm:Note id=\"_N\"><orm:Text>n</orm:Text><orm:Unknown/></orm:Note></orm:Notes></orm:EntityType>");

            Assert.That(modelThings.OfType<Definition>().Single().Text, Is.EqualTo("d"));
            Assert.That(modelThings.OfType<Note>().Single().Text, Is.EqualTo("n"));
            Assert.That(this.logger.SkippedElements.Select(x => x.Name), Is.EqualTo(new[] { "orm:Unknown", "orm:Unknown" }));
        }

        /// <summary>
        /// Verifies that the expanded data of a reading is read when it directly follows the data, without whitespace
        /// </summary>
        [Test]
        public void Verify_that_expanded_data_directly_after_data_is_read()
        {
            var modelThings = this.ReadModel("<orm:Facts><orm:Fact id=\"_F\"><orm:ReadingOrders><orm:ReadingOrder id=\"_RO\"><orm:Readings><orm:Reading id=\"_R\"><orm:Data>{0} has {1}</orm:Data><orm:ExpandedData><orm:RoleText RoleIndex=\"0\" FollowingText=\"has\"/></orm:ExpandedData></orm:Reading></orm:Readings></orm:ReadingOrder></orm:ReadingOrders></orm:Fact></orm:Facts>");

            var reading = modelThings.OfType<Reading>().Single();

            Assert.That(reading.Data, Is.EqualTo("{0} has {1}"));
            Assert.That(reading.ExpandedData, Is.EqualTo(new[] { "_R:0" }));
            Assert.That(reading.FrontText, Is.Null);
            Assert.That(this.logger.SkippedElements, Is.Empty);
        }

        /// <summary>
        /// Verifies that the text before the first role of a reading is read, and that it is available in the object graph
        /// </summary>
        /// <param name="roleText">
        /// The XML of the text of a role that follows the front text, which is empty when only the front text is present
        /// </param>
        [TestCase("")]
        [TestCase("<orm:RoleText RoleIndex=\"0\" FollowingText=\" has \"/>")]
        public void Verify_that_the_front_text_of_a_reading_is_read(string roleText)
        {
            var modelThings = this.ReadModel($"<orm:Facts><orm:Fact id=\"_F\"><orm:ReadingOrders><orm:ReadingOrder id=\"_RO\"><orm:Readings><orm:Reading id=\"_R\"><orm:Data>the {{0}} has {{1}}</orm:Data><orm:ExpandedData FrontText=\"the \">{roleText}</orm:ExpandedData></orm:Reading></orm:Readings></orm:ReadingOrder></orm:ReadingOrders></orm:Fact></orm:Facts>").ToList();

            var assembler = new Kalliope.Dal.Assembler();
            assembler.Synchronize(modelThings);

            Assert.That(modelThings.OfType<Reading>().Single().FrontText, Is.EqualTo("the "));
            Assert.That(((Kalliope.Core.Reading)assembler.Cache["_R"].Value).FrontText, Is.EqualTo("the "));
        }

        /// <summary>
        /// Verifies that the content of a role is read when it follows an unknown element
        /// </summary>
        [Test]
        public void Verify_that_the_role_player_is_read_after_an_unknown_child_of_a_role()
        {
            var modelThings = this.ReadModel("<orm:Facts><orm:Fact id=\"_F\"><orm:FactRoles><orm:Role id=\"_R\"><orm:Unknown><orm:Deep/></orm:Unknown><orm:RolePlayer ref=\"_E\"/></orm:Role></orm:FactRoles></orm:Fact></orm:Facts>");

            Assert.That(modelThings.OfType<Role>().Single().RolePlayer, Is.EqualTo("_E"));
            Assert.That(this.logger.SkippedElements.Select(x => x.Name), Is.EqualTo(new[] { "orm:Unknown" }));
        }

        /// <summary>
        /// Verifies that an unknown child is logged once in elements that do not occur in the test models, or of which
        /// only a reference is read
        /// </summary>
        /// <param name="content">
        /// The XML content of the root element
        /// </param>
        [TestCase("<orm:ORMModel id=\"_M\"><orm:Functions><orm:Function id=\"_F\"><orm:Unknown/></orm:Function></orm:Functions></orm:ORMModel>")]
        [TestCase("<orm:ORMModel id=\"_M\"><orm:DataTypes><orm:MoneyNumericDataType id=\"_D\"><orm:Unknown/></orm:MoneyNumericDataType></orm:DataTypes></orm:ORMModel>")]
        [TestCase("<orm:ORMModel id=\"_M\"><orm:Extensions><orm:CustomProperty id=\"_C\"><orm:Definition ref=\"_D\"><orm:Unknown/></orm:Definition></orm:CustomProperty></orm:Extensions></orm:ORMModel>")]
        [TestCase("<orm:DisplayState id=\"_D\"><orm:Unknown/></orm:DisplayState>")]
        [TestCase("<orm:Grouping id=\"_S\"><orm:Unknown/></orm:Grouping>")]
        [TestCase("<orm:GenerationState id=\"_G\"><orm:Unknown/></orm:GenerationState>")]
        [TestCase("<orm:GenerationState id=\"_G\"><orm:GenerationSettings><orm:Unknown/></orm:GenerationSettings></orm:GenerationState>")]
        [TestCase("<orm:NameGenerator id=\"_N\"><orm:Unknown/></orm:NameGenerator>")]
        [TestCase("<orm:NameGenerator id=\"_N\"><orm:Refinements><orm:Unknown/></orm:Refinements></orm:NameGenerator>")]
        [TestCase("<orm:Grouping id=\"_S\"><orm:Groups><orm:Group id=\"_G\" Name=\"\"><orm:NestedGroups><orm:Unknown/></orm:NestedGroups></orm:Group></orm:Groups></orm:Grouping>")]
        [TestCase("<orm:ElementOrganizations id=\"_O\"><orm:Unknown/></orm:ElementOrganizations>")]
        [TestCase("<orm:ElementOrganizations id=\"_O\"><orm:Hierarchies><orm:Hierarchy id=\"_H\"><orm:ObjectTypes><orm:ObjectType id=\"_A\"><orm:HierarchyChildren><orm:HierarchyChild id=\"_C\"><orm:Unknown/></orm:HierarchyChild></orm:HierarchyChildren></orm:ObjectType></orm:ObjectTypes></orm:Hierarchy></orm:Hierarchies></orm:ElementOrganizations>")]
        [TestCase("<orm:ElementOrganizations id=\"_O\"><orm:Hierarchies><orm:Hierarchy id=\"_H\"><orm:ObjectTypes><orm:ObjectType id=\"_A\"><orm:PossibleChildRoles><orm:ChildRole id=\"_C\"><orm:Unknown/></orm:ChildRole></orm:PossibleChildRoles></orm:ObjectType></orm:ObjectTypes></orm:Hierarchy></orm:Hierarchies></orm:ElementOrganizations>")]
        [TestCase("<orm:ElementOrganizations id=\"_O\"><orm:Hierarchies><orm:Hierarchy id=\"_H\"><orm:FactTypes><orm:FactType id=\"_A\"><orm:AbsorbedRoles><orm:AbsorbedRole id=\"_R\"><orm:AbsorbedFactType ref=\"_F\"><orm:Unknown/></orm:AbsorbedFactType></orm:AbsorbedRole></orm:AbsorbedRoles></orm:FactType></orm:FactTypes></orm:Hierarchy></orm:Hierarchies></orm:ElementOrganizations>")]
        [TestCase("<orm:ElementOrganizations id=\"_O\"><orm:Hierarchies><orm:Hierarchy id=\"_H\"><orm:FactTypes><orm:FactType id=\"_A\"><orm:AbsorbedRoles><orm:AbsorbedRole id=\"_R\"><orm:AbsorbedObjectType ref=\"_F\"><orm:Unknown/></orm:AbsorbedObjectType></orm:AbsorbedRole></orm:AbsorbedRoles></orm:FactType></orm:FactTypes></orm:Hierarchy></orm:Hierarchies></orm:ElementOrganizations>")]
        [TestCase("<orm:ElementOrganizations id=\"_O\"><orm:HierarchyColorSchemes><orm:HierarchyColorScheme id=\"_S\"><orm:DisplayedHierarchies><orm:DisplayedHierarchy ref=\"_H\"><orm:Unknown/></orm:DisplayedHierarchy></orm:DisplayedHierarchies></orm:HierarchyColorScheme></orm:HierarchyColorSchemes></orm:ElementOrganizations>")]
        public void Verify_that_an_unknown_child_is_logged_once(string content)
        {
            this.ReadRoot(content);

            Assert.That(this.logger.SkippedElements.Select(x => x.Name), Is.EqualTo(new[] { "orm:Unknown" }));
        }

        /// <summary>
        /// Verifies that elements that are part of the format but not supported, or that are not supported in the place
        /// where they occur, are logged and do not stop the content after them from being read
        /// </summary>
        /// <param name="content">
        /// The XML content of the root element that is placed before an ORM diagram
        /// </param>
        /// <param name="expected">
        /// The name of the element that is expected to be skipped
        /// </param>
        [TestCase("<orm:Grouping id=\"_S\"><orm:Groups><orm:Group id=\"_G\" Name=\"\"><orm:GroupTypes><orm:ShapeColorGroupType id=\"_T\"/></orm:GroupTypes></orm:Group></orm:Groups></orm:Grouping>", "orm:ShapeColorGroupType")]
        [TestCase("<orm:DisplayState id=\"_D\"><orm:GlobalDisplayOptions><orm:Deep/></orm:GlobalDisplayOptions></orm:DisplayState>", "orm:Deep")]
        [TestCase("<orm:ElementOrganizations id=\"_O\"><orm:XmlSchemaCustomization/></orm:ElementOrganizations>", "orm:XmlSchemaCustomization")]
        [TestCase("<orm:ElementOrganizations id=\"_O\"><orm:GlobalDefaultReferenceModeNaming/></orm:ElementOrganizations>", "orm:GlobalDefaultReferenceModeNaming")]
        [TestCase("<orm:ORMModel id=\"_M\"><orm:ModelErrors><orm:ORMElementsNotOnDiagramError id=\"_X\"><orm:Deep/></orm:ORMElementsNotOnDiagramError></orm:ModelErrors></orm:ORMModel>", "orm:ORMElementsNotOnDiagramError")]
        [TestCase("<orm:ORMModel id=\"_M\"><orm:Objects><orm:ValueType id=\"_V\"><orm:PreferredIdentifier ref=\"_U\"/></orm:ValueType></orm:Objects></orm:ORMModel>", "orm:PreferredIdentifier")]
        [TestCase("<orm:ORMModel id=\"_M\"><orm:Objects><orm:ValueType id=\"_V\"><orm:NestedPredicate id=\"_N\" ref=\"_F\"/></orm:ValueType></orm:Objects></orm:ORMModel>", "orm:NestedPredicate")]
        [TestCase("<orm:ORMModel id=\"_M\"><orm:Facts><orm:Fact id=\"_F\"><orm:ImpliedByObjectification ref=\"_O\"/></orm:Fact></orm:Facts></orm:ORMModel>", "orm:ImpliedByObjectification")]
        public void Verify_that_an_unsupported_element_is_logged_and_that_the_content_after_it_is_read(string content, string expected)
        {
            var modelThings = this.ReadRoot(content + "<orm:ORMDiagram id=\"_DIAGRAM\"/>");

            Assert.That(modelThings.OfType<OrmDiagram>().Single().Id, Is.EqualTo("_DIAGRAM"));
            Assert.That(this.logger.SkippedElements.Select(x => x.Name), Is.EqualTo(new[] { expected }));
        }

        /// <summary>
        /// Verifies that the elements that only a <see cref="CustomReferenceMode"/> supports are skipped and logged for an
        /// <see cref="IntrinsicReferenceMode"/>, and that the kind after it is read
        /// </summary>
        /// <param name="element">
        /// The XML of the element that is not supported
        /// </param>
        /// <param name="expected">
        /// The name of the element that is expected to be skipped
        /// </param>
        [TestCase("<orm:CustomFormatString>{0}{1}</orm:CustomFormatString>", "orm:CustomFormatString")]
        [TestCase("<orm:DefaultDataType ref=\"_D\"/>", "orm:DefaultDataType")]
        public void Verify_that_the_elements_of_a_custom_reference_mode_are_skipped_for_an_intrinsic_reference_mode(string element, string expected)
        {
            var xml = "<orm:IntrinsicReferenceMode xmlns:orm=\"http://schemas.neumont.edu/ORM/2006-04/ORMCore\" id=\"_I\" Name=\"id\">"
                + element
                + "<orm:Kind ref=\"_K\"/></orm:IntrinsicReferenceMode>";

            var intrinsicReferenceMode = new IntrinsicReferenceMode();
            var intrinsicReferenceModeXmlReader = new IntrinsicReferenceModeXmlReader(new UnknownContentHandler(this.logger, false));

            using (var stringReader = new StringReader(xml))
            using (var xmlReader = XmlReader.Create(stringReader))
            {
                xmlReader.MoveToContent();
                intrinsicReferenceModeXmlReader.ReadXml(intrinsicReferenceMode, xmlReader, new List<ModelThing>());
            }

            Assert.That(this.logger.SkippedElements.Select(x => x.Name), Is.EqualTo(new[] { expected }));
            Assert.That(intrinsicReferenceMode.Kind, Is.EqualTo("_K"));
        }

        /// <summary>
        /// Verifies that the <see cref="OrmXmlReader"/> is not strict by default
        /// </summary>
        [Test]
        public void Verify_that_the_reader_is_not_strict_by_default()
        {
            Assert.That(new OrmXmlReader().Strict, Is.False);
        }

        /// <summary>
        /// Verifies that a value that is not the name of an enumeration literal is logged and ignored, and that it causes an
        /// exception when the reader is strict. Numbers, lists and names in another case are not valid in an .orm file either
        /// </summary>
        /// <param name="value">
        /// The value that is not a literal
        /// </param>
        [TestCase("Unknown")]
        [TestCase("acyclic")]
        [TestCase("99")]
        [TestCase("1")]
        [TestCase("Reflexive,Irreflexive")]
        [TestCase("")]
        public void Verify_that_a_value_that_is_not_an_enumeration_literal_is_not_hidden(string value)
        {
            var content = $"<orm:Constraints>\n<orm:RingConstraint id=\"_R\" Name=\"RingConstraint1\" Type=\"{value}\"/></orm:Constraints>";

            var ringConstraint = this.ReadModel(content).OfType<RingConstraint>().Single();

            Assert.That(ringConstraint.RingType, Is.EqualTo(RingConstraintType.Undefined));
            Assert.That(this.logger.IgnoredValues, Is.EqualTo(new[] { ("orm:RingConstraint", "Type", value) }));
            Assert.That(this.logger.SkippedElements, Is.Empty);

            this.ormXmlReader.Strict = true;

            Assert.That(() => this.ReadModel(content), Throws.TypeOf<NotSupportedException>().With.Message.Contains($"'{value}'").And.Message.Contains("Type").And.Message.Contains("orm:RingConstraint").And.Message.Contains("line 4"));
        }

        /// <summary>
        /// Verifies that the object types to which a custom property applies are read, and that a name that is not known is
        /// logged and ignored without an effect on the others
        /// </summary>
        [Test]
        public void Verify_that_an_unknown_name_in_a_list_of_enumeration_literals_is_logged()
        {
            const string file = "<ormRoot:ORM2 xmlns:ormRoot='http://schemas.neumont.edu/ORM/2006-04/ORMRoot' xmlns:orm='http://schemas.neumont.edu/ORM/2006-04/ORMCore' xmlns:cp='http://schemas.neumont.edu/ORM/2007-11/CustomProperties'>"
                                + "<orm:ORMModel id='_M'/><cp:CustomPropertyGroup id='_G' name='Group' isDefault='false'><cp:PropertyDefinitions>"
                                + "<cp:Definition id='_D' name='Property' category='Category' dataType='CustomEnumeration' ORMTypes='EntityType, Unknown, Role'/>"
                                + "</cp:PropertyDefinitions></cp:CustomPropertyGroup></ormRoot:ORM2>";

            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(file)))
            {
                var definition = this.ormXmlReader.Read(stream).OfType<CustomPropertyDefinition>().Single();

                Assert.That(definition.DataType, Is.EqualTo(CustomPropertyDataType.CustomEnumeration));
                Assert.That(definition.ORMTypes, Is.EqualTo(new[] { ORMType.EntityType, ORMType.Role }));
                Assert.That(this.logger.IgnoredValues, Is.EqualTo(new[] { ("cp:Definition", "ORMTypes", "Unknown") }));
            }
        }

        /// <summary>
        /// Verifies that a missing argument causes an <see cref="ArgumentNullException"/>
        /// </summary>
        [Test]
        public void Verify_that_arguments_are_checked()
        {
            Assert.That(() => new UnknownContentHandler(null, false), Throws.ArgumentNullException);
            Assert.That(() => new OrmRootXmlReader(null), Throws.ArgumentNullException);
            Assert.That(() => new EntityTypeXmlReader(null), Throws.ArgumentNullException);

            var unknownContentHandler = new UnknownContentHandler(this.logger, false);

            Assert.That(() => unknownContentHandler.Handle(null), Throws.ArgumentNullException);
            Assert.That(() => unknownContentHandler.HandleChildElements(null), Throws.ArgumentNullException);
            Assert.That(() => unknownContentHandler.HandleAttributeValue(null, "Type", "Value"), Throws.ArgumentNullException);
        }

        /// <summary>
        /// Reads an ORM model that contains the provided object types, which are placed on line 4
        /// </summary>
        /// <param name="objects">
        /// The XML content of the Objects element
        /// </param>
        /// <returns>
        /// The <see cref="ModelThing"/>s that are read
        /// </returns>
        private List<ModelThing> Read(string objects)
        {
            return this.ReadModel("<orm:Objects>\n" + objects + "</orm:Objects>");
        }

        /// <summary>
        /// Reads an ORM model with the provided content, which starts on line 3
        /// </summary>
        /// <param name="content">
        /// The XML content of the ORMModel element
        /// </param>
        /// <returns>
        /// The <see cref="ModelThing"/>s that are read
        /// </returns>
        private List<ModelThing> ReadModel(string content)
        {
            return this.ReadRoot("<orm:ORMModel id=\"_M\" Name=\"Model\">\n" + content + "</orm:ORMModel>");
        }

        /// <summary>
        /// Reads an ORM file with the provided content, which starts on line 2
        /// </summary>
        /// <param name="content">
        /// The XML content of the root element
        /// </param>
        /// <returns>
        /// The <see cref="ModelThing"/>s that are read
        /// </returns>
        private List<ModelThing> ReadRoot(string content)
        {
            var xml = "<ormRoot:ORM2 xmlns:orm=\"http://schemas.neumont.edu/ORM/2006-04/ORMCore\" xmlns:ormRoot=\"http://schemas.neumont.edu/ORM/2006-04/ORMRoot\">\n"
                + content
                + "</ormRoot:ORM2>";

            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(xml)))
            {
                return this.ormXmlReader.Read(stream).ToList();
            }
        }
    }
}
