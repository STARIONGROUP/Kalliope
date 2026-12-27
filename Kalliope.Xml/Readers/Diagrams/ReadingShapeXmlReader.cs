// -------------------------------------------------------------------------------------------------
// <copyright file="ReadingShapeXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ReadingShapeXmlReader"/> is to deserialize a <see cref="ReadingShape"/>
    /// from an .orm XML file
    /// </summary>
    public class ReadingShapeXmlReader : FloatingTextShapeXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReadingShapeXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public ReadingShapeXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="ReadingShape"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="readingShape">
        /// The subject <see cref="ReadingShape"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(ReadingShape readingShape, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(readingShape, reader, modelThings);

            while (reader.Read())
            {
                if (reader.MoveToContent() == XmlNodeType.Element)
                {
                    var localName = reader.LocalName;

                    switch (localName)
                    {
                        case "Subject":
                            readingShape.Subject = reader.GetAttribute("ref");
                            break;
                        default:
                            this.UnknownContentHandler.Handle(reader);
                            break;
                    }
                }
            }
        }
    }
}
