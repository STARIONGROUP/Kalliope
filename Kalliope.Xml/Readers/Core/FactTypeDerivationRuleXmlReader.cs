// -------------------------------------------------------------------------------------------------
// <copyright file="FactTypeDerivationRuleXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="FactTypeDerivationRuleXmlReader"/> is to deserialize a <see cref="FactTypeDerivationRule"/>
    /// from an .orm XML file
    /// </summary>
    public class FactTypeDerivationRuleXmlReader : OrmModelElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FactTypeDerivationRuleXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public FactTypeDerivationRuleXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="FactTypeDerivationRule"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="factTypeDerivationRule">
        /// The subject <see cref="FactTypeDerivationRule"/> that is to be deserialized
        /// </param>
        /// <param name="factType">
        /// The <see cref="FactType"/> that contains the <see cref="FactTypeDerivationRule"/>
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(FactTypeDerivationRule factTypeDerivationRule, FactType factType, XmlReader reader, List<ModelThing> modelThings)
        {
            factTypeDerivationRule.Container = factType.Id;
            base.ReadXml(factTypeDerivationRule, reader, modelThings);
            factTypeDerivationRule.Id = CreateId(factType, null);

            this.ReadChildElements(reader, element => this.ReadElement(factTypeDerivationRule, factType, element, modelThings));
        }

        /// <summary>
        /// Reads a child element of a <see cref="FactTypeDerivationRule"/>
        /// </summary>
        /// <param name="factTypeDerivationRule">
        /// The <see cref="FactTypeDerivationRule"/> that contains the element
        /// </param>
        /// <param name="factType">
        /// The <see cref="FactType"/> that contains the <see cref="FactTypeDerivationRule"/>
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadElement(FactTypeDerivationRule factTypeDerivationRule, FactType factType, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "DerivationExpression":
                    using (var subtree = reader.ReadSubtree())
                    {
                        subtree.MoveToContent();
                        var factTypeDerivationExpression = new FactTypeDerivationExpression();
                        var factTypeDerivationExpressionXmlReader = new FactTypeDerivationExpressionXmlReader(this.UnknownContentHandler);
                        factTypeDerivationExpressionXmlReader.ReadXml(factTypeDerivationExpression, subtree, modelThings);
                        factTypeDerivationExpression.Container = factType.Id;
                        factType.DerivationExpression = factTypeDerivationExpression.Id;
                    }
                    break;
                case "FactTypeDerivationPath":
                    using (var subtree = reader.ReadSubtree())
                    {
                        subtree.MoveToContent();
                        var factTypeDerivationPath = new FactTypeDerivationPath();
                        var factTypeDerivationPathXmlReader = new FactTypeDerivationPathXmlReader(this.UnknownContentHandler);
                        factTypeDerivationPathXmlReader.ReadXml(factTypeDerivationPath, subtree, modelThings);
                        factTypeDerivationRule.FactTypeDerivationPath = factTypeDerivationPath.Id;
                        factTypeDerivationRule.Id = CreateId(factType, factTypeDerivationPath.Id);
                        factTypeDerivationPath.Container = factTypeDerivationRule.Id;
                    }
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }

        /// <summary>
        /// Creates the unique identifier of a <see cref="FactTypeDerivationRule"/>, which has no id in the file
        /// </summary>
        /// <param name="factType">
        /// The <see cref="FactType"/> that contains the <see cref="FactTypeDerivationRule"/>
        /// </param>
        /// <param name="derivationPath">
        /// The unique identifier of the <see cref="FactTypeDerivationPath"/>, which is null when the rule has none
        /// </param>
        /// <returns>
        /// The unique identifier
        /// </returns>
        private static string CreateId(FactType factType, string derivationPath)
        {
            return $"{factType.Id}:DerivationRuleHavingPath:{derivationPath}";
        }
    }
}
