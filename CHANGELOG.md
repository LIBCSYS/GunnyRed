# Changelog

All notable changes to this project are documented here. Format follows
[Keep a Changelog](https://keepachangelog.com/), and this project aims for
[Semantic Versioning](https://semver.org/).

## [1.1.0] - 2026-12-18

### Changed
- Model: `claude-opus-4-8` → **`claude-opus-5-5`** (SDK `Anthropic@12.24.1` → `13.23.0`).
- Explicit `OutputConfig.Effort = Low` — Opus 5.5 thinks by default and defaults to
  `medium`; low keeps a drill instructor punchy and cheap.
- README leads with `ant auth login` (browser sign-in, no key to create); an API key is
  the fallback for servers and CI. The zero-arg client picks up either.
- `extras/gunny.zsh`: same model bump; `Authorization: Bearer` header (the legacy
  `x-api-key` header still works).

### Added
- Refusal handling: a safety-classifier decline is a normal 200 with
  `stop_reason: "refusal"` and empty content; GunnyRed now says so on stderr and exits 1.
- Server-side fallbacks (`fallbacks: "default"`, beta `server-side-fallback-2026-07-01`):
  a decline in a category with a recommended fallback is re-served by that model in the
  same call.

## [1.0.0] - 2026-06-14

### Added
- Initial release of **GunnyRed** — a single-file .NET 10 CLI that answers in the
  voice of Gunny Red, a Marine drill instructor, via the Anthropic API.
- Prompt input from command-line args, piped stdin, or a default
  ("USMC Word of the day").
- File-based app: `#:package Anthropic@12.24.1` — no `.csproj` required.
- Companion zsh one-liner in `extras/gunny.zsh`.
- GitHub Actions build check, issue templates, contributing guide, and code of conduct.
