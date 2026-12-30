// -------------------------------------------------------------------------------------------------
// <copyright file="CalculatedPropertyTestFixture.cs" company="Starion Group S.A.">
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
    using System.Threading.Tasks;

    using Kalliope.Common;
    using Kalliope.Core;
    using Kalliope.Dal;
    using Kalliope.Dal.CalculatedProperties;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests that verify the properties that are not in an .orm file, but are calculated
    /// </summary>
    [TestFixture]
    public class CalculatedPropertyTestFixture
    {
        /// <summary>
        /// Verifies for every sample model that an object refers to the parent in which it was read
        /// </summary>
        [Test]
        public void Verify_that_objects_refer_to_their_parent()
        {
            var types = new HashSet<Type>();

            foreach (var (path, dtos, cache) in ReadSampleModels())
            {
                foreach (var dto in dtos)
                {
                    if (!TryQueryParent(cache[dto.Id].Value, out var parent))
                    {
                        continue;
                    }

                    Assert.That(parent, Is.Not.Null, $"{path} {dto.Id}");
                    Assert.That(parent.Id, Is.EqualTo(dto.GetType().GetProperty("Container").GetValue(dto)), $"{path} {dto.Id}");

                    types.Add(dto.GetType());
                }
            }

            Assert.That(types, Is.EquivalentTo(new[] { typeof(DTO.Definition), typeof(DTO.Function), typeof(DTO.FunctionParameter), typeof(DTO.Reading), typeof(DTO.ValueRange) }));
        }

        /// <summary>
        /// Verifies for each class that has a <see cref="Definition"/> that the definition refers to the object
        /// </summary>
        /// <param name="type">
        /// The type of the object
        /// </param>
        [TestCaseSource(nameof(GetTypesWithDefinition))]
        public void Verify_that_a_definition_refers_to_its_parent(Type type)
        {
            var parent = (ModelThing)Activator.CreateInstance(type);
            var definition = new Definition();
            type.GetProperty(nameof(ObjectType.Definition)).SetValue(parent, definition);

            new ParentCalculationModule().CalculateProperties(CreateCache(parent, definition));

            Assert.That(definition.Container, Is.SameAs(parent));
        }

        /// <summary>
        /// Verifies that an object that is moved refers to its new parent, and that an object without a parent has no reference
        /// </summary>
        [Test]
        public void Verify_that_an_object_that_is_moved_refers_to_its_new_parent()
        {
            var dtos = Read("GroupsAndConstraints.orm");
            var assembler = new Assembler();
            assembler.Synchronize(dtos);

            var reading = (Reading)assembler.Cache["_PersonHasAge.Reading"].Value;
            var oldOrder = dtos.OfType<DTO.ReadingOrder>().Single(x => x.Id == "_PersonHasAge.Order");
            var newOrder = dtos.OfType<DTO.ReadingOrder>().Single(x => x.Id == "_PersonPaysPrice.Order");
            var dto = dtos.OfType<DTO.Reading>().Single(x => x.Id == reading.Id);

            Assert.That(reading.ReadingOrder.Id, Is.EqualTo(oldOrder.Id));

            oldOrder.Readings.Clear();
            newOrder.Readings.Add(reading.Id);
            dto.Container = newOrder.Id;
            assembler.Synchronize(dtos);

            Assert.That(assembler.Cache[reading.Id].Value, Is.SameAs(reading));
            Assert.That(reading.ReadingOrder, Is.SameAs(assembler.Cache[newOrder.Id].Value));

            newOrder.Readings.Remove(reading.Id);
            assembler.Synchronize(dtos);

            Assert.That(reading.ReadingOrder, Is.Null);
        }

        /// <summary>
        /// Verifies for every sample model that an internal constraint applies to the fact type that contains it, and that a constraint
        /// with roles applies to at least one fact type
        /// </summary>
        [Test]
        public void Verify_that_an_internal_constraint_refers_to_its_fact_type()
        {
            var count = 0;

            foreach (var (path, _, cache) in ReadSampleModels())
            {
                var modelThings = cache.Values.Select(x => x.Value).ToList();

                foreach (var factType in modelThings.OfType<FactType>())
                {
                    foreach (var constraint in factType.InternalConstraints)
                    {
                        Assert.That(constraint.FactTypes, Is.EqualTo(new[] { factType }), $"{path} {constraint.Id}");
                        count++;
                    }
                }
            }

            Assert.That(count, Is.GreaterThan(0));
        }

        /// <summary>
        /// Verifies that a constraint refers to the fact types of all its roles, in the order of the roles, and that they are updated when
        /// the roles of another synchronization differ
        /// </summary>
        [Test]
        public void Verify_that_a_constraint_refers_to_the_fact_types_of_its_roles()
        {
            var dtos = Read("GroupsAndConstraints.orm");
            var assembler = new Assembler();
            assembler.Synchronize(dtos);

            var setConstraint = (UniquenessConstraint)assembler.Cache["_PriceAndAge"].Value;
            var setComparisonConstraint = (ExclusionConstraint)assembler.Cache["_PriceOrAge"].Value;

            Assert.That(setConstraint.FactTypes.Select(x => x.Id), Is.EqualTo(new[] { "_PersonPaysPrice", "_PersonHasAge" }));
            Assert.That(setComparisonConstraint.FactTypes.Select(x => x.Id), Is.EqualTo(new[] { "_PersonPaysPrice", "_PersonHasAge" }));

            var dto = dtos.OfType<DTO.UniquenessConstraint>().Single(x => x.Id == setConstraint.Id);
            dto.Roles.RemoveAt(0);
            assembler.Synchronize(new[] { dto });

            Assert.That(setConstraint.FactTypes.Select(x => x.Id), Is.EqualTo(new[] { "_PersonHasAge" }));
            Assert.That(setComparisonConstraint.FactTypes, Has.Count.EqualTo(2));
        }

        /// <summary>
        /// Verifies that a constraint has the text that NORMA shows for its ranges
        /// </summary>
        /// <param name="identifier">
        /// The identifier of the constraint
        /// </param>
        /// <param name="expected">
        /// The expected text
        /// </param>
        [TestCase("_AgeValues", "{[10..20), 30}")]
        [TestCase("_PriceValues", "{..0.5), (1.5..}")]
        [TestCase("_PersonNameValues", "{['A'..'N'), 'O''Brien', '', 'P'..}")]
        [TestCase("_AgedPersonValues", "{'Ann'..'Bob'}", Description = "The person is identified by a name")]
        [TestCase("_LeveledStudentValues", "{'Bob'}", Description = "The student is identified by the name of the person")]
        [TestCase("_IdentifiedPersonValues", "{Ann}", Description = "The role is part of the fact type that identifies the person")]
        [TestCase("_PaidPriceValues", "{2}")]
        [TestCase("_PersonCardinality", "0, 2..5, 10..")]
        [TestCase("_LevelCardinality", "..10")]
        public void Verify_the_text_of_a_constraint(string identifier, string expected)
        {
            var assembler = new Assembler();
            assembler.Synchronize(Read("GroupsAndConstraints.orm"));

            var constraint = assembler.Cache[identifier].Value;

            Assert.That((constraint as ValueConstraint)?.Text ?? ((CardinalityConstraint)constraint).Text, Is.EqualTo(expected));
        }

        /// <summary>
        /// Verifies that the text of the value constraints in a role path depends on the data type of the constrained object type
        /// </summary>
        [Test]
        public void Verify_the_text_of_the_value_constraints_of_a_role_path()
        {
            var dataType = new VariableLengthTextDataType { Id = "_Text" };
            var valueType = new Core.ValueType { Id = "_ValueType", ConceptualDataType = new DataTypeUse { Reference = dataType.Id } };
            var pathedRole = new PathedRole { Id = "_PathedRole", Role = new Role { RolePlayer = valueType }, ValueConstraint = CreateValueConstraint(new PathConditionRoleValueConstraint()) };
            var pathRoot = new RolePathObjectTypeRoot { Id = "_Root", RootObjectType = valueType, ValueConstraint = CreateValueConstraint(new PathConditionRootValueConstraint()) };
            var pathedRoleWithoutRole = new PathedRole { Id = "_Other", ValueConstraint = CreateValueConstraint(new PathConditionRoleValueConstraint()) };

            new ConstraintCalculationModule().CalculateProperties(CreateCache(dataType, valueType, pathedRole, pathedRole.ValueConstraint, pathRoot, pathRoot.ValueConstraint, pathedRoleWithoutRole, pathedRoleWithoutRole.ValueConstraint));

            Assert.That(pathedRole.ValueConstraint.Text, Is.EqualTo("{'a'}"));
            Assert.That(pathRoot.ValueConstraint.Text, Is.EqualTo("{'a'}"));
            Assert.That(pathedRoleWithoutRole.ValueConstraint.Text, Is.EqualTo("{a}"));
        }

        /// <summary>
        /// Verifies that object types that are subtypes of each other, which is an error in a model, do not prevent the calculation
        /// </summary>
        [Test]
        public void Verify_that_a_cycle_of_subtypes_does_not_prevent_the_calculation()
        {
            var first = new EntityType { Id = "_First" };
            var second = new EntityType { Id = "_Second" };
            var role = new Role { Id = "_Role", RolePlayer = first, ValueConstraint = CreateValueConstraint(new RoleValueConstraint()) };

            new ConstraintCalculationModule().CalculateProperties(CreateCache(first, second, CreateSubtypeFact(first, second), CreateSubtypeFact(second, first), role, role.ValueConstraint));

            Assert.That(role.ValueConstraint.Text, Is.EqualTo("{a}"));
        }

        /// <summary>
        /// Verifies that a subtype is identified by the identifier of its supertype when one of the properties of the subtype fact
        /// says so, of which two are deprecated and only used in older files
        /// </summary>
        /// <param name="providesPreferredIdentifier">
        /// The value of <see cref="SubtypeFact.ProvidesPreferredIdentifier"/>
        /// </param>
        /// <param name="preferredIdentificationPath">
        /// The value of the deprecated PreferredIdentificationPath
        /// </param>
        /// <param name="isPrimary">
        /// The value of the deprecated IsPrimary
        /// </param>
        /// <param name="expected">
        /// The expected text, in which a text value has quotes
        /// </param>
        [TestCase(true, false, false, "{'a'}")]
        [TestCase(false, true, false, "{'a'}")]
        [TestCase(false, false, true, "{'a'}")]
        [TestCase(false, false, false, "{a}")]
        public void Verify_that_a_subtype_uses_the_identifier_of_its_supertype(bool providesPreferredIdentifier, bool preferredIdentificationPath, bool isPrimary, string expected)
        {
            var subtype = new EntityType { Id = "_Subtype" };
            var supertype = new EntityType { Id = "_Supertype" };
            var factTypes = CreateIdentifier(supertype, CreateTextValueType("_Name"), out var identifier);
            supertype.PreferredIdentifier = identifier;

            var subtypeFact = CreateSubtypeFact(subtype, supertype);
            subtypeFact.ProvidesPreferredIdentifier = providesPreferredIdentifier;
#pragma warning disable CS0618 // the deprecated properties are used in older files
            subtypeFact.PreferredIdentificationPath = preferredIdentificationPath;
            subtypeFact.IsPrimary = isPrimary;
#pragma warning restore CS0618

            Assert.That(CalculateText(subtype, factTypes.Append(subtypeFact)), Is.EqualTo(expected));
        }

        /// <summary>
        /// Verifies that the data type is found when an object type is identified by an object type that is itself identified by a value
        /// </summary>
        [Test]
        public void Verify_that_the_data_type_is_found_through_several_identifiers()
        {
            var first = new EntityType { Id = "_First" };
            var second = new EntityType { Id = "_Second" };
            var factTypes = CreateIdentifier(first, second, out var firstIdentifier).Concat(CreateIdentifier(second, CreateTextValueType("_Name"), out var secondIdentifier));
            first.PreferredIdentifier = firstIdentifier;
            second.PreferredIdentifier = secondIdentifier;

            Assert.That(CalculateText(first, factTypes), Is.EqualTo("{'a'}"));
        }

        /// <summary>
        /// Verifies that object types that identify each other, which is an error in a model, do not prevent the calculation
        /// </summary>
        [Test]
        public void Verify_that_a_cycle_of_identifiers_does_not_prevent_the_calculation()
        {
            var first = new EntityType { Id = "_First" };
            var second = new EntityType { Id = "_Second" };
            var factTypes = CreateIdentifier(first, second, out var firstIdentifier).Concat(CreateIdentifier(second, first, out var secondIdentifier));
            first.PreferredIdentifier = firstIdentifier;
            second.PreferredIdentifier = secondIdentifier;

            var calculation = Task.Run(() => CalculateText(first, factTypes));

            Assert.That(calculation.Wait(TimeSpan.FromSeconds(30)), Is.True);
            Assert.That(calculation.Result, Is.EqualTo("{a}"));
        }

        /// <summary>
        /// Verifies that an object type that is identified by a combination of values has no data type
        /// </summary>
        [Test]
        public void Verify_that_an_identifier_with_two_roles_does_not_provide_a_data_type()
        {
            var entityType = new EntityType { Id = "_Entity" };
            var factTypes = CreateIdentifier(entityType, CreateTextValueType("_Name"), out var identifier).Concat(CreateIdentifier(entityType, CreateTextValueType("_Code"), out var other));
            identifier.Roles.AddRange(other.Roles);
            entityType.PreferredIdentifier = identifier;

            Assert.That(CalculateText(entityType, factTypes), Is.EqualTo("{a}"));
        }

        /// <summary>
        /// Verifies that the data type is found through the identifier of an objectified fact type
        /// </summary>
        [Test]
        public void Verify_that_the_data_type_is_found_through_the_identifier_of_an_objectified_type()
        {
            var objectifiedType = new ObjectifiedType { Id = "_Objectified" };
            var factTypes = CreateIdentifier(objectifiedType, CreateTextValueType("_Name"), out var identifier);
            objectifiedType.PreferredIdentifier = identifier;

            Assert.That(CalculateText(objectifiedType, factTypes), Is.EqualTo("{'a'}"));
        }

        /// <summary>
        /// Verifies that a constraint without ranges has no text, and that a range without bounds has the text of NORMA for no restriction
        /// </summary>
        [Test]
        public void Verify_the_text_of_constraints_without_a_restriction()
        {
            var valueConstraint = new RoleValueConstraint { Id = "_Value" };
            var empty = new ObjectTypeCardinalityConstraint { Id = "_Empty" };
            var unbounded = new UnaryRoleCardinalityConstraint { Id = "_Unbounded", Ranges = { new CardinalityRange() } };

            new ConstraintCalculationModule().CalculateProperties(CreateCache(valueConstraint, empty, unbounded));

            Assert.That(valueConstraint.Text, Is.Empty);
            Assert.That(empty.Text, Is.Empty);
            Assert.That(unbounded.Text, Is.EqualTo("0.."));
        }

        /// <summary>
        /// Gets the classes that have a <see cref="Definition"/>
        /// </summary>
        /// <returns>
        /// The types that are not abstract
        /// </returns>
        private static IEnumerable<Type> GetTypesWithDefinition()
        {
            return typeof(ModelThing).Assembly.GetTypes()
                .Where(x => typeof(ModelThing).IsAssignableFrom(x) && !x.IsAbstract)
                .Where(x => x.GetProperties().Any(y => y.Name == nameof(ObjectType.Definition) && y.PropertyType == typeof(Definition)))
                .OrderBy(x => x.Name, StringComparer.Ordinal);
        }

        /// <summary>
        /// Queries the parent of an object that has a reference to it
        /// </summary>
        /// <param name="modelThing">
        /// The object
        /// </param>
        /// <param name="parent">
        /// The parent to which the object refers
        /// </param>
        /// <returns>
        /// true when the class of the object has a reference to the parent
        /// </returns>
        private static bool TryQueryParent(ModelThing modelThing, out ModelThing parent)
        {
            switch (modelThing)
            {
                case Definition definition:
                    parent = definition.Container;
                    return true;
                case Function function:
                    parent = function.Model;
                    return true;
                case FunctionParameter functionParameter:
                    parent = functionParameter.Function;
                    return true;
                case Reading reading:
                    parent = reading.ReadingOrder;
                    return true;
                case ValueRange valueRange:
                    parent = valueRange.ValueConstraint;
                    return true;
                default:
                    parent = null;
                    return false;
            }
        }

        /// <summary>
        /// Adds a range with one value to a <see cref="ValueConstraint"/>
        /// </summary>
        /// <typeparam name="T">
        /// The type of the constraint
        /// </typeparam>
        /// <param name="valueConstraint">
        /// The constraint
        /// </param>
        /// <returns>
        /// The constraint
        /// </returns>
        private static T CreateValueConstraint<T>(T valueConstraint) where T : ValueConstraint
        {
            valueConstraint.Id = Guid.NewGuid().ToString();
            valueConstraint.ValueRanges.Add(new ValueRange { MinValue = "a", MaxValue = "a" });

            return valueConstraint;
        }

        /// <summary>
        /// Creates a value type with a text data type
        /// </summary>
        /// <param name="identifier">
        /// The unique identifier
        /// </param>
        /// <returns>
        /// The value type, that has the data type that <see cref="CalculateText"/> adds to the cache
        /// </returns>
        private static Core.ValueType CreateTextValueType(string identifier)
        {
            return new Core.ValueType { Id = identifier, ConceptualDataType = new DataTypeUse { Reference = "_Text" } };
        }

        /// <summary>
        /// Creates a fact type between an object type and the object type that identifies it
        /// </summary>
        /// <param name="objectType">
        /// The object type
        /// </param>
        /// <param name="identifyingType">
        /// The object type that identifies it
        /// </param>
        /// <param name="identifier">
        /// The constraint on the role of the identifying type
        /// </param>
        /// <returns>
        /// The fact type
        /// </returns>
        private static IEnumerable<ModelThing> CreateIdentifier(ObjectType objectType, ObjectType identifyingType, out UniquenessConstraint identifier)
        {
            var identifyingRole = new Role { RolePlayer = identifyingType };
            identifier = new UniquenessConstraint { Roles = { identifyingRole } };

            return new ModelThing[] { new FactType { Roles = { new Role { RolePlayer = objectType }, identifyingRole } } };
        }

        /// <summary>
        /// Calculates the text of a value constraint on a role of another fact type that is played by an object type
        /// </summary>
        /// <param name="objectType">
        /// The object type
        /// </param>
        /// <param name="factTypes">
        /// The fact types that identify the object type
        /// </param>
        /// <returns>
        /// The text of the value constraint
        /// </returns>
        private static string CalculateText(ObjectType objectType, IEnumerable<ModelThing> factTypes)
        {
            var role = new Role { RolePlayer = objectType, ValueConstraint = CreateValueConstraint(new RoleValueConstraint()) };
            var modelThings = factTypes.Concat(new ModelThing[] { new VariableLengthTextDataType { Id = "_Text" }, new FactType { Roles = { role } }, role, role.ValueConstraint });

            new ConstraintCalculationModule().CalculateProperties(CreateCache(modelThings.ToArray()));

            return role.ValueConstraint.Text;
        }

        /// <summary>
        /// Creates a <see cref="SubtypeFact"/> of which the supertype provides the preferred identifier
        /// </summary>
        /// <param name="subtype">
        /// The subtype
        /// </param>
        /// <param name="supertype">
        /// The supertype
        /// </param>
        /// <returns>
        /// The <see cref="SubtypeFact"/>
        /// </returns>
        private static SubtypeFact CreateSubtypeFact(ObjectType subtype, ObjectType supertype)
        {
            var subtypeRole = new SubtypeMetaRole { RolePlayer = subtype };
            subtype.PlayedRoles.Add(subtypeRole);

            return new SubtypeFact { Id = $"{subtype.Id}{supertype.Id}", ProvidesPreferredIdentifier = true, Roles = { subtypeRole, new SupertypeMetaRole { RolePlayer = supertype } } };
        }

        /// <summary>
        /// Creates a cache that contains objects
        /// </summary>
        /// <param name="modelThings">
        /// The objects. An object without an identifier gets one
        /// </param>
        /// <returns>
        /// The cache
        /// </returns>
        private static ConcurrentDictionary<string, Lazy<ModelThing>> CreateCache(params ModelThing[] modelThings)
        {
            var cache = new ConcurrentDictionary<string, Lazy<ModelThing>>();

            foreach (var modelThing in modelThings)
            {
                modelThing.Id = modelThing.Id ?? Guid.NewGuid().ToString();
                cache[modelThing.Id] = new Lazy<ModelThing>(() => modelThing);
            }

            return cache;
        }

        /// <summary>
        /// Reads the sample models that have a supported format
        /// </summary>
        /// <returns>
        /// The path, the DTOs and the object graph of each model
        /// </returns>
        private static IEnumerable<(string Path, List<DTO.ModelThing> Dtos, ConcurrentDictionary<string, Lazy<ModelThing>> Cache)> ReadSampleModels()
        {
            var directory = Path.Combine(TestContext.CurrentContext.TestDirectory, "Data");

            foreach (var path in Directory.GetFiles(directory, "*.orm", SearchOption.AllDirectories))
            {
                List<DTO.ModelThing> dtos;

                try
                {
                    dtos = Read(path);
                }
                catch (UnsupportedOrmFormatException)
                {
                    continue;
                }

                var assembler = new Assembler();
                assembler.Synchronize(dtos);

                yield return (path, dtos, assembler.Cache);
            }
        }

        /// <summary>
        /// Reads an .orm file
        /// </summary>
        /// <param name="path">
        /// The path of the file in the Data directory
        /// </param>
        /// <returns>
        /// The DTOs
        /// </returns>
        private static List<DTO.ModelThing> Read(string path)
        {
            return new OrmXmlReader().Read(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", path)).ToList();
        }
    }
}
