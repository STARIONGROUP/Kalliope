// -------------------------------------------------------------------------------------------------
// <copyright file="RolePathOwnerXmlReader.cs" company="Starion Group S.A.">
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
    using System.Linq;
    using System.Xml;

    using Kalliope.DTO;

    /// <summary>
    /// The purpose of the <see cref="RolePathOwnerXmlReader"/> is to deserialize a <see cref="RolePathOwner"/>
    /// from an .orm XML file
    /// </summary>
    public abstract class RolePathOwnerXmlReader : OrmModelElementXmlReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RolePathOwnerXmlReader"/> class
        /// </summary>
        /// <param name="unknownContentHandler">
        /// The <see cref="UnknownContentHandler"/> that handles the XML elements that are not supported
        /// </param>
        protected RolePathOwnerXmlReader(UnknownContentHandler unknownContentHandler)
            : base(unknownContentHandler)
        {
        }

        /// <summary>
        /// Reads the properties of the provided <see cref="RolePathOwner"/> from the <see cref="XmlReader"/>
        /// </summary>
        /// <param name="rolePathOwner">
        /// The subject <see cref="RolePathOwner"/> that is to be deserialized
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that contains the .orm XML
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        public void ReadXml(RolePathOwner rolePathOwner, XmlReader reader, List<ModelThing> modelThings)
        {
            base.ReadXml(rolePathOwner, reader, modelThings);

            this.ReadChildElements(reader, element => this.ReadElement(rolePathOwner, element, modelThings));

            if (rolePathOwner.LeadRolePaths.Count == 1)
            {
                rolePathOwner.SingleLeadRolePath = rolePathOwner.LeadRolePaths[0];
                rolePathOwner.SingleOwnedLeadRolePath = rolePathOwner.OwnedLeadRolePaths.FirstOrDefault();
            }
        }

        /// <summary>
        /// Reads a child element of a <see cref="RolePathOwner"/>
        /// </summary>
        /// <param name="rolePathOwner">
        /// The <see cref="RolePathOwner"/> that contains the element
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        protected virtual void ReadElement(RolePathOwner rolePathOwner, XmlReader reader, List<ModelThing> modelThings)
        {
            switch (reader.LocalName)
            {
                case "PathComponents":
                case "PathComponent": // deprecated form that contains a single role path
                    this.ReadPathComponents(rolePathOwner, reader, modelThings);
                    break;
                case "CalculatedValues":
                    // deprecated form of the calculated values of the only role path
                    if (rolePathOwner.OwnedLeadRolePaths.Count == 1)
                    {
                        var leadRolePath = modelThings.OfType<LeadRolePath>().Single(x => x.Id == rolePathOwner.OwnedLeadRolePaths[0]);
                        new LeadRolePathXmlReader(this.UnknownContentHandler).ReadCalculatedValues(leadRolePath, reader, modelThings);
                    }
                    else
                    {
                        this.UnknownContentHandler.Handle(reader);
                    }
                    break;
                case "Subqueries":
                    this.ReadChildElements(reader, element =>
                    {
                        switch (element.LocalName)
                        {
                            case "Subquery":
                                this.ReadSubquery(rolePathOwner, element, modelThings);
                                break;
                            case "SharedSubquery":
                                AddShared(rolePathOwner.SharedSubqueries, rolePathOwner.Subqueries, this.ReadReference(element));
                                break;
                            default:
                                this.UnknownContentHandler.Handle(element);
                                break;
                        }
                    });
                    break;
                default:
                    this.UnknownContentHandler.Handle(reader);
                    break;
            }
        }

        /// <summary>
        /// Reads the role paths of a <see cref="RolePathOwner"/>
        /// </summary>
        /// <remarks>
        /// The owned role paths come before the shared ones in the file. The RenderAt attribute contains the position among all
        /// role paths of the owner, it is written by recent versions of NORMA only
        /// </remarks>
        /// <param name="rolePathOwner">
        /// The <see cref="RolePathOwner"/> that uses the role paths
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that contains the role paths
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadPathComponents(RolePathOwner rolePathOwner, XmlReader reader, List<ModelThing> modelThings)
        {
            var positions = new Dictionary<string, int>();

            this.ReadChildElements(reader, element =>
            {
                string rolePath = null;
                var renderAt = element.GetAttribute("RenderAt");

                switch (element.LocalName)
                {
                    case "RolePath":
                        rolePath = this.ReadLeadRolePath(rolePathOwner, element, modelThings);
                        break;
                    case "SharedRolePath":
                        rolePath = this.ReadReference(element);
                        AddShared(rolePathOwner.SharedLeadRolePaths, rolePathOwner.LeadRolePaths, rolePath);
                        break;
                    default:
                        this.UnknownContentHandler.Handle(element);
                        break;
                }

                if (!string.IsNullOrEmpty(rolePath) && !string.IsNullOrEmpty(renderAt))
                {
                    positions[rolePath] = XmlConvert.ToInt32(renderAt);
                }
            });

            if (rolePathOwner.LeadRolePaths.All(positions.ContainsKey))
            {
                rolePathOwner.LeadRolePaths = rolePathOwner.LeadRolePaths.OrderBy(x => positions[x]).ToList();
            }
        }

        /// <summary>
        /// Reads a <see cref="LeadRolePath"/> that is owned by a <see cref="RolePathOwner"/>
        /// </summary>
        /// <param name="rolePathOwner">
        /// The <see cref="RolePathOwner"/> that owns the <see cref="LeadRolePath"/>
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        /// <returns>
        /// The unique identifier of the <see cref="LeadRolePath"/>
        /// </returns>
        private string ReadLeadRolePath(RolePathOwner rolePathOwner, XmlReader reader, List<ModelThing> modelThings)
        {
            using (var subtree = reader.ReadSubtree())
            {
                subtree.MoveToContent();
                var leadRolePath = new LeadRolePath();
                var leadRolePathXmlReader = new LeadRolePathXmlReader(this.UnknownContentHandler);
                leadRolePathXmlReader.ReadXml(leadRolePath, subtree, modelThings);
                leadRolePath.Container = rolePathOwner.Id;
                rolePathOwner.OwnedLeadRolePaths.Add(leadRolePath.Id);
                rolePathOwner.LeadRolePaths.Add(leadRolePath.Id);

                return leadRolePath.Id;
            }
        }

        /// <summary>
        /// Reads a <see cref="Subquery"/> that is owned by a <see cref="RolePathOwner"/>
        /// </summary>
        /// <param name="rolePathOwner">
        /// The <see cref="RolePathOwner"/> that owns the <see cref="Subquery"/>
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        private void ReadSubquery(RolePathOwner rolePathOwner, XmlReader reader, List<ModelThing> modelThings)
        {
            using (var subtree = reader.ReadSubtree())
            {
                subtree.MoveToContent();
                var subquery = new Subquery();
                var subqueryXmlReader = new SubqueryXmlReader(this.UnknownContentHandler);
                subqueryXmlReader.ReadXml(subquery, subtree, modelThings);
                subquery.Container = rolePathOwner.Id;
                rolePathOwner.OwnedSubqueries.Add(subquery.Id);
                rolePathOwner.Subqueries.Add(subquery.Id);
            }
        }

        /// <summary>
        /// Reads the <see cref="InformalDerivationRule"/> of a derivation path
        /// </summary>
        /// <param name="rolePathOwner">
        /// The <see cref="RolePathOwner"/> that contains the <see cref="InformalDerivationRule"/>
        /// </param>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element
        /// </param>
        /// <param name="modelThings">
        /// a list of <see cref="ModelThing"/>s to which the deserialized items are added
        /// </param>
        /// <returns>
        /// The unique identifier of the <see cref="InformalDerivationRule"/>
        /// </returns>
        protected string ReadInformalRule(RolePathOwner rolePathOwner, XmlReader reader, List<ModelThing> modelThings)
        {
            using (var subtree = reader.ReadSubtree())
            {
                subtree.MoveToContent();

                // the id of the rule and the container of its note are derived from the container
                var informalDerivationRule = new InformalDerivationRule { Container = rolePathOwner.Id };
                var informalDerivationRuleXmlReader = new InformalDerivationRuleXmlReader(this.UnknownContentHandler);
                informalDerivationRuleXmlReader.ReadXml(informalDerivationRule, subtree, modelThings);

                return informalDerivationRule.Id;
            }
        }

        /// <summary>
        /// Adds the unique identifier of an element that is owned by another <see cref="RolePathOwner"/>
        /// </summary>
        /// <param name="sharedElements">
        /// The list of the shared elements
        /// </param>
        /// <param name="allElements">
        /// The list of the owned and shared elements
        /// </param>
        /// <param name="reference">
        /// The unique identifier, which can be null
        /// </param>
        private static void AddShared(List<string> sharedElements, List<string> allElements, string reference)
        {
            AddReference(sharedElements, reference);
            AddReference(allElements, reference);
        }
    }
}
