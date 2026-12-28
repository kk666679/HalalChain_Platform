# `public/`

Static image assets served or embedded from the repository root. This directory is
the **single source of truth** for the HalalChain brand assets; UI projects copy
these files into their own `wwwroot/brand/` at build time (see
`Directory.Build.targets` -> `CopyBrandAssets`).

## Contents

- `HalalChain.ico` — multi-size favicon (ICO).
- `HalalChain.png` — raster brand logo (PNG).
- `HalalChain.svg` — vector brand logo (SVG).

## Usage

- Favicon: `<link rel="icon" href="brand/HalalChain.ico" />` in each app's `_Layout.cshtml`.
- Brand mark: `<img src="brand/HalalChain.svg" alt="HalalChain" />` (or `.png`).

Do not duplicate these binaries elsewhere; let the build copy them.