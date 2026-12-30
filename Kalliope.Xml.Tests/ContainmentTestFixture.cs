// -------------------------------------------------------------------------------------------------
// <copyright file="ContainmentTestFixture.cs" company="Starion Group S.A.">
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
    using System.Linq;
    using System.Reflection;

    using Kalliope.Common;
    using Kalliope.Core;
    using Kalliope.Dal;
    using Kalliope.Dal.CalculatedProperties;

    using NUnit.Framework;

    using PropertyAttribute = Kalliope.Common.PropertyAttribute;

    /// <summary>
    /// Suite of tests for the generated methods that query and remove the objects that are contained by an object, and for the list of
    /// calculation modules. The tests use reflection to verify every class, so that none is forgotten
    /// </summary>
    [TestFixture]
    public class ContainmentTestFixture
    {
        /// <summary>
        /// Gets the concrete classes of the model
        /// </summary>
        private static IEnumerable<Type> ModelClasses => typeof(ModelThing).Assembly.GetTypes()
            .Where(x => typeof(ModelThing).IsAssignableFrom(x) && !x.IsAbstract
                && x.GetCustomAttribute<DomainAttribute>(false)?.IsAbstract == false && x.GetCustomAttribute<Common.IgnoreAttribute>() == null);

        /// <summary>
        /// Verifies for every class that the objects in all composite properties are queried, and that they are all removed except the
        /// model errors
        /// </summary>
        [Test]
        public void Verify_that_the_objects_in_all_composite_properties_are_queried_and_removed()
        {
            var numberOfProperties = 0;

            foreach (var modelClass in ModelClasses)
            {
                var container = (ModelThing)Activator.CreateInstance(modelClass);
                var expected = new List<ModelThing>();

                foreach (var property in modelClass.GetProperties().Where(IsComposite))
                {
                    var type = property.PropertyType.IsGenericType ? property.PropertyType.GetGenericArguments()[0] : property.PropertyType;
                    var concreteClass = ModelClasses.FirstOrDefault(type.IsAssignableFrom);

                    if (concreteClass == null)
                    {
                        continue;
                    }

                    var contained = (ModelThing)Activator.CreateInstance(concreteClass);
                    contained.Id = $"{property.Name}.Id";
                    expected.Add(contained);

                    if (property.GetValue(container) is IList list)
                    {
                        list.Add(contained);
                    }
                    else
                    {
                        property.SetValue(container, contained);
                    }
                }

                numberOfProperties += expected.Count;
                Assert.That(container.QueryContainedModelThings(), Is.EquivalentTo(expected), modelClass.Name);

                container.RemoveContainedModelThings(new HashSet<string> { "other" });
                Assert.That(container.QueryContainedModelThings(), Is.EquivalentTo(expected), modelClass.Name);

                container.RemoveContainedModelThings(new HashSet<string>(expected.Select(x => x.Id)));
                Assert.That(container.QueryContainedModelThings(), Is.EquivalentTo(expected.OfType<ModelError>()), modelClass.Name);
            }

            Assert.That(numberOfProperties, Is.GreaterThan(500));
        }

        /// <summary>
        /// Verifies for every class that the generated methods check their arguments
        /// </summary>
        [Test]
        public void Verify_that_the_arguments_of_the_generated_methods_are_checked()
        {
            var identifiers = new HashSet<string>();

            foreach (var modelClass in ModelClasses.Append(typeof(ModelThing)))
            {
                var extensions = typeof(Assembler).Assembly.GetTypes()
                    .Single(x => x.GetMethod("QueryContainedModelThings", new[] { modelClass })?.GetParameters()[0].ParameterType == modelClass);
                var query = extensions.GetMethod("QueryContainedModelThings", new[] { modelClass });
                var remove = extensions.GetMethod("RemoveContainedModelThings", new[] { modelClass, typeof(HashSet<string>) });
                var container = Activator.CreateInstance(modelClass.IsAbstract ? typeof(EntityType) : modelClass);

                Assert.That(() => query.Invoke(null, new object[] { null }), Throws.InnerException.TypeOf<ArgumentNullException>(), modelClass.Name);
                Assert.That(() => remove.Invoke(null, new object[] { null, identifiers }), Throws.InnerException.TypeOf<ArgumentNullException>(), modelClass.Name);
                Assert.That(() => remove.Invoke(null, new[] { container, null }), Throws.InnerException.TypeOf<ArgumentNullException>(), modelClass.Name);
            }
        }

        /// <summary>
        /// Verifies that every calculation module is in the list of modules that are executed
        /// </summary>
        [Test]
        public void Verify_that_all_calculation_modules_are_executed()
        {
            var expected = typeof(ICalculationModule).Assembly.GetTypes().Where(x => typeof(ICalculationModule).IsAssignableFrom(x) && x.IsClass);

            Assert.That(new CalculatedPocoPropertyHandler(new Assembler().Cache).CalculationModules.Select(x => x.GetType()), Is.EquivalentTo(expected));
        }

        /// <summary>
        /// Verifies that a hierarchy is not deleted when it is removed from a color scheme, as the color scheme only refers to it
        /// </summary>
        [Test]
        public void Verify_that_a_hierarchy_that_is_removed_from_a_color_scheme_is_not_deleted()
        {
            var hierarchy = new DTO.Hierarchy { Id = "hierarchy" };
            var colorScheme = new DTO.HierarchyColorScheme { Id = "colorScheme" };
            colorScheme.DisplayedHierarchies.Add(hierarchy.Id);
            var organizations = new DTO.ElementOrganizations { Id = "organizations" };
            organizations.Hierarchies.Add(hierarchy.Id);
            organizations.HierarchyColorSchemes.Add(colorScheme.Id);

            var assembler = new Assembler();
            assembler.Synchronize(new DTO.ModelThing[] { organizations, colorScheme, hierarchy });

            colorScheme.DisplayedHierarchies.Clear();
            assembler.Synchronize(new DTO.ModelThing[] { colorScheme });

            var poco = (Absorption.ElementOrganizations)assembler.Cache[organizations.Id].Value;

            Assert.That(assembler.Cache.ContainsKey(hierarchy.Id), Is.True);
            Assert.That(poco.Hierarchies.Select(x => x.Id), Is.EqualTo(new[] { hierarchy.Id }));
            Assert.That(poco.HierarchyColorSchemes.Single().DisplayedHierarchies, Is.Empty);
        }

        /// <summary>
        /// Queries whether the generator creates code for a property that contains objects
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        /// <returns>
        /// true when the property contains objects
        /// </returns>
        private static bool IsComposite(PropertyInfo property)
        {
            var attribute = property.GetCustomAttribute<PropertyAttribute>();

            return attribute != null && attribute.Aggregation == AggregationKind.Composite && attribute.TypeKind == TypeKind.Object
                && property.GetCustomAttribute<Common.IgnoreAttribute>() == null;
        }
    }
}
