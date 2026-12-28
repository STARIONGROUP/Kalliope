// -------------------------------------------------------------------------------------------------
// <copyright file="ValueTypeInstanceXmlReader.cs" company="Starion Group S.A.">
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
    using System.Collections.Generic;
    using System.Xml;

    using Kalliope.DTO;
    using Kalliope.Xml.Extensions;

    /// <summary>
    /// The purpose of the <see cref="ValueTypeInstanceXmlReader"/> is to deserialize a <see cref="ValueTypeInstance"/>
    /// from an .orm XML file
    /// </summary>
    public class ValueTypeInstanceXmlReader : ObjectTypeInstanceXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ValueTypeInstanceXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public ValueTypeInstanceXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="ValueTypeInstance"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="valueTypeInstance">
        /// The subject <see cref="ValueTypeInstance"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(ValueTypeInstance valueTypeInstance, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(valueTypeInstance, reader, modelThings);
        }

        /// <summary>
        /// Reads a child element of an <see cref="ObjectTypeInstance"/>
        /// </summary>
        /// <param name="objectTypeInstance">
        /// The <see cref="ObjectTypeInstance"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        protected override void ReadElement(ObjectTypeInstance objectTypeInstance, XmlReader reader, List<ModelThing> modelThings)
        {
            var valueTypeInstance = (ValueTypeInstance)objectTypeInstance;

            switch (reader.LocalName)
            {
                case "Value":
                    valueTypeInstance.Value = reader.ReadElementText();
                    break;
                case "InvariantValue":
                    valueTypeInstance.InvariantValue = reader.ReadElementText();
                    break;
                default:
                    base.ReadElement(objectTypeInstance, reader, modelThings);
                    break;
            }
        }
    }
}
