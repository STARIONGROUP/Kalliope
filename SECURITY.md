# Security Policy

## Supported versions

Security fixes are made on the `development` branch and released as a new version; earlier versions are not patched.

| Product | Supported |
|---------|-----------|
| The Kalliope NuGet packages: `Kalliope`, `Kalliope.Common`, `Kalliope.DTO`, `Kalliope.Dal`, `Kalliope.Xml` and `Kalliope.OO` | the newest release |

## Reporting a vulnerability

Do not open a public issue for a vulnerability. Report it privately through GitHub: **Security → Report a vulnerability** on this repository, or [open the report form](https://github.com/STARIONGROUP/Kalliope/security/advisories/new) directly.

Please include:

- the affected package and its version;
- a description of the vulnerability and its impact (for example a crafted `.orm` file);
- the steps or a proof of concept to reproduce it.

We acknowledge the report in the advisory, keep you informed while we fix it, and credit you in the published advisory unless you ask us not to.

## What a release contains

This applies to the releases after `0.18.0`.

- Each `.nupkg` contains an SPDX SBOM of the package (`_manifest/spdx_2.2/manifest.spdx.json`), so it is also there for a package downloaded from nuget.org. It does not list the other Kalliope packages that the package depends on, or their dependencies.
- The GitHub release has the packages (`.nupkg`), the symbol packages (`.snupkg`) and a CycloneDX SBOM (`Kalliope.<version>.cdx.json`) with all NuGet packages that the Kalliope packages depend on.
- Every `.nupkg` and `.snupkg` has a signed build provenance attestation, which proves that the release workflow of this repository built the file. Every `.nupkg` also has a signed attestation that binds it to the CycloneDX SBOM.

Verify a package with the [GitHub CLI](https://cli.github.com/). nuget.org adds its own signature to a package, which changes the file, so use the file that is attached to the GitHub release:

```
gh attestation verify Kalliope.Xml.x.y.z.nupkg --repo STARIONGROUP/Kalliope
gh attestation verify Kalliope.Xml.x.y.z.nupkg --repo STARIONGROUP/Kalliope --predicate-type https://cyclonedx.org/bom
```

The first command verifies the build provenance, the second one the SBOM.

The symbol packages are also published on nuget.org. With SourceLink, a debugger can step into the source code of the commit that a package was built from.

## Handling a vulnerability (maintainers)

**In a dependency** (a NuGet package):

1. The `nuget-reference-check.yml` workflow runs weekly and fails on every vulnerable package, transitive included.
2. Update the package in `Directory.Packages.props`, or override a vulnerable transitive package: add its version to `Directory.Packages.props` and a `PackageReference` to the project that brings it in.
3. Release a new version when a published package depends on it.

**In our own code**:

1. Work on the fix in the private security advisory (**Security → Advisories**), using its temporary private fork, so the fix is not visible before the release.
2. In the advisory, list the affected packages and versions and request a CVE.
3. Merge the fix and release a new version.
4. Publish the advisory. Once it is in the GitHub Advisory Database, NuGet warns everyone who restores an affected version.
5. On nuget.org, deprecate the affected versions with the reason "critical bugs" and point to the fixed version.
