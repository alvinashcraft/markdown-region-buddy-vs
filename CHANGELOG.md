# Changelog

## [2.0.1](https://github.com/alvinashcraft/markdown-region-buddy-vs/releases/tag/v2.0.1) - 2026-12-22

### Build and publishing

- Updated `Microsoft.VSSDK.BuildTools` to 18.13.1091 to address the Visual Studio Marketplace packaging error that blocked 2.0.0. Editor behavior is unchanged.
- Updated `microsoft/setup-msbuild` to v3 so the GitHub Actions build uses Node.js 24 instead of the deprecated Node.js 20 runtime.

## [2.0.0](https://github.com/alvinashcraft/markdown-region-buddy-vs/releases/tag/v2.0.0) - 2026-12-22

### Breaking change

- Markdown Region Buddy now requires Visual Studio 2026 (18.0) or later on x64 or Arm64. If you use Visual Studio 2022 (17.14), stay on [version 1.0.0](https://github.com/alvinashcraft/markdown-region-buddy-vs/releases/tag/v1.0.0).

### Fixed

- Tabs now fold through the last content line before the next tab or the end of the file. An explicit `---` terminator stays visible.
- Nested monikers and zone pivots of the same type and indentation now match their own closing markers.
- Fenced examples no longer create false regions when they contain shorter fences or lack a closing fence. Fences in front matter no longer hide document content.
- Hover previews respect cancellation and skip stale results after edits.
- Decoration opacity is limited to 0.01 through 0.3 before settings are saved.

### Performance

- Outlining, commands, hover previews and decorations reuse parsed sections until the document changes.
- Background decorations render only on visible lines, and outlining returns only regions intersecting the requested text.
- Bulk folding commands no longer scan the entire document separately for each section.

### Build and publishing

- Stable GitHub releases now trigger a build and tests. After approval, GitHub Actions publishes the tested VSIX to Visual Studio Marketplace using Trusted Publishing (OIDC) and attaches it to the existing release.
- Updated test dependencies, moved tests to .NET 10 and added regression coverage for tab boundaries, nested regions and code fences. The extension still runs on .NET Framework 4.8.

## [1.0.0](https://github.com/alvinashcraft/markdown-region-buddy-vs/releases/tag/v1.0.0) - 2026-04-10

### Added

- Initial Visual Studio release with folding for Microsoft Learn monikers, zone pivots, tabs and standard Markdown elements.
- Hover previews, focus and folding commands, keyboard shortcuts and optional region background colors.