// -------------------------------------------------------------------------------------------------
// <copyright file="ConstraintRoleProjectionXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ConstraintRoleProjectionXmlReader"/> is to deserialize a <see cref="ConstraintRoleProjection"/>
    /// from an .orm XML file
    /// </summary>
    public class ConstraintRoleProjectionXmlReader : OrmModelElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConstraintRoleProjectionXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public ConstraintRoleProjectionXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="ConstraintRoleProjection"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="constraintRoleProjection">
        /// The subject <see cref="ConstraintRoleProjection"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(ConstraintRoleProjection constraintRoleProjection, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(constraintRoleProjection, reader, modelThings);

            constraintRoleProjection.ProjectedConstraintRole = reader.GetAttribute("ref");
            constraintRoleProjection.IsAutomatic = this.ReadBooleanAttribute(reader, "IsAutomatic", constraintRoleProjection.IsAutomatic);

            this.ReadChildElements(reader, element => this.ReadElement(constraintRoleProjection, element, modelThings));
        }

        /// <summary>
        /// Reads a child element of a <see cref="ConstraintRoleProjection"/>
        /// </summary>
        /// <param name="constraintRoleProjection">
        /// The <see cref="ConstraintRoleProjection"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadElement(ConstraintRoleProjection constraintRoleProjection, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "ProjectedFrom":
                    var source = new PathSourceXmlReader(this.UnknownContentHandler).Read(constraintRoleProjection.Id, reader, modelThings, "PathRoot", "PathedRole", "CalculatedValue", "Constant");
                    constraintRoleProjection.ProjectedFromPathRoot = source.PathRoot;
                    constraintRoleProjection.ProjectedFromPathedRole = source.PathedRole;
                    constraintRoleProjection.ProjectedFromCalculatedValue = source.CalculatedValue;
                    constraintRoleProjection.ProjectedFromConstant = source.Constant;
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }
    }
}
