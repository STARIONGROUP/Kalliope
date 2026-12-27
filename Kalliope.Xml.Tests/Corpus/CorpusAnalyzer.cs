// -------------------------------------------------------------------------------------------------
// <copyright file="CorpusAnalyzer.cs" company="Starion Group S.A.">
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
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Linq;

    using Kalliope.Dal;
    using Kalliope.DTO;
    using Kalliope.Xml.Readers;

    /// <summary>
    /// The purpose of the <see cref="CorpusAnalyzer"/> is to read a set of .orm files and to report,
    /// per file, whether it can be read and, over all files, which XML content no reader asks for
    /// </summary>
    /// <remarks>
    /// Unread content is detected through attributes: an element counts as read when at least one of its
    /// attributes was requested. Elements without attributes, and element text, are therefore not reported.
    /// </remarks>
    public class CorpusAnalyzer
    {
        /// <summary>
        /// The part of the ORM namespaces that is left out of the report
        /// </summary>
        private const string NamespacePrefix = "http://schemas.neumont.edu/ORM/";

        /// <summary>
        /// The outcome of reading a file that could be read and assembled
        /// </summary>
        private const string OutcomeOk = "Ok";

        /// <summary>
        /// The number of occurrences, and of unread occurrences, per element kind
        /// </summary>
        private readonly ConcurrentDictionary<string, Counter> elementCounters = new ConcurrentDictionary<string, Counter>();

        /// <summary>
        /// The number of occurrences, and of unread occurrences, per attribute of an element kind
        /// </summary>
        private readonly ConcurrentDictionary<string, Counter> attributeCounters = new ConcurrentDictionary<string, Counter>();

        /// <summary>
        /// The outcome per file
        /// </summary>
        private readonly ConcurrentDictionary<string, string> outcomes = new ConcurrentDictionary<string, string>();

        /// <summary>
        /// Gets the outcome per file, one line per file, ordered by path
        /// </summary>
        public IReadOnlyList<string> Outcomes
        {
            get
            {
                return this.outcomes
                    .OrderBy(x => x.Key, StringComparer.Ordinal)
                    .Select(x => $"{x.Key} | {x.Value}")
                    .ToList();
            }
        }

        /// <summary>
        /// Gets the content that is present in the files that could be read but that no reader asked for,
        /// one line per element kind or attribute, ordered
        /// </summary>
        public IReadOnlyList<string> UnreadContent
        {
            get
            {
                var elements = this.elementCounters
                    .Where(x => x.Value.Unread > 0)
                    .Select(x => $"{x.Key} | unread {x.Value.Unread} of {x.Value.Total}");

                var attributes = this.attributeCounters
                    .Where(x => x.Value.Unread > 0)
                    .Select(x => $"{x.Key} | unread {x.Value.Unread} of {x.Value.Total}");

                return elements.Concat(attributes).OrderBy(x => x, StringComparer.Ordinal).ToList();
            }
        }

        /// <summary>
        /// Reads all .orm files in the provided directory and its subdirectories
        /// </summary>
        /// <param name="directory">
        /// The directory that contains the .orm files
        /// </param>
        public void Analyze(DirectoryInfo directory)
        {
            var files = directory.GetFiles("*.orm", SearchOption.AllDirectories);

            var options = new ParallelOptions { MaxDegreeOfParallelism = Math.Min(Environment.ProcessorCount, 6) };

            var consoleOut = Console.Out;

            try
            {
                // the readers write to the console for content they skip
                Console.SetOut(TextWriter.Null);

                Parallel.ForEach(files, options, file =>
                {
                    var relativePath = Path.GetRelativePath(directory.FullName, file.FullName).Replace('\\', '/');

                    var outcome = this.DetermineOutcome(file.FullName);
                    this.outcomes[relativePath] = outcome;

                    if (outcome == OutcomeOk)
                    {
                        this.CountUnreadContent(file.FullName);
                    }
                });
            }
            finally
            {
                Console.SetOut(consoleOut);
            }
        }

        /// <summary>
        /// Reads the file with the <see cref="OrmXmlReader"/> and the <see cref="Assembler"/>
        /// </summary>
        /// <param name="path">
        /// The path of the .orm file
        /// </param>
        /// <returns>
        /// "Ok", "Empty" when no error occurred but nothing was read, or the failure
        /// </returns>
        private string DetermineOutcome(string path)
        {
            List<ModelThing> dtos;

            try
            {
                dtos = new OrmXmlReader().Read(path).ToList();
            }
            catch (Exception exception)
            {
                return $"Reader: {exception.GetType().Name}: {exception.Message}";
            }

            if (dtos.Count == 0)
            {
                return "Empty";
            }

            try
            {
                new Assembler().Synchronize(dtos);
            }
            catch (Exception exception)
            {
                return $"Assembler: {exception.GetType().Name}: {exception.Message}";
            }

            return OutcomeOk;
        }

        /// <summary>
        /// Reads the file through a <see cref="RecordingXmlReader"/> and counts the elements and attributes
        /// in the file that were not requested
        /// </summary>
        /// <param name="path">
        /// The path of the .orm file
        /// </param>
        private void CountUnreadContent(string path)
        {
            var readAttributes = new HashSet<(int Line, int Position, string Attribute)>();
            var readElements = new HashSet<(int Line, int Position)>();

            using (var xmlReader = XmlReader.Create(path))
            using (var recordingXmlReader = new RecordingXmlReader(xmlReader, readAttributes, readElements))
            {
                var dtos = new List<ModelThing>();

                while (recordingXmlReader.Read())
                {
                    if (recordingXmlReader.NodeType == XmlNodeType.Element && recordingXmlReader.Name == "ormRoot:ORM2")
                    {
                        var ormRootXmlReader = new OrmRootXmlReader();
                        ormRootXmlReader.ReadXml(new OrmRoot(), recordingXmlReader, dtos);
                    }
                }
            }

            var document = XDocument.Load(path, LoadOptions.SetLineInfo);

            foreach (var element in document.Root.Descendants())
            {
                var attributes = element.Attributes()
                    .Where(x => !x.IsNamespaceDeclaration && x.Name.NamespaceName == string.Empty)
                    .ToList();

                if (attributes.Count == 0)
                {
                    continue;
                }

                var lineInfo = (IXmlLineInfo)element;
                var position = (lineInfo.LineNumber, lineInfo.LinePosition);

                var parentName = element.Parent == document.Root ? "(root)" : element.Parent.Name.LocalName;
                var elementKey = $"{element.Name.NamespaceName.Replace(NamespacePrefix, string.Empty)} | {parentName}/{element.Name.LocalName}";

                var isElementRead = readElements.Contains(position);

                this.elementCounters.GetOrAdd(elementKey, x => new Counter()).Count(!isElementRead);

                if (!isElementRead)
                {
                    continue;
                }

                foreach (var attribute in attributes)
                {
                    var isAttributeRead = readAttributes.Contains((position.LineNumber, position.LinePosition, attribute.Name.LocalName));

                    this.attributeCounters.GetOrAdd($"{elementKey} @{attribute.Name.LocalName}", x => new Counter()).Count(!isAttributeRead);
                }
            }
        }

        /// <summary>
        /// Counts occurrences and unread occurrences
        /// </summary>
        private class Counter
        {
            /// <summary>
            /// The number of occurrences
            /// </summary>
            private int total;

            /// <summary>
            /// The number of unread occurrences
            /// </summary>
            private int unread;

            /// <summary>
            /// Gets the number of occurrences
            /// </summary>
            public int Total => this.total;

            /// <summary>
            /// Gets the number of unread occurrences
            /// </summary>
            public int Unread => this.unread;

            /// <summary>
            /// Counts an occurrence
            /// </summary>
            /// <param name="isUnread">
            /// a value indicating whether the occurrence was not read
            /// </param>
            public void Count(bool isUnread)
            {
                lock (this)
                {
                    this.total++;

                    if (isUnread)
                    {
                        this.unread++;
                    }
                }
            }
        }
    }
}
