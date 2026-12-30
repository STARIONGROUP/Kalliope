// -------------------------------------------------------------------------------------------------
// <copyright file="ModelPropertyTestFixture.cs" company="Starion Group S.A.">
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
    using System.Reflection;

    using Kalliope.Common;
    using Kalliope.Core;

    using NUnit.Framework;

    using IgnoreAttribute = Kalliope.Common.IgnoreAttribute;
    using PropertyAttribute = Kalliope.Common.PropertyAttribute;

    /// <summary>
    /// Suite of tests that verify that the model classes and their properties are included in the generated code
    /// </summary>
    [TestFixture]
    public class ModelPropertyTestFixture
    {
        /// <summary>
        /// Verifies that every class of the model has a <see cref="DomainAttribute"/>. The generator skips a class without this
        /// attribute. A class that is left out on purpose has an <see cref="IgnoreAttribute"/> with the reason
        /// </summary>
        [Test]
        public void Verify_that_every_class_is_generated_or_ignored_with_a_reason()
        {
            var types = typeof(ModelThing).Assembly.GetTypes().Where(x => typeof(ModelThing).IsAssignableFrom(x)).ToList();

            var skippedTypes = types.Where(x => IsSkippedWithoutReason<DomainAttribute>(x)).Select(x => x.Name);

            Assert.That(types, Is.Not.Empty);
            Assert.That(skippedTypes, Is.Empty);
        }

        /// <summary>
        /// Verifies that every public property of a model class that can be set has a <see cref="PropertyAttribute"/>. The generator skips a
        /// property without this attribute, and the property is then never set when a file is read. A property that is left out
        /// on purpose has an <see cref="IgnoreAttribute"/> with the reason
        /// </summary>
        [Test]
        public void Verify_that_every_property_is_generated_or_ignored_with_a_reason()
        {
            var properties = typeof(ModelThing).Assembly.GetTypes()
                .Where(x => x.GetCustomAttribute<DomainAttribute>() != null)
                .SelectMany(x => x.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                .Where(x => x.CanWrite)
                .ToList();

            var skippedProperties = properties
                .Where(x => IsSkippedWithoutReason<PropertyAttribute>(x))
                .Select(x => $"{x.DeclaringType.Name}.{x.Name}");

            Assert.That(properties, Is.Not.Empty);
            Assert.That(skippedProperties, Is.Empty);
        }

        /// <summary>
        /// Asserts whether the generator skips a class or property for which no reason is given. The <see cref="IgnoreAttribute"/>
        /// takes precedence over the attribute that includes the class or property in the generated code
        /// </summary>
        /// <typeparam name="T">
        /// The attribute that includes the class or property in the generated code
        /// </typeparam>
        /// <param name="member">
        /// The class or property
        /// </param>
        /// <returns>
        /// True when the class or property is skipped and has no reason
        /// </returns>
        private static bool IsSkippedWithoutReason<T>(MemberInfo member) where T : Attribute
        {
            var ignoreAttribute = member.GetCustomAttribute<IgnoreAttribute>(false);

            return ignoreAttribute == null ? member.GetCustomAttribute<T>(false) == null : string.IsNullOrWhiteSpace(ignoreAttribute.Description);
        }
    }
}
