// -------------------------------------------------------------------------------------------------
// <copyright file="PocoExtensionsGenerator.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="PocoExtensionsGenerator"/> is to generate the classes with the extension methods of the POCO classes
    /// </summary>
    public class PocoExtensionsGenerator : Generator
    {
        /// <summary>
        /// The name of the template of a class with extension methods
        /// </summary>
        private const string PocoExtensionsTemplate = "poco-extensions-class-template";

        /// <summary>
        /// Loads the templates used by the generator
        /// </summary>
        public override void LoadTemplates()
        {
            this.LoadTemplate(PocoExtensionsTemplate);
        }

        /// <summary>
        /// Generates a class with extension methods for each concrete class of the model
        /// </summary>
        /// <param name="outputDirectory">
        /// The directory in which the files are created
        /// </param>
        public override void Generate(DirectoryInfo outputDirectory)
        {
            base.Generate(outputDirectory);

            foreach (var type in DomainModel.QueryConcreteClasses())
            {
                Write(outputDirectory, $"{type.Name}Extensions.cs", this.GenerateType(type));
            }
        }

        /// <summary>
        /// Generates the class with the extension methods of a class of the model
        /// </summary>
        /// <param name="type">
        /// The class of the model
        /// </param>
        /// <returns>
        /// The generated code
        /// </returns>
        public string GenerateType(Type type)
        {
            return this.Render(PocoExtensionsTemplate, type);
        }
    }
}
