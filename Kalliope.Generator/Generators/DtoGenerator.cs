// -------------------------------------------------------------------------------------------------
// <copyright file="DtoGenerator.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="DtoGenerator"/> is to generate the DTO classes
    /// </summary>
    public class DtoGenerator : Generator
    {
        /// <summary>
        /// The name of the template of a DTO class
        /// </summary>
        private const string DtoTemplate = "dto-class-template";

        /// <summary>
        /// Loads the templates used by the generator
        /// </summary>
        public override void LoadTemplates()
        {
            this.LoadTemplate(DtoTemplate);
        }

        /// <summary>
        /// Generates a DTO class for each class of the model
        /// </summary>
        /// <param name="outputDirectory">
        /// The directory in which the files are created
        /// </param>
        public override void Generate(DirectoryInfo outputDirectory)
        {
            base.Generate(outputDirectory);

            foreach (var type in DomainModel.QueryClasses())
            {
                Write(outputDirectory, $"{type.Name}.cs", this.GenerateType(type));
            }
        }

        /// <summary>
        /// Generates the DTO class of a class of the model
        /// </summary>
        /// <param name="type">
        /// The class of the model
        /// </param>
        /// <returns>
        /// The generated code
        /// </returns>
        public string GenerateType(Type type)
        {
            return this.Render(DtoTemplate, type);
        }
    }
}
