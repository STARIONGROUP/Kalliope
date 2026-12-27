// -------------------------------------------------------------------------------------------------
// <copyright file="SinglePrecisionFloatingPointNumericDataTypeXmlReader.cs" company="Starion Group S.A.">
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

namespace Kalliope.Xml.Readers
{
    using Kalliope.DTO;

    /// <summary>
    /// The purpose of the <see cref="SinglePrecisionFloatingPointNumericDataTypeXmlReader"/> is to deserialize a <see cref="SinglePrecisionFloatingPointNumericDataType"/>
    /// from an .orm XML file
    /// </summary>
    public class SinglePrecisionFloatingPointNumericDataTypeXmlReader : NumericDataTypeXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SinglePrecisionFloatingPointNumericDataTypeXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public SinglePrecisionFloatingPointNumericDataTypeXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }
    }
}
