// -------------------------------------------------------------------------------------------------
// <copyright file="SetComparisonConstraintXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="SetComparisonConstraintXmlReader"/> is to deserialize a <see cref="SetComparisonConstraint"/>
    /// from an .orm XML file
    /// </summary>
    public abstract class SetComparisonConstraintXmlReader : OrmNamedElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SetComparisonConstraintXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        protected SetComparisonConstraintXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="SetComparisonConstraint"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="setComparisonConstraint">
        /// The subject <see cref="SetComparisonConstraint"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(SetComparisonConstraint setComparisonConstraint, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(setComparisonConstraint, reader, modelThings);

            setComparisonConstraint.Modality = this.ReadEnumAttribute(reader, "Modality", setComparisonConstraint.Modality);

            while (reader.Read())
            {
                if (reader.MoveToContent() == XmlNodeType.Element)
                {
                    this.ReadElement(setComparisonConstraint, reader, modelThings);
                }
            }
        }

        /// <summary>
        /// Reads an element that is contained by the <see cref="SetComparisonConstraint"/>
        /// </summary>
        /// <param name="setComparisonConstraint">
        /// The <see cref="SetComparisonConstraint"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        protected virtual void ReadElement(SetComparisonConstraint setComparisonConstraint, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "Definitions":
                    setComparisonConstraint.Definition = this.ReadDefinitions(setComparisonConstraint, reader, modelThings);
                    break;
                case "Notes":
                    setComparisonConstraint.Note = this.ReadNotes(setComparisonConstraint, reader, modelThings);
                    break;
                case "RoleSequences":
                    this.ReadRoleSequences(setComparisonConstraint, reader, modelThings);
                    break;
                case "Extensions":
                    this.ReadExtensions(setComparisonConstraint, reader, modelThings);
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }

        /// <summary>
        /// Reads the role sequences that the <see cref="SetComparisonConstraint"/> compares
        /// </summary>
        /// <param name="setComparisonConstraint">
        /// The <see cref="SetComparisonConstraint"/> that contains the role sequences
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadRoleSequences(SetComparisonConstraint setComparisonConstraint, XmlReader reader, List<ModelThing> modelThings)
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
                            case "RoleSequence":
                                using (var setComparisonConstraintRoleSequenceSubtree = subtree.ReadSubtree())
                                {
                                    setComparisonConstraintRoleSequenceSubtree.MoveToContent();
                                    var setComparisonConstraintRoleSequence = new SetComparisonConstraintRoleSequence();
                                    var setComparisonConstraintRoleSequenceXmlReader = new SetComparisonConstraintRoleSequenceXmlReader(this.UnknownContentHandler);
                                    setComparisonConstraintRoleSequenceXmlReader.ReadXml(setComparisonConstraintRoleSequence, setComparisonConstraintRoleSequenceSubtree, modelThings);
                                    setComparisonConstraintRoleSequence.Container = setComparisonConstraint.Id;
                                    setComparisonConstraint.RoleSequences.Add(setComparisonConstraintRoleSequence.Id);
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
