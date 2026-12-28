// -------------------------------------------------------------------------------------------------
// <copyright file="SubtypeDerivationRuleXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="SubtypeDerivationRuleXmlReader"/> is to deserialize a <see cref="SubtypeDerivationRule"/>
    /// from an .orm XML file
    /// </summary>
    public class SubtypeDerivationRuleXmlReader : OrmModelElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SubtypeDerivationRuleXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public SubtypeDerivationRuleXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="SubtypeDerivationRule"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="subtypeDerivationRule">
        /// The subject <see cref="SubtypeDerivationRule"/> that is to be deserialized
        /// </param>
        /// <param name="objectType">
        /// The <see cref="ObjectType"/> that contains the <see cref="SubtypeDerivationRule"/>
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(SubtypeDerivationRule subtypeDerivationRule, ObjectType objectType, XmlReader reader, List<ModelThing> modelThings)
        {
            // the id is derived from the container
            subtypeDerivationRule.Container = objectType.Id;
            base.ReadXml(subtypeDerivationRule, reader, modelThings);

            this.ReadChildElements(reader, element => this.ReadElement(subtypeDerivationRule, objectType, element, modelThings));
        }

        /// <summary>
        /// Reads a child element of a <see cref="SubtypeDerivationRule"/>
        /// </summary>
        /// <param name="subtypeDerivationRule">
        /// The <see cref="SubtypeDerivationRule"/> that contains the element
        /// </param>
        /// <param name="objectType">
        /// The <see cref="ObjectType"/> that contains the <see cref="SubtypeDerivationRule"/>
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadElement(SubtypeDerivationRule subtypeDerivationRule, ObjectType objectType, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "SubtypeDerivationExpression":
                    using (var subtree = reader.ReadSubtree())
                    {
                        subtree.MoveToContent();
                        var subtypeDerivationExpression = new SubtypeDerivationExpression();
                        var subtypeDerivationExpressionXmlReader = new SubtypeDerivationExpressionXmlReader(this.UnknownContentHandler);
                        subtypeDerivationExpressionXmlReader.ReadXml(subtypeDerivationExpression, subtree, modelThings);
                        subtypeDerivationExpression.Container = objectType.Id;
                        objectType.DerivationExpression = subtypeDerivationExpression.Id;
                    }
                    break;
                case "SubtypeDerivationPath":
                    using (var subtree = reader.ReadSubtree())
                    {
                        subtree.MoveToContent();
                        var subtypeDerivationPath = new SubtypeDerivationPath();
                        var subtypeDerivationPathXmlReader = new SubtypeDerivationPathXmlReader(this.UnknownContentHandler);
                        subtypeDerivationPathXmlReader.ReadXml(subtypeDerivationPath, subtree, modelThings);
                        subtypeDerivationPath.Container = subtypeDerivationRule.Id;
                        subtypeDerivationRule.SubtypeDerivationPath = subtypeDerivationPath.Id;
                    }
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }
    }
}
