// -------------------------------------------------------------------------------------------------
// <copyright file="ClassExtensionsTestFixture.cs" company="Starion Group S.A.">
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

namespace Kalliope.Generator.Tests
{
    using System.Linq;

    using Kalliope.Core;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests for the <see cref="ClassExtensions"/>
    /// </summary>
    [TestFixture]
    public class ClassExtensionsTestFixture
    {
        /// <summary>
        /// Verifies that the values of the attributes of a class are returned
        /// </summary>
        [Test]
        public void Verify_that_the_attributes_of_a_class_are_queried()
        {
            Assert.That(typeof(ObjectType).QueryIsAbstract(), Is.True);
            Assert.That(typeof(EntityType).QueryIsAbstract(), Is.False);
            Assert.That(typeof(ObjectType).QueryGeneralization(), Is.EqualTo("OrmNamedElement"));
            Assert.That(typeof(ModelThing).QueryGeneralization(), Is.Empty);
            Assert.That(typeof(ObjectType).QueryDescription(), Is.Empty);
            Assert.That(typeof(SubtypeFact).QueryDescription(), Does.StartWith("A fact type representing the subtype meta relationship"));
        }

        /// <summary>
        /// Verifies that a container is only returned for the class that defines it
        /// </summary>
        [Test]
        public void Verify_that_the_containers_of_a_super_class_are_not_included()
        {
            Assert.That(typeof(ObjectType).QueryContainers(), Is.Not.Empty);
            Assert.That(typeof(ObjectType).QueryIntroducesContainer(), Is.True);

            Assert.That(typeof(EntityType).QueryContainers(), Is.Empty);
            Assert.That(typeof(EntityType).QueryIntroducesContainer(), Is.False);
        }

        /// <summary>
        /// Verifies that a class that defines a container does not introduce it when a super class has one as well
        /// </summary>
        [Test]
        public void Verify_that_a_container_is_introduced_once()
        {
            var classes = DomainModel.QueryClasses().Where(x => x.QueryIntroducesContainer()).ToList();

            foreach (var type in classes)
            {
                Assert.That(classes.Where(x => x != type && x.IsAssignableFrom(type)), Is.Empty, type.Name);
            }
        }

        /// <summary>
        /// Verifies that the own properties of a class are distinguished from those of its super classes, and that both are ordered by name
        /// </summary>
        [Test]
        public void Verify_that_the_properties_are_queried()
        {
            var properties = typeof(EntityType).QueryProperties().Select(x => x.Name).ToList();
            var allProperties = typeof(EntityType).QueryAllProperties().Select(x => x.Name).ToList();

            Assert.That(properties, Does.Not.Contain("Id"));
            Assert.That(allProperties, Does.Contain("Id"));
            Assert.That(properties, Is.SubsetOf(allProperties));
            Assert.That(allProperties, Is.Ordered);
        }

        /// <summary>
        /// Verifies that the properties are divided in value properties and reference properties, and that a composite property is a reference property
        /// </summary>
        [Test]
        public void Verify_that_the_properties_are_selected_by_kind()
        {
            var type = typeof(ObjectType);

            Assert.That(typeof(RoleText).QueryAllReferenceProperties(), Is.Empty);
            Assert.That(type.QueryAllReferenceProperties(), Has.Count.EqualTo(23));
            Assert.That(type.QueryAllValueProperties().Concat(type.QueryAllReferenceProperties()), Is.EquivalentTo(type.QueryAllProperties()));
            Assert.That(type.QueryAllCompositeProperties(), Is.Not.Empty.And.SubsetOf(type.QueryAllReferenceProperties()));
        }

        /// <summary>
        /// Verifies that a property with an <see cref="Kalliope.Common.IgnoreAttribute"/> is not included, although it has a <see cref="Kalliope.Common.PropertyAttribute"/>
        /// </summary>
        [Test]
        public void Verify_that_an_ignored_property_is_not_included()
        {
            var propertiesOfGrouping = typeof(ElementGrouping).QueryAllProperties().Select(x => x.Name).ToList();

            Assert.That(propertiesOfGrouping, Does.Contain(nameof(ElementGrouping.MembershipContradictionErrors)));
            Assert.That(propertiesOfGrouping, Does.Not.Contain(nameof(ElementGrouping.GroupingTypes)));

            var propertiesOfModel = typeof(OrmModel).QueryAllProperties().Select(x => x.Name).ToList();

            Assert.That(propertiesOfModel, Does.Contain(nameof(OrmModel.Note)));
            Assert.That(propertiesOfModel, Does.Not.Contain(nameof(OrmModel.ModelErrorDisplayFilter)));
        }
    }
}
