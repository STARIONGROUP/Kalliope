// -------------------------------------------------------------------------------------------------
// <copyright file="SetConstraintXmlReaderTestFixture.cs" company="Starion Group S.A.">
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
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;

    using Kalliope.Dal;
    using Kalliope.DTO;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests to verify that the roles of a <see cref="SetConstraint"/> are read
    /// </summary>
    [TestFixture]
    public class SetConstraintXmlReaderTestFixture
    {
        /// <summary>
        /// Verifies that the id of a role in the file is used
        /// </summary>
        [Test]
        public void Verify_that_the_id_of_a_role_is_read()
        {
            var modelThings = Read("<orm:Role id='_P1' ref='_R1'/><orm:Role id='_P2' ref='_R2'/>");

            Assert.That(modelThings.OfType<RoleProxy>().Select(x => x.Id), Is.EqualTo(new[] { "_P1", "_P2" }));
            Assert.That(modelThings.OfType<UniquenessConstraint>().Single().Roles, Is.EqualTo(new[] { "_P1", "_P2" }));
        }

        /// <summary>
        /// Verifies that a role without an id, which is optional in the schema, gets an id that is unique in the model
        /// and the same each time the file is read
        /// </summary>
        /// <param name="roles">
        /// The XML of the roles of the constraint
        /// </param>
        /// <param name="targetRoles">
        /// The ids of the roles to which the constraint applies
        /// </param>
        [TestCase("<orm:Role ref='_R1'/><orm:Role ref='_R2'/>", new[] { "_R1", "_R2" })]
        [TestCase("<orm:Role id='' ref='_R1'/><orm:Role id='_P2' ref='_R2'/>", new[] { "_R1", "_R2" })]
        [TestCase("<orm:Role ref='_R1'/><orm:Role ref='_R1'/>", new[] { "_R1", "_R1" })]
        public void Verify_that_a_role_without_an_id_gets_a_unique_and_stable_id(string roles, string[] targetRoles)
        {
            var modelThings = Read(roles);
            var roleProxies = modelThings.OfType<RoleProxy>().ToList();
            var ids = roleProxies.Select(x => x.Id).ToList();

            Assert.That(roleProxies.Select(x => x.TargetRole), Is.EqualTo(targetRoles));
            Assert.That(ids, Has.None.Null.Or.Empty);
            Assert.That(modelThings.Select(x => x.Id), Is.Unique);
            Assert.That(modelThings.OfType<UniquenessConstraint>().Single().Roles, Is.EqualTo(ids));
            Assert.That(Read(roles).OfType<RoleProxy>().Select(x => x.Id), Is.EqualTo(ids));
        }

        /// <summary>
        /// Verifies that the constraint refers to the new roles, in the new order, when roles without an id are changed and the
        /// model is synchronized again
        /// </summary>
        /// <param name="roles">
        /// The XML of the changed roles of the constraint, which are _R1 and _R2 at first
        /// </param>
        [TestCase("<orm:Role ref='_R1'/><orm:Role ref='_R2'/><orm:Role ref='_R3'/>")]
        [TestCase("<orm:Role ref='_R3'/><orm:Role ref='_R1'/><orm:Role ref='_R2'/>")]
        [TestCase("<orm:Role ref='_R2'/><orm:Role ref='_R1'/>")]
        [TestCase("<orm:Role ref='_R2'/>")]
        public void Verify_that_changed_roles_without_an_id_can_be_synchronized_again(string roles)
        {
            var assembler = new Assembler();
            assembler.Synchronize(Read("<orm:Role ref='_R1'/><orm:Role ref='_R2'/>"));

            var modelThings = Read(roles);
            assembler.Synchronize(modelThings);

            var expected = modelThings.OfType<UniquenessConstraint>().Single().Roles;

            Assert.That(((Core.UniquenessConstraint)assembler.Cache["_U"].Value).Roles.Select(x => x.Id), Is.EqualTo(expected));
            Assert.That(assembler.Cache.Values.Select(x => x.Value).OfType<Core.RoleProxy>().Select(x => x.Id), Is.EquivalentTo(expected));
        }

        /// <summary>
        /// Verifies that the constraints of a NORMA model in which the roles have no id refer to these roles in the object graph
        /// </summary>
        [Test]
        public void Verify_that_the_constraints_of_a_NORMA_model_without_role_ids_are_available_in_the_object_graph()
        {
            var ormFileReader = new OrmFileReader { OrmXmlReader = new OrmXmlReader() };

            ormFileReader.Read(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "NORMA", "TestSuites", "TestSample", "FCMinMaxTests", "FCMinMaxTests.FCMinMaxTest2a.Load.orm"));

            var constraint = (Core.UniquenessConstraint)ormFileReader.Assembler.Cache["_86049DE4-0B7E-4EB6-BD12-C74021CB59FB"].Value;

            Assert.That(constraint.Roles.Cast<Core.RoleProxy>().Select(x => x.TargetRole.Id), Is.EqualTo(new[] { "_04057827-F201-489A-83DC-DB886884EF53", "_67FF2407-C945-4C93-B01C-3A21F5E1E4F9" }));
        }

        /// <summary>
        /// Reads an ORM model with a uniqueness constraint that has the provided roles
        /// </summary>
        /// <param name="roles">
        /// The XML of the roles of the constraint
        /// </param>
        /// <returns>
        /// The <see cref="ModelThing"/>s that are read
        /// </returns>
        private static List<ModelThing> Read(string roles)
        {
            var content = "<ormRoot:ORM2 xmlns:ormRoot='http://schemas.neumont.edu/ORM/2006-04/ORMRoot' xmlns:orm='http://schemas.neumont.edu/ORM/2006-04/ORMCore'>"
                          + "<orm:ORMModel id='_M'><orm:Constraints><orm:UniquenessConstraint id='_U' Name='U'><orm:RoleSequence>"
                          + roles
                          + "</orm:RoleSequence></orm:UniquenessConstraint></orm:Constraints></orm:ORMModel></ormRoot:ORM2>";

            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(content)))
            {
                return new OrmXmlReader { Strict = true }.Read(stream).ToList();
            }
        }
    }
}
