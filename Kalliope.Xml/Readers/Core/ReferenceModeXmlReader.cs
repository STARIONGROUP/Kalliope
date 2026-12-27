// -------------------------------------------------------------------------------------------------
// <copyright file="ReferenceModeXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ReferenceModeXmlReader"/> is to deserialize a <see cref="ReferenceMode"/>
    /// from an .orm XML file
    /// </summary>
    public abstract class ReferenceModeXmlReader : OrmNamedElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReferenceModeXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        protected ReferenceModeXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="ReferenceMode"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="referenceMode">
        /// The subject <see cref="ReferenceMode"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(ReferenceMode referenceMode, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(referenceMode, reader, modelThings);

            while (reader.Read())
            {
                if (reader.MoveToContent() == XmlNodeType.Element)
                {
                    var localName = reader.LocalName;

                    switch (localName)
                    {
                        case "CustomFormatString":
                            this.ReadCustomFormatString(referenceMode, reader);
                            break;
                        case "Kind":
                            var kindReference = reader.GetAttribute("ref");
                            if (!string.IsNullOrEmpty(kindReference))
                            {
                                referenceMode.Kind = kindReference;
                            }
                            break;
                        case "DefaultDataType":
                            this.ReadDefaultDataType(referenceMode, reader);
                            break;
                        default:
                            this.UnknownContentHandler.Handle(reader);
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// Reads the CustomFormatString, which is only supported by a <see cref="CustomReferenceMode"/> and handled as an
        /// unknown element for other <see cref="ReferenceMode"/>s
        /// </summary>
        /// <param name="referenceMode">
        /// The subject <see cref="ReferenceMode"/>
        /// </param>
        /// <param name="reader">
        /// an instance of <see cref="XmlReader"/> used to read the .orm file
        /// </param>
        public virtual void ReadCustomFormatString(ReferenceMode referenceMode, XmlReader reader)
        {
            this.UnknownContentHandler.Handle(reader);
        }

        /// <summary>
        /// Reads the DefaultDataType, which is only supported by a <see cref="CustomReferenceMode"/> and handled as an
        /// unknown element for other <see cref="ReferenceMode"/>s
        /// </summary>
        /// <param name="referenceMode">
        /// The subject <see cref="ReferenceMode"/>
        /// </param>
        /// <param name="reader">
        /// an instance of <see cref="XmlReader"/> used to read the .orm file
        /// </param>
        public virtual void ReadDefaultDataType(ReferenceMode referenceMode, XmlReader reader)
        {
            this.UnknownContentHandler.Handle(reader);
        }
    }
}
