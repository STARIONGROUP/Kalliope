// -------------------------------------------------------------------------------------------------
// <copyright file="RecordingXmlReader.cs" company="Starion Group S.A.">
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

namespace Kalliope.Xml.Tests.Corpus
{
    using System.Collections.Generic;
    using System.Xml;

    /// <summary>
    /// An <see cref="XmlReader"/> that delegates to another <see cref="XmlReader"/> and records
    /// for which elements, and for which attributes of those elements, a value was requested
    /// </summary>
    public class RecordingXmlReader : XmlReader, IXmlLineInfo
    {
        /// <summary>
        /// The <see cref="XmlReader"/> that does the actual reading
        /// </summary>
        private readonly XmlReader inner;

        /// <summary>
        /// The (line, position, attribute name) of each attribute that was requested
        /// </summary>
        private readonly HashSet<(int Line, int Position, string Attribute)> readAttributes;

        /// <summary>
        /// The (line, position) of each element of which at least one attribute was requested
        /// </summary>
        private readonly HashSet<(int Line, int Position)> readElements;

        /// <summary>
        /// The (line, position) of each element of which the name or at least one attribute was requested
        /// </summary>
        private readonly HashSet<(int Line, int Position)> inspectedElements;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordingXmlReader"/> class
        /// </summary>
        /// <param name="inner">
        /// The <see cref="XmlReader"/> that does the actual reading, which must provide line information
        /// </param>
        /// <param name="readAttributes">
        /// The set to which the (line, position, attribute name) of each requested attribute is added
        /// </param>
        /// <param name="readElements">
        /// The set to which the (line, position) of each element with a requested attribute is added
        /// </param>
        /// <param name="inspectedElements">
        /// The set to which the (line, position) of each element with a requested name or attribute is added
        /// </param>
        public RecordingXmlReader(XmlReader inner, HashSet<(int Line, int Position, string Attribute)> readAttributes, HashSet<(int Line, int Position)> readElements, HashSet<(int Line, int Position)> inspectedElements)
        {
            this.inner = inner;
            this.readAttributes = readAttributes;
            this.readElements = readElements;
            this.inspectedElements = inspectedElements;
        }

        /// <summary>
        /// Gets the number of attributes on the current node
        /// </summary>
        public override int AttributeCount => this.inner.AttributeCount;

        /// <summary>
        /// Gets the base URI of the current node
        /// </summary>
        public override string BaseURI => this.inner.BaseURI;

        /// <summary>
        /// Gets the depth of the current node in the XML document
        /// </summary>
        public override int Depth => this.inner.Depth;

        /// <summary>
        /// Gets a value indicating whether the reader is positioned at the end of the stream
        /// </summary>
        public override bool EOF => this.inner.EOF;

        /// <summary>
        /// Gets a value indicating whether the current node is an empty element
        /// </summary>
        public override bool IsEmptyElement => this.inner.IsEmptyElement;

        /// <summary>
        /// Gets the line number of the current node, or 0 when the inner <see cref="XmlReader"/> has no line information
        /// </summary>
        public int LineNumber => (this.inner as IXmlLineInfo)?.LineNumber ?? 0;

        /// <summary>
        /// Gets the line position of the current node, or 0 when the inner <see cref="XmlReader"/> has no line information
        /// </summary>
        public int LinePosition => (this.inner as IXmlLineInfo)?.LinePosition ?? 0;

        /// <summary>
        /// Gets the local name of the current node, and records that the element was inspected
        /// </summary>
        public override string LocalName
        {
            get
            {
                if (this.inner.NodeType == XmlNodeType.Element)
                {
                    this.inspectedElements.Add((this.LineNumber, this.LinePosition));
                }

                return this.inner.LocalName;
            }
        }

        /// <summary>
        /// Gets the qualified name of the current node
        /// </summary>
        public override string Name => this.inner.Name;

        /// <summary>
        /// Gets the namespace URI of the current node
        /// </summary>
        public override string NamespaceURI => this.inner.NamespaceURI;

        /// <summary>
        /// Gets the <see cref="XmlNameTable"/> that is associated with the inner <see cref="XmlReader"/>
        /// </summary>
        public override XmlNameTable NameTable => this.inner.NameTable;

        /// <summary>
        /// Gets the type of the current node
        /// </summary>
        public override XmlNodeType NodeType => this.inner.NodeType;

        /// <summary>
        /// Gets the namespace prefix of the current node
        /// </summary>
        public override string Prefix => this.inner.Prefix;

        /// <summary>
        /// Gets the state of the inner <see cref="XmlReader"/>
        /// </summary>
        public override ReadState ReadState => this.inner.ReadState;

        /// <summary>
        /// Gets the text value of the current node
        /// </summary>
        public override string Value => this.inner.Value;

        /// <summary>
        /// Gets the value of the attribute with the provided name, and records that it was requested
        /// </summary>
        /// <param name="name">
        /// The qualified name of the attribute
        /// </param>
        /// <returns>
        /// The value of the attribute, or null when the attribute is not found
        /// </returns>
        public override string GetAttribute(string name)
        {
            var separatorIndex = name.IndexOf(':');
            this.Record(separatorIndex < 0 ? name : name.Substring(separatorIndex + 1));

            return this.inner.GetAttribute(name);
        }

        /// <summary>
        /// Gets the value of the attribute with the provided local name and namespace URI, and records that it was requested
        /// </summary>
        /// <param name="name">
        /// The local name of the attribute
        /// </param>
        /// <param name="namespaceURI">
        /// The namespace URI of the attribute
        /// </param>
        /// <returns>
        /// The value of the attribute, or null when the attribute is not found
        /// </returns>
        public override string GetAttribute(string name, string namespaceURI)
        {
            this.Record(name);

            return this.inner.GetAttribute(name, namespaceURI);
        }

        /// <summary>
        /// Gets the value of the attribute with the provided index, which is not recorded
        /// </summary>
        /// <param name="i">
        /// The zero-based index of the attribute
        /// </param>
        /// <returns>
        /// The value of the attribute
        /// </returns>
        public override string GetAttribute(int i)
        {
            return this.inner.GetAttribute(i);
        }

        /// <summary>
        /// Moves to the attribute with the provided name, and records that it was requested
        /// </summary>
        /// <param name="name">
        /// The qualified name of the attribute
        /// </param>
        /// <returns>
        /// true when the attribute is found, false otherwise
        /// </returns>
        public override bool MoveToAttribute(string name)
        {
            this.Record(name);

            return this.inner.MoveToAttribute(name);
        }

        /// <summary>
        /// Moves to the attribute with the provided local name and namespace URI, and records that it was requested
        /// </summary>
        /// <param name="name">
        /// The local name of the attribute
        /// </param>
        /// <param name="ns">
        /// The namespace URI of the attribute
        /// </param>
        /// <returns>
        /// true when the attribute is found, false otherwise
        /// </returns>
        public override bool MoveToAttribute(string name, string ns)
        {
            this.Record(name);

            return this.inner.MoveToAttribute(name, ns);
        }

        /// <summary>
        /// Creates a reader for the current node and all its descendants, which records to the same sets
        /// </summary>
        /// <returns>
        /// A <see cref="RecordingXmlReader"/> for the subtree
        /// </returns>
        public override XmlReader ReadSubtree()
        {
            return new RecordingXmlReader(this.inner.ReadSubtree(), this.readAttributes, this.readElements, this.inspectedElements);
        }

        /// <summary>
        /// Gets a value indicating whether the inner <see cref="XmlReader"/> has line information
        /// </summary>
        /// <returns>
        /// true when the inner <see cref="XmlReader"/> has line information, false otherwise
        /// </returns>
        public bool HasLineInfo()
        {
            return (this.inner as IXmlLineInfo)?.HasLineInfo() ?? false;
        }

        /// <summary>
        /// Closes the inner <see cref="XmlReader"/>
        /// </summary>
        public override void Close()
        {
            this.inner.Close();
        }

        /// <summary>
        /// Resolves a namespace prefix in the scope of the current element
        /// </summary>
        /// <param name="prefix">
        /// The prefix of which the namespace URI is requested
        /// </param>
        /// <returns>
        /// The namespace URI, or null when no matching prefix is found
        /// </returns>
        public override string LookupNamespace(string prefix)
        {
            return this.inner.LookupNamespace(prefix);
        }

        /// <summary>
        /// Moves to the element that contains the current attribute node
        /// </summary>
        /// <returns>
        /// true when the reader was positioned on an attribute, false otherwise
        /// </returns>
        public override bool MoveToElement()
        {
            return this.inner.MoveToElement();
        }

        /// <summary>
        /// Moves to the first attribute of the current node
        /// </summary>
        /// <returns>
        /// true when an attribute exists, false otherwise
        /// </returns>
        public override bool MoveToFirstAttribute()
        {
            return this.inner.MoveToFirstAttribute();
        }

        /// <summary>
        /// Moves to the next attribute of the current node
        /// </summary>
        /// <returns>
        /// true when there is a next attribute, false otherwise
        /// </returns>
        public override bool MoveToNextAttribute()
        {
            return this.inner.MoveToNextAttribute();
        }

        /// <summary>
        /// Reads the next node from the stream
        /// </summary>
        /// <returns>
        /// true when a node was read, false when there are no more nodes
        /// </returns>
        public override bool Read()
        {
            return this.inner.Read();
        }

        /// <summary>
        /// Parses the attribute value into one or more nodes
        /// </summary>
        /// <returns>
        /// true when there are nodes to return, false otherwise
        /// </returns>
        public override bool ReadAttributeValue()
        {
            return this.inner.ReadAttributeValue();
        }

        /// <summary>
        /// Resolves the entity reference of the current entity reference node
        /// </summary>
        public override void ResolveEntity()
        {
            this.inner.ResolveEntity();
        }

        /// <summary>
        /// Disposes the inner <see cref="XmlReader"/>, which for a subtree reader moves the parent
        /// reader to the end of the subtree
        /// </summary>
        /// <param name="disposing">
        /// a value indicating whether the method is called from <see cref="XmlReader.Dispose()"/>
        /// </param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.inner.Dispose();
            }
        }

        /// <summary>
        /// Records that the attribute with the provided name was requested on the current element
        /// </summary>
        /// <param name="attributeName">
        /// The local name of the attribute
        /// </param>
        private void Record(string attributeName)
        {
            if (this.inner.NodeType == XmlNodeType.Element && this.inner is IXmlLineInfo lineInfo)
            {
                this.readAttributes.Add((lineInfo.LineNumber, lineInfo.LinePosition, attributeName));
                this.readElements.Add((lineInfo.LineNumber, lineInfo.LinePosition));
            }
        }
    }
}
