# Build and package HelpMe

I keep development and packaging commands behind one entry point:

```powershell
pwsh -NoProfile -File ./scripts/HelpMe.ps1
```

With no arguments it prints help. Implementations under `Common/` are private helpers. Use the entry point locally and in CI; do not copy those implementations into another launcher.

## Local development

Install Git, PowerShell 7, and the .NET 10 SDK. Local builds default to Debug.

```powershell
pwsh -NoProfile -File ./scripts/HelpMe.ps1 -Command preflight
pwsh -NoProfile -File ./scripts/HelpMe.ps1 -Command restore
pwsh -NoProfile -File ./scripts/HelpMe.ps1 -Command build
pwsh -NoProfile -File ./scripts/HelpMe.ps1 -Command check-format
pwsh -NoProfile -File ./scripts/HelpMe.ps1 -Command check-xml
pwsh -NoProfile -File ./scripts/HelpMe.ps1 -Command clean
```

Use `-Command format` to apply formatting, `-Command status` for Git status, and `-Command changelog -Verify` to check the changelog. The changelog generator remains an internal utility called by this entry point. `-Command smoke` explicitly runs the basic CLI checks with a disposable data directory and no OpenAI credentials. Tests can reuse a matching build with `-NoBuild`.

When you explicitly want automated tests:

```powershell
pwsh -NoProfile -File ./scripts/HelpMe.ps1 -Command test
pwsh -NoProfile -File ./scripts/HelpMe.ps1 -Command clean
```

## Existing databases

The application uses SQLite schema 12 and does not automatically upgrade an existing schema 11 database. Close HelpMe and back up the database before carrying out any separately authorized manual migration.

Builds use `artifacts/build`; test results use `artifacts/test-results`. `clean` runs `dotnet clean` and removes those transient directories, disposable CLI smoke data, and the CI notice-check output. It leaves packages, backups, and unrelated task directories alone. No command commits, pushes, changes a version, or publishes a release.

## Linux Debian packages

Packaging targets glibc-based Debian/Ubuntu systems on x64 (`amd64`) and ARM64 (`arm64`). It is not an Alpine/musl package and does not establish compatibility with every Debian derivative. macOS builds and packages are outside the current scope.

Run the builder on Linux with `dpkg-deb`, `chmod`, and the development tools above:

```powershell
pwsh -NoProfile -File ./scripts/HelpMe.ps1 -Command deb -Runtime linux-x64
pwsh -NoProfile -File ./scripts/HelpMe.ps1 -Command deb -Runtime linux-arm64 -Configuration Release
```

The builder reads the version from `HelpMe/HelpMe.csproj`; it does not add a revision or change the project. Debug and Release outputs stay separate:

```text
artifacts/deb/debug/linux-x64/helpme_<version>_amd64.deb
artifacts/deb/release/linux-arm64/helpme_<version>_arm64.deb
```

Each output directory retains the package, `SHA256SUMS.txt`, and `package.json`. Intermediate publish and build trees are cleaned even after failure. An existing package is preserved: reinstall it directly, or use a fresh `-OutputDirectory artifacts/<task>`. Do not change versions to work around existing output.

The framework-dependent package declares `dotnet-runtime-10.0` and native libraries as dependencies. Configure a suitable package feed for your Debian version and architecture, or obtain the Microsoft .NET 10 Runtime from [Microsoft](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Files install under `/usr/lib/helpme`, with `/usr/bin/hm` as the command. The builder uses a native temporary directory to preserve Unix permissions even when your checkout is on NTFS. It does not run the app, install the package, alter shell profiles, or touch saved HelpMe data.

Install a matching native package explicitly:

```powershell
pwsh -NoProfile -File ./scripts/HelpMe.ps1 -Command install-deb -PackagePath ./artifacts/deb/debug/linux-x64/helpme_<version>_amd64.deb
```

The installer uses `sudo -n apt-get install --reinstall --no-install-recommends`, then checks package status and version. Reinstallation ensures that an explicitly selected local package replaces the installed contents even when its owner-selected version is unchanged. If sudo needs authentication, run `sudo apt install --reinstall ./path/to/package.deb` in your own terminal. Removal uses `sudo apt remove helpme`; your user data remains separate from installed files.

Bash can run conversational commands without PowerShell. PowerShell 7 is still required for PowerShell commands and the generated script, file-preview, and skill wrappers. Clipboard and PDF integrations are optional; see the [command guide](../docs/CLI_REFERENCE.md#linux-path-clipboard-and-pdf-integration).

## CI and GitHub releases

Start GitHub Actions manually. The quality workflow lets you choose a target and build configuration, with tests and Debian packaging as explicit options. Windows validation uses x64. A Debian release or rehearsal requires both supported Linux architectures and reuses its quality workflow outputs. Store packaging uses the separate Windows MSIX workflow and keeps both required package architectures. Release draft creation is opt-in.

Use `HelpMe.ps1 -Command build`, `-Command test`, `-Command deb`, `-Command store-msix`, and `-Command clean` for the corresponding local commands. They never start GitHub Actions.

The owner chooses the source version and creates an annotated `v<version>` tag only after that source is on `main`. A release run verifies the tag and source before preparing a draft with both Debian packages and checksums. You review and publish the draft. A manual rehearsal builds downloadable CI artifacts without creating a release or tag. Merging into `main` does not publish anything.

The Store workflow creates unsigned Windows x64 and ARM64 MSIX files for separate Partner Center submission. It does not upload to the Store. Store, Debug, and Private packages require a separately installed Microsoft .NET 10 Runtime matching the package architecture; obtain it from [Microsoft](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). `store-msix` is restricted to GitHub Actions. The `msix` command packages an already prepared framework-dependent Windows payload. Debug and Private packages use the owner's official Certum certificate, selected through `VIBEWARE_RELEASE_CERTIFICATE_THUMBPRINT` and available with its private key in the current user's certificate store. Their publisher is the certificate subject; the Store identity remains unchanged. A different publisher produces a different Windows package identity and does not replace an older package signed under another publisher. `install-debug-msix` retains the explicit owner-selected four-part version and requires separate installation authorization.

The MSIX Start-menu entry uses a small Windows launcher to open the terminal; the `hm.exe` execution alias continues to invoke the console app directly. Before installing a Debug package, the helper checks for a compatible shared .NET 10 Runtime for the selected architecture. It reports a missing prerequisite and its official download location without installing it.

Keep only the latest validated package for each channel and architecture, its checksum, and minimal metadata. Preserve pending Store uploads, requested rollback packages, backups, and unresolved failure evidence. Clean generated output with literal, verified paths under `artifacts/`; never wipe the whole directory. Full repository rules are in [AGENTS.md](../AGENTS.md).
