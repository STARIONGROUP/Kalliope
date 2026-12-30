// -------------------------------------------------------------------------------------------------
// <copyright file="EnumParserTestFixture.cs" company="Starion Group S.A.">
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
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Xml;

    using Kalliope.Common;
    using Kalliope.Xml.Readers;

    using Microsoft.Extensions.Logging.Abstractions;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests for the generated parsers of the enumerations, and the methods of the <see cref="ModelThingXmlReader"/> that use
    /// them. The tests use reflection to verify every enumeration, so that none is forgotten
    /// </summary>
    [TestFixture]
    public class EnumParserTestFixture
    {
        /// <summary>
        /// Gets the enumerations of the model
        /// </summary>
        private static IEnumerable<Type> Enumerations => typeof(ConstraintModality).Assembly.GetTypes()
            .Where(x => x.IsEnum && x != typeof(AggregationKind) && x != typeof(TypeKind));

        /// <summary>
        /// Verifies that each name of a literal is converted to that literal, and that other text is not converted
        /// </summary>
        /// <param name="type">
        /// The type of the enumeration
        /// </param>
        [TestCaseSource(nameof(Enumerations))]
        public void Verify_that_only_the_names_of_the_literals_are_converted(Type type)
        {
            var names = Enum.GetNames(type);

            foreach (var name in names)
            {
                Assert.That(TryParse(type, new string(name.ToCharArray()), out var literal), Is.True, name);
                Assert.That(literal, Is.EqualTo(Enum.Parse(type, name)), name);

                // each text of the same length that differs in one character, and text that is shorter or longer
                var others = Enumerable.Range(0, name.Length).Select(x => name.Remove(x, 1).Insert(x, "#"))
                    .Append(name.Remove(name.Length - 1))
                    .Append($"{name} ")
                    .Append(name.ToUpperInvariant())
                    .Append(Convert.ToInt32(literal).ToString())
                    .Except(names);

                foreach (var other in others)
                {
                    Assert.That(TryParse(type, other, out var defaultLiteral), Is.False, other);
                    Assert.That(defaultLiteral, Is.EqualTo(Activator.CreateInstance(type)), other);
                }
            }

            Assert.That(TryParse(type, null, out _), Is.False);
            Assert.That(TryParse(type, string.Empty, out _), Is.False);
        }

        /// <summary>
        /// Verifies that an XML attribute with a literal is read, that the default value is used when there is no attribute or when it
        /// has another value, and that another value is reported by a strict reader
        /// </summary>
        /// <param name="type">
        /// The type of the enumeration
        /// </param>
        [TestCaseSource(nameof(Enumerations))]
        public void Verify_that_an_attribute_is_read(Type type)
        {
            var values = Enum.GetValues(type);
            var literal = values.GetValue(values.Length - 1);
            var defaultValue = values.GetValue(0);

            Assert.That(ReadAttribute(false, $"<Element Value='{literal}'/>", defaultValue), Is.EqualTo(literal));
            Assert.That(ReadAttribute(false, "<Element/>", literal), Is.EqualTo(literal));
            Assert.That(ReadAttribute(false, "<Element Value='Unknown value'/>", literal), Is.EqualTo(literal));

            Assert.That(() => ReadAttribute(true, "<Element Value='Unknown value'/>", literal),
                Throws.TypeOf<TargetInvocationException>().With.InnerException.TypeOf<NotSupportedException>());
        }

        /// <summary>
        /// Invokes the parser of an enumeration
        /// </summary>
        /// <param name="type">
        /// The type of the enumeration
        /// </param>
        /// <param name="value">
        /// The text to convert
        /// </param>
        /// <param name="literal">
        /// The literal
        /// </param>
        /// <returns>
        /// true when the text is converted
        /// </returns>
        private static bool TryParse(Type type, string value, out object literal)
        {
            var parser = typeof(ModelThingXmlReader).Assembly.GetType($"Kalliope.Xml.Readers.{type.Name}Parser", true);
            var arguments = new object[] { value, null };

            var result = (bool)parser.GetMethod("TryParse").Invoke(null, arguments);
            literal = arguments[1];

            return result;
        }

        /// <summary>
        /// Invokes the method of the <see cref="ModelThingXmlReader"/> that reads an attribute with an enumeration literal
        /// </summary>
        /// <param name="strict">
        /// A value indicating whether the reader is strict
        /// </param>
        /// <param name="xml">
        /// The XML element
        /// </param>
        /// <param name="defaultValue">
        /// The default value, which has the type of the enumeration
        /// </param>
        /// <returns>
        /// The value that is read
        /// </returns>
        private static object ReadAttribute(bool strict, string xml, object defaultValue)
        {
            using (var reader = XmlReader.Create(new StringReader(xml)))
            {
                reader.MoveToContent();

                var method = typeof(ModelThingXmlReader).GetMethod("ReadEnumAttribute", BindingFlags.Instance | BindingFlags.NonPublic, null,
                    new[] { typeof(XmlReader), typeof(string), defaultValue.GetType() }, null);

                return method.Invoke(new TestReader(new UnknownContentHandler(NullLogger.Instance, strict)), new[] { reader, "Value", defaultValue });
            }
        }

        /// <summary>
        /// A <see cref="ModelThingXmlReader"/> that is not abstract
        /// </summary>
        private class TestReader : ModelThingXmlReader
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="TestReader"/> class
            /// </summary>
            /// <param name="unknownContentHandler">
            /// The <see cref="UnknownContentHandler"/>
            /// </param>
            public TestReader(UnknownContentHandler unknownContentHandler)
                : base(unknownContentHandler)
            {
            }
        }
    }
}
