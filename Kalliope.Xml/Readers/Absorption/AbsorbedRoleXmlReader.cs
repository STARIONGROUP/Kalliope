// -------------------------------------------------------------------------------------------------
// <copyright file="AbsorbedRoleXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="AbsorbedRoleXmlReader"/> is to deserialize a <see cref="AbsorbedRole"/>
    /// from an .orm XML file
    /// </summary>
    public class AbsorbedRoleXmlReader : ModelThingXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AbsorbedRoleXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public AbsorbedRoleXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="AbsorbedRole"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="absorbedRole">
        /// The subject <see cref="AbsorbedRole"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(AbsorbedRole absorbedRole, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(absorbedRole, reader, modelThings);

            absorbedRole.Id = reader.GetAttribute("id");

            var objectifiedRole = reader.GetAttribute("ObjectifiedRole");
            if (!string.IsNullOrEmpty(objectifiedRole))
            {
                absorbedRole.ObjectifiedRole = XmlConvert.ToBoolean(objectifiedRole);
            }

            absorbedRole.Role = reader.GetAttribute("_ref");

            absorbedRole.XmlName = reader.GetAttribute("XmlName");

            absorbedRole.XmlReferenceName = reader.GetAttribute("XmlReferenceName");

            absorbedRole.XmlReferenceSimpleValueForm = reader.GetAttribute("XmlReferenceSimpleValueForm");

            absorbedRole.XmlSimpleValueForm = reader.GetAttribute("XmlSimpleValueForm");
            
            while (reader.Read())
            {
                if (reader.MoveToContent() == XmlNodeType.Element)
                {
                    var localName = reader.LocalName;

                    switch (localName)
                    {
                        case "AbsorbedFactType":
                            using (var absorbedFactTypeSubtree = reader.ReadSubtree())
                            {
                                absorbedFactTypeSubtree.MoveToContent();

                                absorbedRole.AbsorbedFactType = absorbedFactTypeSubtree.GetAttribute("ref");

                                this.UnknownContentHandler.HandleChildElements(absorbedFactTypeSubtree);
                            }
                            break;
                        case "AbsorbedObjectType":
                            using (var absorbedObjectTypeSubtree = reader.ReadSubtree())
                            {
                                absorbedObjectTypeSubtree.MoveToContent();

                                absorbedRole.AbsorbedObjectType = absorbedObjectTypeSubtree.GetAttribute("ref");

                                this.UnknownContentHandler.HandleChildElements(absorbedObjectTypeSubtree);
                            }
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
