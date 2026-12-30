// -------------------------------------------------------------------------------------------------
// <copyright file="GroupTestFixture.cs" company="Starion Group S.A.">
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
    using System.Collections.Concurrent;
    using System.IO;
    using System.Linq;

    using Kalliope.Common;
    using Kalliope.Core;
    using Kalliope.CustomProperties;
    using Kalliope.Dal;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests that verify that groups are read
    /// </summary>
    [TestFixture]
    public class GroupTestFixture
    {
        /// <summary>
        /// The objects of the GroupsAndConstraints model
        /// </summary>
        private ConcurrentDictionary<string, Lazy<ModelThing>> cache;

        /// <summary>
        /// Reads the GroupsAndConstraints model, and fails on content that is not supported
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            var assembler = new Assembler();
            assembler.Synchronize(new OrmXmlReader { Strict = true }.Read(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "GroupsAndConstraints.orm")));

            this.cache = assembler.Cache;
        }

        /// <summary>
        /// Verifies that the root refers to the set of groups, which refers to the model and its groups
        /// </summary>
        [Test]
        public void Verify_that_the_set_of_groups_is_read()
        {
            var ormRoot = this.cache.Values.Select(x => x.Value).OfType<OrmRoot>().Single();

            Assert.That(ormRoot.GroupingSet, Is.SameAs(this.cache["_Grouping"].Value));
            Assert.That(ormRoot.GroupingSet.Model, Is.SameAs(ormRoot.Model));
            Assert.That(ormRoot.GroupingSet.Groupings.Select(x => x.Name), Is.EqualTo(new[] { "People", "Money", "Private" }));
        }

        /// <summary>
        /// Verifies that the properties of a group, its elements and its nested groups are read
        /// </summary>
        [Test]
        public void Verify_that_the_contents_of_a_group_are_read()
        {
            var group = (ElementGrouping)this.cache["_People"].Value;

            Assert.That(group.Priority, Is.EqualTo(2));
            Assert.That(group.TypeCompliance, Is.EqualTo(GroupingMembershipTypeCompliance.FullyApproved));
            Assert.That(group.Definition.Text, Is.EqualTo("Everything about persons"));
            Assert.That(group.Definition.Container, Is.SameAs(group));
            Assert.That(group.Note.Text, Is.EqualTo("Without the students"));

            Assert.That(group.IncludedElements.Select(x => x.Id), Is.EqualTo(new[] { "_Person", "_PersonHasAge" }));
            Assert.That(group.ExcludedElements.Select(x => x.Id), Is.EqualTo(new[] { "_Student" }));
            Assert.That(group.Elements.Select(x => x.Id), Is.EqualTo(new[] { "_Person", "_Student", "_PersonHasAge" }));

            Assert.That(group.IncludedChildGroupings.Select(x => x.Id), Is.EqualTo(new[] { "_Money" }));
            Assert.That(group.ExcludedChildGroupings.Select(x => x.Id), Is.EqualTo(new[] { "_Private" }));
            Assert.That(group.ChildGroupings.Select(x => x.Id), Is.EqualTo(new[] { "_Private", "_Money" }));
        }

        /// <summary>
        /// Verifies that the custom properties of a group are read
        /// </summary>
        [Test]
        public void Verify_that_the_custom_properties_of_a_group_are_read()
        {
            var group = (ElementGrouping)this.cache["_People"].Value;
            var customProperty = (CustomProperty)group.Extensions.Single();

            Assert.That(customProperty.Value, Is.EqualTo("Registry"));
            Assert.That(customProperty.CustomPropertyDefinition, Is.SameAs(this.cache["_Owner"].Value));
            Assert.That(customProperty.CustomPropertyDefinition.ORMTypes, Is.EqualTo(new[] { ORMType.ElementGrouping }));
        }

        /// <summary>
        /// Verifies that a group without optional content has the default values of the schema
        /// </summary>
        [Test]
        public void Verify_that_a_group_has_default_values()
        {
            var group = (ElementGrouping)this.cache["_Private"].Value;

            Assert.That(group.Priority, Is.EqualTo(0));
            Assert.That(group.TypeCompliance, Is.EqualTo(GroupingMembershipTypeCompliance.NotExcluded));
            Assert.That(group.Elements, Is.Empty);
            Assert.That(group.ChildGroupings, Is.Empty);
        }
    }
}
