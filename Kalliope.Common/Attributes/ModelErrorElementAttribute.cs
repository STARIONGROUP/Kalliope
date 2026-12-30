// -------------------------------------------------------------------------------------------------
// <copyright file="ModelErrorElementAttribute.cs" company="Starion Group S.A.">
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

    /// <summary>
    /// The purpose of the <see cref="ModelErrorElementAttribute"/> is to decorate a model error class of which the XML element in an
    /// .orm file does not have the name of the class. Without it, the XML element has the name of the class
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public class ModelErrorElementAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ModelErrorElementAttribute"/> class.
        /// </summary>
        /// <param name="elementName">
        /// The local name of the XML element
        /// </param>
        public ModelErrorElementAttribute(string elementName)
        {
            this.ElementName = elementName;
        }

        /// <summary>
        /// Gets the local name of the XML element
        /// </summary>
        public string ElementName { get; private set; }
    }
}
