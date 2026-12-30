// -------------------------------------------------------------------------------------------------
// <copyright file="EnumParserGenerator.cs" company="Starion Group S.A.">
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

namespace Kalliope.Generator.Generators
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;

    using DotLiquid;

    using Kalliope.Common;

    /// <summary>
    /// The purpose of the <see cref="EnumParserGenerator"/> is to generate a parser for each enumeration of the model, and the methods
    /// of the XML readers that use these parsers
    /// </summary>
    public class EnumParserGenerator : Generator
    {
        /// <summary>
        /// name of the template of a parser
        /// </summary>
        private const string ParserTemplate = "enum-parser-template";

        /// <summary>
        /// name of the template of the methods of the XML readers
        /// </summary>
        private const string ReaderTemplate = "enum-xmlreader-template";

        /// <summary>
        /// Loads the liquid templates used for the generator
        /// </summary>
        public override void LoadTemplates()
        {
            this.LiquidTemplates.Add(ParserTemplate, this.LoadTemplate(ParserTemplate));
            this.LiquidTemplates.Add(ReaderTemplate, this.LoadTemplate(ReaderTemplate));
        }

        /// <summary>
        /// Creates the <see cref="EnumDrop"/>s of the enumerations in Kalliope.Common
        /// </summary>
        /// <returns>
        /// The <see cref="EnumDrop"/>s, ordered by name
        /// </returns>
        public List<EnumDrop> CreateEnumDrops()
        {
            return typeof(ConstraintModality).Assembly.GetTypes()
                .Where(x => x.IsEnum && x.IsPublic)
                .Where(x => x != typeof(AggregationKind) && x != typeof(TypeKind))
                .OrderBy(x => x.Name, System.StringComparer.Ordinal)
                .Select(x => new EnumDrop(x))
                .ToList();
        }

        /// <summary>
        /// Generate the class files
        /// </summary>
        /// <param name="outputDirectory">
        /// The output Directory where the classes will be generated.
        /// </param>
        public override void Generate(DirectoryInfo outputDirectory)
        {
            base.Generate(outputDirectory);

            var drops = this.CreateEnumDrops();

            foreach (var drop in drops)
            {
                File.WriteAllText(Path.Combine(outputDirectory.FullName, $"{drop.Name}Parser.cs"), this.GenerateParser(drop), Encoding.UTF8);
            }

            File.WriteAllText(Path.Combine(outputDirectory.FullName, "ModelThingXmlReader.cs"), this.GenerateReader(drops), Encoding.UTF8);
        }

        /// <summary>
        /// Generates the parser of an enumeration
        /// </summary>
        /// <param name="drop">
        /// The subject <see cref="EnumDrop"/>
        /// </param>
        /// <returns>
        /// returns the generated code
        /// </returns>
        public string GenerateParser(EnumDrop drop)
        {
            return this.Render(ParserTemplate, Hash.FromAnonymousObject(new { Enum = drop }));
        }

        /// <summary>
        /// Generates the part of the ModelThingXmlReader with a method for each enumeration
        /// </summary>
        /// <param name="drops">
        /// The <see cref="EnumDrop"/>s of all enumerations
        /// </param>
        /// <returns>
        /// returns the generated code
        /// </returns>
        public string GenerateReader(List<EnumDrop> drops)
        {
            return this.Render(ReaderTemplate, Hash.FromAnonymousObject(new { Enums = drops }));
        }
    }
}
