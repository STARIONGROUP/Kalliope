// -------------------------------------------------------------------------------------------------
// <copyright file="ConstraintRoleSequenceJoinPathXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ConstraintRoleSequenceJoinPathXmlReader"/> is to deserialize a <see cref="ConstraintRoleSequenceJoinPath"/>
    /// from an .orm XML file
    /// </summary>
    public class ConstraintRoleSequenceJoinPathXmlReader : RolePathOwnerXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConstraintRoleSequenceJoinPathXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public ConstraintRoleSequenceJoinPathXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="ConstraintRoleSequenceJoinPath"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="constraintRoleSequenceJoinPath">
        /// The subject <see cref="ConstraintRoleSequenceJoinPath"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(ConstraintRoleSequenceJoinPath constraintRoleSequenceJoinPath, XmlReader reader, List<ModelThing> modelThings)
        {
            constraintRoleSequenceJoinPath.IsAutomatic = this.ReadBooleanAttribute(reader, "IsAutomatic", constraintRoleSequenceJoinPath.IsAutomatic);

            base.ReadXml(constraintRoleSequenceJoinPath, reader, modelThings);
        }

        /// <summary>
        /// Reads a child element of a <see cref="ConstraintRoleSequenceJoinPath"/>
        /// </summary>
        /// <param name="rolePathOwner">
        /// The <see cref="ConstraintRoleSequenceJoinPath"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        protected override void ReadElement(RolePathOwner rolePathOwner, XmlReader reader, List<ModelThing> modelThings)
        {
            var constraintRoleSequenceJoinPath = (ConstraintRoleSequenceJoinPath)rolePathOwner;

            switch (reader.LocalName)
            {
                case "JoinPathProjections":
                    this.ReadContainedElements(reader, "JoinPathProjection", element =>
                    {
                        var constraintRoleSequenceJoinPathProjection = new ConstraintRoleSequenceJoinPathProjection();
                        var constraintRoleSequenceJoinPathProjectionXmlReader = new ConstraintRoleSequenceJoinPathProjectionXmlReader(this.UnknownContentHandler);
                        constraintRoleSequenceJoinPathProjectionXmlReader.ReadXml(constraintRoleSequenceJoinPathProjection, element, modelThings);
                        constraintRoleSequenceJoinPathProjection.Container = constraintRoleSequenceJoinPath.Id;
                        constraintRoleSequenceJoinPath.JoinPathProjections.Add(constraintRoleSequenceJoinPathProjection.Id);
                    });
                    break;
                default:
                    base.ReadElement(rolePathOwner, reader, modelThings);
                    break;
            }
        }
    }
}
