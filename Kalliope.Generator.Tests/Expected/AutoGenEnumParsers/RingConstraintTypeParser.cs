// -------------------------------------------------------------------------------------------------
// <copyright file="RingConstraintTypeParser.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="RingConstraintTypeParser"/> is to convert the text of an .orm file to a <see cref="RingConstraintType"/>
    /// </summary>
    public static class RingConstraintTypeParser
    {
        /// <summary>
        /// Converts the name of a literal to a <see cref="RingConstraintType"/>. The length and one character of the text select the
        /// literal, so that the text is compared with as few names as possible
        /// </summary>
        /// <param name="value">
        /// The text to convert, which is case-sensitive
        /// </param>
        /// <param name="literal">
        /// The <see cref="RingConstraintType"/>, or the default value when the text is not the name of a literal
        /// </param>
        /// <returns>
        /// true when the text is the name of a literal
        /// </returns>
        public static bool TryParse(string value, out RingConstraintType literal)
        {
            if (value != null)
            {
                switch (value.Length)
                {
                    case 7:
                        if (value == "Acyclic")
                        {
                            literal = RingConstraintType.Acyclic;
                            return true;
                        }

                        break;
                    case 9:
                        switch (value[0])
                        {
                            case 'U':
                                if (value == "Undefined")
                                {
                                    literal = RingConstraintType.Undefined;
                                    return true;
                                }

                                break;
                            case 'R':
                                if (value == "Reflexive")
                                {
                                    literal = RingConstraintType.Reflexive;
                                    return true;
                                }

                                break;
                            case 'S':
                                if (value == "Symmetric")
                                {
                                    literal = RingConstraintType.Symmetric;
                                    return true;
                                }

                                break;
                        }

                        break;
                    case 10:
                        switch (value[0])
                        {
                            case 'A':
                                if (value == "Asymmetric")
                                {
                                    literal = RingConstraintType.Asymmetric;
                                    return true;
                                }

                                break;
                            case 'T':
                                if (value == "Transitive")
                                {
                                    literal = RingConstraintType.Transitive;
                                    return true;
                                }

                                break;
                        }

                        break;
                    case 11:
                        if (value == "Irreflexive")
                        {
                            literal = RingConstraintType.Irreflexive;
                            return true;
                        }

                        break;
                    case 12:
                        if (value == "Intransitive")
                        {
                            literal = RingConstraintType.Intransitive;
                            return true;
                        }

                        break;
                    case 13:
                        if (value == "Antisymmetric")
                        {
                            literal = RingConstraintType.Antisymmetric;
                            return true;
                        }

                        break;
                    case 15:
                        if (value == "PurelyReflexive")
                        {
                            literal = RingConstraintType.PurelyReflexive;
                            return true;
                        }

                        break;
                    case 17:
                        if (value == "AcyclicTransitive")
                        {
                            literal = RingConstraintType.AcyclicTransitive;
                            return true;
                        }

                        break;
                    case 18:
                        if (value == "ReflexiveSymmetric")
                        {
                            literal = RingConstraintType.ReflexiveSymmetric;
                            return true;
                        }

                        break;
                    case 19:
                        switch (value[0])
                        {
                            case 'A':
                                if (value == "AcyclicIntransitive")
                                {
                                    literal = RingConstraintType.AcyclicIntransitive;
                                    return true;
                                }

                                break;
                            case 'R':
                                if (value == "ReflexiveTransitive")
                                {
                                    literal = RingConstraintType.ReflexiveTransitive;
                                    return true;
                                }

                                break;
                            case 'S':
                                if (value == "SymmetricTransitive")
                                {
                                    literal = RingConstraintType.SymmetricTransitive;
                                    return true;
                                }

                                break;
                        }

                        break;
                    case 20:
                        switch (value[1])
                        {
                            case 't':
                                if (value == "StronglyIntransitive")
                                {
                                    literal = RingConstraintType.StronglyIntransitive;
                                    return true;
                                }

                                break;
                            case 'y':
                                if (value == "SymmetricIrreflexive")
                                {
                                    literal = RingConstraintType.SymmetricIrreflexive;
                                    return true;
                                }

                                break;
                            case 'r':
                                if (value == "TransitiveAsymmetric")
                                {
                                    literal = RingConstraintType.TransitiveAsymmetric;
                                    return true;
                                }

                                break;
                        }

                        break;
                    case 21:
                        switch (value[0])
                        {
                            case 'S':
                                if (value == "SymmetricIntransitive")
                                {
                                    literal = RingConstraintType.SymmetricIntransitive;
                                    return true;
                                }

                                break;
                            case 'T':
                                if (value == "TransitiveIrreflexive")
                                {
                                    literal = RingConstraintType.TransitiveIrreflexive;
                                    return true;
                                }

                                break;
                        }

                        break;
                    case 22:
                        switch (value[0])
                        {
                            case 'R':
                                if (value == "ReflexiveAntisymmetric")
                                {
                                    literal = RingConstraintType.ReflexiveAntisymmetric;
                                    return true;
                                }

                                break;
                            case 'A':
                                if (value == "AsymmetricIntransitive")
                                {
                                    literal = RingConstraintType.AsymmetricIntransitive;
                                    return true;
                                }

                                break;
                        }

                        break;
                    case 23:
                        if (value == "TransitiveAntisymmetric")
                        {
                            literal = RingConstraintType.TransitiveAntisymmetric;
                            return true;
                        }

                        break;
                    case 27:
                        if (value == "AcyclicStronglyIntransitive")
                        {
                            literal = RingConstraintType.AcyclicStronglyIntransitive;
                            return true;
                        }

                        break;
                    case 29:
                        if (value == "SymmetricStronglyIntransitive")
                        {
                            literal = RingConstraintType.SymmetricStronglyIntransitive;
                            return true;
                        }

                        break;
                    case 30:
                        if (value == "AsymmetricStronglyIntransitive")
                        {
                            literal = RingConstraintType.AsymmetricStronglyIntransitive;
                            return true;
                        }

                        break;
                    case 32:
                        if (value == "ReflexiveTransitiveAntisymmetric")
                        {
                            literal = RingConstraintType.ReflexiveTransitiveAntisymmetric;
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
