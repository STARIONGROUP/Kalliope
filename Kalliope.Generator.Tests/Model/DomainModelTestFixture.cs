// -------------------------------------------------------------------------------------------------
// <copyright file="DomainModelTestFixture.cs" company="Starion Group S.A.">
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
    using System;
    using System.Linq;

    using Kalliope.Common;
    using Kalliope.Core;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests for the <see cref="DomainModel"/>
    /// </summary>
    [TestFixture]
    public class DomainModelTestFixture
    {
        /// <summary>
        /// Verifies that all classes of the model are returned, ordered by name
        /// </summary>
        [Test]
        public void Verify_that_the_classes_are_returned_in_order()
        {
            var classes = DomainModel.QueryClasses();

            Assert.That(classes, Has.Count.EqualTo(292));
            Assert.That(classes, Does.Contain(typeof(ObjectType)));
            Assert.That(classes.Select(x => x.Name), Is.Ordered.Using((System.Collections.IComparer)StringComparer.InvariantCulture));
        }

        /// <summary>
        /// Verifies that the abstract classes are not returned as concrete classes
        /// </summary>
        [Test]
        public void Verify_that_the_concrete_classes_are_returned()
        {
            var classes = DomainModel.QueryConcreteClasses();

            Assert.That(classes, Does.Contain(typeof(EntityType)));
            Assert.That(classes, Does.Not.Contain(typeof(ObjectType)));
        }

        /// <summary>
        /// Verifies that only the model errors that can be read are returned
        /// </summary>
        [Test]
        public void Verify_that_the_model_errors_that_can_be_read_are_returned()
        {
            var modelErrors = DomainModel.QueryModelErrors();

            Assert.That(modelErrors, Does.Contain(typeof(FactTypeRequiresReadingError)));
            Assert.That(modelErrors, Does.Not.Contain(typeof(ModelError)));
            Assert.That(modelErrors, Does.Not.Contain(typeof(EntityType)));
        }

        /// <summary>
        /// Verifies that the enumerations of the model are returned, without those that are only used by the attributes
        /// </summary>
        [Test]
        public void Verify_that_the_enumerations_are_returned()
        {
            var enumerations = DomainModel.QueryEnumerations();

            Assert.That(enumerations, Does.Contain(typeof(ConstraintModality)));
            Assert.That(enumerations, Does.Not.Contain(typeof(AggregationKind)));
            Assert.That(enumerations, Does.Not.Contain(typeof(TypeKind)));
        }
    }
}
