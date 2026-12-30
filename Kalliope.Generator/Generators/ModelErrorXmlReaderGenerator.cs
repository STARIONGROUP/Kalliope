// -------------------------------------------------------------------------------------------------
// <copyright file="ModelErrorXmlReaderGenerator.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ModelErrorXmlReaderGenerator"/> is to generate the XML readers of the model errors, and the factory
    /// that creates the reader for an XML element
    /// </summary>
    public class ModelErrorXmlReaderGenerator : Generator
    {
        /// <summary>
        /// The name of the template of a reader
        /// </summary>
        private const string ReaderTemplate = "modelerror-xmlreader-template";

        /// <summary>
        /// The name of the template of the factory
        /// </summary>
        private const string FactoryTemplate = "modelerror-xmlreaderfactory-template";

        /// <summary>
        /// Loads the templates used by the generator
        /// </summary>
        public override void LoadTemplates()
        {
            this.LoadTemplate(ReaderTemplate);
            this.LoadTemplate(FactoryTemplate);
        }

        /// <summary>
        /// Generates the readers and the factory
        /// </summary>
        /// <param name="outputDirectory">
        /// The directory in which the files are created
        /// </param>
        public override void Generate(DirectoryInfo outputDirectory)
        {
            base.Generate(outputDirectory);

            var modelErrors = DomainModel.QueryModelErrors();

            foreach (var modelError in modelErrors)
            {
                Write(outputDirectory, $"{modelError.Name}XmlReader.cs", this.GenerateReader(modelError));
            }

            Write(outputDirectory, "ModelErrorXmlReaderFactory.cs", this.GenerateFactory(modelErrors));
        }

        /// <summary>
        /// Generates the reader of a model error
        /// </summary>
        /// <param name="modelError">
        /// The class of the model error
        /// </param>
        /// <returns>
        /// The generated code
        /// </returns>
        /// <exception cref="NotSupportedException">
        /// Thrown when the model error has a property that cannot be read
        /// </exception>
        public string GenerateReader(Type modelError)
        {
            modelError.VerifyThatPropertiesCanBeRead();

            return this.Render(ReaderTemplate, modelError);
        }

        /// <summary>
        /// Generates the factory that creates the reader for an XML element
        /// </summary>
        /// <param name="modelErrors">
        /// The classes of the model errors that can be read
        /// </param>
        /// <returns>
        /// The generated code
        /// </returns>
        public string GenerateFactory(IReadOnlyList<Type> modelErrors)
        {
            return this.Render(FactoryTemplate, modelErrors);
        }
    }
}
