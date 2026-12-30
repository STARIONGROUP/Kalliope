// -------------------------------------------------------------------------------------------------
// <copyright file="DynamicObjectAddPartialIdentifierErrorXmlReader.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="DynamicObjectAddPartialIdentifierErrorXmlReader"/> is to deserialize a <see cref="DynamicObjectAddPartialIdentifierError"/>
    /// from an .orm XML file
    /// </summary>
    public class DynamicObjectAddPartialIdentifierErrorXmlReader : ModelErrorXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DynamicObjectAddPartialIdentifierErrorXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public DynamicObjectAddPartialIdentifierErrorXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Creates the <see cref="DynamicObjectAddPartialIdentifierError"/> and reads its own XML attributes
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <returns>
        /// The <see cref="DynamicObjectAddPartialIdentifierError"/>
        /// </returns>
        protected override ModelError CreateModelError(XmlReader reader)
        {
            var modelError = new DynamicObjectAddPartialIdentifierError();

            return modelError;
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
                case "ObjectUnifier":
                case "PathRoot":
                case "PathedRole":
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
                case "ObjectUnifier":
                    if (owner is Kalliope.DTO.PathObjectUnifier objectUnifierOwner)
                    {
                        objectUnifierOwner.DynamicObjectAddPartialIdentifierError = modelError.Id;
                        return true;
                    }

                    return false;
                case "PathRoot":
                    if (owner is Kalliope.DTO.RolePathObjectTypeRoot pathRootOwner)
                    {
                        pathRootOwner.DynamicObjectAddPartialIdentifierError = modelError.Id;
                        return true;
                    }

                    return false;
                case "PathedRole":
                    if (owner is Kalliope.DTO.PathedRole pathedRoleOwner)
                    {
                        pathedRoleOwner.DynamicObjectAddPartialIdentifierError = modelError.Id;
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
