# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Kalliope is a set of C# libraries for ORM2 (Object-Role Modeling) files, as produced by NORMA and NORMA Pro. It is used by Starion Group to perform code generation from ORM models. Licensed under Apache 2.0.

Kalliope only reads files, it does not write them. `OrmXmlReader.ReadAsync` loads the content into memory asynchronously, and then uses the same code as `Read`.

## Build & Test Commands

```bash
# Restore and build
dotnet restore Kalliope.slnx
dotnet build Kalliope.slnx --no-restore

# Run all tests
dotnet test Kalliope.slnx --no-build --verbosity normal

# Run a single test by fully qualified name
dotnet test Kalliope.Generator.Tests/Kalliope.Generator.Tests.csproj --no-build --filter "FullyQualifiedName~DtoGeneratorTestFixture.Verify_that_DTOs_are_generated"

# Run all tests in a specific test class
dotnet test Kalliope.Generator.Tests/Kalliope.Generator.Tests.csproj --no-build --filter "FullyQualifiedName~DtoGeneratorTestFixture"

# Run a specific test project
dotnet test Kalliope.Generator.Tests/Kalliope.Generator.Tests.csproj --no-build

# Test with coverage (as CI does; the tools and their versions are in .config/dotnet-tools.json)
dotnet tool restore
dotnet coverage collect "dotnet test Kalliope.slnx --no-restore --no-build" -f xml -o "coverage.xml"
```

Target frameworks: `netstandard2.0` for libraries, `net10.0` for the generator and tests.

Properties that all projects share (company, license, package icon and readme, SourceLink) are in `Directory.Build.props`. Package versions are in `Directory.Packages.props`: a `PackageReference` in a project file has no `Version`.

## Architecture

### Data Flow

```
ORM2 files (.orm)
    → [Kalliope.Xml] OrmXmlReader deserializes into a flat list of DTOs
    → [Kalliope.Dal] Assembler converts DTOs → POCOs (with ConcurrentDictionary cache)
    → [Kalliope] POCO object graph (domain model)
    → [Kalliope.OO] ClassGenerator maps to OO classes
```

`OrmFileReader` runs the first two steps; `OrmModelLoader.Load` (Kalliope.OO) wraps it and returns the `OrmRoot`.

- DTOs never reference each other as objects: a reference property holds the `Id` string(s) of its target, and a contained DTO holds the `Id` of its parent in `Container`.
- `Assembler.Synchronize` can be called repeatedly on the same cache. It updates value properties and drops deleted references, deletes the POCOs that are no longer in a container together with everything they contain (unless their DTO is still provided, as after a move), creates POCOs for new ids, resolves reference properties through the cache, gives the lists the order of the DTO (`ReferenceListExtensions`), removes a moved POCO from its previous container when that is not synchronized, and finally runs the calculation modules.
- Calculated POCO properties (marked `[Calculated]`) are filled by `ICalculationModule` implementations in `Kalliope.Dal/CalculatedProperties/`. A new module must be added to the list in `CalculatedPocoPropertyHandler`. Every synchronization clears a calculated reference before it is set again, because the object that has it may not be synchronized. `SubtypeFactCalculationModule` determines which supertypes identify a subtype (`SubtypeFact.ProvidesPreferredIdentifier`) in the way NORMA does when it loads a file; use that property, not `PreferredIdentificationPath` or `IsPrimary`, which are only what the file says. The references to a parent, such as `Reading.ReadingOrder`, are also calculated: `ParentCalculationModule` sets them from the property of the parent that contains the object. The text of constraints does not depend on the culture of the computer, unlike in NORMA.

### Projects

Dependencies run `Kalliope.OO` → `Kalliope.Xml` → `Kalliope.Dal` → `Kalliope` + `Kalliope.DTO` → `Kalliope.Common`. `Kalliope.Generator` depends only on `Kalliope` and is not published.

- **Kalliope** — Hand-written POCO domain model (~275 classes) and the single source for all generated code. Root entity is `OrmRoot`; base class is `ModelThing`. The NORMA `.dsl` metamodel files it is based on are in `Resources/`.
- **Kalliope.Common** — Attributes (`Domain`, `Property`, `Container`, `Description`, `Calculated`, `Ignore`) and enums that drive code generation via reflection.
- **Kalliope.DTO** — `AutoGenDto/` is generated; the partial classes in `Dto/` are hand-coded.
- **Kalliope.Dal** — `Assembler` is hand-coded; all `AutoGen*` folders are generated.
- **Kalliope.Generator** — Handlebars templates (Handlebars.Net) plus Roslyn for formatting.
- **Kalliope.Xml** — XML readers named `<Class>XmlReader`, mirroring the POCO class hierarchy. They are hand-written, except the readers of the model errors in `AutoGenModelErrorReaders/` and the parsers of the enumerations in `AutoGenEnumParsers/`. Not every model class has one. The ORM2 `.xsd` files used for optional validation are in `Resources/`.
- **Kalliope.OO** — Maps ORM models to object-oriented classes (`EntityClass`, `ObjectifiedClass`, `Property`, `ReferenceProperty`).

## Code Generation

Never hand-edit files in an `AutoGen*` folder. Change the POCO attributes or the template, then regenerate.

`DomainModel` queries the classes of the `Kalliope` assembly with a `[Domain]` attribute (and without `[Ignore]`). The generators pass the `Type` itself to the templates in `Kalliope.Generator/Templates/`:

| Generator | Template | Output folder |
|---|---|---|
| `DtoGenerator` | `dto-class-template` | `Kalliope.DTO/AutoGenDto` |
| `PocoExtensionsGenerator` | `poco-extensions-class-template` | `Kalliope.Dal/AutoGenExtension` |
| `PocoFactoryGenerator` | `poco-factory-class-template` | `Kalliope.Dal/AutoGenModelThingFactories` |
| `ModelThingExtensionsGenerator` | `modelthing-extensions-template` | `Kalliope.Dal/AutoGenModelThing` |
| `ModelThingFactoryGenerator` | `modelthingfactory-template` | `Kalliope.Dal/AutoGenModelThingFactory` |
| `EnumParserGenerator` | `enum-parser-template`, `enum-xmlreader-template` | `Kalliope.Xml/AutoGenEnumParsers` |
| `ModelErrorXmlReaderGenerator` | `modelerror-xmlreader-template`, `modelerror-xmlreaderfactory-template` | `Kalliope.Xml/AutoGenModelErrorReaders` |

`EnumParserGenerator` generates a parser for every enumeration in `Kalliope.Common`, and a `ReadEnumAttribute` method for it in the generated part of `ModelThingXmlReader`.

`poco-extensions-class-template` also generates `QueryContainedModelThings` and `RemoveContainedModelThings`, from the properties with `AggregationKind.Composite`. Use `Composite` only for a property that contains the object, not for one that refers to an object that is contained elsewhere: `Assembler` deletes an object that is removed from a composite property.

There is no command that regenerates in place. Running the `Kalliope.Generator.Tests` project writes the output to folders with the same names under `Kalliope.Generator.Tests/bin/Debug/net10.0/`; copy the changed files from there to the output folders by hand. When doing so:

- Generated files differ from the committed ones in BOM and whitespace even when nothing changed, so compare with whitespace ignored and copy only files with real changes.
- Some committed files are named `ORM*.cs` (for example `ORMModel.cs`) while the generator writes `Orm*.cs`. Keep the committed name, otherwise a case-sensitive file system ends up with both.
- Passing tests do not prove the committed files are up to date: the tests compare only a few classes, and against `Kalliope.Generator.Tests/Expected/`, not against the `AutoGen*` folders. Update `Expected/` as well when the output of those classes changes.

What a class or property means is defined by its attributes. The extension methods in `Kalliope.Generator/Extensions/` query them, and `HandlebarsHelpers` registers a helper for each query with the same name, such as `Class.QueryAllProperties` and `Property.QueryIsComposite`. Put logic in an extension method, not in a template or a helper, and register it. In the templates:

- Use `Property.QueryName`, not `property.Name`: the name in the attribute can differ from the C# name.
- Give the items of an `#each` a name (`as |property|`). Inside it `this` is the item, so use `@root` for the class.
- A line with only a block tag is not in the output. Empty lines before another empty line or a line with a closing brace are removed after rendering.
- Values are not escaped, and a name that does not exist causes an exception.

A property with `isDerived: true` is generated in the DTO as `=> this.Compute<Name>()`, so it needs a hand-coded partial class in `Kalliope.DTO/Dto/`. This is how elements that have no id in the XML, such as `RoleText`, get their `Id`.

### Model errors

A model error class has the name of the class in the NORMA `.dsl`. Its reader is generated from two attributes: `[ModelErrorElement]` gives the names of the XML element when they differ from the class name, and `[ModelErrorReference]` gives an XML element that refers to an element that has the error, with the type and the properties of that element. An error class without a `[ModelErrorReference]` has no reader. The names are in `ORMCore.SerializationExtensions.xml` of the NORMA source, and not all in the schema.

An error can refer to an element that is read after it, so `OrmRootXmlReader` resolves the references after the whole file has been read. Every element that has an error also has it in `AssociatedModelErrors`. A reference that cannot be resolved is reported through `UnknownContentHandler`. `ModelErrors.orm` (Kalliope.Xml.Tests) has every error of the schema.

### Adding a model class or property

1. Add or change the POCO in `Kalliope`, with its attributes. The generator skips a property without `[Property]`, so `ModelPropertyTestFixture` fails on it. Give a property that is left out on purpose an `[Ignore]` attribute with the reason. Set a default value both in the constructor and in the `defaultValue` of the attribute, which is used for the DTO; `DefaultValueTestFixture` fails when they differ.
2. Regenerate the DTO and Dal code as described above.
3. Update the matching reader in `Kalliope.Xml/Readers/` by hand. A new contained class also needs a `case` in its parent reader; without it the element is skipped.

`OrmXmlReader` only accepts files with an `ORM2` root element and the 2006-04 namespaces. `OrmFormatVerifier` rejects other files with an `UnsupportedOrmFormatException`, whether or not the reader is strict.

`OrmXmlReader.Read` and `OrmFileReader.Read` validate against the ORM2 schemas when `validate` is true, in a separate pass, because a validating `XmlReader` adds the default values of the schemas to the content. The `.xsd` files in `Resources/` are copies of those in the NORMA source; a new one also needs an `EmbeddedResource` entry and a place in `OrmXmlReader.SchemaResourceNames`. Before validating, the elements and attributes in a namespace without a schema (a NORMA extension) are removed, together with the elements that refer to them, as NORMA does.

The base readers of the constraints (`SetConstraintXmlReader`, `SetComparisonConstraintXmlReader`), role paths (`RolePathXmlReader`, `RolePathOwnerXmlReader`), fact types (`FactTypeXmlReader`), roles (`RoleXmlReader`), notes (`NoteXmlReader`), object types (`ObjectTypeXmlReader`) and object type instances (`ObjectTypeInstanceXmlReader`) also read the child elements, so a derived reader reads its own attributes before it calls `base.ReadXml`, and its own elements in an override of `ReadElement`.

New readers use the helpers of `ModelThingXmlReader` instead of their own reading loop: `ReadChildElements` for the child elements of an element, `ReadContainedElements` and `ReadReferences` for a list with one kind of element, `ReadReference` for an element with a `ref`, `ReadExtensions` for the custom properties of an element, and `ReadBooleanAttribute` and `ReadIntegerAttribute`. They report unknown content.

Groups are read into `OrmRoot.GroupingSet`. The types of a group (`GroupTypes`) are part of NORMA Pro; the schema only has an abstract element for them, so they are reported as not supported.

The abstraction model, the bridges, the relational model and view, and the diagram display that NORMA writes are not in the scope of Kalliope. `UnknownContentHandler` recognizes them by their XML namespace and skips them without a warning, also when the reader is strict. Do not add readers for them.

Every other element that a reader does not support goes through `UnknownContentHandler`, which each reader gets in its constructor: it skips the element and logs a warning, or throws `NotSupportedException` when `OrmXmlReader.Strict` is set. Call `Handle` in the `default` branch of a `switch` on child elements, and `HandleChildElements` after reading the attributes of an element of which only the attributes are read. Read an attribute that contains an enumeration literal with `ReadEnumAttribute`, which applies the same policy to other values. Read the text of an element with the `ReadElementText` extension; `ReadElementContentAsString` moves past the end of the element, so the reading loop would miss the next element. Do not write to the console or skip an element silently. `OrmModelElementXmlReader` has the shared methods for `Definitions` and `Notes`.

## No reflection in the libraries

Do not use reflection in the libraries (`Kalliope`, `Kalliope.Common`, `Kalliope.DTO`, `Kalliope.Dal`, `Kalliope.Xml`, `Kalliope.OO`), especially not for something that can be defined in code. This repository generates code so that the result is static and explicit, which is easier to read, to understand and to debug.

- Code that is needed for every class or property of the model (such as "all contained objects") is generated: add it to a template in `Kalliope.Generator/Templates/`. Do not loop over properties or read attributes at runtime.
- A small, known set of classes is written out in code, for example as a list or a `switch` on the type. Do not search the assemblies for implementations of an interface, and do not create objects with `Activator`.
- `Kalliope.Generator` does use reflection: it reads the attributes of the model when the code is generated. That is the only place where those attributes are read.
- Reading an embedded resource through its `Assembly` is allowed, as .NET has no other way.

## Testing

- NUnit 4.x with `[TestFixture]` classes named `*TestFixture`. Mocking with Moq. Use `Assert.That` syntax.
- The XML and OO tests read `.orm` models from their project's `Data/` directory. A new model file needs a `CopyToOutputDirectory` entry in the `.csproj`.
- `CorpusTestFixture` (Kalliope.Xml.Tests) reads every `.orm` file under `Data/`, including the NORMA sample models in `Data/NORMA`, and compares three results with `Corpus/Baseline/`: the outcome per file (`outcomes.txt`), the XML elements and attributes that no reader asks for (`unread-content.txt`) and the elements that are reported as skipped or as out of scope (`skipped-content.txt`). When reader work changes the result, the test fails and writes the actual result to `bin/Debug/net10.0/corpus-actual/`; check the difference and copy the file over the baseline. `unread-content.txt` does not list unread elements that have no attributes, or unread element text. The fixture also adds an unknown element to every element of every file and fails when one is not reported or changes the result.
- `SchemaValidationTestFixture` validates every `.orm` file under `Data/` and lists the files that are invalid. Write a test model as a file in `Data/`, not as a string in a test, so that it is validated too.
- A new file in `Expected/` needs both a `Compile Remove` and a `None Include` entry in `Kalliope.Generator.Tests.csproj`.

## Code Style

- 4-space indentation, no tabs
- No underscore prefix for member names; use `this.` for instance access
- Use `var` when the type is obvious; use C# type aliases (`int` not `Int32`)
- Always use curly braces for blocks, even single-line
- `using` statements inside namespace
- No `#region` directives
- All files must have the Apache 2.0 copyright header with "Starion Group S.A."
- ReSharper `.DotSettings` file is available for style enforcement

## Branch Strategy and Releases

- `master` — stable releases
- `development` — integration branch
- Feature branches off `development`, kept up to date by rebasing; PRs go to `development`, never from/to `master` directly
- The build and CodeQL workflows run on pull requests and on pushes to `development` and `master`, so a branch without a pull request is not checked. Dependabot updates the NuGet packages, tools and actions weekly.
- Each library's `.csproj` holds its own `VersionPrefix` and `PackageReleaseNotes`; the release workflow builds the GitHub release notes from the latter. The workflow is started by hand, runs on the default branch, updates `CITATION.cff` and publishes to NuGet.
- `dotnet pack` adds an SPDX SBOM to each package (`Microsoft.Sbom.Targets`, see `Directory.Build.props`). The release workflow also makes a CycloneDX SBOM of all packages, attests the build provenance and the SBOM of the packages, and attaches everything to the draft GitHub release. `SECURITY.md` tells users how to verify a package; keep it up to date with the workflow.
