// -------------------------------------------------------------------------------------------------
// <copyright file="OrmFormatVerifier.cs" company="Starion Group S.A.">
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

namespace Kalliope.Xml
{
    using System;
    using System.Xml;

    /// <summary>
    /// The purpose of the <see cref="OrmFormatVerifier"/> is to verify that a file has the format that is supported,
    /// which is version 2006-04 with ORM2 as the root element
    /// </summary>
    internal static class OrmFormatVerifier
    {
        /// <summary>
        /// The XML namespace of the root element
        /// </summary>
        private const string RootNamespace = "http://schemas.neumont.edu/ORM/2006-04/ORMRoot";

        /// <summary>
        /// The XML namespace of the ORM model
        /// </summary>
        private const string CoreNamespace = "http://schemas.neumont.edu/ORM/2006-04/ORMCore";

        /// <summary>
        /// The last part of the XML namespace of the ORM model, which all versions of the format have in common
        /// </summary>
        private const string CoreNamespaceSuffix = "/ORMCore";

        /// <summary>
        /// Moves the <see cref="XmlReader"/> to the root element and verifies that it is the root of a supported ORM file
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned before the root element
        /// </param>
        /// <exception cref="UnsupportedOrmFormatException">
        /// thrown when the content is not XML or when the root element is not supported
        /// </exception>
        internal static void MoveToRoot(XmlReader reader)
        {
            try
            {
                reader.MoveToContent();
            }
            catch (XmlException exception)
            {
                throw new UnsupportedOrmFormatException($"The file is not an ORM file, it cannot be read as XML: {exception.Message}", exception);
            }

            if (reader.LocalName == "ORM2")
            {
                if (reader.NamespaceURI != RootNamespace)
                {
                    throw new UnsupportedOrmFormatException($"The ORM format with namespace '{reader.NamespaceURI}' is not supported, only '{RootNamespace}' is.");
                }

                return;
            }

            if (reader.LocalName == "ORMModel")
            {
                throw new UnsupportedOrmFormatException($"The file has an ORMModel as root element, with namespace '{reader.NamespaceURI}'. Only files with an ORM2 root element are supported.");
            }

            throw new UnsupportedOrmFormatException($"The file is not an ORM file: the root element is '{reader.Name}', with namespace '{reader.NamespaceURI}', and not ORM2.");
        }

        /// <summary>
        /// Verifies that the ORM model on which the <see cref="XmlReader"/> is positioned does not use another version of the format
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the ORMModel element
        /// </param>
        /// <exception cref="UnsupportedOrmFormatException">
        /// thrown when the ORM model uses another version of the format
        /// </exception>
        internal static void VerifyModel(XmlReader reader)
        {
            if (reader.NamespaceURI != CoreNamespace && reader.NamespaceURI.EndsWith(CoreNamespaceSuffix, StringComparison.Ordinal))
            {
                throw new UnsupportedOrmFormatException($"The ORM model format with namespace '{reader.NamespaceURI}' is not supported, only '{CoreNamespace}' is.");
            }
        }
    }
}
