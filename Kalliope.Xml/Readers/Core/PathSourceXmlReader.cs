// -------------------------------------------------------------------------------------------------
// <copyright file="PathSourceXmlReader.cs" company="Starion Group S.A.">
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
    using System.Linq;
    using System.Xml;

    using Kalliope.DTO;

    /// <summary>
    /// The purpose of the <see cref="PathSourceXmlReader"/> is to read the XML element that specifies the source of a
    /// projection or an input from an .orm XML file
    /// </summary>
    internal class PathSourceXmlReader : ModelThingXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PathSourceXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        internal PathSourceXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the source of a projection or an input
        /// </summary>
        /// <param name="container">
        /// The unique identifier of the element that contains the source, which is the container of a <see cref="PathConstant"/>
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        /// <param name="names">
        /// The names of the XML elements that are supported as the source, any other element is handled by the <see cref="UnknownContentHandler"/>
        /// </param>
        /// <returns>
        /// The <see cref="PathSource"/>, which has no value when the element is empty
        /// </returns>
        internal PathSource Read(string container, XmlReader reader, List<ModelThing> modelThings, params string[] names)
        {
            var source = new PathSource();

            this.ReadChildElements(reader, element =>
            {
                switch (names.Contains(element.LocalName) ? element.LocalName : null)
                {
                    case "PathRoot":
                        source.PathRoot = this.ReadReference(element);
                        break;
                    case "PathedRole":
                        source.PathedRole = this.ReadReference(element);
                        break;
                    case "CalculatedValue":
                        source.CalculatedValue = this.ReadReference(element);
                        break;
                    case "Constant":
                        source.Constant = this.ReadConstant(container, element, modelThings);
                        break;
                    default:
                        this.UnknownContentHandler.Handle(element);
                        break;
                }
            });

            return source;
        }

        /// <summary>
        /// Reads a <see cref="PathConstant"/>
        /// </summary>
        /// <param name="container">
        /// The unique identifier of the element that contains the <see cref="PathConstant"/>
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        /// <returns>
        /// The unique identifier of the <see cref="PathConstant"/>
        /// </returns>
        private string ReadConstant(string container, XmlReader reader, List<ModelThing> modelThings)
        {
            using (var subtree = reader.ReadSubtree())
            {
                subtree.MoveToContent();
                var pathConstant = new PathConstant();
                var pathConstantXmlReader = new PathConstantXmlReader(this.UnknownContentHandler);
                pathConstantXmlReader.ReadXml(pathConstant, subtree, modelThings);
                pathConstant.Container = container;

                return pathConstant.Id;
            }
        }
    }
}
