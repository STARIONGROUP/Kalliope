// -------------------------------------------------------------------------------------------------
// <copyright file="CalculatedPathValueXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="CalculatedPathValueXmlReader"/> is to deserialize a <see cref="CalculatedPathValue"/>
    /// from an .orm XML file
    /// </summary>
    public class CalculatedPathValueXmlReader : OrmModelElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CalculatedPathValueXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public CalculatedPathValueXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="CalculatedPathValue"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="calculatedPathValue">
        /// The subject <see cref="CalculatedPathValue"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(CalculatedPathValue calculatedPathValue, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(calculatedPathValue, reader, modelThings);

            calculatedPathValue.UniversalAggregationContext = this.ReadBooleanAttribute(reader, "UniversalAggregationContext", calculatedPathValue.UniversalAggregationContext);

            this.ReadChildElements(reader, element => this.ReadElement(calculatedPathValue, element, modelThings));
        }

        /// <summary>
        /// Reads a child element of a <see cref="CalculatedPathValue"/>
        /// </summary>
        /// <param name="calculatedPathValue">
        /// The <see cref="CalculatedPathValue"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadElement(CalculatedPathValue calculatedPathValue, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "Function":
                    calculatedPathValue.Function = this.ReadReference(reader);
                    break;
                case "AggregationContext":
                    this.ReadChildElements(reader, element => this.ReadAggregationContext(calculatedPathValue, element));
                    break;
                case "Scope":
                    // deprecated form of an aggregation context with a single pathed role
                    AddReference(calculatedPathValue.AggregationContextPathedRoles, this.ReadReference(reader));
                    break;
                case "Inputs":
                    this.ReadContainedElements(reader, "Input", element =>
                    {
                        var calculatedPathValueInput = new CalculatedPathValueInput();
                        var calculatedPathValueInputXmlReader = new CalculatedPathValueInputXmlReader(this.UnknownContentHandler);
                        calculatedPathValueInputXmlReader.ReadXml(calculatedPathValueInput, element, modelThings);
                        calculatedPathValueInput.Container = calculatedPathValue.Id;
                        calculatedPathValue.Inputs.Add(calculatedPathValueInput.Id);
                    });
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }

        /// <summary>
        /// Reads a path node that is part of the context of an aggregate function
        /// </summary>
        /// <param name="calculatedPathValue">
        /// The <see cref="CalculatedPathValue"/> that uses the function
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        private void ReadAggregationContext(CalculatedPathValue calculatedPathValue, XmlReader reader)
        {
            switch (reader.LocalName)
            {
                case "PathRoot":
                    AddReference(calculatedPathValue.AggregationContextPathRoots, this.ReadReference(reader));
                    break;
                case "PathedRole":
                    AddReference(calculatedPathValue.AggregationContextPathedRoles, this.ReadReference(reader));
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }
    }
}
