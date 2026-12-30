// -------------------------------------------------------------------------------------------------
// <copyright file="ModelErrorXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ModelErrorXmlReader"/> is to deserialize a <see cref="ModelError"/> from an .orm XML file. The
    /// derived readers are generated
    /// </summary>
    /// <remarks>
    /// An error can refer to elements that are read after it, so the elements that have the error are resolved separately with
    /// <see cref="ResolveReferences"/>. A reader is therefore used for one error only
    /// </remarks>
    public abstract class ModelErrorXmlReader : OrmModelElementXmlReader
    {
        /// <summary>
        /// The references to the elements that have the error
        /// </summary>
        private readonly List<OwnerReference> ownerReferences = new List<OwnerReference>();

        /// <summary>
        /// The <see cref="ModelError"/> that is read
        /// </summary>
        private ModelError modelError;

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelErrorXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        protected ModelErrorXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads a <see cref="ModelError"/>. The elements that have the error are not resolved
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        /// <returns>
        /// The <see cref="ModelError"/>
        /// </returns>
        public ModelError ReadXml(XmlReader reader, List<ModelThing> modelThings)
        {
            this.modelError = this.CreateModelError(reader);

            base.ReadXml(this.modelError, reader, modelThings);

            this.modelError.ErrorText = reader.GetAttribute("Name");

            this.ReadChildElements(reader, element =>
            {
                if (this.IsContainerElement(element.LocalName))
                {
                    this.ReadChildElements(element, this.ReadOwnerReference);
                }
                else
                {
                    this.ReadOwnerReference(element);
                }
            });

            return this.modelError;
        }

        /// <summary>
        /// Registers the <see cref="ModelError"/> on the elements that have the error. This is done after the file has been read
        /// </summary>
        /// <param name="modelThings">
        /// The <see cref="ModelThing"/>s that have been read, by unique identifier
        /// </param>
        public void ResolveReferences(IReadOnlyDictionary<string, ModelThing> modelThings)
        {
            foreach (var ownerReference in this.ownerReferences)
            {
                var isSupported = false;

                if (ownerReference.Reference != null
                    && modelThings.TryGetValue(ownerReference.Reference, out var modelThing)
                    && modelThing is OrmModelElement owner)
                {
                    // an error can refer to the same element more than once
                    if (owner.AssociatedModelErrors.Contains(this.modelError.Id))
                    {
                        continue;
                    }

                    owner.AssociatedModelErrors.Add(this.modelError.Id);
                    isSupported = this.SetOwner(this.modelError, ownerReference.ElementName, owner);
                }

                if (!isSupported)
                {
                    this.UnknownContentHandler.HandleReference(ownerReference.QualifiedName, ownerReference.Reference, ownerReference.LineNumber, ownerReference.LinePosition);
                }
            }
        }

        /// <summary>
        /// Creates the <see cref="ModelError"/> and reads its own XML attributes
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <returns>
        /// The <see cref="ModelError"/>
        /// </returns>
        protected abstract ModelError CreateModelError(XmlReader reader);

        /// <summary>
        /// Queries whether an XML element contains a list of references
        /// </summary>
        /// <param name="elementName">
        /// The local name of the XML element
        /// </param>
        /// <returns>
        /// true when the element contains a list of references
        /// </returns>
        protected virtual bool IsContainerElement(string elementName)
        {
            return false;
        }

        /// <summary>
        /// Queries whether an XML element refers to an element that has the error
        /// </summary>
        /// <param name="elementName">
        /// The local name of the XML element
        /// </param>
        /// <returns>
        /// true when the element refers to an element that has the error
        /// </returns>
        protected abstract bool IsReferenceElement(string elementName);

        /// <summary>
        /// Sets a reference of the error itself, which is read from an XML element in the reference to the element that has the error
        /// </summary>
        /// <param name="modelError">
        /// The <see cref="ModelError"/> that has the reference
        /// </param>
        /// <param name="elementName">
        /// The local name of the XML element
        /// </param>
        /// <param name="reference">
        /// The unique identifier that is referred to
        /// </param>
        /// <returns>
        /// true when the element is supported
        /// </returns>
        protected virtual bool SetReference(ModelError modelError, string elementName, string reference)
        {
            return false;
        }

        /// <summary>
        /// Registers the error on an element that has the error
        /// </summary>
        /// <param name="modelError">
        /// The <see cref="ModelError"/> that is registered
        /// </param>
        /// <param name="elementName">
        /// The local name of the XML element that refers to the <paramref name="owner"/>
        /// </param>
        /// <param name="owner">
        /// The element that has the error
        /// </param>
        /// <returns>
        /// true when the <paramref name="owner"/> is of the type that can have the error
        /// </returns>
        protected abstract bool SetOwner(ModelError modelError, string elementName, OrmModelElement owner);

        /// <summary>
        /// Reads an XML element that refers to an element that has the error
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        private void ReadOwnerReference(XmlReader reader)
        {
            if (!this.IsReferenceElement(reader.LocalName))
            {
                this.UnknownContentHandler.Handle(reader);
                return;
            }

            var lineInfo = reader as IXmlLineInfo;

            this.ownerReferences.Add(new OwnerReference
            {
                ElementName = reader.LocalName,
                QualifiedName = reader.Name,
                Reference = reader.GetAttribute("ref"),
                LineNumber = lineInfo?.LineNumber ?? 0,
                LinePosition = lineInfo?.LinePosition ?? 0
            });

            this.ReadChildElements(reader, element =>
            {
                if (!this.SetReference(this.modelError, element.LocalName, element.GetAttribute("ref")))
                {
                    this.UnknownContentHandler.Handle(element);
                }
                else
                {
                    this.UnknownContentHandler.HandleChildElements(element);
                }
            });
        }

        /// <summary>
        /// A reference to an element that has the error
        /// </summary>
        private sealed class OwnerReference
        {
            /// <summary>
            /// Gets or sets the local name of the XML element that contains the reference
            /// </summary>
            public string ElementName { get; set; }

            /// <summary>
            /// Gets or sets the name of the XML element including its prefix, which is used to report it
            /// </summary>
            public string QualifiedName { get; set; }

            /// <summary>
            /// Gets or sets the unique identifier that is referred to
            /// </summary>
            public string Reference { get; set; }

            /// <summary>
            /// Gets or sets the line of the XML element
            /// </summary>
            public int LineNumber { get; set; }

            /// <summary>
            /// Gets or sets the position in the line of the XML element
            /// </summary>
            public int LinePosition { get; set; }
        }
    }
}
