// -------------------------------------------------------------------------------------------------
// <copyright file="ExclusionContradictsSubsetErrorXmlReader.cs" company="Starion Group S.A.">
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

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------

namespace Kalliope.Xml.Readers
{
    using System.Xml;

    using Kalliope.DTO;

    /// <summary>
    /// The purpose of the <see cref="ExclusionContradictsSubsetErrorXmlReader"/> is to deserialize a <see cref="ExclusionContradictsSubsetError"/>
    /// from an .orm XML file
    /// </summary>
    public class ExclusionContradictsSubsetErrorXmlReader : ModelErrorXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ExclusionContradictsSubsetErrorXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public ExclusionContradictsSubsetErrorXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Creates the <see cref="ExclusionContradictsSubsetError"/> and reads its own XML attributes
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <returns>
        /// The <see cref="ExclusionContradictsSubsetError"/>
        /// </returns>
        protected override ModelError CreateModelError(XmlReader reader)
        {
            var modelError = new ExclusionContradictsSubsetError();

            return modelError;
        }

        /// <summary>
        /// Queries whether an XML element contains a list of references
        /// </summary>
        /// <param name="elementName">
        /// The local name of the XML element
        /// </param>
        /// <returns>
        /// true when the element contains a list of references
        /// </returns>
        protected override bool IsContainerElement(string elementName)
        {
            switch (elementName)
            {
                case "Constraints":
                    return true;
                default:
                    return false;
            }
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
        protected override bool IsReferenceElement(string elementName)
        {
            switch (elementName)
            {
                case "ExclusionConstraintThatContradictsWithSubset":
                case "SubsetConstraint":
                    return true;
                default:
                    return false;
            }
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
        protected override bool SetOwner(ModelError modelError, string elementName, OrmModelElement owner)
        {
            switch (elementName)
            {
                case "ExclusionConstraintThatContradictsWithSubset":
                    if (owner is Kalliope.DTO.SetComparisonConstraint exclusionConstraintThatContradictsWithSubsetOwner)
                    {
                        exclusionConstraintThatContradictsWithSubsetOwner.ExclusionContradictsSubsetError = modelError.Id;
                        exclusionConstraintThatContradictsWithSubsetOwner.ContradictionError.Add(modelError.Id);
                        return true;
                    }

                    return false;
                case "SubsetConstraint":
                    if (owner is Kalliope.DTO.SetComparisonConstraint subsetConstraintOwner)
                    {
                        subsetConstraintOwner.ExclusionContradictsSubsetError = modelError.Id;
                        subsetConstraintOwner.ContradictionError.Add(modelError.Id);
                        return true;
                    }

                    return false;
                default:
                    return false;
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
