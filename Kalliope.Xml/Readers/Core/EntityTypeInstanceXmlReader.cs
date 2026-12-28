// -------------------------------------------------------------------------------------------------
// <copyright file="EntityTypeInstanceXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="EntityTypeInstanceXmlReader"/> is to deserialize a <see cref="EntityTypeInstance"/>
    /// from an .orm XML file
    /// </summary>
    public class EntityTypeInstanceXmlReader : ObjectTypeInstanceXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EntityTypeInstanceXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public EntityTypeInstanceXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="EntityTypeInstance"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="entityTypeInstance">
        /// The subject <see cref="EntityTypeInstance"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(EntityTypeInstance entityTypeInstance, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(entityTypeInstance, reader, modelThings);
        }

        /// <summary>
        /// Reads a child element of an <see cref="ObjectTypeInstance"/>
        /// </summary>
        /// <param name="objectTypeInstance">
        /// The <see cref="ObjectTypeInstance"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        protected override void ReadElement(ObjectTypeInstance objectTypeInstance, XmlReader reader, List<ModelThing> modelThings)
        {
            var entityTypeInstance = (EntityTypeInstance)objectTypeInstance;

            switch (reader.LocalName)
            {
                case "RoleInstances":
                    this.ReadChildElements(reader, element => this.ReadRoleInstance(entityTypeInstance, element));
                    break;
                default:
                    base.ReadElement(objectTypeInstance, reader, modelThings);
                    break;
            }
        }

        /// <summary>
        /// Reads a reference to a role instance or to a unary role that is populated by an <see cref="EntityTypeInstance"/>
        /// </summary>
        /// <param name="entityTypeInstance">
        /// The <see cref="EntityTypeInstance"/> that contains the reference
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        private void ReadRoleInstance(EntityTypeInstance entityTypeInstance, XmlReader reader)
        {
            switch (reader.LocalName)
            {
                case "EntityTypeRoleInstance":
                    AddReference(entityTypeInstance.RoleInstances, this.ReadReference(reader));
                    break;
                case "EntityTypeUnaryRoleInstance":
                    AddReference(entityTypeInstance.UnaryRoleInstances, this.ReadReference(reader));
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }
    }
}
