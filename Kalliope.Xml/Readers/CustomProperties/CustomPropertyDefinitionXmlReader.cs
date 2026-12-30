// -------------------------------------------------------------------------------------------------
// <copyright file="CustomPropertyDefinitionXmlReader.cs" company="Starion Group S.A.">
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
    using System.Linq;
    using System.Xml;

    using Kalliope.Common;
    using Kalliope.DTO;

    /// <summary>
    /// The purpose of the <see cref="CustomPropertyDefinitionXmlReader"/> is to deserialize a <see cref="CustomPropertyDefinition"/>
    /// from an .orm XML file
    /// </summary>
    public class CustomPropertyDefinitionXmlReader : ModelThingXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomPropertyDefinitionXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public CustomPropertyDefinitionXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="CustomPropertyDefinition"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="customPropertyDefinition">
        /// The subject <see cref="CustomPropertyDefinition"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(CustomPropertyDefinition customPropertyDefinition, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(customPropertyDefinition, reader, modelThings);

            customPropertyDefinition.Id = reader.GetAttribute("id");
            customPropertyDefinition.Name = reader.GetAttribute("name");
            customPropertyDefinition.Description = reader.GetAttribute("description");
            customPropertyDefinition.Category = reader.GetAttribute("category");
            customPropertyDefinition.DefaultValue = reader.GetAttribute("defaultValue");
            customPropertyDefinition.CustomEnumValue = reader.GetAttribute("customEnumValues");

            customPropertyDefinition.DataType = this.ReadEnumAttribute(reader, "dataType", customPropertyDefinition.DataType);

            var verbalizeDefaultValueAttribute = reader.GetAttribute("verbalizeDefaultValue");
            if (verbalizeDefaultValueAttribute != null)
            {
                customPropertyDefinition.VerbalizeDefaultValue = XmlConvert.ToBoolean(verbalizeDefaultValueAttribute);
            }

            var ormTypesAttribute = reader.GetAttribute("ORMTypes");
            var ormTypes = ormTypesAttribute.Split(',').Select(x => x.Trim()).Where(x => x != string.Empty);
            foreach (var ormType in ormTypes)
            {
                if (ORMTypeParser.TryParse(ormType, out var ormTypeInstance))
                {
                    customPropertyDefinition.ORMTypes.Add(ormTypeInstance);
                }
                else
                {
                    this.UnknownContentHandler.HandleAttributeValue(reader, "ORMTypes", ormType);
                }
            }

            this.UnknownContentHandler.HandleChildElements(reader);
        }
    }
}
