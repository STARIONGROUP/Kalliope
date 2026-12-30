// -------------------------------------------------------------------------------------------------
// <copyright file="PocoFactoryGenerator.cs" company="Starion Group S.A.">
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
    using System.IO;

    /// <summary>
    /// The purpose of the <see cref="PocoFactoryGenerator"/> is to generate the factories of the POCO classes
    /// </summary>
    public class PocoFactoryGenerator : Generator
    {
        /// <summary>
        /// The name of the template of a factory
        /// </summary>
        private const string PocoFactoryTemplate = "poco-factory-class-template";

        /// <summary>
        /// Loads the templates used by the generator
        /// </summary>
        public override void LoadTemplates()
        {
            this.LoadTemplate(PocoFactoryTemplate);
        }

        /// <summary>
        /// Generates a factory for each concrete class of the model
        /// </summary>
        /// <param name="outputDirectory">
        /// The directory in which the files are created
        /// </param>
        public override void Generate(DirectoryInfo outputDirectory)
        {
            base.Generate(outputDirectory);

            foreach (var type in DomainModel.QueryConcreteClasses())
            {
                Write(outputDirectory, $"{type.Name}Factory.cs", this.GenerateType(type));
            }
        }

        /// <summary>
        /// Generates the factory of a class of the model
        /// </summary>
        /// <param name="type">
        /// The class of the model
        /// </param>
        /// <returns>
        /// The generated code
        /// </returns>
        public string GenerateType(Type type)
        {
            return this.Render(PocoFactoryTemplate, type);
        }
    }
}
