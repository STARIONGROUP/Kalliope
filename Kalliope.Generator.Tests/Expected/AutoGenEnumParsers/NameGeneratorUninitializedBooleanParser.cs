// -------------------------------------------------------------------------------------------------
// <copyright file="NameGeneratorUninitializedBooleanParser.cs" company="Starion Group S.A.">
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

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------

namespace Kalliope.Xml.Readers
{
    using Kalliope.Common;

    /// <summary>
    /// The purpose of the <see cref="NameGeneratorUninitializedBooleanParser"/> is to convert the text of an .orm file to a <see cref="NameGeneratorUninitializedBoolean"/>
    /// </summary>
    public static class NameGeneratorUninitializedBooleanParser
    {
        /// <summary>
        /// Converts the name of a literal to a <see cref="NameGeneratorUninitializedBoolean"/>. The length and one character of the text select the
        /// literal, so that the text is compared with as few names as possible
        /// </summary>
        /// <param name="value">
        /// The text to convert, which is case-sensitive
        /// </param>
        /// <param name="literal">
        /// The <see cref="NameGeneratorUninitializedBoolean"/>, or the default value when the text is not the name of a literal
        /// </param>
        /// <returns>
        /// true when the text is the name of a literal
        /// </returns>
        public static bool TryParse(string value, out NameGeneratorUninitializedBoolean literal)
        {
            if (value != null)
            {
                switch (value.Length)
                {
                    case 4:
                        if (value == "true")
                        {
                            literal = NameGeneratorUninitializedBoolean.@true;
                            return true;
                        }

                        break;
                    case 5:
                        if (value == "false")
                        {
                            literal = NameGeneratorUninitializedBoolean.@false;
                            return true;
                        }

                        break;
                    case 13:
                        if (value == "Uninitialized")
                        {
                            literal = NameGeneratorUninitializedBoolean.Uninitialized;
                            return true;
                        }

                        break;
                }
            }

            literal = default;
            return false;
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
