// -------------------------------------------------------------------------------------------------
// <copyright file="RolePathXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="RolePathXmlReader"/> is to deserialize a <see cref="RolePath"/>
    /// from an .orm XML file
    /// </summary>
    public abstract class RolePathXmlReader : OrmModelElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RolePathXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        protected RolePathXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="RolePath"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="rolePath">
        /// The subject <see cref="RolePath"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(RolePath rolePath, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(rolePath, reader, modelThings);

            rolePath.SplitIsNegated = this.ReadBooleanAttribute(reader, "SplitIsNegated", rolePath.SplitIsNegated);
            rolePath.SplitCombinationOperator = this.ReadEnumAttribute(reader, "SplitCombinationOperator", rolePath.SplitCombinationOperator);

            this.ReadChildElements(reader, element => this.ReadElement(rolePath, element, modelThings));
        }

        /// <summary>
        /// Reads a child element of a <see cref="RolePath"/>
        /// </summary>
        /// <param name="rolePath">
        /// The <see cref="RolePath"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        protected virtual void ReadElement(RolePath rolePath, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "RootObjectType":
                    using (var subtree = reader.ReadSubtree())
                    {
                        subtree.MoveToContent();
                        var rolePathObjectTypeRoot = new RolePathObjectTypeRoot();
                        var rolePathObjectTypeRootXmlReader = new RolePathObjectTypeRootXmlReader(this.UnknownContentHandler);
                        rolePathObjectTypeRootXmlReader.ReadXml(rolePathObjectTypeRoot, rolePath, subtree, modelThings);
                        rolePathObjectTypeRoot.Container = rolePath.Id;
                        rolePath.PathRoot = rolePathObjectTypeRoot.Id;
                        rolePath.RootObjectType = rolePathObjectTypeRoot.RootObjectType;
                    }
                    break;
                case "PathedRoles":
                    this.ReadContainedElements(reader, "PathedRole", element =>
                    {
                        var pathedRole = new PathedRole();
                        var pathedRoleXmlReader = new PathedRoleXmlReader(this.UnknownContentHandler);
                        pathedRoleXmlReader.ReadXml(pathedRole, element, modelThings);
                        pathedRole.Container = rolePath.Id;
                        rolePath.PathedRoles.Add(pathedRole.Id);
                    });
                    break;
                case "SubPaths":
                    this.ReadContainedElements(reader, "SubPath", element =>
                    {
                        var roleSubPath = new RoleSubPath();
                        var roleSubPathXmlReader = new RoleSubPathXmlReader(this.UnknownContentHandler);
                        roleSubPathXmlReader.ReadXml(roleSubPath, element, modelThings);
                        roleSubPath.Container = rolePath.Id;
                        rolePath.SubPaths.Add(roleSubPath.Id);
                    });
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }
    }
}
