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
        /// The name of the elements that are added to a file to check that they are reported as skipped
        /// </summary>
        private const string UnknownElementName = "UnknownContent";

        /// <summary>
        /// The names of the elements that contain text and can therefore not contain an unknown element
        /// </summary>
        private static readonly HashSet<string> TextElementNames = new HashSet<string> { "Text", "Data", "Body", "CustomFormatString" };

        /// <summary>
        /// The number of occurrences that were reported as skipped or as out of scope, per element kind
        /// </summary>
        private readonly ConcurrentDictionary<string, int> skippedCounters = new ConcurrentDictionary<string, int>();

        /// <summary>
        /// The deviations that were found when an unknown element was added to each element of a file
        /// </summary>
        private readonly ConcurrentDictionary<string, bool> unknownContentDeviations = new ConcurrentDictionary<string, bool>();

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
        /// The elements that were not inspected by any reader and not reported as skipped either
        /// </summary>
        private readonly ConcurrentBag<string> unnoticedElements = new ConcurrentBag<string>();

        /// <summary>
        /// The attribute values that the readers reported as ignored
        /// </summary>
        private readonly ConcurrentBag<string> ignoredValues = new ConcurrentBag<string>();

        /// <summary>
        /// Gets the attribute values that the readers reported as ignored, ordered
        /// </summary>
        public IReadOnlyList<string> IgnoredValues
        {
            get
            {
                return this.ignoredValues.OrderBy(x => x, StringComparer.Ordinal).ToList();
            }
        }

        /// <summary>
        /// Gets the elements that were not inspected by any reader and not reported as skipped either, ordered.
        /// Elements inside a skipped or unnoticed element are not included
        /// </summary>
        public IReadOnlyList<string> UnnoticedElements
        {
            get
            {
                return this.unnoticedElements.OrderBy(x => x, StringComparer.Ordinal).ToList();
            }
        }

        /// <summary>
        /// Gets the content that the readers reported as skipped or as out of scope in the files that could be read,
        /// one line per element kind, ordered. Elements inside a skipped element are not included
        /// </summary>
        public IReadOnlyList<string> SkippedContent
        {
            get
            {
                return this.skippedCounters
                    .Select(x => $"{x.Key} {x.Value}")
                    .OrderBy(x => x, StringComparer.Ordinal)
                    .ToList();
            }
        }

        /// <summary>
        /// Gets the deviations that were found when an unknown element was added to each element of the files that could
        /// be read: the element kinds in which it was not reported, and the files that did not give the same result
        /// </summary>
        public IReadOnlyList<string> UnknownContentDeviations
        {
            get
            {
                return this.unknownContentDeviations.Keys.OrderBy(x => x, StringComparer.Ordinal).ToList();
            }
        }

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

            Parallel.ForEach(files, options, file =>
            {
                var relativePath = Path.GetRelativePath(directory.FullName, file.FullName).Replace('\\', '/');

                var outcome = this.DetermineOutcome(file.FullName);
                this.outcomes[relativePath] = outcome;

                if (outcome == OutcomeOk)
                {
                    this.CountUnreadContent(file.FullName, relativePath);
                    this.CheckAddedUnknownContent(file.FullName, relativePath);
                }
            });
        }

        /// <summary>
        /// Reads the file with the <see cref="OrmXmlReader"/> and the <see cref="Assembler"/>
        /// </summary>
        /// <param name="path">
        /// The path of the .orm file
        /// </param>
        /// <returns>
        /// "Ok" or the failure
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
        /// <param name="relativePath">
        /// The path of the .orm file as used in the report
        /// </param>
        private void CountUnreadContent(string path, string relativePath)
        {
            var readAttributes = new HashSet<(int Line, int Position, string Attribute)>();
            var readElements = new HashSet<(int Line, int Position)>();
            var inspectedElements = new HashSet<(int Line, int Position)>();
            var skippedElementLogger = new SkippedElementLogger();

            using (var xmlReader = XmlReader.Create(path))
            using (var recordingXmlReader = new RecordingXmlReader(xmlReader, readAttributes, readElements, inspectedElements))
            {
                ReadModelThings(recordingXmlReader, skippedElementLogger);
            }

            foreach (var (element, attribute, value) in skippedElementLogger.IgnoredValues)
            {
                this.ignoredValues.Add($"{relativePath} | {element} @{attribute} {value}");
            }

            var document = XDocument.Load(path, LoadOptions.SetLineInfo);

            var skippedElements = new HashSet<(int Line, int Position)>(skippedElementLogger.SkippedElements.Select(x => (x.Line, x.Position)));
            var outOfScopeElements = new HashSet<(int Line, int Position)>(skippedElementLogger.OutOfScopeElements.Select(x => (x.Line, x.Position)));

            this.CollectUnnoticedElements(document.Root, inspectedElements, skippedElements, outOfScopeElements, relativePath);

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

                var elementKey = QueryElementKey(element);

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
        /// Collects the descendants of the provided element that were neither inspected nor reported as skipped
        /// </summary>
        /// <param name="parent">
        /// The element of which the descendants are checked
        /// </param>
        /// <param name="inspectedElements">
        /// The (line, position) of the elements that were inspected by a reader
        /// </param>
        /// <param name="skippedElements">
        /// The (line, position) of the elements that were reported as skipped
        /// </param>
        /// <param name="outOfScopeElements">
        /// The (line, position) of the elements that were skipped because they are not in the scope of Kalliope
        /// </param>
        /// <param name="relativePath">
        /// The path of the .orm file as used in the report
        /// </param>
        private void CollectUnnoticedElements(XElement parent, HashSet<(int Line, int Position)> inspectedElements, HashSet<(int Line, int Position)> skippedElements, HashSet<(int Line, int Position)> outOfScopeElements, string relativePath)
        {
            foreach (var element in parent.Elements())
            {
                var lineInfo = (IXmlLineInfo)element;
                var position = (lineInfo.LineNumber, lineInfo.LinePosition);

                if (skippedElements.Contains(position))
                {
                    this.skippedCounters.AddOrUpdate($"{QueryElementKey(element)} | skipped", 1, (key, count) => count + 1);
                    continue;
                }

                if (outOfScopeElements.Contains(position))
                {
                    this.skippedCounters.AddOrUpdate($"{QueryElementKey(element)} | out of scope", 1, (key, count) => count + 1);
                    continue;
                }

                if (!inspectedElements.Contains(position))
                {
                    this.unnoticedElements.Add($"{relativePath} | {parent.Name.LocalName}/{element.Name.LocalName} at line {lineInfo.LineNumber}");
                    continue;
                }

                this.CollectUnnoticedElements(element, inspectedElements, skippedElements, outOfScopeElements, relativePath);
            }
        }

        /// <summary>
        /// Adds an unknown element as first child to each element in the file, removes the whitespace between the
        /// elements, and checks that each unknown element is reported and that the result of reading does not change
        /// </summary>
        /// <param name="path">
        /// The path of the .orm file
        /// </param>
        /// <param name="relativePath">
        /// The path of the .orm file as used in the report
        /// </param>
        private void CheckAddedUnknownContent(string path, string relativePath)
        {
            List<ModelThing> expected;

            using (var xmlReader = XmlReader.Create(path))
            {
                expected = ReadModelThings(xmlReader, new SkippedElementLogger());
            }

            var document = XDocument.Load(path);

            foreach (var element in document.Root.DescendantsAndSelf().ToList())
            {
                if (!TextElementNames.Contains(element.Name.LocalName) && !element.Nodes().OfType<XText>().Any())
                {
                    element.AddFirst(new XElement(UnknownElementName));
                }
            }

            var xml = document.ToString(SaveOptions.DisableFormatting);
            var skippedElementLogger = new SkippedElementLogger();

            using (var xmlReader = XmlReader.Create(new StringReader(xml)))
            {
                var actual = ReadModelThings(xmlReader, skippedElementLogger);

                if (!actual.Select(Describe).SequenceEqual(expected.Select(Describe)))
                {
                    this.unknownContentDeviations.TryAdd($"{relativePath} | the result of reading is different", true);
                }
            }

            var skippedElements = new HashSet<(int Line, int Position)>(skippedElementLogger.SkippedElements.Concat(skippedElementLogger.OutOfScopeElements).Select(x => (x.Line, x.Position)));

            this.CollectUnreportedUnknownContent(XDocument.Parse(xml, LoadOptions.SetLineInfo).Root, skippedElements);
        }

        /// <summary>
        /// Collects the kinds of element in which an added unknown element was not reported as skipped
        /// </summary>
        /// <param name="parent">
        /// The element of which the descendants are checked
        /// </param>
        /// <param name="skippedElements">
        /// The (line, position) of the elements that were reported as skipped
        /// </param>
        private void CollectUnreportedUnknownContent(XElement parent, HashSet<(int Line, int Position)> skippedElements)
        {
            foreach (var element in parent.Elements())
            {
                var lineInfo = (IXmlLineInfo)element;

                if (skippedElements.Contains((lineInfo.LineNumber, lineInfo.LinePosition)))
                {
                    continue;
                }

                if (element.Name.LocalName == UnknownElementName)
                {
                    this.unknownContentDeviations.TryAdd($"{QueryElementKey(parent)} | an unknown child element is not reported", true);
                    continue;
                }

                this.CollectUnreportedUnknownContent(element, skippedElements);
            }
        }

        /// <summary>
        /// Reads the <see cref="ModelThing"/>s from the provided <see cref="XmlReader"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="skippedElementLogger">
        /// The <see cref="SkippedElementLogger"/> that collects the elements that are skipped
        /// </param>
        /// <returns>
        /// The <see cref="ModelThing"/>s that are read
        /// </returns>
        private static List<ModelThing> ReadModelThings(XmlReader reader, SkippedElementLogger skippedElementLogger)
        {
            var modelThings = new List<ModelThing>();

            while (reader.Read())
            {
                if (reader.NodeType == XmlNodeType.Element && reader.Name == "ormRoot:ORM2")
                {
                    var ormRootXmlReader = new OrmRootXmlReader(new UnknownContentHandler(skippedElementLogger, false));
                    ormRootXmlReader.ReadXml(new OrmRoot(), reader, modelThings);
                }
            }

            return modelThings;
        }

        /// <summary>
        /// Describes a <see cref="ModelThing"/> by its type and the values of its properties
        /// </summary>
        /// <param name="modelThing">
        /// The <see cref="ModelThing"/> to describe
        /// </param>
        /// <returns>
        /// The description
        /// </returns>
        private static string Describe(ModelThing modelThing)
        {
            var values = modelThing.GetType().GetProperties()
                .Select(x => (x.Name, Value: x.GetValue(modelThing)))
                .Select(x => $"{x.Name}={(x.Value is IEnumerable<string> list ? string.Join(",", list) : x.Value)}");

            return $"{modelThing.GetType().Name}|{string.Join("|", values)}";
        }

        /// <summary>
        /// Queries the key under which an element is reported: its namespace, the name of its parent and its name
        /// </summary>
        /// <param name="element">
        /// The element
        /// </param>
        /// <returns>
        /// The key
        /// </returns>
        private static string QueryElementKey(XElement element)
        {
            var parentName = element.Parent == null || element.Parent.Parent == null ? "(root)" : element.Parent.Name.LocalName;

            return $"{element.Name.NamespaceName.Replace(NamespacePrefix, string.Empty)} | {parentName}/{element.Name.LocalName}";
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
