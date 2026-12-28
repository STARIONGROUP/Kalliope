// -------------------------------------------------------------------------------------------------
// <copyright file="OrmFileReader.cs" company="Starion Group S.A.">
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
    using System.Threading.Tasks;
    using System.Xml.Schema;

    using Kalliope.Dal;
    
    /// <summary>
    /// The purpose of the <see cref="OrmFileReader"/> is to read and write the contents of an XML based ORM2 file
    /// </summary>
    public class OrmFileReader
    {
        /// <summary>
        /// Gets the <see cref="Assembler"/> associated with the FileReader
        /// </summary>
        public Assembler Assembler { get; private set; }

        /// <summary>
        /// Gets or sets the (injected) <see cref="IOrmXmlReader"/>
        /// </summary>
        public IOrmXmlReader OrmXmlReader { get; set; }

        /// <summary>
        /// Opens a file and populates the cache of the associated <see cref="Assembler"/>
        /// </summary>
        /// <param name="xmlFilePath">
        /// The Path of the .orm file to read
        /// </param>
        /// <param name="validate">
        /// a value indicating whether the XML document needs to be validated or not. Content of extensions of which the schema is not
        /// included in Kalliope is not validated
        /// </param>
        /// <param name="validationEventHandler">
        /// The <see cref="ValidationEventHandler"/> that processes the problems that are found by the validation; when null, an error
        /// is thrown as an <see cref="XmlSchemaValidationException"/> and the <see cref="Assembler"/> is not changed
        /// </param>
        public void Read(string xmlFilePath, bool validate = false, ValidationEventHandler validationEventHandler = null)
        {
            var dtos = this.OrmXmlReader.Read(xmlFilePath, validate, validationEventHandler);

            this.Assembler = new Assembler();
            this.Assembler.Synchronize(dtos);
        }

        public async Task Write()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Closes the file
        /// </summary>
        public void Close()
        {
            throw new NotImplementedException();
        }
    }
}
