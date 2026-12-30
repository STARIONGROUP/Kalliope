// -------------------------------------------------------------------------------------------------
// <copyright file="IOrmXmlReader.cs" company="Starion Group S.A.">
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
    using System.Collections.Generic;
    using System.IO;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml.Schema;

    using Kalliope.DTO;

    /// <summary>
    /// The purpose of the <see cref="IOrmXmlReader"/> is to read .orm models and return the content as an object graph
    /// </summary>
    public interface IOrmXmlReader
    {
        /// <summary>
        /// Reads a <see cref="OrmRoot"/> from an .orm file
        /// </summary>
        /// <param name="xmlFilePath">
        /// The Path of the .orm file to deserialize
        /// </param>
        /// <param name="validate">
        /// a value indicating whether the XML document needs to be validated or not. The extensions of which the schema is
        /// not included in Kalliope are not validated
        /// </param>
        /// <param name="validationEventHandler">
        /// The <see cref="ValidationEventHandler"/> that processes the problems that are found by the validation. When it is null, an
        /// invalid file causes an exception and warnings are ignored
        /// </param>
        /// <returns>
        /// An <see cref="IEnumerable{ModelThing}"/> which have been read from the data-source
        /// </returns>
        /// <exception cref="ArgumentException">
        /// thrown when there is a <paramref name="validationEventHandler"/> and <paramref name="validate"/> is false, or when the
        /// path is null or empty
        /// </exception>
        /// <exception cref="XmlSchemaValidationException">
        /// thrown when <paramref name="validate"/> is true, the content is not valid and there is no <paramref name="validationEventHandler"/>
        /// </exception>
        /// <exception cref="FormatException">
        /// thrown when an attribute has a value that cannot be read, also when this is reported to the <paramref name="validationEventHandler"/>
        /// </exception>
        /// <exception cref="UnsupportedOrmFormatException">
        /// thrown when the content is not an ORM file, or uses a version of the ORM format that is not supported
        /// </exception>
        IEnumerable<ModelThing> Read(string xmlFilePath, bool validate = false, ValidationEventHandler validationEventHandler = null);

        /// <summary>
        /// Reads a <see cref="OrmRoot"/> from an .orm <see cref="Stream"/>
        /// </summary>
        /// <param name="stream">
        /// The <see cref="Stream"/> that contains the .orm file to read
        /// </param>
        /// <param name="validate">
        /// a value indicating whether the XML document needs to be validated or not. The extensions of which the schema is
        /// not included in Kalliope are not validated
        /// </param>
        /// <param name="validationEventHandler">
        /// The <see cref="ValidationEventHandler"/> that processes the problems that are found by the validation. When it is null, an
        /// invalid file causes an exception and warnings are ignored
        /// </param>
        /// <returns>
        /// An <see cref="IEnumerable{ModelThing}"/> which have been read from the data-source
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// thrown when the <paramref name="stream"/> is null
        /// </exception>
        /// <exception cref="ArgumentException">
        /// thrown when there is a <paramref name="validationEventHandler"/> and <paramref name="validate"/> is false, or when the
        /// <paramref name="stream"/> is empty
        /// </exception>
        /// <exception cref="XmlSchemaValidationException">
        /// thrown when <paramref name="validate"/> is true, the content is not valid and there is no <paramref name="validationEventHandler"/>
        /// </exception>
        /// <exception cref="FormatException">
        /// thrown when an attribute has a value that cannot be read, also when this is reported to the <paramref name="validationEventHandler"/>
        /// </exception>
        /// <exception cref="UnsupportedOrmFormatException">
        /// thrown when the content is not an ORM file, or uses a version of the ORM format that is not supported
        /// </exception>
        IEnumerable<ModelThing> Read(Stream stream, bool validate = false, ValidationEventHandler validationEventHandler = null);

        /// <summary>
        /// Asynchronously reads a <see cref="OrmRoot"/> from an .orm file
        /// </summary>
        /// <param name="xmlFilePath">
        /// The Path of the .orm file to deserialize
        /// </param>
        /// <param name="token">
        /// A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <param name="validate">
        /// a value indicating whether the XML document needs to be validated or not. The extensions of which the schema is
        /// not included in Kalliope are not validated
        /// </param>
        /// <param name="validationEventHandler">
        /// The <see cref="ValidationEventHandler"/> that processes the problems that are found by the validation. When it is null, an
        /// invalid file causes an exception and warnings are ignored
        /// </param>
        /// <returns>
        /// An <see cref="IEnumerable{ModelThing}"/> which have been read from the data-source
        /// </returns>
        /// <exception cref="ArgumentException">
        /// thrown when there is a <paramref name="validationEventHandler"/> and <paramref name="validate"/> is false, or when the
        /// path is null or empty
        /// </exception>
        /// <exception cref="XmlSchemaValidationException">
        /// thrown when <paramref name="validate"/> is true, the content is not valid and there is no <paramref name="validationEventHandler"/>
        /// </exception>
        /// <exception cref="FormatException">
        /// thrown when an attribute has a value that cannot be read, also when this is reported to the <paramref name="validationEventHandler"/>
        /// </exception>
        /// <exception cref="UnsupportedOrmFormatException">
        /// thrown when the content is not an ORM file, or uses a version of the ORM format that is not supported
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// thrown when the <paramref name="token"/> is cancelled before the content is loaded
        /// </exception>
        Task<IEnumerable<ModelThing>> ReadAsync(string xmlFilePath, CancellationToken token, bool validate = false, ValidationEventHandler validationEventHandler = null);

        /// <summary>
        /// Asynchronously reads a <see cref="OrmRoot"/> from an .orm <see cref="Stream"/>
        /// </summary>
        /// <param name="stream">
        /// The <see cref="Stream"/> that contains the .orm file to read
        /// </param>
        /// <param name="token">
        /// A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <param name="validate">
        /// a value indicating whether the XML document needs to be validated or not. The extensions of which the schema is
        /// not included in Kalliope are not validated
        /// </param>
        /// <param name="validationEventHandler">
        /// The <see cref="ValidationEventHandler"/> that processes the problems that are found by the validation. When it is null, an
        /// invalid file causes an exception and warnings are ignored
        /// </param>
        /// <returns>
        /// An <see cref="IEnumerable{ModelThing}"/> which have been read from the data-source
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// thrown when the <paramref name="stream"/> is null
        /// </exception>
        /// <exception cref="ArgumentException">
        /// thrown when there is a <paramref name="validationEventHandler"/> and <paramref name="validate"/> is false, or when the
        /// <paramref name="stream"/> is empty
        /// </exception>
        /// <exception cref="XmlSchemaValidationException">
        /// thrown when <paramref name="validate"/> is true, the content is not valid and there is no <paramref name="validationEventHandler"/>
        /// </exception>
        /// <exception cref="FormatException">
        /// thrown when an attribute has a value that cannot be read, also when this is reported to the <paramref name="validationEventHandler"/>
        /// </exception>
        /// <exception cref="UnsupportedOrmFormatException">
        /// thrown when the content is not an ORM file, or uses a version of the ORM format that is not supported
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// thrown when the <paramref name="token"/> is cancelled before the content is loaded
        /// </exception>
        Task<IEnumerable<ModelThing>> ReadAsync(Stream stream, CancellationToken token, bool validate = false, ValidationEventHandler validationEventHandler = null);
    }
}
