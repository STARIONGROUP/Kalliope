// -------------------------------------------------------------------------------------------------
// <copyright file="CorpusTestFixture.cs" company="Starion Group S.A.">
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

namespace Kalliope.Xml.Tests.Corpus
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;

    using NUnit.Framework;

    /// <summary>
    /// Reads all .orm files in the Data directory and compares the result with the recorded baseline
    /// </summary>
    /// <remarks>
    /// When a test fails because reading has improved, replace the baseline file in
    /// Kalliope.Xml.Tests/Corpus/Baseline with the file that the test wrote to the corpus-actual
    /// directory, of which the path is in the failure message
    /// </remarks>
    [TestFixture]
    public class CorpusTestFixture
    {
        private CorpusAnalyzer corpusAnalyzer;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var dataDirectory = new DirectoryInfo(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data"));

            this.corpusAnalyzer = new CorpusAnalyzer();
            this.corpusAnalyzer.Analyze(dataDirectory);
        }

        [Test]
        public void Verify_that_the_outcome_per_file_is_as_recorded_in_the_baseline()
        {
            this.AssertThatLinesAreAsRecorded("outcomes.txt", this.corpusAnalyzer.Outcomes);
        }

        [Test]
        public void Verify_that_the_unread_content_is_as_recorded_in_the_baseline()
        {
            this.AssertThatLinesAreAsRecorded("unread-content.txt", this.corpusAnalyzer.UnreadContent);
        }

        /// <summary>
        /// Verifies that the content that the readers report as skipped is as recorded in the baseline
        /// </summary>
        [Test]
        public void Verify_that_the_skipped_content_is_as_recorded_in_the_baseline()
        {
            this.AssertThatLinesAreAsRecorded("skipped-content.txt", this.corpusAnalyzer.SkippedContent);
        }

        /// <summary>
        /// Verifies that an unknown element is reported in whichever element it occurs, and that it does not
        /// influence the reading of the other content
        /// </summary>
        [Test]
        public void Verify_that_an_unknown_element_is_reported_wherever_it_is_added()
        {
            Assert.That(this.corpusAnalyzer.UnknownContentDeviations, Is.Empty);
        }

        /// <summary>
        /// Verifies that no element is ignored without a report
        /// </summary>
        [Test]
        public void Verify_that_every_element_is_inspected_by_a_reader_or_reported_as_skipped()
        {
            Assert.That(this.corpusAnalyzer.UnnoticedElements, Is.Empty);
        }

        /// <summary>
        /// Verifies that the enumerations contain every literal that is used in the files
        /// </summary>
        [Test]
        public void Verify_that_no_attribute_value_is_ignored()
        {
            Assert.That(this.corpusAnalyzer.IgnoredValues, Is.Empty);
        }

        /// <summary>
        /// Asserts that the actual lines are equal to the lines in the baseline file, and writes the actual
        /// lines to a file with the same name in the corpus-actual directory
        /// </summary>
        /// <param name="fileName">
        /// The name of the baseline file
        /// </param>
        /// <param name="actual">
        /// The actual lines
        /// </param>
        private void AssertThatLinesAreAsRecorded(string fileName, IReadOnlyList<string> actual)
        {
            var actualDirectory = Directory.CreateDirectory(Path.Combine(TestContext.CurrentContext.TestDirectory, "corpus-actual"));
            var actualPath = Path.Combine(actualDirectory.FullName, fileName);
            File.WriteAllText(actualPath, string.Join("\n", actual) + "\n");

            var baselinePath = Path.Combine(TestContext.CurrentContext.TestDirectory, "Corpus", "Baseline", fileName);

            var baseline = File.ReadAllLines(baselinePath)
                .Where(x => x.Trim() != string.Empty)
                .ToList();

            var added = actual.Except(baseline).ToList();
            var removed = baseline.Except(actual).ToList();

            if (added.Count == 0 && removed.Count == 0)
            {
                return;
            }

            var message = new StringBuilder();
            message.AppendLine($"The result differs from the baseline {fileName}; the actual result is in {actualPath}");

            foreach (var line in removed.Take(40))
            {
                message.AppendLine($"- {line}");
            }

            foreach (var line in added.Take(40))
            {
                message.AppendLine($"+ {line}");
            }

            if (removed.Count + added.Count > Math.Min(removed.Count, 40) + Math.Min(added.Count, 40))
            {
                message.AppendLine($"... {removed.Count} removed and {added.Count} added lines in total");
            }

            Assert.Fail(message.ToString());
        }
    }
}
