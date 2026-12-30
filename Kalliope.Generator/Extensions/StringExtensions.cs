// -------------------------------------------------------------------------------------------------
// <copyright file="StringExtensions.cs" company="Starion Group S.A.">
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

namespace Kalliope.Generator
{
    using System;

    using Microsoft.CodeAnalysis.CSharp;

    /// <summary>
    /// Extension methods for a <see cref="string"/> that is used as a name in the generated code
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        /// Converts the first letter to lower case
        /// </summary>
        /// <param name="value">
        /// The text
        /// </param>
        /// <returns>
        /// The text with a first letter in lower case
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Thrown when the text is null or empty
        /// </exception>
        public static string LowerCaseFirstLetter(this string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("The text may not be empty", nameof(value));
            }

            return char.ToLowerInvariant(value[0]) + value.Substring(1);
        }

        /// <summary>
        /// Adds an @ to a name that is a keyword of C#
        /// </summary>
        /// <param name="value">
        /// The text
        /// </param>
        /// <returns>
        /// The name as it can be used in C#
        /// </returns>
        public static string EscapeCSharpKeyword(this string value)
        {
            return SyntaxFacts.GetKeywordKind(value) == SyntaxKind.None ? value : $"@{value}";
        }
    }
}
