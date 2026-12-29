// -------------------------------------------------------------------------------------------------
// <copyright file="RolePathObjectTypeRootXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="RolePathObjectTypeRootXmlReader"/> is to deserialize a <see cref="RolePathObjectTypeRoot"/>
    /// from an .orm XML file
    /// </summary>
    public class RolePathObjectTypeRootXmlReader : OrmModelElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RolePathObjectTypeRootXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public RolePathObjectTypeRootXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="RolePathObjectTypeRoot"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="rolePathObjectTypeRoot">
        /// The subject <see cref="RolePathObjectTypeRoot"/> that is to be deserialized
        /// </param>
        /// <param name="rolePath">
        /// The <see cref="RolePath"/> that contains the <see cref="RolePathObjectTypeRoot"/>
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(RolePathObjectTypeRoot rolePathObjectTypeRoot, RolePath rolePath, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(rolePathObjectTypeRoot, reader, modelThings);

            rolePathObjectTypeRoot.RootObjectType = reader.GetAttribute("ref");
            rolePathObjectTypeRoot.IsNegated = this.ReadBooleanAttribute(reader, "IsNegated", rolePathObjectTypeRoot.IsNegated);
            rolePathObjectTypeRoot.DynamicRuleState = this.ReadEnumAttribute(reader, "DynamicState", rolePathObjectTypeRoot.DynamicRuleState);

            // the id is optional in the ORM2 schema
            if (string.IsNullOrEmpty(rolePathObjectTypeRoot.Id))
            {
                rolePathObjectTypeRoot.Id = $"{rolePath.Id}:PathRoot";
            }

            this.ReadChildElements(reader, element => this.ReadElement(rolePathObjectTypeRoot, element, modelThings));
        }

        /// <summary>
        /// Reads a child element of a <see cref="RolePathObjectTypeRoot"/>
        /// </summary>
        /// <param name="rolePathObjectTypeRoot">
        /// The <see cref="RolePathObjectTypeRoot"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadElement(RolePathObjectTypeRoot rolePathObjectTypeRoot, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "ValueRestriction":
                    this.ReadContainedElements(reader, "PathRootConditionValueConstraint", element =>
                    {
                        var pathConditionRootValueConstraint = new PathConditionRootValueConstraint();
                        var pathConditionRootValueConstraintXmlReader = new PathConditionRootValueConstraintXmlReader(this.UnknownContentHandler);
                        pathConditionRootValueConstraintXmlReader.ReadXml(pathConditionRootValueConstraint, element, modelThings);
                        pathConditionRootValueConstraint.Container = rolePathObjectTypeRoot.Id;
                        rolePathObjectTypeRoot.ValueConstraint = pathConditionRootValueConstraint.Id;
                    });
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }
    }
}
