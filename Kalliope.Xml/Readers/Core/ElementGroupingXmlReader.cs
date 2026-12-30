// -------------------------------------------------------------------------------------------------
// <copyright file="ElementGroupingXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ElementGroupingXmlReader"/> is to deserialize an <see cref="ElementGrouping"/>
    /// from an .orm XML file
    /// </summary>
    public class ElementGroupingXmlReader : OrmNamedElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ElementGroupingXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public ElementGroupingXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="ElementGrouping"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="elementGrouping">
        /// The subject <see cref="ElementGrouping"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// an instance of <see cref="XmlReader"/> used to read the .orm file
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(ElementGrouping elementGrouping, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(elementGrouping, reader, modelThings);

            elementGrouping.TypeCompliance = this.ReadEnumAttribute(reader, "TypeCompliance", elementGrouping.TypeCompliance);
            elementGrouping.Priority = this.ReadIntegerAttribute(reader, "Priority", elementGrouping.Priority);

            this.ReadChildElements(reader, element => this.ReadElement(elementGrouping, element, modelThings));
        }

        /// <summary>
        /// Reads a child element of the <see cref="ElementGrouping"/>
        /// </summary>
        /// <param name="elementGrouping">
        /// The subject <see cref="ElementGrouping"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// an instance of <see cref="XmlReader"/> used to read the .orm file
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadElement(ElementGrouping elementGrouping, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "Definitions":
                    elementGrouping.Definition = this.ReadDefinitions(elementGrouping, reader, modelThings);
                    break;
                case "Notes":
                    elementGrouping.Note = this.ReadNotes(elementGrouping, reader, modelThings);
                    break;
                case "GroupTypes":
                    // the schema only has an abstract GroupType, the types themselves are part of NORMA Pro
                    this.UnknownContentHandler.HandleChildElements(reader);
                    break;
                case "Elements":
                    this.ReadChildElements(reader, element => this.ReadElementReference(elementGrouping, element));
                    break;
                case "NestedGroups":
                    this.ReadChildElements(reader, element => this.ReadNestedGroup(elementGrouping, element));
                    break;
                case "Extensions":
                    this.ReadExtensions(elementGrouping, reader, modelThings);
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }

        /// <summary>
        /// Reads the reference to an element that is included in or excluded from the <see cref="ElementGrouping"/>
        /// </summary>
        /// <param name="elementGrouping">
        /// The subject <see cref="ElementGrouping"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// an instance of <see cref="XmlReader"/> used to read the .orm file
        /// </param>
        private void ReadElementReference(ElementGrouping elementGrouping, XmlReader reader)
        {
            switch (reader.LocalName)
            {
                case "IncludedElement":
                    this.ReadReference(reader, elementGrouping.IncludedElements, elementGrouping.Elements);
                    break;
                case "ExcludedElement":
                    this.ReadReference(reader, elementGrouping.ExcludedElements, elementGrouping.Elements);
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }

        /// <summary>
        /// Reads the reference to a group that is included in or excluded from the <see cref="ElementGrouping"/>
        /// </summary>
        /// <param name="elementGrouping">
        /// The subject <see cref="ElementGrouping"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// an instance of <see cref="XmlReader"/> used to read the .orm file
        /// </param>
        private void ReadNestedGroup(ElementGrouping elementGrouping, XmlReader reader)
        {
            switch (reader.LocalName)
            {
                case "IncludedGroup":
                    this.ReadReference(reader, elementGrouping.IncludedChildGroupings, elementGrouping.ChildGroupings);
                    break;
                case "ExcludedGroup":
                    this.ReadReference(reader, elementGrouping.ExcludedChildGroupings, elementGrouping.ChildGroupings);
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }

        /// <summary>
        /// Reads a reference and adds it to a list, and to the list with all references of the same kind
        /// </summary>
        /// <param name="reader">
        /// an instance of <see cref="XmlReader"/> used to read the .orm file
        /// </param>
        /// <param name="references">
        /// The list with either the included or the excluded references
        /// </param>
        /// <param name="allReferences">
        /// The list with both the included and the excluded references
        /// </param>
        private void ReadReference(XmlReader reader, List<string> references, List<string> allReferences)
        {
            var reference = this.ReadReference(reader);

            AddReference(references, reference);
            AddReference(allReferences, reference);
        }
    }
}
