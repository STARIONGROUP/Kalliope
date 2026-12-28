// -------------------------------------------------------------------------------------------------
// <copyright file="UniquenessConstraintXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="UniquenessConstraintXmlReader"/> is to deserialize an <see cref="UniquenessConstraint"/>
    /// from an .orm XML file
    /// </summary>
    public class UniquenessConstraintXmlReader : SetConstraintXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UniquenessConstraintXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public UniquenessConstraintXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="UniquenessConstraint"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="uniquenessConstraint">
        /// The subject <see cref="UniquenessConstraint"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(UniquenessConstraint uniquenessConstraint, XmlReader reader, List<ModelThing> modelThings)
        {
            // the attributes are not available anymore after the base class has read the elements
            var isInternal = reader.GetAttribute("IsInternal");
            if (isInternal != null)
            {
                uniquenessConstraint.IsInternal = XmlConvert.ToBoolean(isInternal);
            }

            base.ReadXml(uniquenessConstraint, reader, modelThings);

            // the file contains the reference to the identified object type only
            uniquenessConstraint.IsPreferred = !string.IsNullOrEmpty(uniquenessConstraint.PreferredIdentifierFor);
        }

        /// <summary>
        /// Reads an element that is contained by the <see cref="UniquenessConstraint"/>
        /// </summary>
        /// <param name="setConstraint">
        /// The <see cref="UniquenessConstraint"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        protected override void ReadElement(SetConstraint setConstraint, XmlReader reader, List<ModelThing> modelThings)
        {
            var uniquenessConstraint = (UniquenessConstraint)setConstraint;

            switch (reader.LocalName)
            {
                case "PreferredIdentifierFor":
                    uniquenessConstraint.PreferredIdentifierFor = reader.GetAttribute("ref");
                    break;
                default:
                    base.ReadElement(setConstraint, reader, modelThings);
                    break;
            }
        }
    }
}
