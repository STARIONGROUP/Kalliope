// -------------------------------------------------------------------------------------------------
// <copyright file="ExpressionXmlReader.cs" company="Starion Group S.A.">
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
    using Kalliope.Xml.Extensions;

    /// <summary>
    /// The purpose of the <see cref="ExpressionXmlReader"/> is to deserialize a <see cref="Expression"/>
    /// from an .orm XML file
    /// </summary>
    public class ExpressionXmlReader : OrmModelElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ExpressionXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public ExpressionXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="Expression"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="expression">
        /// The subject <see cref="Expression"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(Expression expression, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(expression, reader, modelThings);

            using (var bodySubtree = reader.ReadSubtree())
            {
                bodySubtree.MoveToContent();

                while (bodySubtree.Read())
                {
                    if (bodySubtree.MoveToContent() == XmlNodeType.Element)
                    {
                        var localName = bodySubtree.LocalName;

                        switch (localName)
                        {
                            case "Body":
                                expression.Body = bodySubtree.ReadElementText();
                                break;
                            default:
                                this.UnknownContentHandler.Handle(bodySubtree);
                                break;
                        }
                    }
                }
            }
        }
    }
}
