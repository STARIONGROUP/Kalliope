// -------------------------------------------------------------------------------------------------
// <copyright file="ModelErrorReferenceAttribute.cs" company="Starion Group S.A.">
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

namespace Kalliope.Common
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// The purpose of the <see cref="ModelErrorReferenceAttribute"/> is to decorate a model error class with an XML element that refers
    /// to an element that has the error. The reader of the error is generated from it
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public class ModelErrorReferenceAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ModelErrorReferenceAttribute"/> class.
        /// </summary>
        /// <param name="elementName">
        /// The local name of the XML element that contains the reference
        /// </param>
        /// <param name="typeName">
        /// The name of the <see cref="Type"/> that is referred to, which has the error
        /// </param>
        /// <param name="propertyNames">
        /// The names of the properties of the <see cref="Type"/> that refer to the error. There are none for an error that is no longer
        /// used, which can only be found through the associated model errors
        /// </param>
        public ModelErrorReferenceAttribute(string elementName, string typeName, params string[] propertyNames)
        {
            this.ElementName = elementName;
            this.TypeName = typeName;
            this.PropertyNames = propertyNames;
        }

        /// <summary>
        /// Gets the local name of the XML element that contains the reference
        /// </summary>
        public string ElementName { get; private set; }

        /// <summary>
        /// Gets the name of the <see cref="Type"/> that is referred to, which has the error
        /// </summary>
        public string TypeName { get; private set; }

        /// <summary>
        /// Gets the names of the properties of the <see cref="Type"/> that refer to the error
        /// </summary>
        public IReadOnlyList<string> PropertyNames { get; private set; }

        /// <summary>
        /// Gets or sets the local name of the XML element that contains the references, or null when the error contains the reference
        /// </summary>
        public string ContainerElementName { get; set; }
    }
}
