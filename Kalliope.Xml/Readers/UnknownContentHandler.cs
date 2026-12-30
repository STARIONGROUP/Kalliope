// -------------------------------------------------------------------------------------------------
// <copyright file="UnknownContentHandler.cs" company="Starion Group S.A.">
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
    using System;
    using System.Xml;

    using Kalliope.Xml.Extensions;

    using Microsoft.Extensions.Logging;

    /// <summary>
    /// The purpose of the <see cref="UnknownContentHandler"/> is to handle the XML elements and attribute values that are
    /// not supported by the readers in one way: they are skipped and logged, or, when strict, an exception is thrown. The sections of
    /// NORMA that Kalliope does not read on purpose are skipped without a warning, also when strict
    /// </summary>
    public class UnknownContentHandler
    {
        /// <summary>
        /// The XML namespace of the abstraction model
        /// </summary>
        private const string AbstractionModelNamespace = "http://schemas.neumont.edu/ORM/Abstraction/2007-06/Core";

        /// <summary>
        /// The XML namespace of the bridge between the ORM model and the abstraction model
        /// </summary>
        private const string AbstractionBridgeNamespace = "http://schemas.neumont.edu/ORM/Bridge/2007-06/ORMToORMAbstraction";

        /// <summary>
        /// The XML namespace of the bridge between the abstraction model and the relational model
        /// </summary>
        private const string RelationalBridgeNamespace = "http://schemas.neumont.edu/ORM/Bridge/2007-06/ORMAbstractionToConceptualDatabase";

        /// <summary>
        /// The XML namespace of the relational model
        /// </summary>
        private const string RelationalModelNamespace = "http://schemas.neumont.edu/ORM/Relational/2007-06/ConceptualDatabase";

        /// <summary>
        /// The XML namespace of the diagram of the relational model
        /// </summary>
        private const string RelationalViewNamespace = "http://schemas.neumont.edu/ORM/2007-11/RelationalView";

        /// <summary>
        /// The XML namespace of the display of the diagrams in the NORMA application
        /// </summary>
        private const string DiagramDisplayNamespace = "http://schemas.neumont.edu/ORM/2008-11/DiagramDisplay";

        /// <summary>
        /// The <see cref="ILogger"/> used to log the elements and attribute values that are skipped
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="UnknownContentHandler"/> class
        /// </summary>
        /// <param name="logger">
        /// The <see cref="ILogger"/> used to log the elements and attribute values that are skipped
        /// </param>
        /// <param name="strict">
        /// a value indicating whether an exception is thrown for an element or attribute value that is not supported
        /// </param>
        public UnknownContentHandler(ILogger logger, bool strict)
        {
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this.Strict = strict;
        }

        /// <summary>
        /// Gets a value indicating whether an exception is thrown for an element or attribute value that is not supported
        /// </summary>
        public bool Strict { get; }

        /// <summary>
        /// Handles the element on which the <see cref="XmlReader"/> is positioned, which is not supported. An element that is not in the
        /// scope of Kalliope, see <see cref="IsOutOfScope"/>, is skipped and only logged at the debug level
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element. When the element is skipped, the
        /// reader is positioned on the end of the element, so that the next read moves to the content that follows it
        /// </param>
        /// <exception cref="NotSupportedException">
        /// thrown when <see cref="Strict"/> is true and the element is in the scope of Kalliope
        /// </exception>
        public void Handle(XmlReader reader)
        {
            if (reader == null)
            {
                throw new ArgumentNullException(nameof(reader));
            }

            var lineInfo = reader as IXmlLineInfo;
            var lineNumber = lineInfo?.LineNumber ?? 0;
            var linePosition = lineInfo?.LinePosition ?? 0;

            if (IsOutOfScope(reader.NamespaceURI))
            {
                this.logger.LogDebug("The {ElementName} element at line {LineNumber}, position {LinePosition} is not in the scope of Kalliope and is skipped", reader.Name, lineNumber, linePosition);

                reader.RunToEndOfSubtree();
                return;
            }

            if (this.Strict)
            {
                throw new NotSupportedException($"The {reader.Name} element at line {lineNumber}, position {linePosition} is not supported");
            }

            this.logger.LogWarning("The {ElementName} element at line {LineNumber}, position {LinePosition} is not supported and is skipped", reader.Name, lineNumber, linePosition);

            reader.RunToEndOfSubtree();
        }

        /// <summary>
        /// Queries whether the elements in an XML namespace are not in the scope of Kalliope: the abstraction model and the relational
        /// model that NORMA derives from the ORM model, the settings of that derivation, and the display of the diagrams in the
        /// NORMA application
        /// </summary>
        /// <param name="namespaceUri">
        /// The XML namespace
        /// </param>
        /// <returns>
        /// true when the elements are not in the scope of Kalliope
        /// </returns>
        private static bool IsOutOfScope(string namespaceUri)
        {
            switch (namespaceUri)
            {
                case AbstractionModelNamespace:
                case AbstractionBridgeNamespace:
                case RelationalBridgeNamespace:
                case RelationalModelNamespace:
                case RelationalViewNamespace:
                case DiagramDisplayNamespace:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Handles the value of an XML attribute that is not supported, such as a value that is not a literal of the enumeration
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="value">
        /// The value that is not supported
        /// </param>
        /// <exception cref="NotSupportedException">
        /// thrown when <see cref="Strict"/> is true
        /// </exception>
        public void HandleAttributeValue(XmlReader reader, string name, string value)
        {
            if (reader == null)
            {
                throw new ArgumentNullException(nameof(reader));
            }

            var lineInfo = reader as IXmlLineInfo;
            var lineNumber = lineInfo?.LineNumber ?? 0;
            var linePosition = lineInfo?.LinePosition ?? 0;

            if (this.Strict)
            {
                throw new NotSupportedException($"The value '{value}' of the {name} attribute of the {reader.Name} element at line {lineNumber}, position {linePosition} is not supported");
            }

            this.logger.LogWarning("The value '{AttributeValue}' of the {AttributeName} attribute of the {ElementName} element at line {LineNumber}, position {LinePosition} is not supported and is ignored", value, name, reader.Name, lineNumber, linePosition);
        }

        /// <summary>
        /// Handles a reference to an element that has not been read, or that is not of a type that is supported for the reference
        /// </summary>
        /// <param name="elementName">
        /// The name of the XML element that contains the reference, including its prefix
        /// </param>
        /// <param name="reference">
        /// The unique identifier that is referred to
        /// </param>
        /// <param name="lineNumber">
        /// The line of the XML element
        /// </param>
        /// <param name="linePosition">
        /// The position in the line of the XML element
        /// </param>
        /// <exception cref="NotSupportedException">
        /// thrown when <see cref="Strict"/> is true
        /// </exception>
        public void HandleReference(string elementName, string reference, int lineNumber, int linePosition)
        {
            if (this.Strict)
            {
                throw new NotSupportedException($"The reference '{reference}' of the {elementName} element at line {lineNumber}, position {linePosition} is not supported");
            }

            this.logger.LogWarning("The reference '{Reference}' of the {ElementName} element at line {LineNumber}, position {LinePosition} is not supported and is ignored", reference, elementName, lineNumber, linePosition);
        }

        /// <summary>
        /// Handles all the child elements of the element on which the <see cref="XmlReader"/> is positioned. This is
        /// used for elements of which only the attributes are supported
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element. The reader is positioned on the
        /// end of the element afterwards, so the attributes of the element must be read first
        /// </param>
        /// <exception cref="NotSupportedException">
        /// thrown when <see cref="Strict"/> is true and the element has a child element
        /// </exception>
        public void HandleChildElements(XmlReader reader)
        {
            if (reader == null)
            {
                throw new ArgumentNullException(nameof(reader));
            }

            using (var subtree = reader.ReadSubtree())
            {
                subtree.MoveToContent();

                while (subtree.Read())
                {
                    if (subtree.NodeType == XmlNodeType.Element)
                    {
                        this.Handle(subtree);
                    }
                }
            }
        }
    }
}
