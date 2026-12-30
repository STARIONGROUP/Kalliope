// -------------------------------------------------------------------------------------------------
// <copyright file="OrmXmlReader.cs" company="Starion Group S.A.">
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
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Resources;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.Schema;

    using Kalliope.DTO;
    using Kalliope.Xml.Readers;

    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Abstractions;

    /// <summary>
    /// The purpose of the <see cref="OrmXmlReader"/> is to read .orm models and return the content as an object graph
    /// </summary>
    public class OrmXmlReader : IOrmXmlReader
    {
        /// <summary>
        /// The size of the buffer, in bytes, that is used to load the content asynchronously
        /// </summary>
        private const int BufferSize = 81920;

        /// <summary>
        /// The names of the embedded resources that contain the schemas of the supported ORM format
        /// </summary>
        private static readonly string[] SchemaResourceNames = { "ORM2Root.xsd", "ORM2Core.xsd", "ORM2Diagram.xsd", "CustomProperties.xsd" };

        /// <summary>
        /// The <see cref="ILogger"/> used to log
        /// </summary>
        private readonly ILogger<OrmXmlReader> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrmXmlReader"/> class.
        /// </summary>
        /// <param name="loggerFactory">
        /// The (injected) <see cref="ILoggerFactory"/> used to setup logging
        /// </param>
        public OrmXmlReader(ILoggerFactory loggerFactory = null)
        {
            this.logger = loggerFactory == null ? NullLogger<OrmXmlReader>.Instance : loggerFactory.CreateLogger<OrmXmlReader>();
        }

        /// <summary>
        /// Gets or sets a value indicating how XML elements and attribute values that are not supported are handled: when true a
        /// <see cref="NotSupportedException"/> is thrown, when false they are skipped and logged as a warning
        /// </summary>
        /// <remarks>
        /// The default value is false. The abstraction model, the relational model and the diagram display that NORMA writes are not in the
        /// scope of Kalliope. They are skipped without a warning or an exception, whatever the value is
        /// </remarks>
        public bool Strict { get; set; }

        /// <summary>
        /// Reads a <see cref="ORMModel"/> from an .orm file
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
        /// <exception cref="UnsupportedOrmFormatException">
        /// thrown when the content is not an ORM file, or uses a version of the ORM format that is not supported
        /// </exception>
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
        public IEnumerable<DTO.ModelThing> Read(string xmlFilePath, bool validate = false, ValidationEventHandler validationEventHandler = null)
        {
            if (string.IsNullOrEmpty(xmlFilePath))
            {
                throw new ArgumentException("The xml file path may not be null or empty");
            }

            using (var fileStream = File.OpenRead(xmlFilePath))
            {
                var sw = Stopwatch.StartNew();

                this.logger.LogTrace("start reading from {path}", xmlFilePath);

                var result = this.Read(fileStream, validate, validationEventHandler);

                this.logger.LogTrace("File {path} read in {time} [ms]", xmlFilePath, sw.ElapsedMilliseconds);

                return result;
            }
        }

        /// <summary>
        /// Reads a <see cref="ORMModel"/> from an .orm <see cref="Stream"/>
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
        /// <exception cref="UnsupportedOrmFormatException">
        /// thrown when the content is not an ORM file, or uses a version of the ORM format that is not supported
        /// </exception>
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
        public IEnumerable<DTO.ModelThing> Read(Stream stream, bool validate = false, ValidationEventHandler validationEventHandler = null)
        {
            if (!validate && validationEventHandler != null)
            {
                throw new ArgumentException("validationEventHandler must be null when validate is false");
            }

            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream), $"The {nameof(stream)} may not be null");
            }

            if (stream.Length == 0)
            {
                throw new ArgumentException($"The {nameof(stream)} may not be empty", nameof(stream));
            }

            return this.ReadOrmRoot(stream, validate, validationEventHandler);
        }

        /// <summary>
        /// Asynchronously reads a <see cref="ORMModel"/> from an .orm file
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
        /// <remarks>
        /// The content is loaded into memory asynchronously. The model is then read from memory, which is not asynchronous and cannot be
        /// cancelled
        /// </remarks>
        /// <exception cref="UnsupportedOrmFormatException">
        /// thrown when the content is not an ORM file, or uses a version of the ORM format that is not supported
        /// </exception>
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
        /// <exception cref="OperationCanceledException">
        /// thrown when the <paramref name="token"/> is cancelled before the content is loaded
        /// </exception>
        public async Task<IEnumerable<DTO.ModelThing>> ReadAsync(string xmlFilePath, CancellationToken token, bool validate = false, ValidationEventHandler validationEventHandler = null)
        {
            if (string.IsNullOrEmpty(xmlFilePath))
            {
                throw new ArgumentException("The xml file path may not be null or empty");
            }

            using (var fileStream = new FileStream(xmlFilePath, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize, true))
            {
                var sw = Stopwatch.StartNew();

                this.logger.LogTrace("start reading from {path}", xmlFilePath);

                var result = await this.ReadAsync(fileStream, token, validate, validationEventHandler).ConfigureAwait(false);

                this.logger.LogTrace("File {path} read in {time} [ms]", xmlFilePath, sw.ElapsedMilliseconds);

                return result;
            }
        }

        /// <summary>
        /// Asynchronously reads a <see cref="ORMModel"/> from an .orm <see cref="Stream"/>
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
        /// <remarks>
        /// The content is loaded into memory asynchronously. The model is then read from memory, which is not asynchronous and cannot be
        /// cancelled
        /// </remarks>
        /// <exception cref="UnsupportedOrmFormatException">
        /// thrown when the content is not an ORM file, or uses a version of the ORM format that is not supported
        /// </exception>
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
        /// <exception cref="OperationCanceledException">
        /// thrown when the <paramref name="token"/> is cancelled before the content is loaded
        /// </exception>
        public async Task<IEnumerable<DTO.ModelThing>> ReadAsync(Stream stream, CancellationToken token, bool validate = false, ValidationEventHandler validationEventHandler = null)
        {
            if (!validate && validationEventHandler != null)
            {
                throw new ArgumentException("validationEventHandler must be null when validate is false");
            }

            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream), $"The {nameof(stream)} may not be null");
            }

            using (var content = new MemoryStream())
            {
                await stream.CopyToAsync(content, BufferSize, token).ConfigureAwait(false);

                // the length of a stream that comes from a network is not known before it is loaded
                if (content.Length == 0)
                {
                    throw new ArgumentException($"The {nameof(stream)} may not be empty", nameof(stream));
                }

                content.Position = 0;

                return this.ReadOrmRoot(content, validate, validationEventHandler);
            }
        }

        /// <summary>
        /// Read the provided <see cref="Stream"/> to <see cref="OrmRoot"/>
        /// </summary>
        /// <param name="stream">
        /// The <see cref="Stream"/> that contains the .orm file to deserialize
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
        private IEnumerable<DTO.ModelThing> ReadOrmRoot(Stream stream, bool validate = false, ValidationEventHandler validationEventHandler = null)
        {
            if (validate)
            {
                // a validating XmlReader adds the default values of the schemas to the content. The validation is done
                // separately to make sure that it does not influence the result
                var position = stream.Position;
                Validate(stream, validationEventHandler);
                stream.Position = position;
            }

            this.logger.LogTrace("reading from ORM file");

            var result = new List<DTO.ModelThing>();

            using (var xmlReader = XmlReader.Create(stream))
            {
                var sw = Stopwatch.StartNew();

                this.logger.LogTrace("starting to read xml");

                OrmFormatVerifier.MoveToRoot(xmlReader);

                var ormRoot = new OrmRoot();
                var ormRootXmlReader = new OrmRootXmlReader(new UnknownContentHandler(this.logger, this.Strict));
                ormRootXmlReader.ReadXml(ormRoot, xmlReader, result);
                result.Add(ormRoot);

                this.logger.LogTrace("xml read in {time}", sw.ElapsedMilliseconds);
                sw.Stop();
            }

            return result;
        }

        /// <summary>
        /// Validates the content of a <see cref="Stream"/> against the schemas of the supported ORM format
        /// </summary>
        /// <param name="stream">
        /// The <see cref="Stream"/> that contains the .orm file
        /// </param>
        /// <param name="validationEventHandler">
        /// The <see cref="ValidationEventHandler"/> that processes the problems that are found; when null, an error is thrown
        /// </param>
        /// <exception cref="UnsupportedOrmFormatException">
        /// thrown when the content is not an ORM file, or uses a version of the ORM format that is not supported
        /// </exception>
        private static void Validate(Stream stream, ValidationEventHandler validationEventHandler)
        {
            var schemaSet = new XmlSchemaSet { XmlResolver = new OrmSchemaResolver() };

            // the schemas import each other without a location, so each of them has to be added
            foreach (var schemaResourceName in SchemaResourceNames)
            {
                schemaSet.Add(GetSchemaFromResource(schemaResourceName));
            }

            schemaSet.Compile();

            var settings = new XmlReaderSettings { ValidationType = ValidationType.Schema, Schemas = schemaSet };
            settings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
            settings.ValidationEventHandler += validationEventHandler;

            using (var xmlReader = XmlReader.Create(stream))
            {
                OrmFormatVerifier.MoveToRoot(xmlReader);

                var document = XDocument.Load(xmlReader, LoadOptions.PreserveWhitespace | LoadOptions.SetLineInfo);

                foreach (var model in document.Root.Elements().Where(x => x.Name.LocalName == "ORMModel"))
                {
                    OrmFormatVerifier.VerifyModel(model.Name.NamespaceName);
                }

                RemoveExtensionsWithoutSchema(document.Root, schemaSet);

                using (var documentReader = document.CreateReader())
                using (var validatingReader = XmlReader.Create(documentReader, settings))
                {
                    while (validatingReader.Read())
                    {
                        // reading the content validates it
                    }
                }
            }
        }

        /// <summary>
        /// Removes the elements and attributes of the extensions of which the schema is not included, and the elements that refer to
        /// a removed element. NORMA does the same with the extensions that are not loaded, before it validates a file
        /// </summary>
        /// <param name="root">
        /// The root element of the ORM file
        /// </param>
        /// <param name="schemaSet">
        /// The schemas that are used to validate
        /// </param>
        private static void RemoveExtensionsWithoutSchema(XElement root, XmlSchemaSet schemaSet)
        {
            // content without a namespace is not an extension, and the XSI attributes are part of XML schema itself
            bool IsExtension(XName name) => name.NamespaceName != string.Empty && name.NamespaceName != XmlSchema.InstanceNamespace && !schemaSet.Contains(name.NamespaceName);

            root.DescendantsAndSelf().Attributes().Where(x => !x.IsNamespaceDeclaration && IsExtension(x.Name)).Remove();

            var removedIds = new HashSet<string>();
            var elements = root.Descendants().Where(x => IsExtension(x.Name)).ToList();

            while (elements.Count > 0)
            {
                removedIds.UnionWith(elements.DescendantsAndSelf().Attributes("id").Select(x => x.Value));
                elements.Remove();

                elements = root.Descendants()
                    .Where(x => x.Attributes().Any(y => y.Name != "id" && removedIds.Contains(y.Value)))
                    .ToList();
            }
        }

        /// <summary>
        /// Gets a schema from the embedded resources.
        /// </summary>
        /// <param name="resourceName">
        /// The resource Name.
        /// </param>
        /// <returns>
        /// The <see cref="XmlSchema"/>
        /// </returns>
        /// <exception cref="MissingManifestResourceException">
        /// the schema resource could not be found.
        /// </exception>
        private static XmlSchema GetSchemaFromResource(string resourceName)
        {
            var type = typeof(OrmXmlReader);
            var schemaResourceName = $"{type.Namespace}.Resources.{resourceName}";

            using (var stream = type.Assembly.GetManifestResourceStream(schemaResourceName))
            {
                if (stream == null)
                {
                    throw new MissingManifestResourceException($"The {schemaResourceName} resource could not be found");
                }

                return XmlSchema.Read(stream, null);
            }
        }
    }
}
