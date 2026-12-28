// -------------------------------------------------------------------------------------------------
// <copyright file="ObjectifiedUnaryRoleTestFixture.cs" company="Starion Group S.A.">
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

namespace Kalliope.OO.Tests.Generation
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    using Kalliope.Core;
    using Kalliope.OO.Generation;
    using Kalliope.OO.StructuralFeature;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests that verify that classes are generated for a model with an objectified unary fact type
    /// </summary>
    [TestFixture]
    public class ObjectifiedUnaryRoleTestFixture
    {
        /// <summary>
        /// The classes that are generated from the model
        /// </summary>
        private List<Class> classes;

        /// <summary>
        /// Generates the classes
        /// </summary>
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var ormRoot = OrmModelLoader.Load(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "Tests.Test5.Compare.orm"));

            this.classes = new ClassGenerator(ormRoot.Model, new GeneratorSettings()).Generate();
        }

        /// <summary>
        /// Verifies that the class of the objectified fact type refers to the player of the unary role, which identifies it
        /// </summary>
        [Test]
        public void Verify_that_the_objectified_class_is_identified_by_the_player_of_the_unary_role()
        {
            var property = this.classes.Single(x => x.Name == "Death").UnfilteredProperties.Single(x => x.Name == "Person");

            Assert.That(property.DataType, Is.EqualTo("Person"));
            Assert.That(property.IsPartOfIdentifier, Is.True);
            Assert.That(property.PropertyRole, Is.TypeOf<ObjectifiedUnaryRole>());
        }

        /// <summary>
        /// Verifies that the class of the player of the unary role refers to the objectified fact type
        /// </summary>
        [Test]
        public void Verify_that_the_player_of_the_unary_role_refers_to_the_objectified_class()
        {
            var property = this.classes.Single(x => x.Name == "Person").UnfilteredProperties.Single(x => x.DataType == "Death");

            Assert.That(property.IsPartOfIdentifier, Is.False);
            Assert.That(property.ClassRole, Is.TypeOf<ObjectifiedUnaryRole>());
        }
    }
}
