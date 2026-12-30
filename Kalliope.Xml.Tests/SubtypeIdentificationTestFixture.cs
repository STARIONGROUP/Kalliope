// -------------------------------------------------------------------------------------------------
// <copyright file="SubtypeIdentificationTestFixture.cs" company="Starion Group S.A.">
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
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    using Kalliope.Core;
    using Kalliope.Dal;
    using Kalliope.Dal.CalculatedProperties;

    using NUnit.Framework;

    using ValueType = Kalliope.Core.ValueType;

    /// <summary>
    /// Suite of tests for the supertypes that identify a subtype. The NORMA test suites contain models before and after NORMA has loaded
    /// them, which gives the expected result
    /// </summary>
    [TestFixture]
    public class SubtypeIdentificationTestFixture
    {
        /// <summary>
        /// Verifies that a model has the same identifying supertypes as after NORMA has loaded and saved it
        /// </summary>
        /// <param name="name">
        /// The name of the test in the NORMA test suite
        /// </param>
        /// <param name="file">
        /// The file that is compared with the file that NORMA saved. The ResolvePreferredTest1 changes the model before it saves it, so
        /// that file is only compared with itself
        /// </param>
        [TestCase("AddPreferredLoadTest1", "Load")]
        [TestCase("AddPreferredLoadTest1", "Compare")]
        [TestCase("ClearPreferredLoadTest1", "Load")]
        [TestCase("ClearPreferredLoadTest1", "Compare")]
        [TestCase("ResolvePreferredTest1", "Compare")]
        public void Verify_that_the_identifying_supertypes_are_those_of_NORMA(string name, string file)
        {
            var directory = Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "NORMA", "TestSuites", "TestSample", "SubtypeTests");
            var actual = ReadSubtypeFacts(Path.Combine(directory, $"PreferredPathTests.{name}.{file}.orm"));
            var expected = ReadSubtypeFacts(Path.Combine(directory, $"PreferredPathTests.{name}.Compare.orm"));

            Assert.That(expected, Is.Not.Empty);
#pragma warning disable CS0618 // this is the property in the file
            Assert.That(actual.Select(x => (x.Id, x.ProvidesPreferredIdentifier)), Is.EquivalentTo(expected.Select(x => (x.Id, x.PreferredIdentificationPath))));
#pragma warning restore CS0618
        }

        /// <summary>
        /// Verifies that a supertype does not identify a subtype that has its own identifier, also when an older file says that it is the
        /// primary supertype
        /// </summary>
        [Test]
        public void Verify_that_a_subtype_with_its_own_identifier_is_not_identified_by_a_supertype()
        {
            var entityType = new EntityType { Id = "_EntityType", PreferredIdentifier = new UniquenessConstraint() };
            var objectifiedType = new ObjectifiedType { Id = "_ObjectifiedType", PreferredIdentifier = new UniquenessConstraint() };
            var supertype = new EntityType { Id = "_Supertype" };
            var subtypeFacts = new[] { CreateSubtypeFact(entityType, supertype, true), CreateSubtypeFact(objectifiedType, supertype, true) };

            Calculate(subtypeFacts);

            Assert.That(subtypeFacts.Select(x => x.ProvidesPreferredIdentifier), Is.All.False);
        }

        /// <summary>
        /// Verifies that every supertype of a value type identifies it
        /// </summary>
        [Test]
        public void Verify_that_a_value_type_is_identified_by_its_supertypes()
        {
            var subtype = new ValueType { Id = "_Subtype" };
            var subtypeFacts = new[] { CreateSubtypeFact(subtype, new ValueType { Id = "_First" }, false), CreateSubtypeFact(subtype, new ValueType { Id = "_Second" }, false) };

            Calculate(subtypeFacts);

            Assert.That(subtypeFacts.Select(x => x.ProvidesPreferredIdentifier), Is.All.True);
        }

        /// <summary>
        /// Verifies that a fact without a supertype, and subtypes that are a supertype of each other, do not prevent the calculation
        /// </summary>
        [Test]
        public void Verify_that_an_incorrect_model_does_not_prevent_the_calculation()
        {
            var first = new EntityType { Id = "_First" };
            var second = new EntityType { Id = "_Second" };
            var third = new EntityType { Id = "_Third" };
            var incomplete = CreateSubtypeFact(first, null, true);

            var subtypeFacts = new[]
            {
                CreateSubtypeFact(first, second, false), CreateSubtypeFact(second, first, false), CreateSubtypeFact(third, first, false),
                CreateSubtypeFact(third, second, false), incomplete
            };

            Assert.That(() => Calculate(subtypeFacts), Throws.Nothing);
            Assert.That(incomplete.ProvidesPreferredIdentifier, Is.False);
        }

        /// <summary>
        /// Reads the <see cref="SubtypeFact"/>s of a model
        /// </summary>
        /// <param name="path">
        /// The path of the file
        /// </param>
        /// <returns>
        /// The <see cref="SubtypeFact"/>s
        /// </returns>
        private static List<SubtypeFact> ReadSubtypeFacts(string path)
        {
            var assembler = new Assembler();
            assembler.Synchronize(new OrmXmlReader().Read(path));

            return assembler.Cache.Values.Select(x => x.Value).OfType<SubtypeFact>().ToList();
        }

        /// <summary>
        /// Calculates which supertypes identify a subtype
        /// </summary>
        /// <param name="subtypeFacts">
        /// The <see cref="SubtypeFact"/>s
        /// </param>
        private static void Calculate(IEnumerable<SubtypeFact> subtypeFacts)
        {
            var cache = new ConcurrentDictionary<string, Lazy<ModelThing>>(subtypeFacts.ToDictionary(x => x.Id, x => new Lazy<ModelThing>(() => x)));

            new SubtypeFactCalculationModule().CalculateProperties(cache);
        }

        /// <summary>
        /// Creates a <see cref="SubtypeFact"/>
        /// </summary>
        /// <param name="subtype">
        /// The subtype
        /// </param>
        /// <param name="supertype">
        /// The supertype
        /// </param>
        /// <param name="isPrimary">
        /// The value of <see cref="SubtypeFact.IsPrimary"/>
        /// </param>
        /// <returns>
        /// The <see cref="SubtypeFact"/>
        /// </returns>
        private static SubtypeFact CreateSubtypeFact(ObjectType subtype, ObjectType supertype, bool isPrimary)
        {
#pragma warning disable CS0618 // the deprecated property is used in older files
            return new SubtypeFact
            {
                Id = $"{subtype.Id}{supertype?.Id}",
                IsPrimary = isPrimary,
                Roles = { new SubtypeMetaRole { RolePlayer = subtype }, new SupertypeMetaRole { RolePlayer = supertype } }
            };
#pragma warning restore CS0618
        }
    }
}
