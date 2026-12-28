// -------------------------------------------------------------------------------------------------
// <copyright file="ModelThingXmlReader.cs" company="Starion Group S.A.">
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

namespace Kalliope.Xml.Readers
{
    using System;
    using System.Collections.Generic;
    using System.Xml;
    
    using Kalliope.DTO;

    /// <summary>
    /// The purpose of the <see cref="ModelThingXmlReader"/> is to deserialize a <see cref="ModelThing"/>
    /// from an .orm XML file
    /// </summary>
    public abstract class ModelThingXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ModelThingXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        protected ModelThingXmlReader(UnknownContentHandler unknownContentHandler)
        {
            this.UnknownContentHandler = unknownContentHandler ?? throw new ArgumentNullException(nameof(unknownContentHandler));
        }

        /// <summary>
        /// Gets the <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </summary>
        protected UnknownContentHandler UnknownContentHandler { get; }

        /// <summary>
        /// Reads the properties of the provided <see cref="ModelThing"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="modelThing">
        /// The subject <see cref="ModelThing"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(ModelThing modelThing, XmlReader reader, List<ModelThing> modelThings)
        {
            modelThings.Add(modelThing);
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of an enumeration literal
        /// </summary>
        /// <typeparam name="T">
        /// The type of the enumeration
        /// </typeparam>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected T ReadEnumAttribute<T>(XmlReader reader, string name, T defaultValue) where T : struct
        {
            var value = reader.GetAttribute(name);

            return value != null && this.TryParseLiteral(reader, name, value, out T literal) ? literal : defaultValue;
        }

        /// <summary>
        /// Converts the name of an enumeration literal, and lets the <see cref="UnknownContentHandler"/> handle any other value
        /// </summary>
        /// <typeparam name="T">
        /// The type of the enumeration
        /// </typeparam>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute that contains the value
        /// </param>
        /// <param name="value">
        /// The value to convert
        /// </param>
        /// <param name="literal">
        /// The enumeration literal
        /// </param>
        /// <returns>
        /// true when the value is the name of an enumeration literal
        /// </returns>
        protected bool TryParseLiteral<T>(XmlReader reader, string name, string value, out T literal) where T : struct
        {
            // Enum.TryParse also accepts numbers and lists of literals, which are not valid in an .orm file
            if (Enum.IsDefined(typeof(T), value))
            {
                literal = (T)Enum.Parse(typeof(T), value);

                return true;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);
            literal = default;

            return false;
        }
    }
}
