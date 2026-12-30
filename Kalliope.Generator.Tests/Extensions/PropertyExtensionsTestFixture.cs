// -------------------------------------------------------------------------------------------------
// <copyright file="PropertyExtensionsTestFixture.cs" company="Starion Group S.A.">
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
    using System.Collections.Generic;
    using System.Reflection;

    using Kalliope.Common;
    using Kalliope.Core;

    using Moq;

    using NUnit.Framework;

    using DescriptionAttribute = Kalliope.Common.DescriptionAttribute;
    using PropertyAttribute = Kalliope.Common.PropertyAttribute;

    /// <summary>
    /// Suite of tests for the <see cref="PropertyExtensions"/>
    /// </summary>
    [TestFixture]
    public class PropertyExtensionsTestFixture
    {
        /// <summary>
        /// Verifies that the name is the one of the attribute and not the one of the C# property
        /// </summary>
        [Test]
        public void Verify_that_the_name_of_the_attribute_is_used()
        {
            Assert.That(Query(nameof(TestClass.Renamed)).QueryName(), Is.EqualTo("NameInModel"));
        }

        /// <summary>
        /// Verifies the name of the type of the property, and the one of the property of the DTO, which refers to an object by its identifier
        /// </summary>
        /// <param name="name">
        /// The name of the property
        /// </param>
        /// <param name="expected">
        /// The expected name of the type
        /// </param>
        /// <param name="expectedOfDto">
        /// The expected name of the type of the property of the DTO
        /// </param>
        [TestCase(nameof(TestClass.Text), "string", "string")]
        [TestCase(nameof(TestClass.Flag), "bool", "bool")]
        [TestCase(nameof(TestClass.Number), "int", "int")]
        [TestCase(nameof(TestClass.Kind), "RingConstraintType", "RingConstraintType")]
        [TestCase(nameof(TestClass.Errors), "ModelError", "string")]
        public void Verify_that_the_name_of_the_type_is_queried(string name, string expected, string expectedOfDto)
        {
            Assert.That(Query(name).QueryTypeName(), Is.EqualTo(expected));
            Assert.That(Query(name).QueryDtoTypeName(), Is.EqualTo(expectedOfDto));
        }

        /// <summary>
        /// Verifies that every kind of value has a C# type
        /// </summary>
        /// <param name="typeKind">
        /// The <see cref="TypeKind"/>
        /// </param>
        /// <param name="expected">
        /// The expected name of the type
        /// </param>
        [TestCase(TypeKind.Boolean, "bool")]
        [TestCase(TypeKind.String, "string")]
        [TestCase(TypeKind.Byte, "byte")]
        [TestCase(TypeKind.Char, "char")]
        [TestCase(TypeKind.Int16, "short")]
        [TestCase(TypeKind.Int32, "int")]
        [TestCase(TypeKind.Int64, "long")]
        [TestCase(TypeKind.SByte, "sbyte")]
        [TestCase(TypeKind.UInt16, "ushort")]
        [TestCase(TypeKind.UInt32, "uint")]
        [TestCase(TypeKind.UInt64, "ulong")]
        [TestCase(TypeKind.Single, "float")]
        [TestCase(TypeKind.Double, "double")]
        [TestCase(TypeKind.Obj, "object")]
        public void Verify_that_each_kind_of_value_has_a_type(TypeKind typeKind, string expected)
        {
            Assert.That(CreateProperty(typeKind).QueryTypeName(), Is.EqualTo(expected));
        }

        /// <summary>
        /// Verifies that a kind of value that is not known is reported
        /// </summary>
        [Test]
        public void Verify_that_an_unknown_kind_of_value_is_reported()
        {
            var property = CreateProperty((TypeKind)99);

            Assert.That(() => property.QueryTypeName(), Throws.TypeOf<NotSupportedException>());
        }

        /// <summary>
        /// Verifies that the C# code of the attribute has all its values, with the booleans as C# literals
        /// </summary>
        [Test]
        public void Verify_that_the_code_of_the_attribute_is_queried()
        {
            Assert.That(Query(nameof(TestClass.Errors)).QueryAttributeCode(), Is.EqualTo(
                "Property(name: \"Errors\", aggregation: AggregationKind.Composite, multiplicity: \"0..*\", typeKind: TypeKind.Object, defaultValue: \"\", "
                + "typeName: \"ModelError\", allowOverride: true, isOverride: false, isDerived: false)"));
        }

        /// <summary>
        /// Verifies the characteristics of properties that refer to objects
        /// </summary>
        [Test]
        public void Verify_that_a_reference_is_recognized()
        {
            var errors = Query(nameof(TestClass.Errors));

            Assert.That(errors.QueryIsReference(), Is.True);
            Assert.That(errors.QueryIsEnumerable(), Is.True);
            Assert.That(errors.QueryIsComposite(), Is.True);
            Assert.That(errors.QueryIsModelError(), Is.True);

            var role = Query(nameof(TestClass.Role));

            Assert.That(role.QueryIsReference(), Is.True);
            Assert.That(role.QueryIsEnumerable(), Is.False);
            Assert.That(role.QueryIsComposite(), Is.False);
            Assert.That(role.QueryIsModelError(), Is.False);
            Assert.That(Query(nameof(TestClass.Text)).QueryIsReference(), Is.False);
        }

        /// <summary>
        /// Verifies that the identifier is recognized
        /// </summary>
        [Test]
        public void Verify_that_the_identifier_is_recognized()
        {
            Assert.That(typeof(ModelThing).GetProperty("Id").QueryIsIdentifier(), Is.True);
            Assert.That(Query(nameof(TestClass.Text)).QueryIsIdentifier(), Is.False);
        }

        /// <summary>
        /// Verifies the modifiers of the property of the DTO
        /// </summary>
        [Test]
        public void Verify_that_the_modifiers_are_queried()
        {
            Assert.That(Query(nameof(TestClass.Text)).QueryModifiers(), Is.EqualTo("public"));
            Assert.That(Query(nameof(TestClass.Errors)).QueryModifiers(), Is.EqualTo("public virtual"));
            Assert.That(Query(nameof(TestClass.Number)).QueryModifiers(), Is.EqualTo("public override"));
        }

        /// <summary>
        /// Verifies that the description, and the one of the calculation, are empty when the property does not have them
        /// </summary>
        [Test]
        public void Verify_that_the_descriptions_are_queried()
        {
            var flag = Query(nameof(TestClass.Flag));

            Assert.That(flag.QueryDescription(), Is.EqualTo("A flag"));
            Assert.That(flag.QueryIsCalculated(), Is.True);
            Assert.That(flag.QueryCalculatedDescription(), Is.EqualTo("The calculation"));
            Assert.That(flag.QueryIsDerived(), Is.False);

            var text = Query(nameof(TestClass.Text));

            Assert.That(text.QueryDescription(), Is.Empty);
            Assert.That(text.QueryIsCalculated(), Is.False);
            Assert.That(text.QueryCalculatedDescription(), Is.Empty);
            Assert.That(text.QueryIsDerived(), Is.True);
        }

        /// <summary>
        /// Verifies which properties need a default value in the constructor: those with a value that differs from the default value of C#
        /// </summary>
        /// <param name="name">
        /// The name of the property
        /// </param>
        /// <param name="isEnumeration">
        /// true when it is an enumeration with a default value
        /// </param>
        /// <param name="isPrimitive">
        /// true when it is a boolean or an integer with a default value
        /// </param>
        [TestCase(nameof(TestClass.Kind), true, false)]
        [TestCase(nameof(TestClass.KindWithoutDefault), false, false)]
        [TestCase(nameof(TestClass.Number), false, true)]
        [TestCase(nameof(TestClass.Zero), false, false)]
        [TestCase(nameof(TestClass.Flag), false, true)]
        [TestCase(nameof(TestClass.FalseFlag), false, false)]
        [TestCase(nameof(TestClass.Text), false, false)]
        public void Verify_that_the_default_value_is_recognized(string name, bool isEnumeration, bool isPrimitive)
        {
            Assert.That(Query(name).QueryIsEnumerationWithDefaultValue(), Is.EqualTo(isEnumeration));
            Assert.That(Query(name).QueryIsPrimitiveWithDefaultValue(), Is.EqualTo(isPrimitive));
        }

        /// <summary>
        /// Queries a property of the <see cref="TestClass"/>
        /// </summary>
        /// <param name="name">
        /// The name of the C# property
        /// </param>
        /// <returns>
        /// The <see cref="PropertyInfo"/>
        /// </returns>
        private static PropertyInfo Query(string name)
        {
            return typeof(TestClass).GetProperty(name);
        }

        /// <summary>
        /// Creates a property that contains a value of the provided kind
        /// </summary>
        /// <param name="typeKind">
        /// The <see cref="TypeKind"/>
        /// </param>
        /// <returns>
        /// The <see cref="PropertyInfo"/>
        /// </returns>
        private static PropertyInfo CreateProperty(TypeKind typeKind)
        {
            var property = new Mock<PropertyInfo>();
            property.Setup(x => x.MemberType).Returns(MemberTypes.Property);
            property.Setup(x => x.GetIndexParameters()).Returns(Array.Empty<ParameterInfo>());
            property.Setup(x => x.GetCustomAttributes(typeof(PropertyAttribute), It.IsAny<bool>())).Returns(new[] { new PropertyAttribute("Value", typeKind: typeKind) });

            return property.Object;
        }

        /// <summary>
        /// A class with the kinds of property that are not all present in one class of the model
        /// </summary>
        private class TestClass
        {
            /// <summary>
            /// Gets or sets a property with another name in the model
            /// </summary>
            [Property(name: "NameInModel", typeKind: TypeKind.String)]
            public string Renamed { get; set; }

            /// <summary>
            /// Gets or sets a text
            /// </summary>
            [Property(name: "Text", typeKind: TypeKind.String, defaultValue: "text", isDerived: true)]
            public string Text { get; set; }

            /// <summary>
            /// Gets or sets a boolean that is true by default
            /// </summary>
            [Description("A flag")]
            [Property(name: "Flag", typeKind: TypeKind.Boolean, defaultValue: "true")]
            [Calculated("The calculation")]
            public bool Flag { get; set; }

            /// <summary>
            /// Gets or sets a boolean that is false by default
            /// </summary>
            [Property(name: "FalseFlag", typeKind: TypeKind.Boolean, defaultValue: "false")]
            public bool FalseFlag { get; set; }

            /// <summary>
            /// Gets or sets an integer that is 7 by default
            /// </summary>
            [Property(name: "Number", typeKind: TypeKind.Int32, defaultValue: "7", isOverride: true)]
            public int Number { get; set; }

            /// <summary>
            /// Gets or sets an integer that is 0 by default
            /// </summary>
            [Property(name: "Zero", typeKind: TypeKind.Int32, defaultValue: "0")]
            public int Zero { get; set; }

            /// <summary>
            /// Gets or sets an enumeration literal
            /// </summary>
            [Property(name: "Kind", typeKind: TypeKind.Enumeration, defaultValue: "Acyclic", typeName: "RingConstraintType")]
            public RingConstraintType Kind { get; set; }

            /// <summary>
            /// Gets or sets an enumeration literal without a default value
            /// </summary>
            [Property(name: "KindWithoutDefault", typeKind: TypeKind.Enumeration, defaultValue: "", typeName: "RingConstraintType")]
            public RingConstraintType KindWithoutDefault { get; set; }

            /// <summary>
            /// Gets or sets the errors, which are contained
            /// </summary>
            [Property(name: "Errors", aggregation: AggregationKind.Composite, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "ModelError", allowOverride: true)]
            public List<ModelError> Errors { get; set; }

            /// <summary>
            /// Gets or sets the role, which is referred to
            /// </summary>
            [Property(name: "Role", multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "Role")]
            public Role Role { get; set; }
        }
    }
}
