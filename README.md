# Time-Traveling Typewriter

A point-and-click temporal correspondence office. Explore the illustrated Time Bureau, route a sentence to one of seven imaginary eras, inspect its alternate arrivals, and file favorite editions in a local cabinet.

The repository is led by C#. `TemporalEngine.cs` contains the deterministic transformation engine, domain model, routing profiles, drift filters, grammar repair, cataloging, and edition generation. `TemporalEngineSpecifications.cs` carries the framework-free behavioral specification suite. A compact browser port powers the static GitHub Pages experience without accounts, APIs, or keys.

## Run

Open `index.html`, or serve the directory with any static server. The site uses only local browser storage and optional Web Audio.
