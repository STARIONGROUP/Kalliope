// -------------------------------------------------------------------------------------------------
// <copyright file="ObjectifiedUnaryRoleXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ObjectifiedUnaryRoleXmlReader"/> is to deserialize a <see cref="ObjectifiedUnaryRole"/>
    /// from an .orm XML file
    /// </summary>
    public class ObjectifiedUnaryRoleXmlReader : RoleXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ObjectifiedUnaryRoleXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public ObjectifiedUnaryRoleXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="ObjectifiedUnaryRole"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="objectifiedUnaryRole">
        /// The subject <see cref="ObjectifiedUnaryRole"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(ObjectifiedUnaryRole objectifiedUnaryRole, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(objectifiedUnaryRole, reader, modelThings);
        }

        /// <summary>
        /// Reads a child element of an <see cref="ObjectifiedUnaryRole"/>
        /// </summary>
        /// <param name="role">
        /// The <see cref="ObjectifiedUnaryRole"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        protected override void ReadElement(Role role, XmlReader reader, List<ModelThing> modelThings)
        {
            var objectifiedUnaryRole = (ObjectifiedUnaryRole)role;

            switch (reader.LocalName)
            {
                case "UnaryRole":
                    objectifiedUnaryRole.TargetRole = this.ReadReference(reader);
                    break;
                default:
                    base.ReadElement(role, reader, modelThings);
                    break;
            }
        }
    }
}
