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
    using System;
    using System.Collections.Generic;
    using System.IO;

    /// <summary>
    /// The purpose of the <see cref="EnumParserGenerator"/> is to generate a parser for each enumeration of the model, and the methods
    /// of the XML readers that use these parsers
    /// </summary>
    public class EnumParserGenerator : Generator
    {
        /// <summary>
        /// The name of the template of a parser
        /// </summary>
        private const string ParserTemplate = "enum-parser-template";

        /// <summary>
        /// The name of the template of the methods of the XML readers
        /// </summary>
        private const string ReaderTemplate = "enum-xmlreader-template";

        /// <summary>
        /// Loads the templates used by the generator
        /// </summary>
        public override void LoadTemplates()
        {
            this.LoadTemplate(ParserTemplate);
            this.LoadTemplate(ReaderTemplate);
        }

        /// <summary>
        /// Generates the parsers and the methods of the XML readers
        /// </summary>
        /// <param name="outputDirectory">
        /// The directory in which the files are created
        /// </param>
        public override void Generate(DirectoryInfo outputDirectory)
        {
            base.Generate(outputDirectory);

            var enumerations = DomainModel.QueryEnumerations();

            foreach (var enumeration in enumerations)
            {
                Write(outputDirectory, $"{enumeration.Name}Parser.cs", this.GenerateParser(enumeration));
            }

            Write(outputDirectory, "ModelThingXmlReader.cs", this.GenerateReader(enumerations));
        }

        /// <summary>
        /// Generates the parser of an enumeration
        /// </summary>
        /// <param name="enumeration">
        /// The enumeration
        /// </param>
        /// <returns>
        /// The generated code
        /// </returns>
        public string GenerateParser(Type enumeration)
        {
            return this.Render(ParserTemplate, enumeration);
        }

        /// <summary>
        /// Generates the part of the ModelThingXmlReader with a method for each enumeration
        /// </summary>
        /// <param name="enumerations">
        /// The enumerations
        /// </param>
        /// <returns>
        /// The generated code
        /// </returns>
        public string GenerateReader(IReadOnlyList<Type> enumerations)
        {
            return this.Render(ReaderTemplate, enumerations);
        }
    }
}
