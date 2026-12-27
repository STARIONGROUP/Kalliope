// -------------------------------------------------------------------------------------------------
// <copyright file="SetConstraintXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="SetConstraintXmlReader"/> is to deserialize a <see cref="SetConstraint"/>
    /// from an .orm XML file
    /// </summary>
    public abstract class SetConstraintXmlReader : ConstraintRoleSequenceXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SetConstraintXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        protected SetConstraintXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="SetConstraint"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="setConstraint">
        /// The subject <see cref="SetConstraint"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(SetConstraint setConstraint, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(setConstraint, reader, modelThings);
        }

        /// <summary>
        /// Reads <see cref="Role"/> sequences from the .orm file
        /// </summary>
        /// <param name="setConstraint">
        /// The <see cref="SetConstraint"/> that contains the <see cref="Role"/>s
        /// </param>
        /// <param name="reader">
        /// an instance of <see cref="XmlReader"/> used to read the .orm file
        /// </param>
        protected void ReadRoleSequences(SetConstraint setConstraint, XmlReader reader, List<ModelThing> modelThings)
        {
            while (reader.Read())
            {
                if (reader.MoveToContent() == XmlNodeType.Element)
                {
                    var localName = reader.LocalName;

                    switch (localName)
                    {
                        case "Role":
                            using (var roleProxySubTree = reader.ReadSubtree())
                            {
                                roleProxySubTree.MoveToContent();
                                var roleProxy = new RoleProxy();
                                var roleProxyXmlReader = new RoleProxyXmlReader(this.UnknownContentHandler);
                                roleProxyXmlReader.ReadXml(roleProxy, roleProxySubTree, modelThings);
                                roleProxy.Container = setConstraint.Id;

                                // the id is optional in the ORM2 schema
                                if (string.IsNullOrEmpty(roleProxy.Id))
                                {
                                    roleProxy.Id = $"{setConstraint.Id}:{setConstraint.Roles.Count}:{roleProxy.TargetRole}";
                                }

                                setConstraint.Roles.Add(roleProxy.Id);
                            }
                            break;
                        case "JoinRule":
                            using (var joinRuleSubtree = reader.ReadSubtree())
                            {
                                joinRuleSubtree.MoveToContent();
                                this.ReadJoinRules(setConstraint, joinRuleSubtree, modelThings);
                            }
                            break;
                        default:
                            this.UnknownContentHandler.Handle(reader);
                            break;
                    }

                }
            }
        }

		/// <summary>
		/// Reads <see cref="ConstraintRoleSequenceJoinPath"/> sequences from the .orm file
		/// </summary>
		/// <param name="setConstraint">
		/// The <see cref="SetConstraint"/> that contains the <see cref="ConstraintRoleSequenceJoinPath"/>s
		/// </param>
		/// <param name="reader">
		/// an instance of <see cref="XmlReader"/> used to read the .orm file
		/// </param>
		private void ReadJoinRules(SetConstraint setConstraint, XmlReader reader, List<ModelThing> modelThings)
        {
            while (reader.Read())
            {
                if (reader.MoveToContent() == XmlNodeType.Element)
                {
                    var localName = reader.LocalName;

                    switch (localName)
                    {
                        case "JoinPath":
                            using (var joinPathSubTree = reader.ReadSubtree())
                            {
                                joinPathSubTree.MoveToContent();
                                var constraintRoleSequenceJoinPath = new ConstraintRoleSequenceJoinPath();
                                var constraintRoleSequenceJoinPathXmlReader = new ConstraintRoleSequenceJoinPathXmlReader(this.UnknownContentHandler);
                                constraintRoleSequenceJoinPathXmlReader.ReadXml(constraintRoleSequenceJoinPath, joinPathSubTree, modelThings);
                                constraintRoleSequenceJoinPath.Container = setConstraint.Id;
                                setConstraint.JoinPath = constraintRoleSequenceJoinPath.Id;
                            }
                            break;
                        default:
                            this.UnknownContentHandler.Handle(reader);
                            break;
                    }
                }
            }
        }
    }
}
