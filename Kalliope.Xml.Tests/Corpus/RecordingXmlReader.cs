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
    public class RecordingXmlReader : XmlReader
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
        public RecordingXmlReader(XmlReader inner, HashSet<(int Line, int Position, string Attribute)> readAttributes, HashSet<(int Line, int Position)> readElements)
        {
            this.inner = inner;
            this.readAttributes = readAttributes;
            this.readElements = readElements;
        }

        /// <inheritdoc />
        public override int AttributeCount => this.inner.AttributeCount;

        /// <inheritdoc />
        public override string BaseURI => this.inner.BaseURI;

        /// <inheritdoc />
        public override int Depth => this.inner.Depth;

        /// <inheritdoc />
        public override bool EOF => this.inner.EOF;

        /// <inheritdoc />
        public override bool IsEmptyElement => this.inner.IsEmptyElement;

        /// <inheritdoc />
        public override string LocalName => this.inner.LocalName;

        /// <inheritdoc />
        public override string Name => this.inner.Name;

        /// <inheritdoc />
        public override string NamespaceURI => this.inner.NamespaceURI;

        /// <inheritdoc />
        public override XmlNameTable NameTable => this.inner.NameTable;

        /// <inheritdoc />
        public override XmlNodeType NodeType => this.inner.NodeType;

        /// <inheritdoc />
        public override string Prefix => this.inner.Prefix;

        /// <inheritdoc />
        public override ReadState ReadState => this.inner.ReadState;

        /// <inheritdoc />
        public override string Value => this.inner.Value;

        /// <inheritdoc />
        public override string GetAttribute(string name)
        {
            var separatorIndex = name.IndexOf(':');
            this.Record(separatorIndex < 0 ? name : name.Substring(separatorIndex + 1));

            return this.inner.GetAttribute(name);
        }

        /// <inheritdoc />
        public override string GetAttribute(string name, string namespaceURI)
        {
            this.Record(name);

            return this.inner.GetAttribute(name, namespaceURI);
        }

        /// <inheritdoc />
        public override string GetAttribute(int i)
        {
            return this.inner.GetAttribute(i);
        }

        /// <inheritdoc />
        public override bool MoveToAttribute(string name)
        {
            this.Record(name);

            return this.inner.MoveToAttribute(name);
        }

        /// <inheritdoc />
        public override bool MoveToAttribute(string name, string ns)
        {
            this.Record(name);

            return this.inner.MoveToAttribute(name, ns);
        }

        /// <inheritdoc />
        public override XmlReader ReadSubtree()
        {
            return new RecordingXmlReader(this.inner.ReadSubtree(), this.readAttributes, this.readElements);
        }

        /// <inheritdoc />
        public override void Close()
        {
            this.inner.Close();
        }

        /// <inheritdoc />
        public override string LookupNamespace(string prefix)
        {
            return this.inner.LookupNamespace(prefix);
        }

        /// <inheritdoc />
        public override bool MoveToElement()
        {
            return this.inner.MoveToElement();
        }

        /// <inheritdoc />
        public override bool MoveToFirstAttribute()
        {
            return this.inner.MoveToFirstAttribute();
        }

        /// <inheritdoc />
        public override bool MoveToNextAttribute()
        {
            return this.inner.MoveToNextAttribute();
        }

        /// <inheritdoc />
        public override bool Read()
        {
            return this.inner.Read();
        }

        /// <inheritdoc />
        public override bool ReadAttributeValue()
        {
            return this.inner.ReadAttributeValue();
        }

        /// <inheritdoc />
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
