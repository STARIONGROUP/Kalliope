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

            setConstraint.Modality = this.ReadEnumAttribute(reader, "Modality", setConstraint.Modality);

            while (reader.Read())
            {
                if (reader.MoveToContent() == XmlNodeType.Element)
                {
                    this.ReadElement(setConstraint, reader, modelThings);
                }
            }
        }

        /// <summary>
        /// Reads an element that is contained by the <see cref="SetConstraint"/>
        /// </summary>
        /// <param name="setConstraint">
        /// The <see cref="SetConstraint"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        protected virtual void ReadElement(SetConstraint setConstraint, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "Definitions":
                    setConstraint.Definition = this.ReadDefinitions(setConstraint, reader, modelThings);
                    break;
                case "Notes":
                    setConstraint.Note = this.ReadNotes(setConstraint, reader, modelThings);
                    break;
                case "RoleSequence":
                    this.ReadRoleSequence(setConstraint, reader, modelThings);
                    break;
                case "Extensions":
                    this.ReadExtensions(setConstraint, reader, modelThings);
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }

        /// <summary>
        /// Reads the role sequence of the <see cref="SetConstraint"/>, which has no identifier of its own
        /// </summary>
        /// <param name="setConstraint">
        /// The <see cref="SetConstraint"/> that contains the role sequence
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadRoleSequence(SetConstraint setConstraint, XmlReader reader, List<ModelThing> modelThings)
        {
            using (var subtree = reader.ReadSubtree())
            {
                subtree.MoveToContent();

                while (subtree.Read())
                {
                    if (subtree.MoveToContent() == XmlNodeType.Element)
                    {
                        this.ReadRoleSequenceElement(setConstraint, subtree, modelThings);
                    }
                }
            }
        }
    }
}
