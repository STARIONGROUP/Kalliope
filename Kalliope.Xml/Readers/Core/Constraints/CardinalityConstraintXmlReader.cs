// -------------------------------------------------------------------------------------------------
// <copyright file="CardinalityConstraintXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="CardinalityConstraintXmlReader"/> is to deserialize a <see cref="CardinalityConstraint"/>
    /// from an .orm XML file
    /// </summary>
    public abstract class CardinalityConstraintXmlReader : OrmNamedElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CardinalityConstraintXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        protected CardinalityConstraintXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="CardinalityConstraint"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="cardinalityConstraint">
        /// The subject <see cref="CardinalityConstraint"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(CardinalityConstraint cardinalityConstraint, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(cardinalityConstraint, reader, modelThings);

            cardinalityConstraint.Modality = this.ReadEnumAttribute(reader, "Modality", cardinalityConstraint.Modality);

            while (reader.Read())
            {
                if (reader.MoveToContent() == XmlNodeType.Element)
                {
                    this.ReadElement(cardinalityConstraint, reader, modelThings);
                }
            }
        }

        /// <summary>
        /// Reads an element that is contained by the <see cref="CardinalityConstraint"/>
        /// </summary>
        /// <param name="cardinalityConstraint">
        /// The <see cref="CardinalityConstraint"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadElement(CardinalityConstraint cardinalityConstraint, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "Definitions":
                    cardinalityConstraint.Definition = this.ReadDefinitions(cardinalityConstraint, reader, modelThings);
                    break;
                case "Notes":
                    cardinalityConstraint.Note = this.ReadNotes(cardinalityConstraint, reader, modelThings);
                    break;
                case "Ranges":
                    this.ReadRanges(cardinalityConstraint, reader, modelThings);
                    break;
                case "Extensions":
                    this.ReadExtensions(cardinalityConstraint, reader, modelThings);
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }

        /// <summary>
        /// Reads the <see cref="CardinalityRange"/>s of the <see cref="CardinalityConstraint"/>
        /// </summary>
        /// <param name="cardinalityConstraint">
        /// The <see cref="CardinalityConstraint"/> that contains the <see cref="CardinalityRange"/>s
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadRanges(CardinalityConstraint cardinalityConstraint, XmlReader reader, List<ModelThing> modelThings)
        {
            using (var subtree = reader.ReadSubtree())
            {
                subtree.MoveToContent();

                while (subtree.Read())
                {
                    if (subtree.MoveToContent() == XmlNodeType.Element)
                    {
                        switch (subtree.LocalName)
                        {
                            case "CardinalityRange":
                                using (var cardinalityRangeSubtree = subtree.ReadSubtree())
                                {
                                    cardinalityRangeSubtree.MoveToContent();
                                    var cardinalityRange = new CardinalityRange();
                                    var cardinalityRangeXmlReader = new CardinalityRangeXmlReader(this.UnknownContentHandler);
                                    cardinalityRangeXmlReader.ReadXml(cardinalityRange, cardinalityRangeSubtree, modelThings);
                                    cardinalityRange.Container = cardinalityConstraint.Id;
                                    cardinalityConstraint.Ranges.Add(cardinalityRange.Id);
                                }
                                break;
                            default:
                                this.UnknownContentHandler.Handle(subtree);
                                break;
                        }
                    }
                }
            }
        }
    }
}
