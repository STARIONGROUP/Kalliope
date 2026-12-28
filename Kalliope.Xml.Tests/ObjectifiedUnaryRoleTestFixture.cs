// -------------------------------------------------------------------------------------------------
// <copyright file="ObjectifiedUnaryRoleTestFixture.cs" company="Starion Group S.A.">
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

namespace Kalliope.Xml.Tests
{
    using System;
    using System.IO;
    using System.Linq;

    using Kalliope.Common;
    using Kalliope.Core;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests that verify that an <see cref="ObjectifiedUnaryRole"/> is read
    /// </summary>
    [TestFixture]
    public class ObjectifiedUnaryRoleTestFixture
    {
        /// <summary>
        /// Verifies that an <see cref="ObjectifiedUnaryRole"/> is read from a file that is written by NORMA, and that the
        /// references to it resolve
        /// </summary>
        [Test]
        public void Verify_that_an_objectified_unary_role_is_read()
        {
            var fileReader = new OrmFileReader { OrmXmlReader = new OrmXmlReader() };
            fileReader.Read(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "NORMA", "TestSuites", "RelationalTests", "FullRegeneration", "Tests.Test5.Compare.orm"));

            var modelThings = fileReader.Assembler.Cache.Values.Select(x => x.Value).ToList();
            var role = modelThings.OfType<ObjectifiedUnaryRole>().Single();
            var factType = modelThings.OfType<ImpliedFactType>().Single(x => x.Roles.Contains(role));

            Assert.That(role.RolePlayer.Name, Is.EqualTo("Person"));
            Assert.That(role.RolePlayer.PlayedRoles, Does.Contain(role));
            Assert.That(role.Multiplicity, Is.EqualTo(Multiplicity.ExactlyOne));
            Assert.That(role.TargetRole, Is.TypeOf<Role>());
            Assert.That(role.TargetRole.RolePlayer, Is.SameAs(role.RolePlayer));

            Assert.That(factType.Roles, Has.Count.EqualTo(2));
            Assert.That(factType.ReadingOrders.Select(x => x.Roles), Has.All.Contains(role));
            Assert.That(factType.ImpliedByObjectification.NestedFactType.Roles, Does.Contain(role.TargetRole));
        }

        /// <summary>
        /// Verifies that an element in an <see cref="ObjectifiedUnaryRole"/> that is not supported is reported
        /// </summary>
        [Test]
        public void Verify_that_an_unknown_element_in_an_objectified_unary_role_is_reported()
        {
            Assert.That(() => OrmContentReader.ReadModelThings("<orm:ORMModel id='_M'><orm:Facts><orm:Fact id='_F'><orm:FactRoles><orm:ObjectifiedUnaryRole id='_R'><orm:UnaryRole ref='_U'/><orm:Other/></orm:ObjectifiedUnaryRole></orm:FactRoles></orm:Fact></orm:Facts></orm:ORMModel>"),
                Throws.TypeOf<NotSupportedException>().With.Message.Contains("The orm:Other element"));
        }
    }
}
