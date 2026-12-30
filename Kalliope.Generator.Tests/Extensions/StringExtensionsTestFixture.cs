// -------------------------------------------------------------------------------------------------
// <copyright file="StringExtensionsTestFixture.cs" company="Starion Group S.A.">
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

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests for the <see cref="StringExtensions"/>
    /// </summary>
    [TestFixture]
    public class StringExtensionsTestFixture
    {
        /// <summary>
        /// Verifies that only the first letter is converted
        /// </summary>
        [Test]
        public void Verify_that_the_first_letter_is_converted_to_lower_case()
        {
            Assert.That("ObjectType".LowerCaseFirstLetter(), Is.EqualTo("objectType"));
            Assert.That("X".LowerCaseFirstLetter(), Is.EqualTo("x"));
        }

        /// <summary>
        /// Verifies that an empty name is reported
        /// </summary>
        [Test]
        public void Verify_that_an_empty_name_is_reported()
        {
            Assert.That(() => string.Empty.LowerCaseFirstLetter(), Throws.ArgumentException);
            Assert.That(() => ((string)null).LowerCaseFirstLetter(), Throws.ArgumentException);
        }

        /// <summary>
        /// Verifies that only a keyword of C# is escaped
        /// </summary>
        [Test]
        public void Verify_that_a_keyword_is_escaped()
        {
            Assert.That("true".EscapeCSharpKeyword(), Is.EqualTo("@true"));
            Assert.That("True".EscapeCSharpKeyword(), Is.EqualTo("True"));
        }
    }
}
