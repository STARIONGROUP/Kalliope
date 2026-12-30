// -------------------------------------------------------------------------------------------------
// <copyright file="OrmRootXmlReader.cs" company="Starion Group S.A.">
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
    using System;
    using System.Collections.Generic;
    using System.Xml;

    using Kalliope.DTO;

    /// <summary>
    /// The purpose of the <see cref="OrmRootXmlReader"/> is to read the contents of the
    /// <see cref="OrmRoot"/> XML element
    /// </summary>
    public class OrmRootXmlReader
    {
        /// <summary>
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </summary>
        private readonly UnknownContentHandler unknownContentHandler;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrmRootXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public OrmRootXmlReader(UnknownContentHandler unknownContentHandler)
        {
            this.unknownContentHandler = unknownContentHandler ?? throw new ArgumentNullException(nameof(unknownContentHandler));
        }

        /// <summary>
        /// Generates a <see cref="OrmRoot"/> object from its XML representation.
        /// </summary>
        /// <param name="ormRoot">
        /// The subject <see cref="OrmRoot"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// an instance of <see cref="XmlReader"/>
        /// </param>
        /// <param name="modelThings">
        /// The <see cref="List{ModelThing}"/> to which the read <see cref="ModelThing"/> are added
        /// </param>
        public void ReadXml(OrmRoot ormRoot, XmlReader reader, List<ModelThing> modelThings)
        {
            if (modelThings == null)
            {
                throw new ArgumentNullException(nameof(modelThings), $"The {nameof(modelThings)} may not be null");
            }

            OrmModelXmlReader ormModelXmlReader = null;

            while (reader.Read())
            {
                if (reader.MoveToContent() == XmlNodeType.Element)
                {
                    var localName = reader.LocalName;

                    switch (localName)
                    {
                        case "ORMModel":
                            OrmFormatVerifier.VerifyModel(reader.NamespaceURI);

                            using (var ormModelSubtree = reader.ReadSubtree())
                            {
                                ormModelSubtree.MoveToContent();
                                var ormModel = new OrmModel();
                                ormModelXmlReader = new OrmModelXmlReader(this.unknownContentHandler);
                                ormModelXmlReader.ReadXml(ormModel, ormModelSubtree, modelThings);
                                ormRoot.Model = ormModel.Id;
                            }
                            break;
                        case "NameGenerator":
                            using (var nameGeneratorSubtree = reader.ReadSubtree())
                            {
                                nameGeneratorSubtree.MoveToContent();
                                var nameGenerator = new NameGenerator();
                                var nameGeneratorXmlReader = new NameGeneratorXmlReader(this.unknownContentHandler);
                                nameGeneratorXmlReader.ReadXml(nameGenerator, nameGeneratorSubtree, modelThings);
                                ormRoot.NameGenerator = nameGenerator.Id;
                            }
                            break;
                        case "GenerationState":
                            using (var generationStateSubTree = reader.ReadSubtree())
                            {
                                generationStateSubTree.MoveToContent();
                                var generationState = new GenerationState();
                                var generationStateXmlReader = new GenerationStateXmlReader(this.unknownContentHandler);
                                generationStateXmlReader.ReadXml(generationState, generationStateSubTree, modelThings);
                                ormRoot.GenerationState = generationState.Id;
                            }
                            break;
                        case "DisplayState":
                            using (var displayStateSubTree = reader.ReadSubtree())
                            {
                                displayStateSubTree.MoveToContent();
                                var displayState = new DisplayState();
                                var displayStateXmlReader = new DisplayStateXmlReader(this.unknownContentHandler);
                                displayStateXmlReader.ReadXml(displayState, displayStateSubTree, modelThings);
                                ormRoot.DisplayState = displayState.Id;
                            }
                            break;
                        case "ORMDiagram":
                            using (var diagramSubtree = reader.ReadSubtree())
                            {
                                diagramSubtree.MoveToContent();
                                var ormDiagram = new OrmDiagram();
                                var ormDiagramXmlReader = new OrmDiagramXmlReader(this.unknownContentHandler);
                                ormDiagramXmlReader.ReadXml(ormDiagram, diagramSubtree, modelThings);
                                ormRoot.Diagrams.Add(ormDiagram.Id);
                            }
                            break;
                        case "CustomPropertyGroup":
                            using (var customPropertyGroupSubtree = reader.ReadSubtree())
                            {
                                customPropertyGroupSubtree.MoveToContent();
                                var customPropertyGroup = new CustomPropertyGroup();
                                var customPropertyGroupXmlReader = new CustomPropertyGroupXmlReader(this.unknownContentHandler);
                                customPropertyGroupXmlReader.ReadXml(customPropertyGroup, customPropertyGroupSubtree, modelThings);
                                ormRoot.CustomPropertyGroups.Add(customPropertyGroup.Id);
                            }
                            break;
                        case "Grouping":
                            using (var groupingSubtree = reader.ReadSubtree())
                            {
                                groupingSubtree.MoveToContent();
                                var elementGroupingSet = new ElementGroupingSet();
                                var elementGroupingSetXmlReader = new ElementGroupingSetXmlReader(this.unknownContentHandler);
                                elementGroupingSetXmlReader.ReadXml(elementGroupingSet, groupingSubtree, modelThings);
                                ormRoot.GroupingSet = elementGroupingSet.Id;
                            }
                            break;
                        case "ElementOrganizations":
                            using (var elementOrganizationsSubtree = reader.ReadSubtree())
                            {
                                elementOrganizationsSubtree.MoveToContent();
                                var elementOrganizations = new ElementOrganizations();
                                var elementOrganizationsXmlReader = new ElementOrganizationsXmlReader(this.unknownContentHandler);
                                elementOrganizationsXmlReader.ReadXml(elementOrganizations, elementOrganizationsSubtree, modelThings);
                                ormRoot.ElementOrganizations = elementOrganizations.Id;
                            }
                            break;
                        default:
                            this.unknownContentHandler.Handle(reader);
                            break;
                    }
                }
            }

            // an error can refer to an element that is not part of the model, such as a group
            ormModelXmlReader?.ResolveModelErrors(modelThings);
        }
    }
}
