// -------------------------------------------------------------------------------------------------
// <copyright file="ValueTypeXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ValueTypeXmlReader"/> is to deserialize a <see cref="ValueType"/>
    /// from an .orm XML file
    /// </summary>
    public class ValueTypeXmlReader : ObjectTypeXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ValueTypeXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public ValueTypeXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="ValueType"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="valueType">
        /// The subject <see cref="ValueType"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(ValueType valueType, XmlReader reader, List<ModelThing> modelThings)
        {
            valueType.DefaultState = this.ReadEnumAttribute(reader, "DefaultState", valueType.DefaultState);

            base.ReadXml(valueType, reader, modelThings);
        }

        /// <summary>
        /// Reads a child element of a <see cref="ValueType"/>
        /// </summary>
        /// <param name="objectType">
        /// The subject <see cref="ValueType"/>
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        protected override void ReadElement(ObjectType objectType, XmlReader reader, List<ModelThing> modelThings)
        {
            var valueType = (ValueType)objectType;

            switch (reader.LocalName)
            {
                case "DefaultValue":
                    valueType.DefaultValue = reader.ReadElementText();
                    break;
                case "InvariantDefaultValue":
                    valueType.InvariantDefaultValue = reader.ReadElementText();
                    break;
                default:
                    base.ReadElement(objectType, reader, modelThings);
                    break;
            }
        }
    }
}
