// -------------------------------------------------------------------------------------------------
// <copyright file="OrmModelElementXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="OrmModelElementXmlReader"/> is to read properties of the <see cref="OrmModelElement"/>
    /// </summary>
    public abstract class OrmModelElementXmlReader : ModelThingXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OrmModelElementXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        protected OrmModelElementXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="OrmModelElement"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="ormModelElement">
        /// The subject <see cref="ModelThing"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(OrmModelElement ormModelElement, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(ormModelElement, reader, modelThings);

            ormModelElement.Id = reader.GetAttribute("id");
        }

        /// <summary>
        /// Reads the <see cref="Definition"/> that is contained by an element
        /// </summary>
        /// <param name="ormModelElement">
        /// The <see cref="OrmModelElement"/> that contains the <see cref="Definition"/>
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        /// <returns>
        /// The identifier of the <see cref="Definition"/>, or null when there is none
        /// </returns>
        protected string ReadDefinitions(OrmModelElement ormModelElement, XmlReader reader, List<ModelThing> modelThings)
        {
            string id = null;

            using (var subtree = reader.ReadSubtree())
            {
                subtree.MoveToContent();

                while (subtree.Read())
                {
                    if (subtree.MoveToContent() == XmlNodeType.Element)
                    {
                        switch (subtree.LocalName)
                        {
                            case "Definition":
                                using (var definitionSubtree = subtree.ReadSubtree())
                                {
                                    definitionSubtree.MoveToContent();
                                    var definition = new Definition();
                                    var definitionXmlReader = new DefinitionXmlReader(this.UnknownContentHandler);
                                    definitionXmlReader.ReadXml(definition, definitionSubtree, modelThings);
                                    definition.Container = ormModelElement.Id;
                                    id = definition.Id;
                                }
                                break;
                            default:
                                this.UnknownContentHandler.Handle(subtree);
                                break;
                        }
                    }
                }
            }

            return id;
        }

        /// <summary>
        /// Reads the <see cref="Note"/> that is contained by an element
        /// </summary>
        /// <param name="ormModelElement">
        /// The <see cref="OrmModelElement"/> that contains the <see cref="Note"/>
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        /// <returns>
        /// The identifier of the <see cref="Note"/>, or null when there is none
        /// </returns>
        protected string ReadNotes(OrmModelElement ormModelElement, XmlReader reader, List<ModelThing> modelThings)
        {
            string id = null;

            using (var subtree = reader.ReadSubtree())
            {
                subtree.MoveToContent();

                while (subtree.Read())
                {
                    if (subtree.MoveToContent() == XmlNodeType.Element)
                    {
                        switch (subtree.LocalName)
                        {
                            case "Note":
                                using (var noteSubtree = subtree.ReadSubtree())
                                {
                                    noteSubtree.MoveToContent();
                                    var note = new Note();
                                    var noteXmlReader = new NoteXmlReader(this.UnknownContentHandler);
                                    noteXmlReader.ReadXml(note, noteSubtree, modelThings);
                                    note.Container = ormModelElement.Id;
                                    id = note.Id;
                                }
                                break;
                            default:
                                this.UnknownContentHandler.Handle(subtree);
                                break;
                        }
                    }
                }
            }

            return id;
        }

        /// <summary>
        /// Reads the <see cref="CustomProperty"/>s that are contained by an element
        /// </summary>
        /// <param name="ormModelElement">
        /// The <see cref="OrmModelElement"/> that contains the <see cref="CustomProperty"/>s
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        protected void ReadExtensions(OrmModelElement ormModelElement, XmlReader reader, List<ModelThing> modelThings)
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
                            case "CustomProperty":
                                using (var customPropertySubtree = subtree.ReadSubtree())
                                {
                                    customPropertySubtree.MoveToContent();
                                    var customProperty = new CustomProperty();
                                    var customPropertyXmlReader = new CustomPropertyXmlReader(this.UnknownContentHandler);
                                    customPropertyXmlReader.ReadXml(customProperty, customPropertySubtree, modelThings);
                                    customProperty.Container = ormModelElement.Id;
                                    ormModelElement.Extensions.Add(customProperty.Id);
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
