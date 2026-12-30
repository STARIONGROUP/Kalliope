// -------------------------------------------------------------------------------------------------
// <copyright file="ModelErrorExtensions.cs" company="Starion Group S.A.">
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

    using Kalliope.Common;

    /// <summary>
    /// Extension methods for a <see cref="Type"/> that is a model error
    /// </summary>
    public static class ModelErrorExtensions
    {
        /// <summary>
        /// Queries the names of the XML elements that contain the model error
        /// </summary>
        /// <param name="type">
        /// The class of the model error
        /// </param>
        /// <returns>
        /// The names, ordered. It is the name of the class when there is no <see cref="ModelErrorElementAttribute"/>
        /// </returns>
        public static IReadOnlyList<string> QueryElementNames(this Type type)
        {
            // the order in which reflection returns attributes is not specified
            return type.GetCustomAttributes<ModelErrorElementAttribute>(false)
                .Select(x => x.ElementName)
                .DefaultIfEmpty(type.Name)
                .OrderBy(x => x, StringComparer.Ordinal)
                .ToList();
        }

        /// <summary>
        /// Queries the XML elements that refer to an element that has the model error
        /// </summary>
        /// <param name="type">
        /// The class of the model error
        /// </param>
        /// <returns>
        /// The <see cref="ModelErrorReference"/>s, ordered by the name of the XML element
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when an attribute refers to a class or a property that does not exist
        /// </exception>
        public static IReadOnlyList<ModelErrorReference> QueryReferences(this Type type)
        {
            return type.GetCustomAttributes<ModelErrorReferenceAttribute>(false)
                .GroupBy(x => x.ElementName)
                .OrderBy(x => x.Key, StringComparer.Ordinal)
                .Select(x => new ModelErrorReference(type, x.First()))
                .ToList();
        }

        /// <summary>
        /// Queries the names of the XML elements that contain a list of references
        /// </summary>
        /// <param name="type">
        /// The class of the model error
        /// </param>
        /// <returns>
        /// The names, ordered
        /// </returns>
        public static IReadOnlyList<string> QueryContainerElementNames(this Type type)
        {
            return type.GetCustomAttributes<ModelErrorReferenceAttribute>(false)
                .Select(x => x.ContainerElementName)
                .Where(x => x != null)
                .Distinct()
                .OrderBy(x => x, StringComparer.Ordinal)
                .ToList();
        }

        /// <summary>
        /// Queries the properties of the model error itself that are read from an XML attribute
        /// </summary>
        /// <param name="type">
        /// The class of the model error
        /// </param>
        /// <returns>
        /// The properties, ordered by name
        /// </returns>
        public static IReadOnlyList<PropertyInfo> QueryIntegerProperties(this Type type)
        {
            return type.QueryProperties().Where(x => x.GetCustomAttribute<PropertyAttribute>().TypeKind == TypeKind.Int32).ToList();
        }

        /// <summary>
        /// Queries the properties of the model error itself that are read from a reference
        /// </summary>
        /// <param name="type">
        /// The class of the model error
        /// </param>
        /// <returns>
        /// The properties, ordered by name
        /// </returns>
        public static IReadOnlyList<PropertyInfo> QueryReferenceProperties(this Type type)
        {
            return type.QueryProperties().Where(x => x.QueryIsReference()).ToList();
        }

        /// <summary>
        /// Verifies that a reader can be generated for all the properties of the model error itself
        /// </summary>
        /// <param name="type">
        /// The class of the model error
        /// </param>
        /// <exception cref="NotSupportedException">
        /// Thrown when a property is neither an integer nor a reference
        /// </exception>
        public static void VerifyThatPropertiesCanBeRead(this Type type)
        {
            var unsupportedProperty = type.QueryProperties()
                .Except(type.QueryIntegerProperties())
                .Except(type.QueryReferenceProperties())
                .FirstOrDefault();

            if (unsupportedProperty != null)
            {
                throw new NotSupportedException($"No reader can be generated for the property {unsupportedProperty.Name} of {type.Name}");
            }
        }
    }
}
