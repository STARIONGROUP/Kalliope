// -------------------------------------------------------------------------------------------------
// <copyright file="ModelErrorDrop.cs" company="Starion Group S.A.">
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
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    using DotLiquid;

    using Kalliope.Common;

    /// <summary>
    /// The <see cref="ModelErrorDrop"/> represents the XML content of a model error
    /// </summary>
    public class ModelErrorDrop : Drop
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ModelErrorDrop"/> class
        /// </summary>
        /// <param name="typeDrop">
        /// The <see cref="Kalliope.Generator.TypeDrop"/> of the model error
        /// </param>
        public ModelErrorDrop(TypeDrop typeDrop)
        {
            this.TypeDrop = typeDrop ?? throw new ArgumentNullException(nameof(typeDrop));

            // the order in which reflection returns attributes is not specified
            this.ElementNames = typeDrop.Type.GetCustomAttributes<ModelErrorElementAttribute>(false)
                .Select(x => x.ElementName)
                .DefaultIfEmpty(typeDrop.Name)
                .OrderBy(x => x, StringComparer.Ordinal)
                .ToList();

            var referenceAttributes = typeDrop.Type.GetCustomAttributes<ModelErrorReferenceAttribute>(false).ToList();

            this.References = referenceAttributes
                .GroupBy(x => x.ElementName)
                .OrderBy(x => x.Key, StringComparer.Ordinal)
                .Select(x => new ModelErrorReferenceDrop(typeDrop.Type, x.First()))
                .ToList();

            this.ContainerElementNames = referenceAttributes
                .Select(x => x.ContainerElementName)
                .Where(x => x != null)
                .Distinct()
                .OrderBy(x => x, StringComparer.Ordinal)
                .ToList();

            this.IntegerProperties = typeDrop.Properties.Where(x => x.PropertyAttribute.TypeKind == TypeKind.Int32).ToList();
            this.ReferenceProperties = typeDrop.Properties.Where(x => x.IsReferenceType).ToList();

            var unsupportedProperty = typeDrop.Properties.Except(this.IntegerProperties).Except(this.ReferenceProperties).FirstOrDefault();

            if (unsupportedProperty != null)
            {
                throw new NotSupportedException($"No reader can be generated for the property {unsupportedProperty.Name} of {typeDrop.Name}");
            }
        }

        /// <summary>
        /// Gets the <see cref="Kalliope.Generator.TypeDrop"/> of the model error
        /// </summary>
        public TypeDrop TypeDrop { get; }

        /// <summary>
        /// Gets the local names of the XML elements that contain the error
        /// </summary>
        public List<string> ElementNames { get; }

        /// <summary>
        /// Gets the XML elements that refer to an element that has the error
        /// </summary>
        public List<ModelErrorReferenceDrop> References { get; }

        /// <summary>
        /// Gets the local names of the XML elements that contain a list of references
        /// </summary>
        public List<string> ContainerElementNames { get; }

        /// <summary>
        /// Gets the integer properties of the error itself, which are XML attributes
        /// </summary>
        public List<PropertyDrop> IntegerProperties { get; }

        /// <summary>
        /// Gets the reference properties of the error itself, which are XML elements in the reference to the element that has the error
        /// </summary>
        public List<PropertyDrop> ReferenceProperties { get; }
    }
}
