// -------------------------------------------------------------------------------------------------
// <copyright file="RoleProxyXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="RoleProxyXmlReader"/> is to deserialize a <see cref="RoleProxy"/>
    /// from an .orm XML file
    /// </summary>
    public class RoleProxyXmlReader : RoleBaseXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RoleProxyXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public RoleProxyXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="RoleProxy"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="roleProxy">
        /// The subject <see cref="RoleProxy"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        /// <param name="defaultId">
        /// The unique identifier to use when the element has none, which is allowed for a role in a constraint
        /// </param>
        public void ReadXml(RoleProxy roleProxy, XmlReader reader, List<ModelThing> modelThings, string defaultId = null)
        {
            base.ReadXml(roleProxy, reader, modelThings);

            if (string.IsNullOrEmpty(roleProxy.Id))
            {
                roleProxy.Id = defaultId;
            }

            var roleReference = reader.GetAttribute("ref");
            if (!string.IsNullOrEmpty(roleReference))
            {
                roleProxy.TargetRole = roleReference;
            }

            while (reader.Read())
            {
                if (reader.MoveToContent() == XmlNodeType.Element)
                {
                    var localName = reader.LocalName;

                    switch (localName)
                    {
                        case "Role":
                            using (var rolesSubtree = reader.ReadSubtree())
                            {
                                rolesSubtree.MoveToContent();
                                roleProxy.TargetRole = rolesSubtree.GetAttribute("ref");

                                this.UnknownContentHandler.HandleChildElements(rolesSubtree);
                            }
                            break;
                        case "ProjectedFrom":
                            this.ReadProjectedFrom(roleProxy, reader, modelThings);
                            break;
                        default:
                            this.UnknownContentHandler.Handle(reader);
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// Reads the deprecated form of a projection of a join path onto a constrained role
        /// </summary>
        /// <param name="roleProxy">
        /// The <see cref="RoleProxy"/> that represents the constrained role
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadProjectedFrom(RoleProxy roleProxy, XmlReader reader, List<ModelThing> modelThings)
        {
            var source = new PathSourceXmlReader(this.UnknownContentHandler).Read(roleProxy.Id, reader, modelThings, "PathedRole", "CalculatedValue", "Constant");
            roleProxy.ProjectedFromPathedRole = source.PathedRole;
            roleProxy.ProjectedFromCalculatedValue = source.CalculatedValue;
            roleProxy.ProjectedFromConstant = source.Constant;
        }
    }
}
