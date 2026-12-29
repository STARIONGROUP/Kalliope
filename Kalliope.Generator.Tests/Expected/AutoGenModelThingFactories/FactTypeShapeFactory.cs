// -------------------------------------------------------------------------------------------------
// <copyright file="FactTypeShapeFactory.cs" company="Starion Group S.A.">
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

namespace Kalliope.Dal
{
    using System;

    using Kalliope.Core;
    using Kalliope.Diagrams;

    /// <summary>
    /// The purpose of the <see cref="FactTypeShapeFactory"/> is to create a new instance of a
    /// <see cref="Kalliope.Diagrams.FactTypeShape"/> based on a <see cref="Kalliope.DTO.FactTypeShape"/>
    /// </summary>
    public class FactTypeShapeFactory
    {
        /// <summary>
        /// Creates an instance of the <see cref="FactTypeShape"/> and sets the value properties
        /// based on the DTO
        /// </summary>
        /// <param name="dto">
        /// The instance of the <see cref="Kalliope.DTO.FactTypeShape"/>
        /// </param>
        /// <returns>
        /// an instance of <see cref="Kalliope.Diagrams.FactTypeShape"/>
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// thrown when <paramref name="dto"/> is null
        /// </exception>
        public Kalliope.Diagrams.FactTypeShape Create(Kalliope.DTO.FactTypeShape dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), $"the {nameof(dto)} may not be null");
            }

            var factTypeShape = new Kalliope.Diagrams.FactTypeShape()
            {
                AbsoluteBounds = dto.AbsoluteBounds,
                ConstraintDisplayPosition = dto.ConstraintDisplayPosition,
                DisplayAsObjectType = dto.DisplayAsObjectType,
                DisplayOrientation = dto.DisplayOrientation,
                DisplayReadingDirection = dto.DisplayReadingDirection,
                DisplayRelatedTypes = dto.DisplayRelatedTypes,
                DisplayReverseReading = dto.DisplayReverseReading,
                DisplayRoleNames = dto.DisplayRoleNames,
                ExpandRefMode = dto.ExpandRefMode,
                Id = dto.Id,
                IsExpanded = dto.IsExpanded,
            };

            return factTypeShape;
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
