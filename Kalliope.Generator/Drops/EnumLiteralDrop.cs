// -------------------------------------------------------------------------------------------------
// <copyright file="EnumLiteralDrop.cs" company="Starion Group S.A.">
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
    using DotLiquid;

    using Microsoft.CodeAnalysis.CSharp;

    /// <summary>
    /// The purpose of the <see cref="EnumLiteralDrop"/> is to provide the name of an enumeration literal
    /// </summary>
    public class EnumLiteralDrop : Drop
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EnumLiteralDrop"/> class
        /// </summary>
        /// <param name="name">
        /// The name of the literal
        /// </param>
        public EnumLiteralDrop(string name)
        {
            this.Name = name;
            this.Identifier = SyntaxFacts.GetKeywordKind(name) == SyntaxKind.None ? name : $"@{name}";
        }

        /// <summary>
        /// Gets the name of the literal, which is the text in the .orm file
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the C# identifier of the literal, which starts with an @ when the name is a keyword, such as true
        /// </summary>
        public string Identifier { get; }
    }
}
