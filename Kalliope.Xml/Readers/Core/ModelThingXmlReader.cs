// -------------------------------------------------------------------------------------------------
// <copyright file="ModelThingXmlReader.cs" company="Starion Group S.A.">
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
    using System.Collections.Generic;
    using System.Xml;
    
    using Kalliope.DTO;

    /// <summary>
    /// The purpose of the <see cref="ModelThingXmlReader"/> is to deserialize a <see cref="ModelThing"/>
    /// from an .orm XML file
    /// </summary>
    public abstract class ModelThingXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ModelThingXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        protected ModelThingXmlReader(UnknownContentHandler unknownContentHandler)
        {
            this.UnknownContentHandler = unknownContentHandler ?? throw new ArgumentNullException(nameof(unknownContentHandler));
        }

        /// <summary>
        /// Gets the <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </summary>
        protected UnknownContentHandler UnknownContentHandler { get; }

        /// <summary>
        /// Reads the properties of the provided <see cref="ModelThing"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="modelThing">
        /// The subject <see cref="ModelThing"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(ModelThing modelThing, XmlReader reader, List<ModelThing> modelThings)
        {
            modelThings.Add(modelThing);
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of an enumeration literal
        /// </summary>
        /// <typeparam name="T">
        /// The type of the enumeration
        /// </typeparam>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected T ReadEnumAttribute<T>(XmlReader reader, string name, T defaultValue) where T : struct
        {
            var value = reader.GetAttribute(name);

            return value != null && this.TryParseLiteral(reader, name, value, out T literal) ? literal : defaultValue;
        }

        /// <summary>
        /// Converts the name of an enumeration literal, and lets the <see cref="UnknownContentHandler"/> handle any other value
        /// </summary>
        /// <typeparam name="T">
        /// The type of the enumeration
        /// </typeparam>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute that contains the value
        /// </param>
        /// <param name="value">
        /// The value to convert
        /// </param>
        /// <param name="literal">
        /// The enumeration literal
        /// </param>
        /// <returns>
        /// true when the value is the name of an enumeration literal
        /// </returns>
        protected bool TryParseLiteral<T>(XmlReader reader, string name, string value, out T literal) where T : struct
        {
            // Enum.TryParse also accepts numbers and lists of literals, which are not valid in an .orm file
            if (Enum.IsDefined(typeof(T), value))
            {
                literal = (T)Enum.Parse(typeof(T), value);

                return true;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);
            literal = default;

            return false;
        }

        /// <summary>
        /// Reads an XML attribute that contains a boolean
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected bool ReadBooleanAttribute(XmlReader reader, string name, bool defaultValue)
        {
            var value = reader.GetAttribute(name);

            return string.IsNullOrEmpty(value) ? defaultValue : XmlConvert.ToBoolean(value);
        }

        /// <summary>
        /// Reads an XML attribute that contains an integer
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected int ReadIntegerAttribute(XmlReader reader, string name, int defaultValue)
        {
            var value = reader.GetAttribute(name);

            return string.IsNullOrEmpty(value) ? defaultValue : XmlConvert.ToInt32(value);
        }

        /// <summary>
        /// Reads the <see cref="CustomProperty"/>s in the XML element that contains the extensions of an element
        /// </summary>
        /// <param name="container">
        /// The identifier of the element that contains the extensions
        /// </param>
        /// <param name="extensions">
        /// The list to which the identifiers of the <see cref="CustomProperty"/>s are added
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        protected void ReadExtensions(string container, List<string> extensions, XmlReader reader, List<ModelThing> modelThings)
        {
            this.ReadContainedElements(reader, "CustomProperty", element =>
            {
                var customProperty = new CustomProperty();
                var customPropertyXmlReader = new CustomPropertyXmlReader(this.UnknownContentHandler);
                customPropertyXmlReader.ReadXml(customProperty, element, modelThings);
                customProperty.Container = container;
                extensions.Add(customProperty.Id);
            });
        }

        /// <summary>
        /// Reads an XML element that only refers to another element
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <returns>
        /// The identifier of the element that is referred to, or null when there is none
        /// </returns>
        protected string ReadReference(XmlReader reader)
        {
            var reference = reader.GetAttribute("ref");
            this.UnknownContentHandler.HandleChildElements(reader);

            return reference;
        }

        /// <summary>
        /// Reads the XML elements of a list that refer to other elements
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that contains the list
        /// </param>
        /// <param name="name">
        /// The name of the elements in the list, any other element is handled by the <see cref="UnknownContentHandler"/>
        /// </param>
        /// <param name="references">
        /// The list to which the identifiers are added
        /// </param>
        protected void ReadReferences(XmlReader reader, string name, List<string> references)
        {
            this.ReadContainedElements(reader, name, element => AddReference(references, this.ReadReference(element)));
        }

        /// <summary>
        /// Adds an identifier to a list of references, unless the XML element did not have one
        /// </summary>
        /// <param name="references">
        /// The list to which the identifier is added
        /// </param>
        /// <param name="reference">
        /// The identifier, which can be null
        /// </param>
        protected static void AddReference(List<string> references, string reference)
        {
            if (!string.IsNullOrEmpty(reference))
            {
                references.Add(reference);
            }
        }

        /// <summary>
        /// Reads the child elements of an XML element
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element. The reader is positioned on the
        /// end of the element afterwards, so the attributes of the element must be read first
        /// </param>
        /// <param name="readElement">
        /// The method that reads a child element. It gets a reader that is positioned on the start of the child element
        /// and must read that element or let the <see cref="UnknownContentHandler"/> handle it
        /// </param>
        protected void ReadChildElements(XmlReader reader, Action<XmlReader> readElement)
        {
            using (var subtree = reader.ReadSubtree())
            {
                subtree.MoveToContent();

                while (subtree.Read())
                {
                    if (subtree.MoveToContent() == XmlNodeType.Element)
                    {
                        readElement(subtree);
                    }
                }
            }
        }

        /// <summary>
        /// Reads the child elements of an XML element that contains a list or a single element
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that contains the list
        /// </param>
        /// <param name="name">
        /// The name of the elements in the list, any other element is handled by the <see cref="UnknownContentHandler"/>
        /// </param>
        /// <param name="readElement">
        /// The method that reads an element of the list. It gets a reader that contains only that element
        /// </param>
        protected void ReadContainedElements(XmlReader reader, string name, Action<XmlReader> readElement)
        {
            this.ReadChildElements(reader, element =>
            {
                if (element.LocalName == name)
                {
                    using (var subtree = element.ReadSubtree())
                    {
                        subtree.MoveToContent();
                        readElement(subtree);
                    }
                }
                else
                {
                    this.UnknownContentHandler.Handle(element);
                }
            });
        }
    }
}
