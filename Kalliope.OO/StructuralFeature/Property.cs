// -------------------------------------------------------------------------------------------------
// <copyright file="Property.cs" company="Starion Group S.A.">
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
// -------------------------------------------------------------------------------------------------

namespace Kalliope.OO.StructuralFeature
{
    using System;
    using System.Linq;
    using System.Runtime.CompilerServices;

    using Kalliope.Common;
    using Kalliope.Core;
    using Kalliope.CustomProperties;
    using Kalliope.OO.Extensions;
    using Kalliope.OO.Generation;

    using ValueType = Kalliope.Core.ValueType;

    /// <summary>
    /// Class that defines a Property
    /// </summary>
    public abstract class Property<T> : StructuralFeature, IProperty where T : ObjectType
    {
        /// <summary>
        /// Gets the <see cref="Class"/> that this <see cref="IProperty"/> belongs to
        /// </summary>
        public Class Class { get; }

        /// <summary>
        /// Gets or sets the property's DataType as a string
        /// </summary>
        public string DataType { get; protected set; }

        /// <summary>
        /// Gets the ORM ReferenceMode as a string
        /// </summary>
        public string ReferenceMode => this.GetReferenceMode();

        /// <summary>
        /// Retrieves the ReferenceMode
        /// </summary>
        /// <returns>the ReferenceMode as a string</returns>
        private string GetReferenceMode()
        {
            if (this.ObjectType.PlayedRoles.OfType<SubtypeMetaRole>().Any())
            {
                foreach (var subTypeMetaRole in this.ObjectType.PlayedRoles.OfType<SubtypeMetaRole>())
                {
                    var inheritanceFactType = this.OrmModel.FactTypes.OfType<SubtypeFact>().SingleOrDefault(x => x.Roles.Contains(subTypeMetaRole) && this.IsIdentifiedBySuperType(x));

                    var superTypeMetaRole = inheritanceFactType?.Roles.OfType<SupertypeMetaRole>().FirstOrDefault();

                    if (superTypeMetaRole != null)
                    {
                        return superTypeMetaRole.RolePlayer.ReferenceMode;
                    }
                }
            }

            return this.ObjectType.ReferenceMode;
        }

        /// <summary>
        /// Queries whether the <see cref="ObjectType"/> is identified by the supertype of a <see cref="SubtypeFact"/>
        /// </summary>
        /// <param name="subtypeFact">
        /// The <see cref="SubtypeFact"/> of which the <see cref="ObjectType"/> is the subtype
        /// </param>
        /// <returns>
        /// true when the supertype provides the preferred identifier
        /// </returns>
        private bool IsIdentifiedBySuperType(SubtypeFact subtypeFact)
        {
#pragma warning disable CS0618 // files of older versions of NORMA only have a deprecated property
            if (subtypeFact.ProvidesPreferredIdentifier || subtypeFact.PreferredIdentificationPath)
            {
                return true;
            }

            // in older files, the primary supertype does not provide the identifier of a subtype that has its own
            return subtypeFact.IsPrimary && !this.HasPreferredIdentifier();
#pragma warning restore CS0618
        }

        /// <summary>
        /// Queries whether the <see cref="ObjectType"/> has a preferred identifier of its own
        /// </summary>
        /// <returns>
        /// true when the <see cref="ObjectType"/> has a preferred identifier
        /// </returns>
        private bool HasPreferredIdentifier()
        {
            switch ((ObjectType)this.ObjectType)
            {
                case EntityType entityType:
                    return entityType.PreferredIdentifier != null;
                case ObjectifiedType objectifiedType:
                    return objectifiedType.PreferredIdentifier != null;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Gets or sets the scale of the property
        /// </summary>
        public int Scale { get; protected set; } = -1;

        /// <summary>
        /// Gets or sets the Length of the property
        /// </summary>
        public int Length { get; protected set; } = -1;

        /// <summary>
        /// Gets a value indicating if the property is mandatory
        /// </summary>
        public bool IsMandatory => this.ClassRole.IsMandatory && this.ClassRole.MandatoryConstraintModality != ConstraintModality.Deontic;

        /// <summary>
        /// Gets a value indicating that this property is part of the primary key
        /// </summary>
        public bool IsPartOfIdentifier { get; private set; }

        /// <summary>
        /// Gets a value indicating that this property of an enum type
        /// </summary>
        public bool IsEnum => this.ObjectType.IsEnum(this.OrmModel);

        /// <summary>
        /// Calculates if this property is (part of) the identifier
        /// </summary>
        /// <returns>True if the property is part of the identifier</returns>
        private bool CalculateIsPartOfIdentity()
        {
            if (this.ClassRole.RolePlayer is EntityType entityType)
            {
                return
                    (entityType
                        .PreferredIdentifier?
                        .Roles
                        .OfType<Role>()
                        .Contains(this.PropertyRole) ?? false)
                    ||
                    (entityType
                        .PreferredIdentifier?
                        .Roles
                        .OfType<RoleProxy>()
                        .Select(x => x.TargetRole)
                        .Contains(this.PropertyRole) ?? false);
            }

            if (this.ClassRole.RolePlayer is ObjectifiedType objectifiedType)
            {
                return (objectifiedType
                           .PreferredIdentifier?
                           .Roles
                           .OfType<Role>()
                           .Contains(this.PropertyRole) ?? false)
                       ||
                       (objectifiedType
                           .PreferredIdentifier?
                           .Roles
                           .OfType<RoleProxy>()
                           .Select(x => x.TargetRole)
                           .Contains(this.PropertyRole) ?? false);
            }

            return false;
        }

        /// <summary>
        /// Gets or sets the <see cref="IProperty"/>'s ORM <see cref="DataType"/>
        /// </summary>
        public DataType OrmDataType => this.GetOrmDataType();

        /// <summary>
        /// Retrieves the ORM <see cref="DataType"/> for a <see cref="IProperty"/>
        /// </summary>
        /// <returns>The ORM <see cref="DataType"/></returns>
        private DataType GetOrmDataType()
        {
            if (this.IsEnum)
            {
                return null;
            }

            if (this.ObjectType.ConceptualDataType == null)
            {
                return null;
            }

            var dataTypeId = this.ObjectType.ConceptualDataType.Reference;
            return this.OrmModel.DataTypes.FirstOrDefault(dt => dt.Id == dataTypeId);
        }

        /// <summary>
        /// Gets or sets the multiplicity of the <see cref="Property{T}"/> relationship
        /// </summary>
        public Multiplicity Multiplicity => this.CalculateMultiplicity();

        /// <summary>
        /// Calculates the Multiplicity for this property 
        /// </summary>
        /// <returns>The Calculated <see cref="Multiplicity"/></returns>
        protected abstract Multiplicity CalculateMultiplicity();

        /// <summary>
        /// The property's <see cref="Role"/>
        /// </summary>
        public Role PropertyRole { get; }

        /// <summary>
        /// The class's <see cref="Role"/>
        /// </summary>
        public Role ClassRole { get; }

        /// <summary>
        /// The <see cref="FactType"/>
        /// </summary>
        public FactType FactType { get; }

        /// <summary>
        /// The <see cref="Core.OrmModel"/>
        /// </summary>
        public OrmModel OrmModel { get; }

        /// <summary>
        /// The <see cref="ObjectType"/>
        /// </summary>
        public T ObjectType { get; }

        /// <summary>
        /// Gets a value indicating if the property type is an Enumerable type
        /// </summary>
        public bool IsEnumerable => this.CalculateIsEnumerable();

        /// <summary>
        /// Calculates if this property is an Enumerable type
        /// </summary>
        /// <returns>True if this property is an Enumerable type</returns>
        protected abstract bool CalculateIsEnumerable();

        /// <summary>
        /// Gets a value indicating if the property type is a reference type
        /// </summary>
        public bool IsReferenceProperty => this is IReferenceProperty;

                /// <summary>
        /// Gets a value indicating the RelationType of a ReferencedProperty
        /// </summary>
        public RelationType RelationType => this.CalculateRelationType();

        /// <summary>
        /// Calculates the <see cref="RelationType"/> of the relationship that belongs to this <see cref="ReferenceProperty{T}"/>
        /// </summary>
        /// <returns>The <see cref="RelationType"/></returns>
        private RelationType CalculateRelationType()
        {
            var factType = this.FactType is ImpliedFactType impliedFactType ? impliedFactType.ImpliedByObjectification.NestedFactType : this.FactType;

            var modelRelationType = factType.Extensions?
                       .OfType<CustomProperty>()
                       .SingleOrDefault(x =>
                           x.CustomPropertyDefinition.Category == "KALLIOPE"
                           && x.CustomPropertyDefinition.Name == "RelationshipType")?
                       .Value.ToString();

            return string.Equals(modelRelationType?.Trim(), nameof(RelationType.Composite), StringComparison.OrdinalIgnoreCase)
                ? RelationType.Composite
                : RelationType.Aggregation;
        }

        /// <summary>
        /// Gets a value indicating that the property represents the owner of the Role
        /// </summary>
        public bool IsRoleOwner => this.CalculateIsRoleOwner(this.PropertyRole);

        /// <summary>
        /// Gets a value indicating that this <see cref="IProperty"/> is a derived property
        /// </summary>
        public bool IsDerived => this.FactType.DerivationRule != null;

        /// <summary>
        /// Gets a value indicating that this <see cref="IProperty"/> is a fully derived property
        /// </summary>
        public bool IsFullyDerived => this.IsDerived && this.DerivationCompleteness == Common.DerivationCompleteness.FullyDerived;

        /// <summary>
        /// Gets a value indicating that this <see cref="IProperty"/> is a partially derived property
        /// </summary>
        public bool IsPartiallyDerived => this.IsDerived && this.DerivationCompleteness == Common.DerivationCompleteness.PartiallyDerived;

        /// <summary>
        /// Gets the <see cref="DerivationStorage"/> type of this <see cref="IProperty"/>
        /// </summary>
        public DerivationStorage? DerivationStorage => this.IsDerived ? this.FactType.DerivationRule.FactTypeDerivationPath?.DerivationStorage : null;

        /// <summary>
        /// Gets the <see cref="DerivationCompleteness"/> type of this <see cref="IProperty"/>
        /// </summary>
        public DerivationCompleteness? DerivationCompleteness => this.IsDerived ? this.FactType.DerivationRule.FactTypeDerivationPath?.DerivationCompleteness : null;

        /// <summary>
        /// Calculates if the Class that belongs to a Role is the Role Owner of the relationship that belongs to this <see cref="ReferenceProperty{T}"/>
        /// </summary>
        /// <returns>True if the class that belongs to the Role is the role owner, otherwise false</returns>
        protected bool CalculateIsRoleOwner(Role role)
        {
            var modelRoleOwner = role.Extensions?
                .OfType<CustomProperty>()
                .SingleOrDefault(x =>
                    x.CustomPropertyDefinition.Category == "KALLIOPE"
                    && x.CustomPropertyDefinition.Name == "RoleOwner")?
                .Value.ToString();

            if (modelRoleOwner == null || !bool.TryParse(modelRoleOwner, out var isRoleOwner))
            {
                return false;
            }

            return isRoleOwner;
        }

        /// <summary>
        /// Creates a new instance of the <see cref="Property{T}"/> class
        /// </summary>
        /// <param name="ormModel">The <see cref="OrmModel"/></param>
        /// <param name="class">The <see cref="Class"/> that this property belongs to</param>
        /// <param name="objectType">The <see cref="ObjectType"/></param>
        /// <param name="propertyRole">The <see cref="Property{Role}"/></param>
        /// <param name="classRole">The <see cref="Class"/> <see cref="Role"/></param>
        /// <param name="generatorSettings">The <see cref="GeneratorSettings"/></param>
        protected Property(OrmModel ormModel, Class @class, T objectType, Role propertyRole, Role classRole, GeneratorSettings generatorSettings)
        {
            this.GeneratorSettings = generatorSettings;
            this.Class = @class;
            this.OrmModel = ormModel;
            this.ObjectType = objectType;
            this.FactType = this.OrmModel.FactTypes.Single(x => x.Roles.Contains(propertyRole));
            this.PropertyRole = propertyRole;
            this.ClassRole = classRole;
            this.Definition = objectType.Definition?.Text ?? string.Empty;
            this.Initialize();
        }

        /// <summary>
        /// Initializes this class
        /// </summary>
        protected virtual void Initialize()
        {
            this.DataType = this.GetDataType();
            this.Name = this.GetName().ToUsableName(this.GeneratorSettings.ReservedWords);
            this.IsPartOfIdentifier = this.CalculateIsPartOfIdentity();
        }

        /// <summary>
        /// Get the Datatype of the <see cref="ObjectType"/>
        /// </summary>
        /// <returns>The <see cref="ObjectType"/>'s datatype</returns>
        protected abstract string GetDataType();

        /// <summary>
        /// Get the Name of the <see cref="ObjectType"/>
        /// </summary>
        /// <returns>The <see cref="ObjectType"/>'s Name</returns>
        protected abstract string GetName();
    }
}
