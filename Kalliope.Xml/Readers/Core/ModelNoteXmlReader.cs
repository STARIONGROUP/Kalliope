// -------------------------------------------------------------------------------------------------
// <copyright file="ModelNoteXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ModelNoteXmlReader"/> is to deserialize a <see cref="ModelNote"/>
    /// from an .orm XML file
    /// </summary>
    public class ModelNoteXmlReader : NoteXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ModelNoteXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public ModelNoteXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="ModelNote"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="modelNote">
        /// The subject <see cref="ModelNote"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(ModelNote modelNote, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(modelNote, reader, modelThings);
        }

        /// <summary>
        /// Reads a child element of a <see cref="ModelNote"/>
        /// </summary>
        /// <param name="note">
        /// The <see cref="ModelNote"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        protected override void ReadElement(Note note, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "ReferencedBy":
                    this.ReadChildElements(reader, element => this.ReadReferencedElement((ModelNote)note, element));
                    break;
                default:
                    base.ReadElement(note, reader, modelThings);
                    break;
            }
        }

        /// <summary>
        /// Reads the reference to an element that is discussed by a <see cref="ModelNote"/>
        /// </summary>
        /// <param name="modelNote">
        /// The <see cref="ModelNote"/> that discusses the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the reference
        /// </param>
        private void ReadReferencedElement(ModelNote modelNote, XmlReader reader)
        {
            List<string> references;

            switch (reader.LocalName)
            {
                case "FactType":
                    references = modelNote.FactTypes;
                    break;
                case "ObjectType":
                    references = modelNote.ObjectTypes;
                    break;
                case "SetConstraint":
                    references = modelNote.SetConstraints;
                    break;
                case "SetComparisonConstraint":
                    references = modelNote.SetComparisonConstraints;
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    return;
            }

            var reference = this.ReadReference(reader);
            AddReference(references, reference);
            AddReference(modelNote.Elements, reference);
        }
    }
}
