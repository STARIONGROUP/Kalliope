// -------------------------------------------------------------------------------------------------
// <copyright file="ConstraintRoleSequenceXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ConstraintRoleSequenceXmlReader"/> is to deserialize a <see cref="ConstraintRoleSequence"/>
    /// from an .orm XML file
    /// </summary>
    public abstract class ConstraintRoleSequenceXmlReader : OrmNamedElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConstraintRoleSequenceXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        protected ConstraintRoleSequenceXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="ConstraintRoleSequence"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="constraintRoleSequence">
        /// The subject <see cref="ConstraintRoleSequence"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(ConstraintRoleSequence constraintRoleSequence, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(constraintRoleSequence, reader, modelThings);
        }

        /// <summary>
        /// Reads an element of a role sequence, which is a constrained role or the rule that joins the roles
        /// </summary>
        /// <param name="constraintRoleSequence">
        /// The <see cref="ConstraintRoleSequence"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        protected void ReadRoleSequenceElement(ConstraintRoleSequence constraintRoleSequence, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "Role":
                    using (var roleProxySubtree = reader.ReadSubtree())
                    {
                        roleProxySubtree.MoveToContent();
                        var roleProxy = new RoleProxy();
                        var roleProxyXmlReader = new RoleProxyXmlReader(this.UnknownContentHandler);
                        roleProxyXmlReader.ReadXml(roleProxy, roleProxySubtree, modelThings);
                        roleProxy.Container = constraintRoleSequence.Id;

                        // the id is optional in the ORM2 schema
                        if (string.IsNullOrEmpty(roleProxy.Id))
                        {
                            roleProxy.Id = $"{constraintRoleSequence.Id}:{constraintRoleSequence.Roles.Count}:{roleProxy.TargetRole}";
                        }

                        constraintRoleSequence.Roles.Add(roleProxy.Id);
                    }
                    break;
                case "JoinRule":
                    this.ReadJoinRule(constraintRoleSequence, reader, modelThings);
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }

        /// <summary>
        /// Reads the rule that joins the roles of a role sequence
        /// </summary>
        /// <param name="constraintRoleSequence">
        /// The <see cref="ConstraintRoleSequence"/> that contains the join rule
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadJoinRule(ConstraintRoleSequence constraintRoleSequence, XmlReader reader, List<ModelThing> modelThings)
        {
            using (var subtree = reader.ReadSubtree())
            {
                subtree.MoveToContent();

                while (subtree.Read())
                {
                    if (subtree.MoveToContent() == XmlNodeType.Element)
                    {
                        switch (subtree.LocalName)
                        {
                            case "JoinPath":
                                using (var constraintRoleSequenceJoinPathSubtree = subtree.ReadSubtree())
                                {
                                    constraintRoleSequenceJoinPathSubtree.MoveToContent();
                                    var constraintRoleSequenceJoinPath = new ConstraintRoleSequenceJoinPath();
                                    var constraintRoleSequenceJoinPathXmlReader = new ConstraintRoleSequenceJoinPathXmlReader(this.UnknownContentHandler);
                                    constraintRoleSequenceJoinPathXmlReader.ReadXml(constraintRoleSequenceJoinPath, constraintRoleSequenceJoinPathSubtree, modelThings);
                                    constraintRoleSequenceJoinPath.Container = constraintRoleSequence.Id;
                                    constraintRoleSequence.JoinPath = constraintRoleSequenceJoinPath.Id;
                                }
                                break;
                            default:
                                this.UnknownContentHandler.Handle(subtree);
                                break;
                        }
                    }
                }
            }
        }
    }
}
