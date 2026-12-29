// -------------------------------------------------------------------------------------------------
// <copyright file="PathedRoleXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="PathedRoleXmlReader"/> is to deserialize a <see cref="PathedRole"/>
    /// from an .orm XML file
    /// </summary>
    public class PathedRoleXmlReader : OrmModelElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PathedRoleXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public PathedRoleXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="PathedRole"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="pathedRole">
        /// The subject <see cref="PathedRole"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(PathedRole pathedRole, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(pathedRole, reader, modelThings);

            pathedRole.Role = reader.GetAttribute("ref");
            pathedRole.IsNegated = this.ReadBooleanAttribute(reader, "IsNegated", pathedRole.IsNegated);
            pathedRole.DynamicRuleState = this.ReadEnumAttribute(reader, "DynamicState", pathedRole.DynamicRuleState);
            pathedRole.Purpose = this.ReadEnumAttribute(reader, "Purpose", pathedRole.Purpose);

            this.ReadChildElements(reader, element => this.ReadElement(pathedRole, element, modelThings));
        }

        /// <summary>
        /// Reads a child element of a <see cref="PathedRole"/>
        /// </summary>
        /// <param name="pathedRole">
        /// The <see cref="PathedRole"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadElement(PathedRole pathedRole, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "ValueRestriction":
                    this.ReadContainedElements(reader, "PathedRoleConditionValueConstraint", element =>
                    {
                        var pathConditionRoleValueConstraint = new PathConditionRoleValueConstraint();
                        var pathConditionRoleValueConstraintXmlReader = new PathConditionRoleValueConstraintXmlReader(this.UnknownContentHandler);
                        pathConditionRoleValueConstraintXmlReader.ReadXml(pathConditionRoleValueConstraint, element, modelThings);
                        pathConditionRoleValueConstraint.Container = pathedRole.Id;
                        pathedRole.ValueConstraint = pathConditionRoleValueConstraint.Id;
                    });
                    break;
                case "CorrelatedWith":
                    pathedRole.CorrelatingParent = this.ReadReference(reader);
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }
    }
}
