// -------------------------------------------------------------------------------------------------
// <copyright file="DerivedRoleProjectionXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="DerivedRoleProjectionXmlReader"/> is to deserialize a <see cref="DerivedRoleProjection"/>
    /// from an .orm XML file
    /// </summary>
    public class DerivedRoleProjectionXmlReader : OrmModelElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DerivedRoleProjectionXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public DerivedRoleProjectionXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="DerivedRoleProjection"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="derivedRoleProjection">
        /// The subject <see cref="DerivedRoleProjection"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(DerivedRoleProjection derivedRoleProjection, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(derivedRoleProjection, reader, modelThings);

            derivedRoleProjection.ProjectedRole = reader.GetAttribute("ref");
            derivedRoleProjection.IsAutomatic = this.ReadBooleanAttribute(reader, "IsAutomatic", derivedRoleProjection.IsAutomatic);

            this.ReadChildElements(reader, element => this.ReadElement(derivedRoleProjection, element, modelThings));
        }

        /// <summary>
        /// Reads a child element of a <see cref="DerivedRoleProjection"/>
        /// </summary>
        /// <param name="derivedRoleProjection">
        /// The <see cref="DerivedRoleProjection"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadElement(DerivedRoleProjection derivedRoleProjection, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "DerivationSource":
                    var source = new PathSourceXmlReader(this.UnknownContentHandler).Read(derivedRoleProjection.Id, reader, modelThings, "PathRoot", "PathedRole", "CalculatedValue", "Constant");
                    derivedRoleProjection.ProjectedFromPathRoot = source.PathRoot;
                    derivedRoleProjection.ProjectedFromPathedRole = source.PathedRole;
                    derivedRoleProjection.ProjectedFromCalculatedValue = source.CalculatedValue;
                    derivedRoleProjection.ProjectedFromConstant = source.Constant;
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }
    }
}
