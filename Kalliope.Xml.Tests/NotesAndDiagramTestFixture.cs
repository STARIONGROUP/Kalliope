// -------------------------------------------------------------------------------------------------
// <copyright file="NotesAndDiagramTestFixture.cs" company="Starion Group S.A.">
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
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Xml.Linq;

    using Kalliope.Common;
    using Kalliope.Core;
    using Kalliope.CustomProperties;
    using Kalliope.Dal;
    using Kalliope.Diagrams;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests that verify that the references of model notes, the content of diagrams and the definitions of custom
    /// properties are read
    /// </summary>
    [TestFixture]
    public class NotesAndDiagramTestFixture
    {
        /// <summary>
        /// Verifies that the elements that are discussed by a note are read, by kind and in the order of the file
        /// </summary>
        [Test]
        public void Verify_that_the_elements_that_are_discussed_by_a_note_are_read()
        {
            var cache = Synchronize(new Assembler(), Read("NotesAndDiagram.orm")).Cache;
            var note = (ModelNote)cache["_ReviewNote"].Value;
            var generalNote = (ModelNote)cache["_GeneralNote"].Value;

            Assert.That(note.Text, Is.EqualTo("An employee does not review a project that the employee works on"));
            Assert.That(note.Elements.Select(x => x.Id), Is.EqualTo(new[] { "_EmployeeReviewsProject", "_Project", "_NoOwnReview", "_Employee", "_UC_Review" }));
            Assert.That(note.FactTypes, Is.EqualTo(new[] { cache["_EmployeeReviewsProject"].Value }));
            Assert.That(note.ObjectTypes, Is.EqualTo(new[] { cache["_Project"].Value, cache["_Employee"].Value }));
            Assert.That(note.SetConstraints, Is.EqualTo(new[] { cache["_UC_Review"].Value }));
            Assert.That(note.SetComparisonConstraints, Is.EqualTo(new[] { cache["_NoOwnReview"].Value }));

            Assert.That(generalNote.Text, Is.EqualTo("The model does not cover external employees"));
            Assert.That(generalNote.Elements, Is.Empty);
        }

        /// <summary>
        /// Verifies that the notes and the note shapes of the files that are written by NORMA have the references that are in the file
        /// </summary>
        [Test]
        public void Verify_that_the_references_of_the_notes_in_the_sample_models_are_read()
        {
            var count = 0;

            foreach (var path in Directory.GetFiles(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "NORMA"), "*.orm", SearchOption.AllDirectories).Where(x => File.ReadAllText(x).Contains("ModelNote ")))
            {
                var document = XDocument.Load(path);
                var modelThings = Synchronize(new Assembler(), new OrmXmlReader().Read(path)).Cache;

                foreach (var note in document.Descendants().Where(x => x.Name.LocalName == "ModelNote"))
                {
                    var expected = note.Elements().Where(x => x.Name.LocalName == "ReferencedBy").Elements().Select(x => x.Attribute("ref").Value).ToList();
                    var actual = (ModelNote)modelThings[note.Attribute("id").Value].Value;

                    Assert.That(actual.Elements.Select(x => x.Id), Is.EqualTo(expected), path);
                    Assert.That(actual.FactTypes.Count + actual.ObjectTypes.Count + actual.SetConstraints.Count + actual.SetComparisonConstraints.Count, Is.EqualTo(expected.Count), path);

                    count += expected.Count;
                }

                foreach (var shape in document.Descendants().Where(x => x.Name.LocalName == "ModelNoteShape"))
                {
                    var expected = shape.Elements().Single(x => x.Name.LocalName == "Subject").Attribute("ref").Value;

                    Assert.That(((ModelNoteShape)modelThings[shape.Attribute("id").Value].Value).Subject?.Id, Is.EqualTo(expected), path);
                }
            }

            Assert.That(count, Is.GreaterThan(0));
        }

        /// <summary>
        /// Verifies that the shapes of notes and of constraints refer to the element that they represent
        /// </summary>
        [Test]
        public void Verify_that_the_subjects_of_shapes_are_read()
        {
            var cache = Synchronize(new Assembler(), Read("NotesAndDiagram.orm")).Cache;
            var diagram = (OrmDiagram)cache["_Diagram"].Value;
            var projectShape = (ObjectTypeShape)cache["_Project.Shape"].Value;
            var cancelledShape = (FactTypeShape)cache["_ProjectIsCancelled.Shape"].Value;

            Assert.That(diagram.ModelNoteShapes.Single().Subject, Is.SameAs(cache["_ReviewNote"].Value));
            Assert.That(projectShape.CardinalityConstraintShapes.Single().Subject, Is.SameAs(cache["_ProjectCardinality"].Value));
            Assert.That(cancelledShape.CardinalityConstraintShapes.Single().Subject, Is.InstanceOf<UnaryRoleCardinalityConstraint>());
            Assert.That(cancelledShape.CardinalityConstraintShapes.Single().Subject, Is.SameAs(((Role)cache["_ProjectIsCancelled.Project"].Value).Cardinality));
        }

        /// <summary>
        /// Verifies that the maximum number of values and columns of a value constraint shape is read
        /// </summary>
        [Test]
        public void Verify_that_the_maximum_number_of_displayed_values_is_read()
        {
            var cache = Synchronize(new Assembler(), Read("NotesAndDiagram.orm")).Cache;
            var shape = ((ObjectTypeShape)cache["_Status.Shape"].Value).ValueConstraintShapes.Single();

            Assert.That(shape.Subject, Is.SameAs(cache["_StatusValues"].Value));
            Assert.That(shape.MaximumDisplayedValues, Is.EqualTo(2));
            Assert.That(shape.MaximumDisplayedColumns, Is.EqualTo(1));
        }

        /// <summary>
        /// Verifies that the attributes that determine how a shape is displayed are read, and have their default value when the file
        /// does not have them
        /// </summary>
        [Test]
        public void Verify_that_the_display_attributes_of_shapes_are_read()
        {
            var cache = Synchronize(new Assembler(), Read("NotesAndDiagram.orm")).Cache;
            var assignmentShape = (FactTypeShape)cache["_Assignment.Shape"].Value;
            var statusShape = (FactTypeShape)cache["_EmployeeHasStatus.Shape"].Value;

            Assert.That(assignmentShape.DisplayAsObjectType, Is.True);
            Assert.That(assignmentShape.ExpandRefMode, Is.True);
            Assert.That(assignmentShape.DisplayRelatedTypes, Is.EqualTo(RelatedTypesDisplay.AttachSubtypes));
            Assert.That(statusShape.DisplayAsObjectType, Is.False);
            Assert.That(statusShape.ExpandRefMode, Is.False);

            Assert.That(((ObjectTypeShape)cache["_Employee.Shape"].Value).DisplayRelatedTypes, Is.EqualTo(RelatedTypesDisplay.AttachNoTypes));
            Assert.That(((ObjectTypeShape)cache["_Manager.Shape"].Value).DisplayRelatedTypes, Is.EqualTo(RelatedTypesDisplay.AttachAllTypes));
        }

        /// <summary>
        /// Verifies that the display settings of a diagram are read, and have their default value when the file does not have them
        /// </summary>
        /// <param name="identifier">
        /// The identifier of the diagram
        /// </param>
        /// <param name="displayRoleNames">
        /// The expected setting for role names
        /// </param>
        /// <param name="displayReverseReadings">
        /// The expected setting for reverse readings
        /// </param>
        /// <param name="displayReadingDirection">
        /// The expected setting for the direction indicator of readings
        /// </param>
        [TestCase("_Diagram", DisplayRoleNames.Off, CustomBinaryFactTypeReadingDisplay.OnlyOneReading, CustomReadingDirectionIndicatorDisplay.Rotated)]
        [TestCase("_CompleteDiagram", DisplayRoleNames.Default, CustomBinaryFactTypeReadingDisplay.Default, CustomReadingDirectionIndicatorDisplay.Default)]
        public void Verify_that_the_display_settings_of_a_diagram_are_read(string identifier, DisplayRoleNames displayRoleNames, CustomBinaryFactTypeReadingDisplay displayReverseReadings, CustomReadingDirectionIndicatorDisplay displayReadingDirection)
        {
            var diagram = (OrmDiagram)Synchronize(new Assembler(), Read("NotesAndDiagram.orm")).Cache[identifier].Value;

            Assert.That(diagram.DisplayRoleNames, Is.EqualTo(displayRoleNames));
            Assert.That(diagram.DisplayReverseReadings, Is.EqualTo(displayReverseReadings));
            Assert.That(diagram.DisplayReadingDirection, Is.EqualTo(displayReadingDirection));
        }

        /// <summary>
        /// Verifies that the display settings of a fact type shape are read, also when the file has the default value or does not have them
        /// </summary>
        /// <param name="identifier">
        /// The identifier of the shape
        /// </param>
        /// <param name="displayRoleNames">
        /// The expected setting for role names
        /// </param>
        /// <param name="displayReverseReading">
        /// The expected setting for the reverse reading
        /// </param>
        /// <param name="displayReadingDirection">
        /// The expected setting for the direction indicator of the reading
        /// </param>
        [TestCase("_EmployeeReviewsProject.Shape", DisplayRoleNames.On, CustomBinaryFactTypeReadingDisplay.ShowReverseReading, CustomReadingDirectionIndicatorDisplay.Always)]
        [TestCase("_ManagerLeadsProject.Shape", DisplayRoleNames.Default, CustomBinaryFactTypeReadingDisplay.Default, CustomReadingDirectionIndicatorDisplay.Default)]
        [TestCase("_EmployeeHasStatus.Shape", DisplayRoleNames.Default, CustomBinaryFactTypeReadingDisplay.Default, CustomReadingDirectionIndicatorDisplay.Default)]
        public void Verify_that_the_display_settings_of_a_fact_type_shape_are_read(string identifier, DisplayRoleNames displayRoleNames, CustomBinaryFactTypeReadingDisplay displayReverseReading, CustomReadingDirectionIndicatorDisplay displayReadingDirection)
        {
            var shape = (FactTypeShape)Synchronize(new Assembler(), Read("NotesAndDiagram.orm")).Cache[identifier].Value;

            Assert.That(shape.DisplayRoleNames, Is.EqualTo(displayRoleNames));
            Assert.That(shape.DisplayReverseReading, Is.EqualTo(displayReverseReading));
            Assert.That(shape.DisplayReadingDirection, Is.EqualTo(displayReadingDirection));
        }

        /// <summary>
        /// Verifies that the attributes and the custom properties of a diagram are read
        /// </summary>
        [Test]
        public void Verify_that_the_content_of_a_diagram_is_read()
        {
            var modelThings = Read("NotesAndDiagram.orm");
            var cache = Synchronize(new Assembler(), modelThings).Cache;
            var diagram = (OrmDiagram)cache["_Diagram"].Value;
            var completeDiagram = (OrmDiagram)cache["_CompleteDiagram"].Value;
            var customProperty = (CustomProperty)diagram.Extensions.Single();

            Assert.That(diagram.AutoPopulateShapes, Is.False);
            Assert.That(completeDiagram.AutoPopulateShapes, Is.True);
            Assert.That(completeDiagram.Extensions, Is.Empty);

            Assert.That(customProperty.Value, Is.EqualTo("approved"));
            Assert.That(customProperty.CustomPropertyDefinition, Is.SameAs(cache["_ReviewState"].Value));
            Assert.That(modelThings.OfType<DTO.CustomProperty>().Single().Container, Is.EqualTo("_Diagram"));
        }

        /// <summary>
        /// Verifies that the values of a custom property definition are read. A default value that is not in the file is null, as in NORMA
        /// </summary>
        /// <param name="identifier">
        /// The identifier of the definition
        /// </param>
        /// <param name="dataType">
        /// The expected data type
        /// </param>
        /// <param name="defaultValue">
        /// The expected default value
        /// </param>
        /// <param name="verbalizeDefaultValue">
        /// The expected value that indicates whether the default value is verbalized
        /// </param>
        /// <param name="customEnumValue">
        /// The expected text that defines the values of a custom enumeration
        /// </param>
        [TestCase("_ReviewState", CustomPropertyDataType.String, "draft", false, "draft")]
        [TestCase("_ReviewCount", CustomPropertyDataType.Integer, "0", true, null)]
        [TestCase("_Reviewer", CustomPropertyDataType.String, null, true, null)]
        [TestCase("_ReviewComment", CustomPropertyDataType.String, "", true, null)]
        public void Verify_that_the_definition_of_a_custom_property_is_read(string identifier, CustomPropertyDataType dataType, string defaultValue, bool verbalizeDefaultValue, string customEnumValue)
        {
            var definition = (CustomPropertyDefinition)Synchronize(new Assembler(), Read("NotesAndDiagram.orm")).Cache[identifier].Value;

            Assert.That(definition.DataType, Is.EqualTo(dataType));
            Assert.That(definition.DefaultValue, Is.EqualTo(defaultValue));
            Assert.That(definition.VerbalizeDefaultValue, Is.EqualTo(verbalizeDefaultValue));
            Assert.That(definition.CustomEnumValue, Is.EqualTo(customEnumValue));
        }

        /// <summary>
        /// Verifies that a reference of a note and a custom property of a diagram are removed when they are not in the model that is
        /// synchronized later
        /// </summary>
        [Test]
        public void Verify_that_removed_references_and_custom_properties_are_synchronized()
        {
            var assembler = Synchronize(new Assembler(), Read("NotesAndDiagram.orm"));
            var note = (ModelNote)assembler.Cache["_ReviewNote"].Value;
            var diagram = (OrmDiagram)assembler.Cache["_Diagram"].Value;

            var changed = Read("NotesAndDiagram.orm");
            var changedNote = changed.OfType<DTO.ModelNote>().Single(x => x.Id == "_ReviewNote");
            changedNote.Elements.Remove("_Project");
            changedNote.ObjectTypes.Remove("_Project");
            changed.OfType<DTO.OrmDiagram>().Single(x => x.Id == "_Diagram").Extensions.Clear();
            changed.RemoveAll(x => x is DTO.CustomProperty);

            Synchronize(assembler, changed);

            Assert.That(note.Elements.Select(x => x.Id), Is.EqualTo(new[] { "_EmployeeReviewsProject", "_NoOwnReview", "_Employee", "_UC_Review" }));
            Assert.That(note.ObjectTypes.Select(x => x.Id), Is.EqualTo(new[] { "_Employee" }));
            Assert.That(diagram.Extensions, Is.Empty);
            Assert.That(assembler.Cache.ContainsKey("_Diagram.ReviewState"), Is.False);
        }

        /// <summary>
        /// Verifies that the values of a custom property definition, which does not have references, are updated when a changed model
        /// is synchronized later
        /// </summary>
        [Test]
        public void Verify_that_a_changed_custom_property_definition_is_synchronized()
        {
            var assembler = Synchronize(new Assembler(), Read("NotesAndDiagram.orm"));
            var definition = (CustomPropertyDefinition)assembler.Cache["_ReviewState"].Value;

            var changed = Read("NotesAndDiagram.orm");
            var changedDefinition = changed.OfType<DTO.CustomPropertyDefinition>().Single(x => x.Id == "_ReviewState");
            changedDefinition.Name = "State";
            changedDefinition.DefaultValue = "final";
            changedDefinition.CustomEnumValue = "final";
            changedDefinition.VerbalizeDefaultValue = true;
            changedDefinition.ORMTypes = new List<ORMType> { ORMType.FactType };

            Synchronize(assembler, changed);

            Assert.That(assembler.Cache["_ReviewState"].Value, Is.SameAs(definition));
            Assert.That(definition.Name, Is.EqualTo("State"));
            Assert.That(definition.DefaultValue, Is.EqualTo("final"));
            Assert.That(definition.CustomEnumValue, Is.EqualTo("final"));
            Assert.That(definition.VerbalizeDefaultValue, Is.True);
            Assert.That(definition.ORMTypes, Is.EqualTo(new[] { ORMType.FactType }));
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
