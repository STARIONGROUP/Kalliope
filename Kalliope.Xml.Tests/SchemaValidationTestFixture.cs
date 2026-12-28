// -------------------------------------------------------------------------------------------------
// <copyright file="SchemaValidationTestFixture.cs" company="Starion Group S.A.">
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

namespace Kalliope.Xml.Tests
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text.Json;
    using System.Xml.Schema;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests for the validation of .orm files by the <see cref="OrmXmlReader"/> and the <see cref="OrmFileReader"/>
    /// </summary>
    [TestFixture]
    public class SchemaValidationTestFixture
    {
        /// <summary>
        /// The problems of the files that are not valid, all other files in the Data directory are
        /// </summary>
        private static readonly Dictionary<string, string[]> ExpectedProblems = new Dictionary<string, string[]>
        {
            { "HandMade.orm", new[] { "invalid child element 'ElementOrganizations'" } },
            { "UndeclaredReference.orm", new[] { "Reference to undeclared ID is '_Missing'" } }
        };

        /// <summary>
        /// Gets the full path of the Data directory
        /// </summary>
        private static string DataDirectory => Path.Combine(TestContext.CurrentContext.TestDirectory, "Data");

        /// <summary>
        /// Verifies for every .orm file in a supported format that the validation reports the expected problems, and that validation
        /// does not change what is read
        /// </summary>
        [Test]
        public void Verify_that_the_files_are_valid_and_that_validation_does_not_change_the_result()
        {
            var validated = 0;

            Assert.Multiple(() =>
            {
                foreach (var path in Directory.EnumerateFiles(DataDirectory, "*.orm", SearchOption.AllDirectories))
                {
                    string expected;

                    try
                    {
                        expected = Serialize(new OrmXmlReader().Read(path));
                    }
                    catch (UnsupportedOrmFormatException)
                    {
                        Assert.That(() => new OrmXmlReader().Read(path, true), Throws.TypeOf<UnsupportedOrmFormatException>(), path);
                        continue;
                    }

                    var problems = new List<string>();
                    var actual = Serialize(new OrmXmlReader().Read(path, true, (sender, args) => problems.Add(args.Message)));

                    if (!ExpectedProblems.TryGetValue(Path.GetFileName(path), out var expectedProblems))
                    {
                        expectedProblems = Array.Empty<string>();
                    }

                    Assert.That(problems, Has.Count.EqualTo(expectedProblems.Length), $"{path}: {string.Join(Environment.NewLine, problems)}");
                    Assert.That(expectedProblems.Where(x => !problems.Any(y => y.Contains(x))), Is.Empty, path);
                    Assert.That(actual == expected, Is.True, $"{path}: the result with validation is different");

                    validated++;
                }
            });

            Assert.That(validated, Is.GreaterThan(100));
        }

        /// <summary>
        /// Verifies that a valid file is read when there is no handler, also when it has extensions of which the schema is not included
        /// </summary>
        /// <param name="fileName">
        /// The name of the file
        /// </param>
        [TestCase("SamplePopulationChanged.orm")]
        [TestCase("ORM_Lab8.orm")]
        public void Verify_that_a_valid_file_is_read_without_a_handler(string fileName)
        {
            Assert.That(new OrmXmlReader().Read(FindFile(fileName), true), Is.Not.Empty);
        }

        /// <summary>
        /// Verifies that an invalid file causes an exception when there is no handler
        /// </summary>
        /// <param name="fileName">
        /// The name of the file
        /// </param>
        [TestCase("HandMade.orm")]
        [TestCase("UndeclaredReference.orm")]
        public void Verify_that_an_invalid_file_throws_without_a_handler(string fileName)
        {
            Assert.That(() => new OrmXmlReader().Read(FindFile(fileName), true),
                Throws.TypeOf<XmlSchemaValidationException>().With.Message.Contains(ExpectedProblems[fileName][0]));
        }

        /// <summary>
        /// Verifies that the <see cref="OrmFileReader"/> passes the problems of an invalid file to the handler, and reads the file
        /// </summary>
        [Test]
        public void Verify_that_the_file_reader_reports_problems_to_the_handler()
        {
            var problems = new List<string>();
            var fileReader = new OrmFileReader { OrmXmlReader = new OrmXmlReader() };

            fileReader.Read(FindFile("UndeclaredReference.orm"), true, (sender, args) => problems.Add(args.Message));

            Assert.That(problems, Has.Count.EqualTo(1));
            Assert.That(problems[0], Does.Contain(ExpectedProblems["UndeclaredReference.orm"][0]));
            Assert.That(fileReader.Assembler.Cache.ContainsKey("_Person"), Is.True);
        }

        /// <summary>
        /// Verifies that the <see cref="OrmFileReader"/> only validates when this is requested, and that it keeps the content of the
        /// previous file when an invalid file causes an exception
        /// </summary>
        [Test]
        public void Verify_that_the_file_reader_throws_without_a_handler()
        {
            var path = FindFile("UndeclaredReference.orm");
            var fileReader = new OrmFileReader { OrmXmlReader = new OrmXmlReader() };

            fileReader.Read(FindFile("SamplePopulation.orm"), true);
            var assembler = fileReader.Assembler;

            Assert.That(assembler.Cache.ContainsKey("_Ann"), Is.True);
            Assert.That(() => fileReader.Read(path, true), Throws.TypeOf<XmlSchemaValidationException>());
            Assert.That(fileReader.Assembler, Is.SameAs(assembler));
            Assert.That(() => fileReader.Read(path), Throws.Nothing);
        }

        /// <summary>
        /// Serializes DTOs to compare them
        /// </summary>
        /// <param name="modelThings">
        /// The DTOs
        /// </param>
        /// <returns>
        /// The type and the values of the properties of every DTO
        /// </returns>
        private static string Serialize(IEnumerable<DTO.ModelThing> modelThings)
        {
            return string.Join("\n", modelThings.Select(x => $"{x.GetType().Name} {JsonSerializer.Serialize(x, x.GetType())}"));
        }

        /// <summary>
        /// Finds a file in the Data directory or one of its subdirectories
        /// </summary>
        /// <param name="fileName">
        /// The name of the file
        /// </param>
        /// <returns>
        /// The full path of the file
        /// </returns>
        private static string FindFile(string fileName)
        {
            return Directory.EnumerateFiles(DataDirectory, fileName, SearchOption.AllDirectories).First();
        }
    }
}
