// -------------------------------------------------------------------------------------------------
// <copyright file="DefaultValueOutOfRangeErrorFactory.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="DefaultValueOutOfRangeErrorFactory"/> is to create a new instance of a
    /// <see cref="Kalliope.Core.DefaultValueOutOfRangeError"/> based on a <see cref="Kalliope.DTO.DefaultValueOutOfRangeError"/>
    /// </summary>
    public class DefaultValueOutOfRangeErrorFactory
    {
        /// <summary>
        /// Creates an instance of the <see cref="DefaultValueOutOfRangeError"/> and sets the value properties
        /// based on the DTO
        /// </summary>
        /// <param name="dto">
        /// The instance of the <see cref="Kalliope.DTO.DefaultValueOutOfRangeError"/>
        /// </param>
        /// <returns>
        /// an instance of <see cref="Kalliope.Core.DefaultValueOutOfRangeError"/>
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// thrown when <paramref name="dto"/> is null
        /// </exception>
        public Kalliope.Core.DefaultValueOutOfRangeError Create(Kalliope.DTO.DefaultValueOutOfRangeError dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), $"the {nameof(dto)} may not be null");
            }

            var defaultValueOutOfRangeError = new Kalliope.Core.DefaultValueOutOfRangeError()
            {
                ErrorState = dto.ErrorState,
                ErrorText = dto.ErrorText,
                Id = dto.Id,
            };

            return defaultValueOutOfRangeError;
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
