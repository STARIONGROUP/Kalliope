// -------------------------------------------------------------------------------------------------
// <copyright file="OrmXmlReaderAsyncTestFixture.cs" company="Starion Group S.A.">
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

namespace Kalliope.Xml.Tests.OrmXmlReaders
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.IO.Compression;
    using System.Linq;
    using System.Text.Json;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml.Schema;

    using Kalliope.DTO;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests for the asynchronous methods of the <see cref="OrmXmlReader"/>
    /// </summary>
    [TestFixture]
    public class OrmXmlReaderAsyncTestFixture
    {
        /// <summary>
        /// Gets the folder with the test models
        /// </summary>
        private static string DataDirectory => Path.Combine(TestContext.CurrentContext.TestDirectory, "Data");

        /// <summary>
        /// Verifies that the asynchronous method gives the same result as the synchronous one, or the same exception, for every
        /// test model
        /// </summary>
        /// <returns>
        /// An awaitable <see cref="Task"/>
        /// </returns>
        [Test]
        public async Task Verify_that_every_file_gives_the_same_result_as_the_synchronous_method()
        {
            var numberOfFilesRead = 0;

            foreach (var path in Directory.EnumerateFiles(DataDirectory, "*.orm", SearchOption.AllDirectories))
            {
                List<string> expected;

                try
                {
                    expected = Describe(new OrmXmlReader().Read(path));
                }
                catch (Exception exception)
                {
                    Assert.That(async () => await new OrmXmlReader().ReadAsync(path, CancellationToken.None), Throws.TypeOf(exception.GetType()).With.Message.EqualTo(exception.Message), path);

                    continue;
                }

                Assert.That(Describe(await new OrmXmlReader().ReadAsync(path, CancellationToken.None)), Is.EqualTo(expected), path);

                numberOfFilesRead++;
            }

            Assert.That(numberOfFilesRead, Is.GreaterThan(100));
        }

        /// <summary>
        /// Verifies that a stream of which the length is not known, such as one from a network, can be read
        /// </summary>
        /// <returns>
        /// An awaitable <see cref="Task"/>
        /// </returns>
        [Test]
        public async Task Verify_that_a_stream_without_a_length_can_be_read()
        {
            var path = FindFile("Talent.orm");
            var compressed = new MemoryStream();

            using (var zipStream = new GZipStream(compressed, CompressionMode.Compress, true))
            {
                var content = File.ReadAllBytes(path);
                zipStream.Write(content, 0, content.Length);
            }

            compressed.Position = 0;

            using (var stream = new GZipStream(compressed, CompressionMode.Decompress))
            {
                Assert.That(stream.CanSeek, Is.False);

                var modelThings = await new OrmXmlReader().ReadAsync(stream, CancellationToken.None, true);

                Assert.That(Describe(modelThings), Is.EqualTo(Describe(new OrmXmlReader().Read(path))));
            }
        }

        /// <summary>
        /// Verifies that the content is validated when this is requested: without a handler an invalid file causes an exception, and
        /// with a handler the problems are reported and the file is read
        /// </summary>
        /// <returns>
        /// An awaitable <see cref="Task"/>
        /// </returns>
        [Test]
        public async Task Verify_that_the_content_is_validated()
        {
            var path = FindFile("UndeclaredReference.orm");
            var reader = new OrmXmlReader();

            Assert.That(async () => await reader.ReadAsync(path, CancellationToken.None, true), Throws.InstanceOf<XmlSchemaValidationException>());

            var problems = new List<string>();
            var modelThings = await reader.ReadAsync(path, CancellationToken.None, true, (sender, args) => problems.Add(args.Message));

            Assert.That(problems, Is.Not.Empty);
            Assert.That(modelThings, Is.Not.Empty);
        }

        /// <summary>
        /// Verifies that incorrect arguments cause an exception
        /// </summary>
        [Test]
        public void Verify_that_incorrect_arguments_throw()
        {
            var reader = new OrmXmlReader();

            Assert.That(async () => await reader.ReadAsync(string.Empty, CancellationToken.None), Throws.ArgumentException);
            Assert.That(async () => await reader.ReadAsync((string)null, CancellationToken.None), Throws.ArgumentException);
            Assert.That(async () => await reader.ReadAsync((Stream)null, CancellationToken.None), Throws.ArgumentNullException);
            Assert.That(async () => await reader.ReadAsync(new MemoryStream(), CancellationToken.None), Throws.ArgumentException.With.Message.Contains("may not be empty"));
            Assert.That(async () => await reader.ReadAsync(FindFile("Talent.orm"), CancellationToken.None, false, (sender, args) => { }), Throws.ArgumentException);
        }

        /// <summary>
        /// Verifies that nothing is read when the token is cancelled
        /// </summary>
        [Test]
        public void Verify_that_a_cancelled_token_throws()
        {
            using (var source = new CancellationTokenSource())
            {
                source.Cancel();

                Assert.That(async () => await new OrmXmlReader().ReadAsync(FindFile("Talent.orm"), source.Token), Throws.InstanceOf<OperationCanceledException>());
            }
        }

        /// <summary>
        /// Finds a test model
        /// </summary>
        /// <param name="fileName">
        /// The name of the file
        /// </param>
        /// <returns>
        /// The path of the file
        /// </returns>
        private static string FindFile(string fileName)
        {
            return Directory.EnumerateFiles(DataDirectory, fileName, SearchOption.AllDirectories).Single();
        }

        /// <summary>
        /// Describes the objects that are read, with the values of all their properties
        /// </summary>
        /// <param name="modelThings">
        /// The objects that are read
        /// </param>
        /// <returns>
        /// A text for each object
        /// </returns>
        private static List<string> Describe(IEnumerable<ModelThing> modelThings)
        {
            return modelThings.Select(x => $"{x.GetType().Name} {JsonSerializer.Serialize(x, x.GetType())}").ToList();
        }
    }
}
