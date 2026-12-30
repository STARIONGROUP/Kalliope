// -------------------------------------------------------------------------------------------------
// <copyright file="SkippedElementLogger.cs" company="Starion Group S.A.">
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
    using System.Linq;

    using Kalliope.Xml.Readers;

    using Microsoft.Extensions.Logging;

    /// <summary>
    /// An <see cref="ILogger"/> that collects the elements that the <see cref="UnknownContentHandler"/> skips
    /// </summary>
    public class SkippedElementLogger : ILogger
    {
        /// <summary>
        /// Gets the name, line and position of each element that was logged as a warning, in the order of logging
        /// </summary>
        public List<(string Name, int Line, int Position)> SkippedElements { get; } = new List<(string Name, int Line, int Position)>();

        /// <summary>
        /// Gets the name, line and position of each element that was logged at the debug level because it is not in the scope of Kalliope,
        /// in the order of logging
        /// </summary>
        public List<(string Name, int Line, int Position)> OutOfScopeElements { get; } = new List<(string Name, int Line, int Position)>();

        /// <summary>
        /// Gets the element name, attribute name and value of each attribute value that was logged as a warning, in the order of logging
        /// </summary>
        public List<(string Element, string Attribute, string Value)> IgnoredValues { get; } = new List<(string Element, string Attribute, string Value)>();

        /// <summary>
        /// Begins a logical operation scope, which is not supported by this logger
        /// </summary>
        /// <typeparam name="TState">
        /// The type of the state
        /// </typeparam>
        /// <param name="state">
        /// The identifier of the scope
        /// </param>
        /// <returns>
        /// null
        /// </returns>
        public IDisposable BeginScope<TState>(TState state)
        {
            return null;
        }

        /// <summary>
        /// Checks whether the provided <see cref="LogLevel"/> is enabled
        /// </summary>
        /// <param name="logLevel">
        /// The <see cref="LogLevel"/> to check
        /// </param>
        /// <returns>
        /// true, all levels are enabled
        /// </returns>
        public bool IsEnabled(LogLevel logLevel)
        {
            return true;
        }

        /// <summary>
        /// Adds the element that the log entry reports as skipped to the <see cref="SkippedElements"/> or, when it is logged at the debug
        /// level, to the <see cref="OutOfScopeElements"/>, or the attribute value that it reports as ignored to the <see cref="IgnoredValues"/>
        /// </summary>
        /// <typeparam name="TState">
        /// The type of the state
        /// </typeparam>
        /// <param name="logLevel">
        /// The <see cref="LogLevel"/> of the entry
        /// </param>
        /// <param name="eventId">
        /// The id of the event
        /// </param>
        /// <param name="state">
        /// The named values of the entry
        /// </param>
        /// <param name="exception">
        /// The exception that is related to the entry
        /// </param>
        /// <param name="formatter">
        /// The function that creates the message
        /// </param>
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
        {
            if (logLevel != LogLevel.Warning && logLevel != LogLevel.Debug)
            {
                return;
            }

            var values = ((IEnumerable<KeyValuePair<string, object>>)state).ToDictionary(x => x.Key, x => x.Value);

            if (values.TryGetValue("AttributeName", out var attributeName))
            {
                this.IgnoredValues.Add(((string)values["ElementName"], (string)attributeName, (string)values["AttributeValue"]));
                return;
            }

            var elements = logLevel == LogLevel.Debug ? this.OutOfScopeElements : this.SkippedElements;
            elements.Add(((string)values["ElementName"], (int)values["LineNumber"], (int)values["LinePosition"]));
        }
    }
}
