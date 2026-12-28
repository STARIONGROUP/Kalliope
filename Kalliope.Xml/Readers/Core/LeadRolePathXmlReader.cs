// -------------------------------------------------------------------------------------------------
// <copyright file="LeadRolePathXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="LeadRolePathXmlReader"/> is to deserialize a <see cref="LeadRolePath"/>
    /// from an .orm XML file
    /// </summary>
    public class LeadRolePathXmlReader : RolePathXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LeadRolePathXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public LeadRolePathXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads a child element of a <see cref="LeadRolePath"/>
        /// </summary>
        /// <param name="rolePath">
        /// The <see cref="LeadRolePath"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        protected override void ReadElement(RolePath rolePath, XmlReader reader, List<ModelThing> modelThings)
        {
            var leadRolePath = (LeadRolePath)rolePath;

            switch (reader.LocalName)
            {
                case "ObjectUnifiers":
                    this.ReadContainedElements(reader, "ObjectUnifier", element =>
                    {
                        var pathObjectUnifier = new PathObjectUnifier();
                        var pathObjectUnifierXmlReader = new PathObjectUnifierXmlReader(this.UnknownContentHandler);
                        pathObjectUnifierXmlReader.ReadXml(pathObjectUnifier, element, modelThings);
                        pathObjectUnifier.Container = leadRolePath.Id;
                        leadRolePath.ObjectUnifiers.Add(pathObjectUnifier.Id);
                    });
                    break;
                case "SubqueryParameterInputs":
                    this.ReadContainedElements(reader, "SubqueryParameterInputsFor", element =>
                    {
                        var subqueryParameterInputs = new SubqueryParameterInputs();
                        var subqueryParameterInputsXmlReader = new SubqueryParameterInputsXmlReader(this.UnknownContentHandler);
                        subqueryParameterInputsXmlReader.ReadXml(subqueryParameterInputs, element, modelThings);
                        subqueryParameterInputs.Container = leadRolePath.Id;
                        leadRolePath.SubqueryParameterInputs.Add(subqueryParameterInputs.Id);
                    });
                    break;
                case "CalculatedValues":
                    this.ReadCalculatedValues(leadRolePath, reader, modelThings);
                    break;
                case "Conditions":
                    this.ReadReferences(reader, "CalculatedCondition", leadRolePath.CalculatedConditions);
                    break;
                case "Notes":
                    leadRolePath.Note = this.ReadNotes(leadRolePath, reader, modelThings);
                    break;
                default:
                    base.ReadElement(rolePath, reader, modelThings);
                    break;
            }
        }

        /// <summary>
        /// Reads the <see cref="CalculatedPathValue"/>s of a <see cref="LeadRolePath"/>
        /// </summary>
        /// <param name="leadRolePath">
        /// The <see cref="LeadRolePath"/> to which the <see cref="CalculatedPathValue"/>s belong
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that contains the list
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        internal void ReadCalculatedValues(LeadRolePath leadRolePath, XmlReader reader, List<ModelThing> modelThings)
        {
            this.ReadContainedElements(reader, "CalculatedValue", element =>
            {
                var calculatedPathValue = new CalculatedPathValue();
                var calculatedPathValueXmlReader = new CalculatedPathValueXmlReader(this.UnknownContentHandler);
                calculatedPathValueXmlReader.ReadXml(calculatedPathValue, element, modelThings);
                calculatedPathValue.Container = leadRolePath.Id;
                leadRolePath.CalculatedValues.Add(calculatedPathValue.Id);
            });
        }
    }
}
