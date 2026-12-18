## 🌟 Contributing

Contributions to this project are welcome! If you encounter any issues or have suggestions for improvement, please open an issue on the GitHub repository: https://github.com/fauxtix/PropertyManagerFL/Issues 

Fork the project (https://github.com/fauxtix/PropertyManagerFL/fork)

Create a branch for your modification (git checkout -b fauxtix/PropertyManagerFL)

Commit (git commit -am 'added a new feature - some files changed')

Push_ (git push origin fauxtix/PropertyManagerFL)

Create a new Pull Request

More info: https://www.digitalocean.com/community/tutorials/how-to-create-a-pull-request-on-github

When contributing code, please follow the existing code style and submit a pull request with your changes.

## Local configuration

Before running the solution, read the **Summary** and the **Guides** table in [README.md](README.md) (or [README-EN.md](README-EN.md)):

> **Language:** the detailed guides are written in **Portuguese** and start with a short English `TL;DR`. The installation checklist has a full English version: [INSTALL-NEW-PC.en.md](docs/INSTALL-NEW-PC.en.md).

1. [DATABASE.md](docs/DATABASE.md) — install SQL Server Express/Developer and create a fresh local `PropertyManagerDB` with the scripts in the documented order. These scripts are for Development/test only: never use them on the Production database. If you already have an older local database, apply only the `SuggestedAction` upgrade described there.
2. [LOCAL-SETUP.md](docs/LOCAL-SETUP.md) — Development Kestrel ports (API 5001 / UI 7181, distinct from IIS Production 4300/4310), per-project user-secrets, startup and troubleshooting.
3. [SYNCFUSION-LICENSES.md](docs/SYNCFUSION-LICENSES.md) — which Syncfusion key/version/edition to choose. The repo currently uses **35.2.12**; a key must match the version of the NuGet packages.
4. [PRODUCTION.md](docs/PRODUCTION.md) — GitHub Secrets and IIS deployment (maintainers only).

GitHub Secrets are **not copied by a clone**: use your own `dotnet user-secrets`, your own database and your own Syncfusion licences for the API and the UI. SMTP credentials are only needed for Production; Development writes e-mails to the log. Never commit keys, connection strings or tenant data.

## Architecture and internal rules

For code changes, read [AGENTS.md](AGENTS.md) first — the global contract for build, ports,
safety and critical config — then the playbook for the area in
[docs/agents/README.md](docs/agents/README.md). Start with
[project-map.md](docs/agents/project-map.md) for routes, modules and the data model.

The playbooks and the checklists in `.opencode/skills/` are plain Markdown notes used for
**AI-assisted development and maintenance**. They are read on demand by a coding agent — or
by you — and work with any tool: they are not autonomous agents, not required tooling and
not features of the app. The checklists are invokable procedures (OpenCode-specific) that
point back to the playbooks. This is technical material for contributors, not the landlord's
manual (`PropertyManagerFL.UI/docs/Help.md`).
