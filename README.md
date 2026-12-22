# Markdown Region Buddy for Visual Studio

<img src="icon.png" width="128" alt="Markdown Region Buddy icon" align="right" />

[![Visual Studio Marketplace Version](https://img.shields.io/visual-studio-marketplace/v/alvinashcraft.MarkdownRegionBuddy)](https://marketplace.visualstudio.com/items?itemName=alvinashcraft.MarkdownRegionBuddy)
[![Visual Studio Marketplace Installs](https://img.shields.io/visual-studio-marketplace/i/alvinashcraft.MarkdownRegionBuddy)](https://marketplace.visualstudio.com/items?itemName=alvinashcraft.MarkdownRegionBuddy)
[![Build](https://github.com/alvinashcraft/markdown-region-buddy-vs/actions/workflows/build.yml/badge.svg)](https://github.com/alvinashcraft/markdown-region-buddy-vs/actions/workflows/build.yml)

A Visual Studio extension that helps authors manage markdown regions — **monikers**, **zone pivots**, and **tabs** — with outlining (folding), hover previews, focus commands, and optional background decorations. Built for [Microsoft Learn](https://learn.microsoft.com/) content authors and anyone working with regional markdown syntax.

This is the Visual Studio port of the [Markdown Region Buddy](https://marketplace.visualstudio.com/items?itemName=alvinashcraft.markdown-region-buddy) VS Code extension.

## Features

### Region outlining

Collapse and expand moniker, zone pivot, and tab sections directly in the editor margin. The extension also provides standard markdown outlining for headings, fenced code blocks, tables, front matter, blockquotes, HTML blocks, `<!-- #region -->` markers, and lists.

### Hover previews

Hover over a collapsed section's start line to see a QuickInfo preview of up to 20 lines of content without expanding it.

### Focus mode

Use the **Focus on Section** command to expand sections of a specific type/name while collapsing everything else — great for isolating the content you're working on.

### Context menu

All operations are available from a **Markdown Region Buddy** submenu in the right-click context menu when editing markdown files.

### Background decorations (optional)

Enable subtle, theme-aware background colors to visually distinguish moniker (blue), zone pivot (green), and tab (pink) regions. Configure under **Tools → Options → Markdown Region Buddy**.

## Supported section types

| Type | Start syntax | End syntax |
|------|-------------|------------|
| Moniker | `::: moniker range="..."` | `::: moniker-end` |
| Zone Pivot | `:::zone pivot="..."` | `::: zone-end` |
| Tab | `# [Label](#tab/id)` | `---` or next tab header |

> Tab headers support any heading level (`#` through `######`) and optional dependent-tab syntax: `# [Label](#tab/tab-id/tab-condition)`.

## Getting started

1. Install the extension by double-clicking the `.vsix` file or via the Visual Studio Marketplace.
2. Open any `.md` file — the extension activates automatically.
3. Look for outlining indicators in the margin next to region start lines.

## Keyboard shortcuts

| Shortcut | Action |
|----------|--------|
| `Ctrl+Alt+[` | Toggle current section |
| `Ctrl+Alt+]` | Expand current section |
| `Ctrl+Alt+F` | Focus on section (opens picker) |

## Commands

| Command | Description |
|---------|-------------|
| Toggle Current Section | Collapse or expand the section at the cursor |
| Expand Current Section | Expand the section at the cursor |
| Collapse Current Section | Collapse the section at the cursor |
| Expand All Regions | Expand all moniker, zone pivot, and tab sections |
| Collapse All Regions | Collapse all moniker, zone pivot, and tab sections |
| Expand Named Section | Expand all sections matching the current section's name |
| Collapse Named Section | Collapse all sections matching the current section's name |
| Focus on Section | Pick a section type/name to focus; others collapse |
| Toggle Section Background Colors | Enable or disable background decorations |

## Configuration

Settings are available under **Tools → Options → Markdown Region Buddy**.

| Setting | Type | Default | Description |
|---------|------|---------|-------------|
| Enable Decorations | boolean | `false` | Enable background colors for different section types |
| Decoration Opacity | number | `0.05` | Opacity for section background colors (0.01–0.3) |

## Requirements

Version 2.0 requires Visual Studio 2026 (18.0) or later, on x64 or Arm64.
For Visual Studio 2022 (17.14), use [version 1.0.0](https://github.com/alvinashcraft/markdown-region-buddy-vs/releases/tag/v1.0.0).

## Building from source

Use a Visual Studio 2026 Developer PowerShell with the Visual Studio extension
development workload and the .NET 10 SDK. The extension runs on .NET Framework
4.8; only the tests target .NET 10.

```shell
# Restore and build
msbuild vs-md-extension-buddy.slnx /p:Configuration=Debug /restore

# Run tests
dotnet test vs-md-extension-buddy.Tests
```

Press F5 to launch the Visual Studio Experimental Instance for debugging.

## Publishing a release

One-time setup: create the `publish` environment in GitHub repository settings and
restrict deployments to release tags (for example, `v*`). Consider requiring a reviewer.
In [Marketplace publisher management](https://marketplace.visualstudio.com/manage),
open `alvinashcraft` and create a **Trusted Publishing** policy with these exact values:

| Repository owner | Repository | Workflow | Environment |
|---|---|---|---|
| `alvinashcraft` | `markdown-region-buddy-vs` | `publish.yml` | `publish` |

1. Update the identity version and release notes in `source.extension.vsixmanifest`.
	 Include the release date (`YYYY-MM-DD`) in [the changelog](CHANGELOG.md) in the same PR.
   Merge the changes and wait for Build and Test to pass.
2. In GitHub Releases, draft a new release targeting that commit. Create the tag
	  right there (for example, `v2.0.0` for version `2.0.0`) and publish the release.
   Drafts, prereleases and tag pushes alone do not publish to Marketplace.
3. Approve the environment deployment if required. Actions validates the version,
   builds and tests the release, publishes via OIDC, then attaches the same VSIX
   to the existing release. No Marketplace PAT is required.

For Visual Studio 2026 targets, build the VSIX with `Microsoft.VSSDK.BuildTools`
18.x. Updating the publisher alone does not update the package. If a build fix
is needed after publication of a GitHub release, create a new patch release
from the corrected commit. Re-running the old workflow uses the original commit.

If only the attachment fails, re-run the failed job, not the entire workflow:
Marketplace won't accept the same version twice. After verifying the first OIDC
release, remove the old `VS_MARKETPLACE_PAT` secret and revoke any dedicated PAT.

## Documentation

- [Changelog](CHANGELOG.md) — Release history and compatibility changes
- [Architecture](docs/ARCHITECTURE.md) — Technical design and component overview
- [Testing Guide](docs/TESTING.md) — Manual and automated testing instructions
- [Next release](docs/NEXT-RELEASE.md) — Pending quality-of-life improvements
- [Sample File](docs/sample.md) — Example markdown with all supported section types

## License

[MIT](LICENSE)
