// -------------------------------------------------------------------------------------------------
// <copyright file="QueryDerivationRuleXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="QueryDerivationRuleXmlReader"/> is to deserialize a <see cref="QueryDerivationRule"/>
    /// from an .orm XML file
    /// </summary>
    public class QueryDerivationRuleXmlReader : OrmModelElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDerivationRuleXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public QueryDerivationRuleXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="QueryDerivationRule"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="queryDerivationRule">
        /// The subject <see cref="QueryDerivationRule"/> that is to be deserialized
        /// </param>
        /// <param name="query">
        /// The <see cref="QueryBase"/> that contains the <see cref="QueryDerivationRule"/>
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(QueryDerivationRule queryDerivationRule, QueryBase query, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(queryDerivationRule, reader, modelThings);

            // the rule has no id in the file
            queryDerivationRule.Id = $"{query.Id}:QueryDerivationRule";
            queryDerivationRule.Container = query.Id;

            this.ReadChildElements(reader, element => this.ReadElement(queryDerivationRule, element, modelThings));
        }

        /// <summary>
        /// Reads a child element of a <see cref="QueryDerivationRule"/>
        /// </summary>
        /// <param name="queryDerivationRule">
        /// The <see cref="QueryDerivationRule"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadElement(QueryDerivationRule queryDerivationRule, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "QueryDerivationPath":
                    using (var subtree = reader.ReadSubtree())
                    {
                        subtree.MoveToContent();
                        var queryDerivationPath = new QueryDerivationPath();
                        var queryDerivationPathXmlReader = new QueryDerivationPathXmlReader(this.UnknownContentHandler);
                        queryDerivationPathXmlReader.ReadXml(queryDerivationPath, subtree, modelThings);
                        queryDerivationPath.Container = queryDerivationRule.Id;
                        queryDerivationRule.QueryDerivationPath = queryDerivationPath.Id;
                    }
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }
    }
}
