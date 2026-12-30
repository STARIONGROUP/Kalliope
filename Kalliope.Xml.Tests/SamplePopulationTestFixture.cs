// -------------------------------------------------------------------------------------------------
// <copyright file="SamplePopulationTestFixture.cs" company="Starion Group S.A.">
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

    using Kalliope.Core;
    using Kalliope.CustomProperties;
    using Kalliope.Dal;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests that verify that the sample populations of object types and fact types are read
    /// </summary>
    [TestFixture]
    public class SamplePopulationTestFixture
    {
        /// <summary>
        /// Verifies that the sample population of a file that is written by NORMA is read, from the instance of a fact type to the
        /// values that identify the instances of its role players
        /// </summary>
        [Test]
        public void Verify_that_the_population_of_a_sample_model_is_read()
        {
            var modelThings = Synchronize(new Assembler(), Path.Combine("NORMA", "TestSuites", "TestSample", "SamplePopulationTests", "PopulationTests.PopulationSampleTest.Compare.orm")).Cache.Values.Select(x => x.Value).ToList();
            var entityType = modelThings.OfType<EntityType>().Single(x => x.Name == "PopulateMe");
            var factTypes = modelThings.OfType<FactType>().ToDictionary(x => x.Id);
            var factType = factTypes["_64C0D721-5E32-43AF-8429-B93086BF735A"];

            Assert.That(entityType.EntityTypeInstances.Select(Format), Is.EqualTo(new[] { "Tom", "Dick" }));
            Assert.That(factType.FactTypeInstances.Select(x => string.Join(" ", x.RoleInstances.Select(y => Format(y.ObjectTypeInstance)))), Is.EqualTo(new[] { "Tom 10", "Dick 20" }));

            foreach (var instance in factTypes.Values.SelectMany(x => x.FactTypeInstances))
            {
                Assert.That(instance.RoleInstances, Has.Count.EqualTo(2), instance.Id);
            }

            Assert.That(modelThings.OfType<Role>().SelectMany(x => x.RoleInstances), Is.EquivalentTo(modelThings.OfType<RoleInstance>()));
            Assert.That(modelThings.OfType<RoleInstance>().Select(x => x.ObjectTypeInstance), Has.None.Null);
        }

        /// <summary>
        /// Verifies that the instances of an entity type, a subtype, an objectified type and a value type are read
        /// </summary>
        [Test]
        public void Verify_that_the_instances_of_object_types_are_read()
        {
            var cache = Synchronize(new Assembler(), "SamplePopulation.orm").Cache;

            var persons = ((EntityType)cache["_Person"].Value).EntityTypeInstances;
            var student = ((EntityType)cache["_Student"].Value).EntityTypeSubtypeInstances.Single();
            var rating = ((ObjectifiedType)cache["_Rating"].Value).EntityTypeInstances.Single();
            var enrollment = ((ObjectifiedType)cache["_Enrollment"].Value).EntityTypeSubtypeInstances.Single();
            var name = ((ValueType)cache["_PersonName"].Value).ValueTypeInstances.First();
            var score = ((ValueType)cache["_Score"].Value).ValueTypeInstances.Single();

            Assert.That(persons.Select(Format), Is.EqualTo(new[] { "Ann", "Bob" }));
            Assert.That(persons.SelectMany(x => x.RoleInstances), Is.EqualTo(new[] { cache["_Ann.Name"].Value, cache["_Bob.Name"].Value }));
            Assert.That(persons.Select(x => x.ObjectifiedInstance), Is.All.Null);

            Assert.That(student.SupertypeInstance, Is.SameAs(persons[0]));
            Assert.That(student.ObjectifiedInstance, Is.Null);

            Assert.That(rating.RoleInstances, Is.Empty);
            Assert.That(rating.ObjectifiedInstance, Is.SameAs(cache["_BobRatedLogic"].Value));

            Assert.That(enrollment.SupertypeInstance, Is.SameAs(cache["_Registration1"].Value));
            Assert.That(enrollment.ObjectifiedInstance, Is.SameAs(cache["_AnnEnrolledInLogic"].Value));

            Assert.That(name.Value, Is.EqualTo("Ann"));
            Assert.That(name.InvariantValue, Is.Null);
            Assert.That(score.Value, Is.EqualTo("7,5"));
            Assert.That(score.InvariantValue, Is.EqualTo("7.5"));
        }

        /// <summary>
        /// Verifies that the objectifying instance of a fact type instance is removed when only the instance that objectified it is
        /// synchronized, and that of the other fact type instances is not
        /// </summary>
        [Test]
        public void Verify_that_an_objectifying_instance_is_removed_when_only_that_instance_is_synchronized()
        {
            var modelThings = Read("SamplePopulation.orm");
            var assembler = new Assembler();
            assembler.Synchronize(modelThings);

            var rating = modelThings.OfType<DTO.EntityTypeInstance>().Single(x => x.Id == "_Rating1");
            rating.ObjectifiedInstance = null;
            assembler.Synchronize(new[] { rating });

            Assert.That(((FactTypeInstance)assembler.Cache["_BobRatedLogic"].Value).ObjectifyingInstance, Is.Null);
            Assert.That(((FactTypeInstance)assembler.Cache["_AnnEnrolledInLogic"].Value).ObjectifyingInstance, Is.SameAs(assembler.Cache["_Enrollment1"].Value));
        }

        /// <summary>
        /// Verifies that the custom property of an instance is read
        /// </summary>
        /// <param name="identifier">
        /// The identifier of the instance
        /// </param>
        [TestCase("_AnnName")]
        [TestCase("_Rating1")]
        [TestCase("_Enrollment1")]
        [TestCase("_AnnEnrolledInLogic")]
        public void Verify_that_the_custom_properties_of_an_instance_are_read(string identifier)
        {
            var cache = Synchronize(new Assembler(), "SamplePopulation.orm").Cache;
            var customProperty = (CustomProperty)((OrmModelElement)cache[identifier].Value).Extensions.Single();

            Assert.That(customProperty.Value, Is.EqualTo("survey"));
            Assert.That(customProperty.CustomPropertyDefinition, Is.SameAs(cache["_Source"].Value));
        }

        /// <summary>
        /// Verifies that the unary roles that are populated by an instance are read
        /// </summary>
        [Test]
        public void Verify_that_the_unary_roles_of_an_instance_are_read()
        {
            var cache = Synchronize(new Assembler(), "SamplePopulationChanged.orm").Cache;
            var persons = ((EntityType)cache["_Person"].Value).EntityTypeInstances;

            Assert.That(persons[0].UnaryRoleInstances.Single(), Is.SameAs(cache["_PersonSmokes.Person"].Value));
            Assert.That(persons[0].RoleInstances, Has.Count.EqualTo(1));
            Assert.That(persons[1].UnaryRoleInstances, Is.Empty);
        }

        /// <summary>
        /// Verifies that the instances of a fact type and the uses of an instance by a role are read
        /// </summary>
        [Test]
        public void Verify_that_the_instances_of_a_fact_type_and_its_roles_are_read()
        {
            var cache = Synchronize(new Assembler(), "SamplePopulation.orm").Cache;

            var factType = (FactType)cache["_PersonRatedCourse"].Value;
            var role = (Role)cache["_PersonRatedCourse.Person"].Value;
            var nameRole = (Role)cache["_PersonHasName.Name"].Value;

            Assert.That(factType.FactTypeInstances.Select(x => string.Join(" ", x.RoleInstances.Select(y => Format(y.ObjectTypeInstance)))), Is.EqualTo(new[] { "Ann LOG1", "Bob LOG1" }));

            Assert.That(role.RoleInstances, Has.Count.EqualTo(2).And.All.TypeOf<FactTypeRoleInstance>());
            Assert.That(role.RoleInstances.Select(x => x.ObjectTypeInstance), Is.EqualTo(((EntityType)role.RolePlayer).EntityTypeInstances));
            Assert.That(nameRole.RoleInstances, Has.Count.EqualTo(2).And.All.TypeOf<EntityTypeRoleInstance>());
        }

        /// <summary>
        /// Verifies that every instance has the element that contains it as container
        /// </summary>
        /// <param name="identifier">
        /// The identifier of the instance
        /// </param>
        /// <param name="container">
        /// The identifier of the expected container
        /// </param>
        [TestCase("_Ann", "_Person")]
        [TestCase("_AnnAsStudent", "_Student")]
        [TestCase("_Rating1", "_Rating")]
        [TestCase("_Enrollment1", "_Enrollment")]
        [TestCase("_AnnName", "_PersonName")]
        [TestCase("_BobRatedLogic", "_PersonRatedCourse")]
        [TestCase("_Ann.Name", "_PersonHasName.Name")]
        [TestCase("_AnnName.Source", "_AnnName")]
        [TestCase("_BobRatedLogic.Person", "_PersonRatedCourse.Person")]
        public void Verify_that_the_containers_are_set(string identifier, string container)
        {
            var modelThing = Read("SamplePopulation.orm").Single(x => x.Id == identifier);

            Assert.That(modelThing.GetType().GetProperty("Container").GetValue(modelThing), Is.EqualTo(container));
        }

        /// <summary>
        /// Verifies that the instance of an objectified fact type refers to the instance of the objectifying type, and that this
        /// follows the reference from the other side when a changed version of the model is synchronized
        /// </summary>
        [Test]
        public void Verify_that_the_objectifying_instance_is_calculated()
        {
            var assembler = Synchronize(new Assembler(), "SamplePopulation.orm");
            var ratings = ((FactType)assembler.Cache["_PersonRatedCourse"].Value).FactTypeInstances;
            var enrollments = ((FactType)assembler.Cache["_StudentEnrolledInCourse"].Value).FactTypeInstances;

            Assert.That(ratings.Select(x => x.Id), Is.EqualTo(new[] { "_AnnRatedLogic", "_BobRatedLogic" }));
            Assert.That(ratings.Select(x => x.ObjectifyingInstance?.Id), Is.EqualTo(new[] { null, "_Rating1" }));
            Assert.That(enrollments.Select(x => x.ObjectifyingInstance?.Id), Is.EqualTo(new[] { "_Enrollment1" }));

            Synchronize(assembler, "SamplePopulationChanged.orm");

            Assert.That(ratings.Select(x => x.ObjectifyingInstance?.Id), Is.EqualTo(new[] { "_Rating1", null }));
            Assert.That(enrollments.Select(x => x.ObjectifyingInstance?.Id), Is.EqualTo(new[] { "_Enrollment1" }));
        }

        /// <summary>
        /// Reads an .orm file and synchronizes the content with an <see cref="Assembler"/>
        /// </summary>
        /// <param name="assembler">
        /// The <see cref="Assembler"/> that contains the object graph
        /// </param>
        /// <param name="path">
        /// The path of the file in the Data directory
        /// </param>
        /// <returns>
        /// The <see cref="Assembler"/>
        /// </returns>
        private static Assembler Synchronize(Assembler assembler, string path)
        {
            assembler.Synchronize(Read(path));

            return assembler;
        }

        /// <summary>
        /// Reads an .orm file, and fails on content that is not supported
        /// </summary>
        /// <param name="path">
        /// The path of the file in the Data directory
        /// </param>
        /// <returns>
        /// The DTOs that are read
        /// </returns>
        private static List<DTO.ModelThing> Read(string path)
        {
            return new OrmXmlReader { Strict = true }.Read(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", path)).ToList();
        }

        /// <summary>
        /// Formats an instance as the values that identify it
        /// </summary>
        /// <param name="instance">
        /// The instance
        /// </param>
        /// <returns>
        /// The value of a value type instance, or the values of the role instances of an entity type instance
        /// </returns>
        private static string Format(ObjectTypeInstance instance)
        {
            return instance is EntityTypeInstance entityTypeInstance
                ? string.Join(",", entityTypeInstance.RoleInstances.Select(x => Format(x.ObjectTypeInstance)))
                : ((ValueTypeInstance)instance).Value;
        }
    }
}
