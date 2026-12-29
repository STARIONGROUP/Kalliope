// -------------------------------------------------------------------------------------------------
// <copyright file="RoleXmlReader.cs" company="Starion Group S.A.">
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
    using Kalliope.Xml.Extensions;

    /// <summary>
    /// The purpose of the <see cref="RoleXmlReader"/> is to deserialize a <see cref="Role"/>
    /// from an .orm XML file
    /// </summary>
    public class RoleXmlReader : RoleBaseXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RoleXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        public RoleXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="Role"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="role">
        /// The subject <see cref="Role"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(Role role, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(role, reader, modelThings);

            var isMandatory = reader.GetAttribute("_IsMandatory");
            if (!string.IsNullOrEmpty(isMandatory))
            {
                role.IsMandatory = XmlConvert.ToBoolean(isMandatory);
            }

            role.Multiplicity = this.ReadEnumAttribute(reader, "_Multiplicity", role.Multiplicity);
            role.DefaultState = this.ReadEnumAttribute(reader, "DefaultState", role.DefaultState);

            this.ReadChildElements(reader, element => this.ReadElement(role, element, modelThings));
        }

        /// <summary>
        /// Reads a child element of a <see cref="Role"/>
        /// </summary>
        /// <param name="role">
        /// The <see cref="Role"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        protected virtual void ReadElement(Role role, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "RolePlayer":
                    role.RolePlayer = this.ReadReference(reader);
                    break;
                case "ValueRestriction":
                    using (var valueRestrictionSubTree = reader.ReadSubtree())
                    {
                        valueRestrictionSubTree.MoveToContent();
                        this.ReadValueRestriction(role, valueRestrictionSubTree, modelThings);
                    }
                    break;
                case "DefaultValue":
                    role.DefaultValue = reader.ReadElementText();
                    break;
                case "InvariantDefaultValue":
                    role.InvariantDefaultValue = reader.ReadElementText();
                    break;
                case "CardinalityRestriction":
                    this.ReadCardinalityRestriction(role, reader, modelThings);
                    break;
                case "DerivationSource":
                    this.ReadDerivationSource(role, reader, modelThings);
                    break;
                case "RoleInstances":
                    this.ReadChildElements(reader, element => this.ReadRoleInstance(role, element, modelThings));
                    break;
                case "Extensions":
                    this.ReadExtensions(role, reader, modelThings);
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }

        /// <summary>
        /// deserializes the contained <see cref="RoleValueConstraint"/>
        /// </summary>
        /// <param name="role">
        /// The subject <see cref="Role"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadValueRestriction(Role role, XmlReader reader, List<ModelThing> modelThings)
        {
            while (reader.Read())
            {
                if (reader.MoveToContent() == XmlNodeType.Element)
                {
                    var localName = reader.LocalName;

                    switch (localName)
                    {
                        case "RoleValueConstraint":
                            using (var valueRestrictionSubTree = reader.ReadSubtree())
                            {
                                valueRestrictionSubTree.MoveToContent();

                                var roleValueConstraint = new RoleValueConstraint();
                                var roleValueConstraintXmlReader = new RoleValueConstraintXmlReader(this.UnknownContentHandler);
                                roleValueConstraintXmlReader.ReadXml(roleValueConstraint, valueRestrictionSubTree, modelThings);
                                roleValueConstraint.Container = role.Id;
                                role.ValueConstraint = roleValueConstraint.Id;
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
        /// Reads the <see cref="UnaryRoleCardinalityConstraint"/> of the <see cref="Role"/>
        /// </summary>
        /// <param name="role">
        /// The <see cref="Role"/> that contains the <see cref="UnaryRoleCardinalityConstraint"/>
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadCardinalityRestriction(Role role, XmlReader reader, List<ModelThing> modelThings)
        {
            using (var subtree = reader.ReadSubtree())
            {
                subtree.MoveToContent();

                while (subtree.Read())
                {
                    if (subtree.MoveToContent() == XmlNodeType.Element)
                    {
                        switch (subtree.LocalName)
                        {
                            case "UnaryRoleCardinalityConstraint":
                                using (var cardinalityConstraintSubtree = subtree.ReadSubtree())
                                {
                                    cardinalityConstraintSubtree.MoveToContent();
                                    var cardinalityConstraint = new UnaryRoleCardinalityConstraint();
                                    var cardinalityConstraintXmlReader = new UnaryRoleCardinalityConstraintXmlReader(this.UnknownContentHandler);
                                    cardinalityConstraintXmlReader.ReadXml(cardinalityConstraint, cardinalityConstraintSubtree, modelThings);
                                    cardinalityConstraint.Container = role.Id;
                                    role.Cardinality = cardinalityConstraint.Id;
                                }
                                break;
                            default:
                                this.UnknownContentHandler.Handle(subtree);
                                break;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Reads the deprecated form of a projection onto the <see cref="Role"/> of a derived fact type
        /// </summary>
        /// <param name="role">
        /// The <see cref="Role"/> that is populated
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadDerivationSource(Role role, XmlReader reader, List<ModelThing> modelThings)
        {
            var source = new PathSourceXmlReader(this.UnknownContentHandler).Read(role.Id, reader, modelThings, "PathedRole", "CalculatedValue", "Constant");
            role.DerivedFromPathedRole = source.PathedRole;
            role.DerivedFromCalculatedValue = source.CalculatedValue;
            role.DerivedFromConstant = source.Constant;
        }

        /// <summary>
        /// Reads the use of an instance of the role player by a <see cref="Role"/>
        /// </summary>
        /// <param name="role">
        /// The <see cref="Role"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadRoleInstance(Role role, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "EntityTypeRoleInstance":
                    var entityTypeRoleInstance = new EntityTypeRoleInstance();
                    new EntityTypeRoleInstanceXmlReader(this.UnknownContentHandler).ReadXml(entityTypeRoleInstance, reader, modelThings);
                    entityTypeRoleInstance.Container = role.Id;
                    role.RoleInstances.Add(entityTypeRoleInstance.Id);
                    break;
                case "FactTypeRoleInstance":
                    var factTypeRoleInstance = new FactTypeRoleInstance();
                    new FactTypeRoleInstanceXmlReader(this.UnknownContentHandler).ReadXml(factTypeRoleInstance, reader, modelThings);
                    factTypeRoleInstance.Container = role.Id;
                    role.RoleInstances.Add(factTypeRoleInstance.Id);
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }
    }
}
