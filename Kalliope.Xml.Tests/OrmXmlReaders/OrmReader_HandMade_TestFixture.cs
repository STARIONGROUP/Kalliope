// -------------------------------------------------------------------------------------------------
// <copyright file="OrmReader_HandMade_TestFixture.cs" company="Starion Group S.A.">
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

    using Kalliope.DTO;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests to verify that the element kinds that only occur in the hand-made model are read
    /// </summary>
    [TestFixture]
    public class OrmReader_HandMade_TestFixture
    {
        /// <summary>
        /// The <see cref="ModelThing"/>s that are read from the hand-made model
        /// </summary>
        private List<ModelThing> modelThings;

        /// <summary>
        /// Reads the hand-made model, in which all content is supported
        /// </summary>
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "HandMade.orm");

            this.modelThings = new OrmXmlReader { Strict = true }.Read(path).ToList();
        }

        /// <summary>
        /// Verifies that each kind of data type is read
        /// </summary>
        [Test]
        public void Verify_that_all_data_types_are_read()
        {
            var dataTypes = this.modelThings.OfType<DataType>().ToList();

            Assert.That(dataTypes.Select(x => x.GetType()).Distinct().Count(), Is.EqualTo(31));
            Assert.That(this.modelThings.OfType<OrmModel>().Single().DataTypes, Is.EqualTo(dataTypes.Select(x => x.Id)));
        }

        /// <summary>
        /// Verifies that the value constraint of a role is read with its definition and value ranges
        /// </summary>
        [Test]
        public void Verify_that_the_value_constraint_of_a_role_is_read()
        {
            var roleValueConstraint = this.modelThings.OfType<RoleValueConstraint>().Single();

            Assert.That(this.modelThings.OfType<Role>().Single().ValueConstraint, Is.EqualTo(roleValueConstraint.Id));
            Assert.That(roleValueConstraint.Definition, Is.EqualTo("_DEF1"));
            Assert.That(roleValueConstraint.ValueRanges, Is.EqualTo(new[] { "_VR1" }));
        }

        /// <summary>
        /// Verifies that the hierarchies are read with their object types, fact types and roles
        /// </summary>
        [Test]
        public void Verify_that_the_hierarchies_are_read()
        {
            var elementOrganizations = this.modelThings.OfType<ElementOrganizations>().Single();
            Assert.That(elementOrganizations.Model, Is.EqualTo("_MODEL"));
            Assert.That(elementOrganizations.Hierarchies, Is.EqualTo(new[] { "_H1" }));
            Assert.That(elementOrganizations.ActiveOrganization, Is.EqualTo("_H1"));

            var hierarchy = this.modelThings.OfType<Hierarchy>().Single();
            Assert.That(hierarchy.AbsorbedObjectTypes, Is.EqualTo(new[] { "_AO1" }));
            Assert.That(hierarchy.AbsorbedFactTypes, Is.EqualTo(new[] { "_AF1" }));

            var absorbedObjectType = this.modelThings.OfType<AbsorbedObjectType>().Single();
            Assert.That(absorbedObjectType.ObjectType, Is.EqualTo("_E1"));
            Assert.That(absorbedObjectType.AbsorbedRoles, Is.EqualTo(new[] { "_AR1" }));
            Assert.That(absorbedObjectType.HierarchyChildren, Is.EqualTo(new[] { "_HC1" }));
            Assert.That(absorbedObjectType.PossibleChildRoles, Is.EqualTo(new[] { "_CR1" }));

            var absorbedFactType = this.modelThings.OfType<AbsorbedFactType>().Single();
            Assert.That(absorbedFactType.AbsorbedRoles, Is.EqualTo(new[] { "_AR2" }));
            Assert.That(absorbedFactType.PossibleChildRoles, Is.EqualTo(new[] { "_CR2" }));

            var absorbedRole = this.modelThings.OfType<AbsorbedRole>().Single(x => x.Id == "_AR1");
            Assert.That(absorbedRole.AbsorbedFactType, Is.EqualTo("_AF1"));
            Assert.That(absorbedRole.AbsorbedObjectType, Is.EqualTo("_AO1"));
        }

        /// <summary>
        /// Verifies that the color of each aspect of a color scheme is read
        /// </summary>
        [Test]
        public void Verify_that_the_color_schemes_are_read()
        {
            var hierarchyColorScheme = this.modelThings.OfType<HierarchyColorScheme>().Single();

            Assert.That(hierarchyColorScheme.TopLevel.Select(this.QueryColorValue), Is.EqualTo(new[] { "Red" }));
            Assert.That(hierarchyColorScheme.Absorbed.Select(this.QueryColorValue), Is.EqualTo(new[] { "Green" }));
            Assert.That(hierarchyColorScheme.NotIncluded.Select(this.QueryColorValue), Is.EqualTo(new[] { "Gray" }));
            Assert.That(hierarchyColorScheme.AbsorptionAttachPoint.Select(this.QueryColorValue), Is.EqualTo(new[] { "Blue" }));
            Assert.That(hierarchyColorScheme.PrimaryLocation.Select(this.QueryColorValue), Is.EqualTo(new[] { "White" }));
            Assert.That(hierarchyColorScheme.ReferenceLocation.Select(this.QueryColorValue), Is.EqualTo(new[] { "Black" }));
            Assert.That(hierarchyColorScheme.DisplayedHierarchies, Is.EqualTo(new[] { "_H1" }));
        }

        /// <summary>
        /// Queries the value of the color with the provided id
        /// </summary>
        /// <param name="id">
        /// The id of the <see cref="DiagramDynamicColor"/>
        /// </param>
        /// <returns>
        /// The value of the color
        /// </returns>
        private string QueryColorValue(string id)
        {
            return this.modelThings.OfType<DiagramDynamicColor>().Single(x => x.Id == id).ColorValue;
        }
    }
}
