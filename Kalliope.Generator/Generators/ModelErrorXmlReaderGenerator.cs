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
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Text;

    using DotLiquid;

    using Kalliope.Common;

    /// <summary>
    /// The purpose of the <see cref="ModelErrorXmlReaderGenerator"/> is to generate the XML readers of the model errors, and the factory
    /// that creates the reader for an XML element
    /// </summary>
    public class ModelErrorXmlReaderGenerator : Generator
    {
        /// <summary>
        /// name of the template of a reader
        /// </summary>
        private const string ReaderTemplate = "modelerror-xmlreader-template";

        /// <summary>
        /// name of the template of the factory
        /// </summary>
        private const string FactoryTemplate = "modelerror-xmlreaderfactory-template";

        /// <summary>
        /// Loads the liquid templates used for the generator
        /// </summary>
        public override void LoadTemplates()
        {
            this.LiquidTemplates.Add(ReaderTemplate, this.LoadTemplate(ReaderTemplate));
            this.LiquidTemplates.Add(FactoryTemplate, this.LoadTemplate(FactoryTemplate));
        }

        /// <summary>
        /// Creates the <see cref="ModelErrorDrop"/>s of the model errors that can be read, which are the concrete classes with a
        /// <see cref="ModelErrorReferenceAttribute"/>
        /// </summary>
        /// <returns>
        /// The <see cref="ModelErrorDrop"/>s
        /// </returns>
        public List<ModelErrorDrop> CreateModelErrorDrops()
        {
            return this.TypeDrops
                .Where(x => !x.IsAbstract && x.Type.GetCustomAttributes<ModelErrorReferenceAttribute>(false).Any())
                .Select(x => new ModelErrorDrop(x))
                .ToList();
        }

        /// <summary>
        /// Generate the reader and factory class files
        /// </summary>
        /// <param name="outputDirectory">
        /// The output Directory where the classes will be generated.
        /// </param>
        public override void Generate(DirectoryInfo outputDirectory)
        {
            base.Generate(outputDirectory);

            var drops = this.CreateModelErrorDrops();

            foreach (var drop in drops)
            {
                File.WriteAllText(Path.Combine(outputDirectory.FullName, $"{drop.TypeDrop.Name}XmlReader.cs"), this.GenerateReader(drop), Encoding.UTF8);
            }

            File.WriteAllText(Path.Combine(outputDirectory.FullName, "ModelErrorXmlReaderFactory.cs"), this.GenerateFactory(drops), Encoding.UTF8);
        }

        /// <summary>
        /// Generates the reader of a model error
        /// </summary>
        /// <param name="drop">
        /// The subject <see cref="ModelErrorDrop"/>
        /// </param>
        /// <returns>
        /// returns the generated code
        /// </returns>
        public string GenerateReader(ModelErrorDrop drop)
        {
            return this.Render(ReaderTemplate, Hash.FromAnonymousObject(new { ModelError = drop }));
        }

        /// <summary>
        /// Generates the factory that creates the reader for an XML element
        /// </summary>
        /// <param name="drops">
        /// The <see cref="ModelErrorDrop"/>s of all the errors that can be read
        /// </param>
        /// <returns>
        /// returns the generated code
        /// </returns>
        public string GenerateFactory(List<ModelErrorDrop> drops)
        {
            return this.Render(FactoryTemplate, Hash.FromAnonymousObject(new { ModelErrors = drops }));
        }

        /// <summary>
        /// Renders a template
        /// </summary>
        /// <param name="templateName">
        /// The name of the template
        /// </param>
        /// <param name="content">
        /// The content that is provided to the template
        /// </param>
        /// <returns>
        /// returns the generated code
        /// </returns>
        private string Render(string templateName, Hash content)
        {
            if (!this.LiquidTemplates.TryGetValue(templateName, out var liquidTemplate))
            {
                throw new KeyNotFoundException($"Could not load the {templateName}");
            }

            var code = Template.Parse(liquidTemplate).Render(content);

            return this.CodeCleanup(this.RemoveRedundantLines(code));
        }
    }
}
