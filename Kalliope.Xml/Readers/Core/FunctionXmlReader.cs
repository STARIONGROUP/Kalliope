// -------------------------------------------------------------------------------------------------
// <copyright file="FunctionXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="FunctionXmlReader"/> is to deserialize a <see cref="Function"/>
    /// from an .orm XML file
    /// </summary>
    public class FunctionXmlReader : OrmNamedElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public FunctionXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="Function"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="function">
        /// The subject <see cref="Function"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(Function function, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(function, reader, modelThings);

            function.IsBoolean = this.ReadBooleanAttribute(reader, "IsBoolean", function.IsBoolean);
            function.OperatorSymbol = reader.GetAttribute("OperatorSymbol");

            this.ReadChildElements(reader, element => this.ReadElement(function, element, modelThings));
        }

        /// <summary>
        /// Reads a child element of a <see cref="Function"/>
        /// </summary>
        /// <param name="function">
        /// The <see cref="Function"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadElement(Function function, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "Parameters":
                    this.ReadContainedElements(reader, "Parameter", element =>
                    {
                        var functionParameter = new FunctionParameter();
                        var functionParameterXmlReader = new FunctionParameterXmlReader(this.UnknownContentHandler);
                        functionParameterXmlReader.ReadXml(functionParameter, element, modelThings);
                        functionParameter.Container = function.Id;
                        function.Parameters.Add(functionParameter.Id);

                        // an aggregate function is a function with a bag input
                        function.IsAggregate |= functionParameter.BagInput;
                    });
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }
    }
}
