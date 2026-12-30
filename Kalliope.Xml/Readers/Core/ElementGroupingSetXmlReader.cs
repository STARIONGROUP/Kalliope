// -------------------------------------------------------------------------------------------------
// <copyright file="ElementGroupingSetXmlReader.cs" company="Starion Group S.A.">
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

    /// <summary>
    /// The purpose of the <see cref="ElementGroupingSetXmlReader"/> is to deserialize a <see cref="ElementGroupingSet"/>
    /// from an .orm XML file
    /// </summary>
    public class ElementGroupingSetXmlReader : ModelThingXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ElementGroupingSetXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public ElementGroupingSetXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="ElementGroupingSet"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="elementGroupingSet">
        /// The subject <see cref="ElementGroupingSet"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(ElementGroupingSet elementGroupingSet, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(elementGroupingSet, reader, modelThings);

            elementGroupingSet.Id = reader.GetAttribute("id");

            this.ReadChildElements(reader, element => this.ReadElement(elementGroupingSet, element, modelThings));
        }

        /// <summary>
        /// Reads a child element of the <see cref="ElementGroupingSet"/>
        /// </summary>
        /// <param name="elementGroupingSet">
        /// The subject <see cref="ElementGroupingSet"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// an instance of <see cref="XmlReader"/> used to read the .orm file
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadElement(ElementGroupingSet elementGroupingSet, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "ORMModel":
                    elementGroupingSet.Model = this.ReadReference(reader);
                    break;
                case "Groups":
                    this.ReadContainedElements(reader, "Group", element =>
                    {
                        var elementGrouping = new ElementGrouping();
                        var elementGroupingXmlReader = new ElementGroupingXmlReader(this.UnknownContentHandler);
                        elementGroupingXmlReader.ReadXml(elementGrouping, element, modelThings);
                        elementGrouping.Container = elementGroupingSet.Id;
                        elementGroupingSet.Groupings.Add(elementGrouping.Id);
                    });
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }
    }
}
