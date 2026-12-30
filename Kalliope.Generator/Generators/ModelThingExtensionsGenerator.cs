// -------------------------------------------------------------------------------------------------
// <copyright file="ModelThingExtensionsGenerator.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ModelThingExtensionsGenerator"/> is to generate the class with the extension methods that call those of the concrete class of an object
    /// </summary>
    public class ModelThingExtensionsGenerator : Generator
    {
        /// <summary>
        /// The name of the template of the class
        /// </summary>
        private const string ModelThingExtensionsTemplate = "modelthing-extensions-template";

        /// <summary>
        /// Loads the templates used by the generator
        /// </summary>
        public override void LoadTemplates()
        {
            this.LoadTemplate(ModelThingExtensionsTemplate);
        }

        /// <summary>
        /// Generates the class with the extension methods that call those of the concrete class of an object
        /// </summary>
        /// <param name="outputDirectory">
        /// The directory in which the files are created
        /// </param>
        public override void Generate(DirectoryInfo outputDirectory)
        {
            base.Generate(outputDirectory);

            Write(outputDirectory, "ModelThingExtensions.cs", this.GenerateType(DomainModel.QueryConcreteClasses()));
        }

        /// <summary>
        /// Generates the class with the extension methods that call those of the concrete class of an object
        /// </summary>
        /// <param name="types">
        /// The concrete classes of the model
        /// </param>
        /// <returns>
        /// The generated code
        /// </returns>
        public string GenerateType(IReadOnlyList<Type> types)
        {
            return this.Render(ModelThingExtensionsTemplate, types);
        }
    }
}
