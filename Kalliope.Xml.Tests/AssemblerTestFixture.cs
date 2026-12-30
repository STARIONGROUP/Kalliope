// -------------------------------------------------------------------------------------------------
// <copyright file="AssemblerTestFixture.cs" company="Starion Group S.A.">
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
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Reflection;

    using Kalliope.Common;
    using Kalliope.Dal;

    using Microsoft.Extensions.Logging;

    using Moq;

    using NUnit.Framework;

    using PropertyAttribute = Kalliope.Common.PropertyAttribute;

    /// <summary>
    /// Suite of tests to verify that the <see cref="Assembler"/> updates a cache that already contains a model
    /// </summary>
    [TestFixture]
    public class AssemblerTestFixture
    {
        /// <summary>
        /// The references that cannot be added, because of the model: there is no concrete GenerationSetting. The model of an
        /// <see cref="DTO.OrmRoot"/> cannot be changed, because the identifier of the root is based on it
        /// </summary>
        private static readonly HashSet<string> UnsupportedReferences = new HashSet<string>
        {
            "GenerationState.GenerationSettings",
            "OrmRoot.Model"
        };

        /// <summary>
        /// The <see cref="ILogger"/> to which the <see cref="Assembler"/> logs
        /// </summary>
        private Mock<ILogger> logger;

        /// <summary>
        /// The <see cref="Assembler"/> that is tested, which contains the ORM_Lab1 model
        /// </summary>
        private Assembler assembler;

        /// <summary>
        /// The DTOs of the ORM_Lab1 model, which are to be changed and synchronized again
        /// </summary>
        private List<DTO.ModelThing> dtos;

        /// <summary>
        /// Creates the <see cref="Assembler"/> and reads the ORM_Lab1 model
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            this.logger = new Mock<ILogger>();

            var loggerFactory = new Mock<ILoggerFactory>();
            loggerFactory.Setup(x => x.CreateLogger(It.IsAny<string>())).Returns(this.logger.Object);

            this.assembler = new Assembler(loggerFactory.Object);
            this.assembler.Synchronize(Read("ORM_Lab1.orm"));

            this.dtos = Read("ORM_Lab1.orm");
        }

        /// <summary>
        /// Verifies that an object that is removed from a list is removed from the object graph and from the cache
        /// </summary>
        [Test]
        public void Verify_that_an_object_that_is_removed_from_a_list_is_deleted()
        {
            var entityTypes = this.dtos.OfType<DTO.EntityType>().Take(2).ToList();
            var ormModel = this.dtos.OfType<DTO.OrmModel>().Single();

            foreach (var entityType in entityTypes)
            {
                ormModel.ObjectTypes.Remove(entityType.Id);
                this.dtos.Remove(entityType);
            }

            this.assembler.Synchronize(this.dtos);

            var poco = (Core.OrmModel)this.assembler.Cache[ormModel.Id].Value;

            Assert.That(entityTypes, Has.Count.EqualTo(2));
            Assert.That(poco.ObjectTypes.Select(x => x.Id), Is.EqualTo(ormModel.ObjectTypes));
            Assert.That(this.assembler.Cache.Keys.Intersect(entityTypes.Select(x => x.Id)), Is.Empty);
        }

        /// <summary>
        /// Verifies that an object that is removed from a property with a single value is removed from the object graph and
        /// from the cache
        /// </summary>
        [Test]
        public void Verify_that_an_object_that_is_removed_from_a_single_reference_is_deleted()
        {
            var ormRoot = this.dtos.OfType<DTO.OrmRoot>().Single();
            var identifier = this.RemoveNameGenerator(ormRoot);

            this.assembler.Synchronize(this.dtos);

            Assert.That(((Kalliope.OrmRoot)this.assembler.Cache[ormRoot.Id].Value).NameGenerator, Is.Null);
            Assert.That(this.assembler.Cache.ContainsKey(identifier), Is.False);
            this.VerifyWarnings(identifier, Times.Never());
        }

        /// <summary>
        /// Verifies that a warning is logged when an object that is to be deleted is not in the cache
        /// </summary>
        [Test]
        public void Verify_that_a_warning_is_logged_when_a_deleted_object_is_not_in_the_cache()
        {
            var ormRoot = this.dtos.OfType<DTO.OrmRoot>().Single();
            var identifier = this.RemoveNameGenerator(ormRoot);

            Assert.That(this.assembler.Cache.TryRemove(identifier, out _), Is.True);

            this.assembler.Synchronize(this.dtos);

            Assert.That(((Kalliope.OrmRoot)this.assembler.Cache[ormRoot.Id].Value).NameGenerator, Is.Null);
            this.VerifyWarnings(identifier, Times.Once());
        }

        /// <summary>
        /// Verifies that an object that is moved to another container is not deleted, so that the objects that refer to it keep
        /// referring to the object in the cache
        /// </summary>
        [Test]
        public void Verify_that_an_object_that_is_moved_to_another_container_is_not_replaced()
        {
            var factTypes = this.dtos.OfType<DTO.FactType>().Take(2).ToList();
            var identifier = factTypes[0].Roles[0];
            var role = this.assembler.Cache[identifier].Value;

            factTypes[0].Roles.Remove(identifier);
            factTypes[1].Roles.Add(identifier);

            this.assembler.Synchronize(this.dtos);

            Assert.That(this.assembler.Cache[identifier].Value, Is.SameAs(role));
            Assert.That(((Core.FactType)this.assembler.Cache[factTypes[0].Id].Value).Roles, Has.No.Member(role));
            Assert.That(((Core.FactType)this.assembler.Cache[factTypes[1].Id].Value).Roles, Has.Member(role));
            Assert.That(QueryReferencesThatAreNotInTheCache(this.assembler), Is.Empty);
        }

        /// <summary>
        /// Verifies that a list in the object graph gets the order of the DTO when objects change places and when an object is added
        /// at the start, and that the objects are not replaced
        /// </summary>
        [Test]
        public void Verify_that_a_list_has_the_order_of_the_last_synchronization()
        {
            var modelThings = Read("GroupsAndConstraints.orm");
            var modelAssembler = new Assembler();
            modelAssembler.Synchronize(modelThings);

            var constraint = (Core.ExclusionConstraint)modelAssembler.Cache["_PriceOrAge"].Value;
            var roleSequences = constraint.RoleSequences;
            var price = roleSequences[0];
            var age = roleSequences[1];
            var dto = modelThings.OfType<DTO.ExclusionConstraint>().Single();

            dto.RoleSequences.Reverse();
            modelAssembler.Synchronize(new[] { dto });

            Assert.That(roleSequences, Is.EqualTo(new[] { age, price }));
            Assert.That(constraint.RoleSequences, Is.SameAs(roleSequences));

            var added = new DTO.SetComparisonConstraintRoleSequence { Id = "_ADDED", Container = dto.Id };
            dto.RoleSequences.Insert(0, added.Id);
            modelAssembler.Synchronize(new DTO.ModelThing[] { dto, added });

            Assert.That(roleSequences, Is.EqualTo(new[] { modelAssembler.Cache[added.Id].Value, age, price }));
        }

        /// <summary>
        /// Verifies that an object that is moved is removed from its previous container and refers to its new parent, when only the new
        /// container and the object are synchronized
        /// </summary>
        /// <param name="from">
        /// The identifier of the reading order that contains the reading
        /// </param>
        /// <param name="to">
        /// The identifier of the reading order to which the reading is moved
        /// </param>
        [TestCase("_PersonHasAge", "_PersonPaysPrice")]
        [TestCase("_PersonPaysPrice", "_PersonHasAge")]
        [TestCase("_PersonHasName", "_StudentHasLevel")]
        [TestCase("_StudentHasLevel", "_PersonHasName")]
        public void Verify_that_a_moved_object_is_removed_from_a_container_that_is_not_synchronized(string from, string to)
        {
            var modelThings = Read("GroupsAndConstraints.orm");
            var modelAssembler = new Assembler();
            modelAssembler.Synchronize(modelThings);

            var order = modelThings.OfType<DTO.ReadingOrder>().Single(x => x.Id == $"{to}.Order");
            var reading = modelThings.OfType<DTO.Reading>().Single(x => x.Id == $"{from}.Reading");
            order.Readings.Add(reading.Id);
            reading.Container = order.Id;
            modelAssembler.Synchronize(new DTO.ModelThing[] { order, reading });

            var poco = (Core.Reading)modelAssembler.Cache[reading.Id].Value;

            Assert.That(((Core.ReadingOrder)modelAssembler.Cache[$"{from}.Order"].Value).Readings, Is.Empty);
            Assert.That(((Core.ReadingOrder)modelAssembler.Cache[order.Id].Value).Readings, Has.Count.EqualTo(2).And.Member(poco));
            Assert.That(poco.ReadingOrder, Is.SameAs(modelAssembler.Cache[order.Id].Value));
        }

        /// <summary>
        /// Verifies that a definition is moved from an object to an object of another class, when only the new container and the
        /// definition are synchronized
        /// </summary>
        [Test]
        public void Verify_that_a_moved_object_is_removed_from_a_single_reference()
        {
            var modelThings = Read("GroupsAndConstraints.orm");
            var modelAssembler = new Assembler();
            modelAssembler.Synchronize(modelThings);

            var factType = modelThings.OfType<DTO.FactType>().Single(x => x.Id == "_PersonHasAge");
            var definition = modelThings.OfType<DTO.Definition>().Single(x => x.Id == "_AgeValues.Definition");
            factType.Definition = definition.Id;
            definition.Container = factType.Id;
            modelAssembler.Synchronize(new DTO.ModelThing[] { factType, definition });

            var poco = (Core.Definition)modelAssembler.Cache[definition.Id].Value;

            Assert.That(((Core.ValueConstraint)modelAssembler.Cache["_AgeValues"].Value).Definition, Is.Null);
            Assert.That(((Core.FactType)modelAssembler.Cache[factType.Id].Value).Definition, Is.SameAs(poco));
            Assert.That(poco.Container, Is.SameAs(modelAssembler.Cache[factType.Id].Value));
        }

        /// <summary>
        /// Verifies that the constraints and fact types that are implied by an object are not removed from the model, as the object
        /// only refers to them
        /// </summary>
        [Test]
        public void Verify_that_implied_objects_are_not_removed_from_the_model()
        {
            var modelThings = Read("ORM_Lab1.orm");
            var modelAssembler = new Assembler();
            modelAssembler.Synchronize(modelThings);

            var model = modelAssembler.Cache.Values.Select(x => x.Value).OfType<Core.OrmModel>().Single();
            var constraints = model.SetConstraints.ToList();
            var factTypes = model.FactTypes.ToList();

            var entityType = modelThings.OfType<DTO.EntityType>().First();
            entityType.ImpliedMandatoryConstraint = constraints.OfType<Core.MandatoryConstraint>().First().Id;
            var objectification = new DTO.Objectification { Id = "_Objectification", ImpliedFactTypes = { factTypes[0].Id } };
            modelAssembler.Synchronize(new DTO.ModelThing[] { entityType, objectification });

            Assert.That(((Core.EntityType)modelAssembler.Cache[entityType.Id].Value).ImpliedMandatoryConstraint, Is.Not.Null);
            Assert.That(((Core.Objectification)modelAssembler.Cache[objectification.Id].Value).ImpliedFactTypes, Is.EqualTo(new[] { factTypes[0] }));
            Assert.That(model.SetConstraints, Is.EqualTo(constraints));
            Assert.That(model.FactTypes, Is.EqualTo(factTypes));
        }

        /// <summary>
        /// Verifies for every object of a model that the synchronization of that object only, without a change, does not remove
        /// anything from the other objects
        /// </summary>
        /// <param name="fileName">
        /// The name of the .orm file
        /// </param>
        [TestCase("ModelErrors.orm", Description = "An error is contained by more than one object")]
        [TestCase("HandMade.orm", Description = "The element organizations refer to the model")]
        [TestCase("GroupsAndConstraints.orm")]
        public void Verify_that_the_synchronization_of_a_single_object_does_not_change_other_objects(string fileName)
        {
            var modelThings = Read(fileName);
            var modelAssembler = new Assembler();
            modelAssembler.Synchronize(modelThings);

            var expected = QueryValues(modelAssembler);

            foreach (var modelThing in modelThings)
            {
                modelAssembler.Synchronize(new[] { modelThing });

                Assert.That(QueryValues(modelAssembler), Is.EqualTo(expected), modelThing.Id);
            }
        }

        /// <summary>
        /// Verifies that the objects that are contained by a deleted object are deleted as well, and that the references are
        /// correct when the deleted objects are added again
        /// </summary>
        /// <param name="path">
        /// The path of the model before and after a change, without the last part of the file names
        /// </param>
        [TestCase("RelationalTests/FullRegeneration/Tests.Test3")]
        [TestCase("TestSample/FCMinMaxTests/FCMinMaxTests.FCMinMaxTest1a")]
        public void Verify_that_the_contents_of_a_deleted_object_are_deleted_and_can_be_added_again(string path)
        {
            var before = Read($"NORMA/TestSuites/{path}.Load.orm");
            var after = Read($"NORMA/TestSuites/{path}.Compare.orm");

            var modelAssembler = new Assembler();

            foreach (var version in new[] { before, after, before, after })
            {
                modelAssembler.Synchronize(version);

                Assert.That(modelAssembler.Cache.Keys, Is.EquivalentTo(version.Select(x => x.Id)));
                Assert.That(QueryReferencesThatAreNotInTheCache(modelAssembler), Is.Empty);
            }
        }

        /// <summary>
        /// Verifies that the readings in the object graph refer to the texts of their roles
        /// </summary>
        [Test]
        public void Verify_that_a_reading_refers_to_the_texts_of_its_roles()
        {
            var reading = (Core.Reading)this.assembler.Cache["_76B4CE17-8622-4C32-9F33-A07942FDFB61"].Value;

            Assert.That(reading.ExpandedData.Single().RoleIndex, Is.EqualTo(0));
            Assert.That(reading.ExpandedData.Single().FollowingText, Is.EqualTo(" has "));

            var roleTexts = this.assembler.Cache.Values.Select(x => x.Value).OfType<Core.RoleText>().ToList();
            var readings = this.assembler.Cache.Values.Select(x => x.Value).OfType<Core.Reading>();

            Assert.That(roleTexts, Is.Not.Empty);
            Assert.That(readings.SelectMany(x => x.ExpandedData), Is.EquivalentTo(roleTexts));
        }

        /// <summary>
        /// Verifies for each class of the model that the objects to which its references refer are added, and that they are
        /// removed when the references are cleared. Objects that are contained are deleted from the cache as well
        /// </summary>
        /// <param name="type">
        /// The type of the DTO
        /// </param>
        [TestCaseSource(nameof(GetModelThingTypes))]
        public void Verify_that_references_are_added_and_removed(Type type)
        {
            var modelThings = new List<DTO.ModelThing>();
            var modelThing = CreateModelThing(type, "_SUBJECT");
            var identifiers = new Dictionary<PropertyInfo, string[]>();

            foreach (var property in GetReferenceProperties(type))
            {
                var isList = property.PropertyType == typeof(List<string>);
                var referenceType = GetReferenceType(modelThing.GetType().Name, property.Name);
                var references = Enumerable.Range(1, isList ? 2 : 1).Select(x => CreateModelThing(referenceType, $"_{property.Name}{x}")).ToList();

                modelThings.AddRange(references);
                identifiers.Add(property, references.Select(x => x.Id).ToArray());
                property.SetValue(modelThing, isList ? (object)identifiers[property].ToList() : identifiers[property].Single());
            }

            modelThings.Add(modelThing);

            var modelAssembler = new Assembler();
            modelAssembler.Synchronize(modelThings);

            var poco = modelAssembler.Cache[modelThing.Id].Value;

            foreach (var property in identifiers.Keys)
            {
                Assert.That(GetReferences(poco, property.Name), Is.EqualTo(identifiers[property]), property.Name);

                property.SetValue(modelThing, property.PropertyType == typeof(List<string>) ? new List<string>() : null);
            }

            modelAssembler.Synchronize(new[] { modelThing });

            Assert.That(modelAssembler.Cache[modelThing.Id].Value, Is.SameAs(poco));

            foreach (var property in identifiers.Keys)
            {
                var isDeleted = GetPropertyAttribute(property).Aggregation == AggregationKind.Composite;

                Assert.That(GetReferences(poco, property.Name), Is.Empty, property.Name);
                Assert.That(identifiers[property].Select(x => modelAssembler.Cache.ContainsKey(x)), Is.All.EqualTo(!isDeleted), property.Name);
            }
        }

        /// <summary>
        /// Verifies for each class of the model that the values of an object that is already in the cache are updated
        /// </summary>
        /// <param name="type">
        /// The type of the DTO
        /// </param>
        [TestCaseSource(nameof(GetConcreteModelThingTypes))]
        public void Verify_that_values_are_updated(Type type)
        {
            var modelThing = CreateModelThing(type, "_SUBJECT");

            var modelAssembler = new Assembler();
            modelAssembler.Synchronize(new[] { modelThing });

            var poco = modelAssembler.Cache[modelThing.Id].Value;
            var properties = GetValueProperties(type).ToList();

            foreach (var property in properties)
            {
                property.SetValue(modelThing, CreateOtherValue(property.PropertyType, property.GetValue(modelThing)));
            }

            modelAssembler.Synchronize(new[] { modelThing });

            Assert.That(modelAssembler.Cache[modelThing.Id].Value, Is.SameAs(poco));

            foreach (var property in properties)
            {
                Assert.That(poco.GetType().GetProperty(property.Name).GetValue(poco), Is.EqualTo(property.GetValue(modelThing)), property.Name);
            }
        }

        /// <summary>
        /// Verifies for each class of the model that an object cannot be updated without the object itself or the DTO
        /// </summary>
        /// <param name="type">
        /// The type of the DTO
        /// </param>
        [TestCaseSource(nameof(GetConcreteModelThingTypes))]
        public void Verify_that_an_object_is_not_updated_when_an_argument_is_null(Type type)
        {
            var modelThing = CreateModelThing(type, "_SUBJECT");
            var poco = new ModelThingFactory().Create(modelThing);
            var method = typeof(Assembler).Assembly.GetType($"Kalliope.Dal.{type.Name}Extensions").GetMethod("UpdateValueAndRemoveDeletedReferenceProperties");

            Assert.That(() => method.Invoke(null, new object[] { null, modelThing }), Throws.InnerException.TypeOf<ArgumentNullException>());
            Assert.That(() => method.Invoke(null, new object[] { poco, null }), Throws.InnerException.TypeOf<ArgumentNullException>());
        }

        /// <summary>
        /// Verifies that the objects of a model are the same when it is synchronized over another version of that model as when it
        /// is synchronized in an empty cache. The NORMA test suites contain the model before and after a change
        /// </summary>
        [Test]
        public void Verify_that_a_changed_model_is_the_same_as_when_it_is_read_in_an_empty_cache()
        {
            var directory = Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "NORMA", "TestSuites");
            var differences = new List<string>();
            var count = 0;

            foreach (var before in Directory.GetFiles(directory, "*.Load.orm", SearchOption.AllDirectories))
            {
                foreach (var after in Directory.GetFiles(Path.GetDirectoryName(before), Path.GetFileName(before).Replace(".Load.orm", ".Compare*.orm")))
                {
                    List<DTO.ModelThing> dtosBefore;
                    List<DTO.ModelThing> dtosAfter;

                    try
                    {
                        dtosBefore = Read(before);
                        dtosAfter = Read(after);
                    }
                    catch (UnsupportedOrmFormatException)
                    {
                        continue;
                    }

                    differences.AddRange(Compare(dtosBefore, dtosAfter).Select(x => $"{after}: {x}"));
                    differences.AddRange(Compare(dtosAfter, dtosBefore).Select(x => $"{before}: {x}"));
                    count++;
                }
            }

            Assert.That(count, Is.GreaterThan(0));
            Assert.That(differences, Is.Empty);
        }

        /// <summary>
        /// Gets the types of the DTOs that have references
        /// </summary>
        /// <returns>
        /// The types of the DTOs
        /// </returns>
        private static IEnumerable<Type> GetModelThingTypes()
        {
            return GetConcreteModelThingTypes().Where(x => GetReferenceProperties(x).Any());
        }

        /// <summary>
        /// Gets the types of the DTOs that are not abstract
        /// </summary>
        /// <returns>
        /// The types of the DTOs
        /// </returns>
        private static IEnumerable<Type> GetConcreteModelThingTypes()
        {
            return typeof(DTO.ModelThing).Assembly.GetTypes()
                .Where(x => typeof(DTO.ModelThing).IsAssignableFrom(x) && !x.IsAbstract)
                .OrderBy(x => x.Name, StringComparer.Ordinal);
        }

        /// <summary>
        /// Gets the properties of a DTO that contain a value, without the identifier, the properties on which it is based and the properties that are calculated
        /// </summary>
        /// <param name="type">
        /// The type of the DTO
        /// </param>
        /// <returns>
        /// The properties
        /// </returns>
        private static IEnumerable<PropertyInfo> GetValueProperties(Type type)
        {
            return type.GetProperties()
                .Where(x => x.CanWrite && x.Name != nameof(DTO.ModelThing.Id))
                .Where(x => type != typeof(DTO.RoleText) || x.Name != nameof(DTO.RoleText.RoleIndex))
                .Where(x => GetPropertyAttribute(x) != null && GetPropertyAttribute(x).TypeKind != TypeKind.Object)
                .Where(x => x.GetCustomAttribute<CalculatedAttribute>() == null);
        }

        /// <summary>
        /// Creates a value that differs from the current value of a property
        /// </summary>
        /// <param name="type">
        /// The type of the property
        /// </param>
        /// <param name="value">
        /// The current value of the property
        /// </param>
        /// <returns>
        /// The other value
        /// </returns>
        private static object CreateOtherValue(Type type, object value)
        {
            if (type.IsGenericType)
            {
                var list = (IList)Activator.CreateInstance(type);
                list.Add(CreateOtherValue(type.GetGenericArguments().Single(), null));

                return list;
            }

            if (type.IsEnum)
            {
                return Enum.GetValues(type).Cast<object>().First(x => !x.Equals(value));
            }

            if (type == typeof(bool))
            {
                return !(bool)value;
            }

            return type.IsPrimitive ? Convert.ChangeType(Convert.ToInt32(value) + 1, type) : "_OTHER";
        }

        /// <summary>
        /// Gets the properties of a DTO that refer to other objects, without those that are not supported
        /// </summary>
        /// <param name="type">
        /// The type of the DTO
        /// </param>
        /// <returns>
        /// The properties
        /// </returns>
        private static IEnumerable<PropertyInfo> GetReferenceProperties(Type type)
        {
            return type.GetProperties()
                .Where(x => GetPropertyAttribute(x)?.TypeKind == TypeKind.Object)
                .Where(x => x.GetCustomAttribute<CalculatedAttribute>() == null)
                .Where(x => !UnsupportedReferences.Contains($"{type.Name}.{x.Name}"));
        }

        /// <summary>
        /// Gets the <see cref="PropertyAttribute"/> of a property
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        /// <returns>
        /// The <see cref="PropertyAttribute"/>, or null when the property has none
        /// </returns>
        private static PropertyAttribute GetPropertyAttribute(PropertyInfo property)
        {
            return property.GetCustomAttribute<PropertyAttribute>();
        }

        /// <summary>
        /// Gets the type of a DTO of which the POCO can be the value of a reference property
        /// </summary>
        /// <param name="typeName">
        /// The name of the class that has the property
        /// </param>
        /// <param name="propertyName">
        /// The name of the property
        /// </param>
        /// <returns>
        /// The type of the DTO
        /// </returns>
        private static Type GetReferenceType(string typeName, string propertyName)
        {
            var pocoTypes = typeof(Core.ModelThing).Assembly.GetTypes().Where(x => typeof(Core.ModelThing).IsAssignableFrom(x) && !x.IsAbstract).ToList();
            var propertyType = pocoTypes.Single(x => x.Name == typeName).GetProperty(propertyName).PropertyType;
            var referenceType = propertyType.IsGenericType ? propertyType.GetGenericArguments().Single() : propertyType;

            return pocoTypes
                .Where(x => referenceType.IsAssignableFrom(x))
                .OrderBy(x => x.Name, StringComparer.Ordinal)
                .Select(x => typeof(DTO.ModelThing).Assembly.GetType($"Kalliope.DTO.{x.Name}"))
                .First(x => x != null);
        }

        /// <summary>
        /// Creates a DTO with an identifier
        /// </summary>
        /// <param name="type">
        /// The type of the DTO
        /// </param>
        /// <param name="identifier">
        /// The identifier. When the class computes its identifier, this is the identifier of the container on which it is based, if
        /// it has one
        /// </param>
        /// <returns>
        /// The DTO
        /// </returns>
        private static DTO.ModelThing CreateModelThing(Type type, string identifier)
        {
            var modelThing = (DTO.ModelThing)Activator.CreateInstance(type);
            var property = type.GetProperty(nameof(DTO.ModelThing.Id));

            (property.CanWrite ? property : type.GetProperty("Container"))?.SetValue(modelThing, identifier);

            return modelThing;
        }

        /// <summary>
        /// Queries the references in the object graph to an object that is not the one in the cache
        /// </summary>
        /// <param name="assembler">
        /// The <see cref="Assembler"/> that contains the object graph
        /// </param>
        /// <returns>
        /// The name of the property and the identifier of the object to which it refers
        /// </returns>
        private static IEnumerable<string> QueryReferencesThatAreNotInTheCache(Assembler assembler)
        {
            foreach (var poco in assembler.Cache.Values.Select(x => x.Value))
            {
                foreach (var property in poco.GetType().GetProperties())
                {
                    var value = property.GetValue(poco);
                    var references = value is Core.ModelThing modelThing ? new[] { modelThing } : (value as IEnumerable)?.OfType<Core.ModelThing>() ?? Enumerable.Empty<Core.ModelThing>();

                    foreach (var reference in references)
                    {
                        if (!assembler.Cache.TryGetValue(reference.Id, out var lazyPoco) || !ReferenceEquals(lazyPoco.Value, reference))
                        {
                            yield return $"{poco.GetType().Name}.{property.Name}: {reference.Id}";
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets the identifiers of the objects to which a property of a POCO refers
        /// </summary>
        /// <param name="poco">
        /// The POCO
        /// </param>
        /// <param name="propertyName">
        /// The name of the property
        /// </param>
        /// <returns>
        /// The identifiers
        /// </returns>
        private static IEnumerable<string> GetReferences(Core.ModelThing poco, string propertyName)
        {
            var value = poco.GetType().GetProperty(propertyName).GetValue(poco);

            return (value is Core.ModelThing modelThing ? new[] { modelThing } : ((IEnumerable)value)?.Cast<Core.ModelThing>() ?? Enumerable.Empty<Core.ModelThing>())
                .Select(x => x.Id)
                .ToList();
        }

        /// <summary>
        /// Synchronizes two versions of a model after each other, and compares the result with that of only the last version
        /// </summary>
        /// <param name="first">
        /// The DTOs of the version that is synchronized first
        /// </param>
        /// <param name="last">
        /// The DTOs of the version that is synchronized last
        /// </param>
        /// <returns>
        /// The properties that are different
        /// </returns>
        private static IEnumerable<string> Compare(List<DTO.ModelThing> first, List<DTO.ModelThing> last)
        {
            var updated = new Assembler();
            updated.Synchronize(first);
            updated.Synchronize(last);

            var expected = new Assembler();
            expected.Synchronize(last);

            foreach (var identifier in expected.Cache.Keys)
            {
                var expectedPoco = expected.Cache[identifier].Value;
                var updatedPoco = updated.Cache[identifier].Value;

                foreach (var property in expectedPoco.GetType().GetProperties())
                {
                    if (!Equals(Format(property.GetValue(expectedPoco)), Format(property.GetValue(updatedPoco))))
                    {
                        yield return $"{expectedPoco.GetType().Name} {identifier} {property.Name}";
                    }
                }
            }
        }

        /// <summary>
        /// Queries the values of all properties of the objects in the cache
        /// </summary>
        /// <param name="assembler">
        /// The <see cref="Assembler"/> that has the cache
        /// </param>
        /// <returns>
        /// The formatted values
        /// </returns>
        private static List<string> QueryValues(Assembler assembler)
        {
            return assembler.Cache.Values
                .Select(x => x.Value)
                .OrderBy(x => x.Id, StringComparer.Ordinal)
                .SelectMany(x => x.GetType().GetProperties(), (poco, property) => $"{poco.Id} {property.Name}: {Format(property.GetValue(poco))}")
                .ToList();
        }

        /// <summary>
        /// Formats the value of a property, with the identifiers of the objects that it refers to in their order
        /// </summary>
        /// <param name="value">
        /// The value of the property
        /// </param>
        /// <returns>
        /// The formatted value
        /// </returns>
        private static string Format(object value)
        {
            if (value is Core.ModelThing modelThing)
            {
                return modelThing.Id;
            }

            if (value is IEnumerable enumerable && !(value is string))
            {
                return string.Join(",", enumerable.Cast<object>().Select(Format));
            }

            return Convert.ToString(value);
        }

        /// <summary>
        /// Reads a model from the test data
        /// </summary>
        /// <param name="path">
        /// The path of the file, relative to the Data directory or absolute
        /// </param>
        /// <returns>
        /// The DTOs that are read
        /// </returns>
        private static List<DTO.ModelThing> Read(string path)
        {
            return new OrmXmlReader().Read(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", path)).ToList();
        }

        /// <summary>
        /// Removes the name generator from the DTOs
        /// </summary>
        /// <param name="ormRoot">
        /// The <see cref="DTO.OrmRoot"/> that refers to the name generator
        /// </param>
        /// <returns>
        /// The identifier of the name generator
        /// </returns>
        private string RemoveNameGenerator(DTO.OrmRoot ormRoot)
        {
            var identifier = ormRoot.NameGenerator;

            Assert.That(this.assembler.Cache.ContainsKey(identifier), Is.True);

            ormRoot.NameGenerator = null;
            this.dtos.RemoveAll(x => x.Id == identifier);

            return identifier;
        }

        /// <summary>
        /// Verifies how many warnings are logged that contain an identifier
        /// </summary>
        /// <param name="identifier">
        /// The identifier
        /// </param>
        /// <param name="times">
        /// The expected number of warnings
        /// </param>
        private void VerifyWarnings(string identifier, Times times)
        {
            this.logger.Verify(
                x => x.Log(
                    LogLevel.Warning,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((state, type) => state.ToString().Contains(identifier)),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                times);
        }
    }
}
