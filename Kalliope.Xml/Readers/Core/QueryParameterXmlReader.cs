// -------------------------------------------------------------------------------------------------
// <copyright file="QueryParameterXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="QueryParameterXmlReader"/> is to deserialize a <see cref="QueryParameter"/>
    /// from an .orm XML file
    /// </summary>
    public class QueryParameterXmlReader : OrmModelElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="QueryParameterXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public QueryParameterXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="QueryParameter"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="queryParameter">
        /// The subject <see cref="QueryParameter"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(QueryParameter queryParameter, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(queryParameter, reader, modelThings);

            queryParameter.Name = reader.GetAttribute("Name");

            this.ReadChildElements(reader, element => this.ReadElement(queryParameter, element, modelThings));
        }

        /// <summary>
        /// Reads a child element of a <see cref="QueryParameter"/>
        /// </summary>
        /// <param name="queryParameter">
        /// The <see cref="QueryParameter"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadElement(QueryParameter queryParameter, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "ParameterType":
                    queryParameter.ParameterType = this.ReadReference(reader);
                    break;
                case "ParameterBindings":
                    this.ReadContainedElements(reader, "ParameterBinding", element =>
                    {
                        var queryParameterBinding = new QueryParameterBinding();
                        var queryParameterBindingXmlReader = new QueryParameterBindingXmlReader(this.UnknownContentHandler);
                        queryParameterBindingXmlReader.ReadXml(queryParameterBinding, element, modelThings);
                        queryParameterBinding.Container = queryParameter.Id;
                        queryParameter.PathBindings.Add(queryParameterBinding.Id);
                    });
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }
    }
}
