// -------------------------------------------------------------------------------------------------
// <copyright file="QueryBaseXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="QueryBaseXmlReader"/> is to deserialize a <see cref="QueryBase"/>
    /// from an .orm XML file
    /// </summary>
    public abstract class QueryBaseXmlReader : FactTypeXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="QueryBaseXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        protected QueryBaseXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="QueryBase"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="queryBase">
        /// The subject <see cref="QueryBase"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(QueryBase queryBase, XmlReader reader, List<ModelThing> modelThings)
        {
            var signature = reader.GetAttribute("_Signature");

            base.ReadXml(queryBase, reader, modelThings);

            queryBase.Name = signature;
        }

        /// <summary>
        /// Reads a child element of a <see cref="QueryBase"/>
        /// </summary>
        /// <param name="factType">
        /// The <see cref="QueryBase"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        protected override void ReadElement(FactType factType, XmlReader reader, List<ModelThing> modelThings)
        {
            var queryBase = (QueryBase)factType;

            switch (reader.LocalName)
            {
                case "QueryRoles":
                    using (var subtree = reader.ReadSubtree())
                    {
                        subtree.MoveToContent();
                        this.ReadFactRoles(queryBase, subtree, modelThings);
                    }
                    break;
                case "DerivationRule":
                    using (var subtree = reader.ReadSubtree())
                    {
                        subtree.MoveToContent();
                        var queryDerivationRule = new QueryDerivationRule();
                        var queryDerivationRuleXmlReader = new QueryDerivationRuleXmlReader(this.UnknownContentHandler);
                        queryDerivationRuleXmlReader.ReadXml(queryDerivationRule, queryBase, subtree, modelThings);
                        queryBase.QueryDerivationRule = queryDerivationRule.Id;
                    }
                    break;
                case "QueryParameters":
                    this.ReadContainedElements(reader, "QueryParameter", element =>
                    {
                        var queryParameter = new QueryParameter();
                        var queryParameterXmlReader = new QueryParameterXmlReader(this.UnknownContentHandler);
                        queryParameterXmlReader.ReadXml(queryParameter, element, modelThings);
                        queryParameter.Container = queryBase.Id;
                        queryBase.Parameters.Add(queryParameter.Id);
                    });
                    break;
                default:
                    base.ReadElement(factType, reader, modelThings);
                    break;
            }
        }
    }
}
