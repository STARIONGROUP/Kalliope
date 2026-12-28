// -------------------------------------------------------------------------------------------------
// <copyright file="FactTypeDerivationPathXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="FactTypeDerivationPathXmlReader"/> is to deserialize a <see cref="FactTypeDerivationPath"/>
    /// from an .orm XML file
    /// </summary>
    public class FactTypeDerivationPathXmlReader : RolePathOwnerXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FactTypeDerivationPathXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public FactTypeDerivationPathXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="FactTypeDerivationPath"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="factTypeDerivationPath">
        /// The subject <see cref="FactTypeDerivationPath"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(FactTypeDerivationPath factTypeDerivationPath, XmlReader reader, List<ModelThing> modelThings)
        {
            factTypeDerivationPath.Name = reader.GetAttribute("Name");
            factTypeDerivationPath.ExternalDerivation = this.ReadBooleanAttribute(reader, "ExternalDerivation", factTypeDerivationPath.ExternalDerivation);
            factTypeDerivationPath.SetProjection = this.ReadBooleanAttribute(reader, "SetProjection", factTypeDerivationPath.SetProjection);
            factTypeDerivationPath.DerivationCompleteness = this.ReadEnumAttribute(reader, "DerivationCompleteness", factTypeDerivationPath.DerivationCompleteness);
            factTypeDerivationPath.DerivationStorage = this.ReadEnumAttribute(reader, "DerivationStorage", factTypeDerivationPath.DerivationStorage);

            base.ReadXml(factTypeDerivationPath, reader, modelThings);
        }

        /// <summary>
        /// Reads a child element of a <see cref="FactTypeDerivationPath"/>
        /// </summary>
        /// <param name="rolePathOwner">
        /// The <see cref="FactTypeDerivationPath"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        protected override void ReadElement(RolePathOwner rolePathOwner, XmlReader reader, List<ModelThing> modelThings)
        {
            var factTypeDerivationPath = (FactTypeDerivationPath)rolePathOwner;

            switch (reader.LocalName)
            {
                case "DerivationProjections":
                    this.ReadContainedElements(reader, "DerivationProjection", element =>
                    {
                        var roleSetDerivationProjection = new RoleSetDerivationProjection();
                        var roleSetDerivationProjectionXmlReader = new RoleSetDerivationProjectionXmlReader(this.UnknownContentHandler);
                        roleSetDerivationProjectionXmlReader.ReadXml(roleSetDerivationProjection, element, modelThings);
                        roleSetDerivationProjection.Container = factTypeDerivationPath.Id;
                        factTypeDerivationPath.DerivationProjections.Add(roleSetDerivationProjection.Id);
                    });
                    break;
                case "InformalRule":
                    factTypeDerivationPath.InformalRule = this.ReadInformalRule(factTypeDerivationPath, reader, modelThings);
                    break;
                default:
                    base.ReadElement(rolePathOwner, reader, modelThings);
                    break;
            }
        }
    }
}
