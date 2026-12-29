// -------------------------------------------------------------------------------------------------
// <copyright file="FactTypeXmlReader.cs" company="Starion Group S.A.">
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

    using Kalliope.Common;
    using Kalliope.DTO;

    /// <summary>
    /// The purpose of the <see cref="FactTypeXmlReader"/> is to deserialize a <see cref="FactType"/>
    /// from an .orm XML file
    /// </summary>
    public class FactTypeXmlReader : OrmModelElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FactTypeXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public FactTypeXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="FactType"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="factType">
        /// The subject <see cref="FactType"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(FactType factType, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(factType, reader, modelThings);

            factType.Name = reader.GetAttribute("_Name");
            factType.UnaryPattern = this.ReadEnumAttribute(reader, "UnaryPattern", factType.UnaryPattern);

            while (reader.Read())
            {
                if (reader.MoveToContent() == XmlNodeType.Element)
                {
                    this.ReadElement(factType, reader, modelThings);
                }
            }

            // a file of an older version of NORMA does not have the pattern of a unary fact type. NORMA corrects it in the same way
            // when it loads the file, and does not use the pattern for subtype facts and queries
            if (factType.UnaryPattern == UnaryValuePattern.NotUnary && factType.Roles.Count == 1 && !(factType is SubtypeFact || factType is QueryBase))
            {
                factType.UnaryPattern = UnaryValuePattern.OptionalWithoutNegation;
            }
        }

        /// <summary>
        /// Reads a child element of a <see cref="FactType"/>
        /// </summary>
        /// <param name="factType">
        /// The <see cref="FactType"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        protected virtual void ReadElement(FactType factType, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "Definitions":
                    factType.Definition = this.ReadDefinitions(factType, reader, modelThings);
                    break;
                case "Notes":
                    factType.Note = this.ReadNotes(factType, reader, modelThings);
                    break;
                case "FactRoles":
                    using (var rolesSubtree = reader.ReadSubtree())
                    {
                        rolesSubtree.MoveToContent();
                        this.ReadFactRoles(factType, rolesSubtree, modelThings);
                    }
                    break;
                case "ReadingOrders":
                    using (var readingOrdersSubtree = reader.ReadSubtree())
                    {
                        readingOrdersSubtree.MoveToContent();
                        this.ReadReadingOrders(factType, readingOrdersSubtree, modelThings);
                    }
                    break;
                case "InternalConstraints":
                    using (var internalConstraintsSubtree = reader.ReadSubtree())
                    {
                        internalConstraintsSubtree.MoveToContent();
                        this.ReadInternalConstraints(factType, internalConstraintsSubtree);
                    }
                    break;
                case "NegatedByUnaryFactType":
                    factType.NegationUnaryFactType = this.ReadReference(reader);
                    break;
                case "UnaryNegationExclusionConstraint":
                    factType.NegationExclusionConstraint = this.ReadReference(reader);
                    break;
                case "UnaryNegationMandatoryConstraint":
                    factType.NegationMandatoryConstraint = this.ReadReference(reader);
                    break;
                case "DerivationRule":
                    using (var derivationRuleSubtree = reader.ReadSubtree())
                    {
                        derivationRuleSubtree.MoveToContent();
                        this.ReadDerivationRule(factType, derivationRuleSubtree, modelThings);
                    }
                    break;
                case "ImpliedByObjectification":
                    this.ReadImpliedByObjectification(factType, reader);
                    break;
                case "Instances":
                    this.ReadContainedElements(reader, "FactTypeInstance", element =>
                    {
                        var factTypeInstance = new FactTypeInstance();
                        var factTypeInstanceXmlReader = new FactTypeInstanceXmlReader(this.UnknownContentHandler);
                        factTypeInstanceXmlReader.ReadXml(factTypeInstance, element, modelThings);
                        factTypeInstance.Container = factType.Id;
                        factType.FactTypeInstances.Add(factTypeInstance.Id);
                    });
                    break;
                case "Extensions":
                    this.ReadExtensions(factType, reader, modelThings);
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }

        /// <summary>
        /// Reads the referenced <see cref="Objectification"/>, which is only supported by an <see cref="ImpliedFactType"/>
        /// and handled as an unknown element for other <see cref="FactType"/>s
        /// </summary>
        /// <param name="impliedFactType">
        /// The subject <see cref="ImpliedFactType"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// an instance of <see cref="XmlReader"/> used to read the .orm file
        /// </param>
        public virtual void ReadImpliedByObjectification(FactType impliedFactType, XmlReader reader)
        {
            this.UnknownContentHandler.Handle(reader);
        }

        /// <summary>
        /// Reads <see cref="Role"/>s from the .orm file
        /// </summary>
        /// <param name="factType">
        /// The subject <see cref="FactType"/> that is to be deserialized and is the container of the <see cref="RoleBase"/>s
        /// </param>
        /// <param name="reader">
        /// an instance of <see cref="XmlReader"/> used to read the .orm file
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public virtual void ReadFactRoles(FactType factType, XmlReader reader, List<ModelThing> modelThings)
        {
            while (reader.Read())
            {
                if (reader.MoveToContent() == XmlNodeType.Element)
                {
                    var localName = reader.LocalName;

                    switch (localName)
                    {
                        case "Role":
                            using (var roleSubtree = reader.ReadSubtree())
                            {
                                roleSubtree.MoveToContent();
                                var role = new Role();
                                var roleXmlReader = new RoleXmlReader(this.UnknownContentHandler);
                                roleXmlReader.ReadXml(role, roleSubtree, modelThings);
                                role.Container = factType.Id;
                                factType.Roles.Add(role.Id);
                            }
                            break;
                        case "RoleProxy":
                            using (var roleProxySubtree = reader.ReadSubtree())
                            {
                                roleProxySubtree.MoveToContent();
                                var roleProxy = new RoleProxy();
                                var roleProxyXmlReader = new RoleProxyXmlReader(this.UnknownContentHandler);
                                roleProxyXmlReader.ReadXml(roleProxy, roleProxySubtree, modelThings);
                                roleProxy.Container = factType.Id;
                                factType.Roles.Add(roleProxy.Id);
                            }
                            break;
                        case "ObjectifiedUnaryRole":
                            using (var objectifiedUnaryRoleSubtree = reader.ReadSubtree())
                            {
                                objectifiedUnaryRoleSubtree.MoveToContent();
                                var objectifiedUnaryRole = new ObjectifiedUnaryRole();
                                var objectifiedUnaryRoleXmlReader = new ObjectifiedUnaryRoleXmlReader(this.UnknownContentHandler);
                                objectifiedUnaryRoleXmlReader.ReadXml(objectifiedUnaryRole, objectifiedUnaryRoleSubtree, modelThings);
                                objectifiedUnaryRole.Container = factType.Id;
                                factType.Roles.Add(objectifiedUnaryRole.Id);
                            }
                            break;
                        default:
                            this.UnknownContentHandler.Handle(reader);
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// Reads <see cref="ReadingOrder"/>s from the .orm file
        /// </summary>
        /// <param name="factType">
        /// The subject <see cref="FactType"/> that is to be deserialized and is the container of the <see cref="ReadingOrder"/>s
        /// </param>
        /// <param name="reader">
        /// an instance of <see cref="XmlReader"/> used to read the .orm file
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadReadingOrders(FactType factType, XmlReader reader, List<ModelThing> modelThings)
        {
            while (reader.Read())
            {
                if (reader.MoveToContent() == XmlNodeType.Element)
                {
                    var localName = reader.LocalName;

                    switch (localName)
                    {
                        case "ReadingOrder":
                            using (var readingOrderSubtree = reader.ReadSubtree())
                            {
                                readingOrderSubtree.MoveToContent();
                                var readingOrder = new ReadingOrder();
                                var readingOrderXmlReader = new ReadingOrderXmlReader(this.UnknownContentHandler);
                                readingOrderXmlReader.ReadXml(readingOrder, readingOrderSubtree, modelThings);
                                readingOrder.Container = factType.Id;
                                factType.ReadingOrders.Add(readingOrder.Id);
                            }
                            break;
                        default:
                            this.UnknownContentHandler.Handle(reader);
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// Reads <see cref="SetConstraint"/>s from the .orm file
        /// </summary>
        /// <param name="factType">
        /// The subject <see cref="FactType"/> that is to be deserialized and references the internal constraints
        /// </param>
        /// <param name="reader">
        /// an instance of <see cref="XmlReader"/> used to read the .orm file
        /// </param>
        private void ReadInternalConstraints(FactType factType, XmlReader reader)
        {
            while (reader.Read())
            {
                if (reader.MoveToContent() == XmlNodeType.Element)
                {
                    var localName = reader.LocalName;

                    switch (localName)
                    {
                        case "MandatoryConstraint":
                            var mandatoryConstraintReference = reader.GetAttribute("ref");
                            if (!string.IsNullOrEmpty(mandatoryConstraintReference))
                            {
                                factType.InternalConstraints.Add(mandatoryConstraintReference);
                            }
                            break;
                        case "UniquenessConstraint":
                            var uniquenessConstraintReference = reader.GetAttribute("ref");
                            if (!string.IsNullOrEmpty(uniquenessConstraintReference))
                            {
                                factType.InternalConstraints.Add(uniquenessConstraintReference);
                            }
                            break;
                        default:
                            this.UnknownContentHandler.Handle(reader);
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// Reads <see cref="FactTypeDerivationRule"/>s and <see cref="FactTypeDerivationPath"/> from the .orm file
        /// </summary>
        /// <param name="factType">
        /// The subject <see cref="FactType"/> that is to be deserialized and is the container of the <see cref="FactTypeDerivationExpression"/>s and <see cref="FactTypeDerivationPath"/>
        /// </param>
        /// <param name="reader">
        /// an instance of <see cref="XmlReader"/> used to read the .orm file
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadDerivationRule(FactType factType, XmlReader reader, List<ModelThing> modelThings)
        {
            using (var factTypeDerivationRuleSubtree = reader.ReadSubtree())
            {
                factTypeDerivationRuleSubtree.MoveToContent();
                var factTypeDerivationRule = new FactTypeDerivationRule();
                var factTypeDerivationRuleXmlReader = new FactTypeDerivationRuleXmlReader(this.UnknownContentHandler);
                factTypeDerivationRuleXmlReader.ReadXml(factTypeDerivationRule, factType, factTypeDerivationRuleSubtree, modelThings);
                factType.DerivationRule = factTypeDerivationRule.Id;
            }
        }
    }
}
