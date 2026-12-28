// -------------------------------------------------------------------------------------------------
// <copyright file="MandatoryConstraintXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="MandatoryConstraintXmlReader"/> is to deserialize a <see cref="MandatoryConstraint"/>
    /// from an .orm XML file
    /// </summary>
    public class MandatoryConstraintXmlReader : SetConstraintXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MandatoryConstraintXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public MandatoryConstraintXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="MandatoryConstraint"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="mandatoryConstraint">
        /// The subject <see cref="MandatoryConstraint"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(MandatoryConstraint mandatoryConstraint, XmlReader reader, List<ModelThing> modelThings)
        {
            // the attributes are not available anymore after the base class has read the elements
            var isSimple = reader.GetAttribute("IsSimple");
            if (isSimple != null)
            {
                mandatoryConstraint.IsSimple = XmlConvert.ToBoolean(isSimple);
            }

            var isImplied = reader.GetAttribute("IsImplied");
            if (isImplied != null)
            {
                mandatoryConstraint.IsImplied = XmlConvert.ToBoolean(isImplied);
            }

            base.ReadXml(mandatoryConstraint, reader, modelThings);
        }

        /// <summary>
        /// Reads an element that is contained by the <see cref="MandatoryConstraint"/>
        /// </summary>
        /// <param name="setConstraint">
        /// The <see cref="MandatoryConstraint"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        protected override void ReadElement(SetConstraint setConstraint, XmlReader reader, List<ModelThing> modelThings)
        {
            var mandatoryConstraint = (MandatoryConstraint)setConstraint;

            switch (reader.LocalName)
            {
                case "ImpliedByObjectType":
                    mandatoryConstraint.ImpliedByObjectType = reader.GetAttribute("ref");
                    break;
                case "InherentForObjectType":
                    mandatoryConstraint.InherentForObjectType = reader.GetAttribute("ref");
                    break;
                case "ExclusiveOrExclusionConstraint":
                    mandatoryConstraint.ExclusiveOrExclusionConstraint = reader.GetAttribute("ref");
                    break;
                default:
                    base.ReadElement(setConstraint, reader, modelThings);
                    break;
            }
        }
    }
}
