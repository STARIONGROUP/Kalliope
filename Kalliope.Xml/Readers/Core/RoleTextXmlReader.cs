// -------------------------------------------------------------------------------------------------
// <copyright file="RoleTextXmlReader.cs" company="Starion Group S.A.">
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
    using System.Collections.Generic;
    using System.Xml;

    using Kalliope.DTO;

    /// <summary>
    /// The purpose of the <see cref="RoleTextXmlReader"/> is to deserialize a <see cref="RoleText"/>
    /// from an .orm XML file
    /// </summary>
    public class RoleTextXmlReader : ModelThingXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RoleTextXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public RoleTextXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="RoleText"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="roleText">
        /// The subject <see cref="RoleText"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(RoleText roleText, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(roleText, reader, modelThings);

            var roleIndexAttribute = reader.GetAttribute("RoleIndex");
            if (!string.IsNullOrEmpty(roleIndexAttribute))
            {
                roleText.RoleIndex = XmlConvert.ToInt32(roleIndexAttribute);
            }

            roleText.PreBoundText = reader.GetAttribute("PreBoundText");

            roleText.PostBoundText = reader.GetAttribute("PostBoundText");

            roleText.FollowingText = reader.GetAttribute("FollowingText");

            this.UnknownContentHandler.HandleChildElements(reader);
        }
    }
}
