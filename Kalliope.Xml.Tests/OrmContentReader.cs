// -------------------------------------------------------------------------------------------------
// <copyright file="OrmContentReader.cs" company="Starion Group S.A.">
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
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;

    using Kalliope.Dal;
    using Kalliope.DTO;

    /// <summary>
    /// Reads .orm content that is written in a test
    /// </summary>
    internal static class OrmContentReader
    {
        /// <summary>
        /// Reads the content of an .orm file into an object graph
        /// </summary>
        /// <param name="content">
        /// The XML inside the root element
        /// </param>
        /// <returns>
        /// The <see cref="Assembler"/> that contains the object graph
        /// </returns>
        internal static Assembler Read(string content)
        {
            var assembler = new Assembler();
            assembler.Synchronize(ReadModelThings(content));

            return assembler;
        }

        /// <summary>
        /// Reads the content of an .orm file into DTOs
        /// </summary>
        /// <param name="content">
        /// The XML inside the root element
        /// </param>
        /// <returns>
        /// The <see cref="ModelThing"/>s that are read
        /// </returns>
        internal static List<ModelThing> ReadModelThings(string content)
        {
            var file = "<ormRoot:ORM2 xmlns:ormRoot='http://schemas.neumont.edu/ORM/2006-04/ORMRoot' xmlns:orm='http://schemas.neumont.edu/ORM/2006-04/ORMCore' xmlns:cp='http://schemas.neumont.edu/ORM/2007-11/CustomProperties'>"
                       + content
                       + "</ormRoot:ORM2>";

            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(file)))
            {
                return new OrmXmlReader { Strict = true }.Read(stream).ToList();
            }
        }
    }
}
