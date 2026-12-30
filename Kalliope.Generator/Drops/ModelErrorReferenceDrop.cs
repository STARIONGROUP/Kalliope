// -------------------------------------------------------------------------------------------------
// <copyright file="ModelErrorReferenceDrop.cs" company="Starion Group S.A.">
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

    using DotLiquid;

    using Kalliope.Common;

    /// <summary>
    /// The <see cref="ModelErrorReferenceDrop"/> represents an XML element with which a model error refers to an element that has the error
    /// </summary>
    public class ModelErrorReferenceDrop : Drop
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ModelErrorReferenceDrop"/> class
        /// </summary>
        /// <param name="errorType">
        /// The <see cref="Type"/> of the model error
        /// </param>
        /// <param name="attribute">
        /// The <see cref="ModelErrorReferenceAttribute"/> that describes the XML element
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// thrown when the type or a property that is named by the <paramref name="attribute"/> does not exist
        /// </exception>
        public ModelErrorReferenceDrop(Type errorType, ModelErrorReferenceAttribute attribute)
        {
            this.ElementName = attribute.ElementName;
            this.TypeName = attribute.TypeName;

            var ownerType = errorType.Assembly.GetTypes().SingleOrDefault(x => x.Namespace == errorType.Namespace && x.Name == attribute.TypeName);

            if (ownerType == null)
            {
                throw new InvalidOperationException($"The type {attribute.TypeName} that is referred to by {errorType.Name} does not exist");
            }

            var singleProperties = new List<string>();
            var listProperties = new List<string>();

            foreach (var propertyName in attribute.PropertyNames)
            {
                var propertyType = ownerType.GetProperty(propertyName)?.PropertyType;

                if (propertyType != null && propertyType.IsAssignableFrom(errorType))
                {
                    singleProperties.Add(propertyName);
                }
                else if (propertyType != null && propertyType.IsGenericType && propertyType.GetGenericArguments()[0].IsAssignableFrom(errorType))
                {
                    listProperties.Add(propertyName);
                }
                else
                {
                    throw new InvalidOperationException($"The type {ownerType.Name} has no property {propertyName} for a {errorType.Name}");
                }
            }

            this.SingleProperties = singleProperties;
            this.ListProperties = listProperties;
        }

        /// <summary>
        /// Gets the local name of the XML element
        /// </summary>
        public string ElementName { get; }

        /// <summary>
        /// Gets the name of the type that has the error
        /// </summary>
        public string TypeName { get; }

        /// <summary>
        /// Gets the names of the properties that refer to one error
        /// </summary>
        public List<string> SingleProperties { get; }

        /// <summary>
        /// Gets the names of the properties that refer to a list of errors
        /// </summary>
        public List<string> ListProperties { get; }

        /// <summary>
        /// Gets a value indicating whether the type has a property that refers to the error
        /// </summary>
        public bool HasProperties => this.SingleProperties.Any() || this.ListProperties.Any();
    }
}
