// -------------------------------------------------------------------------------------------------
// <copyright file="DynamicRuleXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="DynamicRuleXmlReader"/> is to deserialize a <see cref="DynamicRule"/>
    /// from an .orm XML file
    /// </summary>
    public class DynamicRuleXmlReader : OrmNamedElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DynamicRuleXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public DynamicRuleXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="DynamicRule"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="dynamicRule">
        /// The subject <see cref="DynamicRule"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(DynamicRule dynamicRule, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(dynamicRule, reader, modelThings);

            this.ReadChildElements(reader, element => this.ReadElement(dynamicRule, element, modelThings));
        }

        /// <summary>
        /// Reads a child element of a <see cref="DynamicRule"/>
        /// </summary>
        /// <param name="dynamicRule">
        /// The subject <see cref="DynamicRule"/>
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadElement(DynamicRule dynamicRule, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "RuleDefinition":
                    this.ReadContainedElements(reader, "RolePath", element =>
                    {
                        var leadRolePath = new LeadRolePath();
                        var leadRolePathXmlReader = new LeadRolePathXmlReader(this.UnknownContentHandler);
                        leadRolePathXmlReader.ReadXml(leadRolePath, element, modelThings);
                        leadRolePath.Container = dynamicRule.Id;
                        dynamicRule.LeadRolePath = leadRolePath.Id;
                    });
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }
    }
}
