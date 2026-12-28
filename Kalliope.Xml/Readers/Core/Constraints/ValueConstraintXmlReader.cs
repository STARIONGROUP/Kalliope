// -------------------------------------------------------------------------------------------------
// <copyright file="ValueConstraintXmlReader.cs" company="Starion Group S.A.">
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
// -------------------------------------------------------------------------------------------------

namespace Kalliope.Xml.Readers
{
    using System.Collections.Generic;
    using System.Xml;

    using Kalliope.DTO;

    /// <summary>
    /// The purpose of the <see cref="ValueConstraintXmlReader"/> is to deserialize a <see cref="ValueConstraint"/>
    /// from an .orm XML file
    /// </summary>
    public abstract class ValueConstraintXmlReader : OrmNamedElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ValueConstraintXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        protected ValueConstraintXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="ValueConstraint"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="valueConstraint">
        /// The subject <see cref="ValueConstraint"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(ValueConstraint valueConstraint, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(valueConstraint, reader, modelThings);

            valueConstraint.Modality = this.ReadEnumAttribute(reader, "Modality", valueConstraint.Modality);

            while (reader.Read())
            {
                if (reader.MoveToContent() == XmlNodeType.Element)
                {
                    this.ReadElement(valueConstraint, reader, modelThings);
                }
            }
        }

        /// <summary>
        /// Reads an element that is contained by the <see cref="ValueConstraint"/>
        /// </summary>
        /// <param name="valueConstraint">
        /// The <see cref="ValueConstraint"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadElement(ValueConstraint valueConstraint, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "Definitions":
                    valueConstraint.Definition = this.ReadDefinitions(valueConstraint, reader, modelThings);
                    break;
                case "Notes":
                    valueConstraint.Note = this.ReadNotes(valueConstraint, reader, modelThings);
                    break;
                case "ValueRanges":
                    this.ReadValueRanges(valueConstraint, reader, modelThings);
                    break;
                case "Extensions":
                    this.ReadExtensions(valueConstraint, reader, modelThings);
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }

        /// <summary>
        /// Reads the <see cref="ValueRange"/>s of the <see cref="ValueConstraint"/>
        /// </summary>
        /// <param name="valueConstraint">
        /// The <see cref="ValueConstraint"/> that contains the <see cref="ValueRange"/>s
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadValueRanges(ValueConstraint valueConstraint, XmlReader reader, List<ModelThing> modelThings)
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
                            case "ValueRange":
                                using (var valueRangeSubtree = subtree.ReadSubtree())
                                {
                                    valueRangeSubtree.MoveToContent();
                                    var valueRange = new ValueRange();
                                    var valueRangeXmlReader = new ValueRangeXmlReader(this.UnknownContentHandler);
                                    valueRangeXmlReader.ReadXml(valueRange, valueRangeSubtree, modelThings);
                                    valueRange.Container = valueConstraint.Id;
                                    valueConstraint.ValueRanges.Add(valueRange.Id);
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
