# Time-Traveling Typewriter

> A painted point-and-click bureau for routing one sentence through impossible eras.

**Live exhibit:** https://jean-tmk.github.io/time-traveling-typewriter/

## What it is

The typewriter is a playful transformation system about how language changes when context changes. A sentence travels to one of seven invented eras, picks up period-specific drift, returns in alternate editions, and can be filed in a local cabinet.

## What a visitor can do

1. Explore the illustrated Time Bureau and inspect its curiosities.
2. Clock in and type a sentence or request a prompt.
3. Select a destination era and paradox value.
4. Route the sentence through the pneumatic network.
5. Compare returned editions and file a favorite locally.

## How it works

- C# defines the deterministic temporal engine, eras, routing profiles, drift filters, grammar repair, catalogue numbers, editions, and framework-free specifications.
- JavaScript is the compact static browser port for scene exploration, audio, routing animation, transformations, and local filing.
- The illustrated Bureau is a single optimized WebP scene with interactive hotspots layered over it.

## Repository map

| Path | What it does |
|---|---|
| `.github/workflows/pages.yml` | GitHub Actions workflow that validates, builds, and/or deploys the exhibit. |
| `app.js` | The browser interaction runtime and top-level state coordinator. |
| `index.html` | The deployable HTML shell: metadata, accessible structure, controls, and script/style entry points. |
| `src/TemporalEngine.cs` | Domain, engine, tooling, or specification source in the repository’s polyglot architecture. |
| `src/TemporalEngineSpecifications.cs` | Domain, engine, tooling, or specification source in the repository’s polyglot architecture. |
| `src/TimeBureau.csproj` | Project configuration or supporting source used by the build/deployment. |
| `style.css` | The primary responsive visual system. |
| `assets/` | 1 production illustration/icon files loaded by the live interface. |

## Languages and why they are here

Percentages below are calculated from the byte counts currently returned by GitHub Linguist. Tiny language-atlas modules are intentionally isolated from the production frontend.

| Language | GitHub | Role |
|---|---:|---|
| C# | 86.9% | the majority temporal domain engine and specifications |
| HTML | 13.1% | semantic office shell |

### About the language atlas

Where present, `polyglot/language-atlas.json` is the machine-readable index of the languages assigned to this repository. `polyglot/languages/` contains one small, independent signature module per assignment, and `polyglot/majority/` contains the larger registry that preserves the intended majority language. These files are documentation and comparative code specimens: the live site does not download or execute them.

## Local development

```bash
python3 -m http.server 8000
```

Then open `http://localhost:8000` unless the framework development server prints a different local address.

## Privacy and access

- No sign-in is required.
- No API key is required for the live exhibit.
- No visitor text is sent to an AI service.
- Any saved progress stays in local browser storage unless the README explicitly describes an optional external architecture.
- Sound begins only after a user gesture where browser autoplay rules require it.

## Deployment

The public version is a static GitHub Pages deployment. The workflow in `.github/workflows/` is the source of truth for its exact build and publish steps. The favicon is stored with the deployed app so browser tabs and bookmarks use the project’s own mark.
