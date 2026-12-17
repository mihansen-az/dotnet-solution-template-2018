# Strata: .NET Layered Solution Template (Visual Studio Extension)

> [!IMPORTANT]
> **This is an archived 2018 version, published as a code sample.** It targets Visual Studio 2017 and generates .NET Core 2.0 projects, both long out of support. It isn't maintained, and its package versions have known vulnerabilities, so don't use it as-is for new work. It's here to show the design and techniques, not as a current tool.

A Visual Studio extension (VSIX) that creates a complete multi-project, layered .NET solution from **File → New Project**. A custom wizard asks for a few settings, then builds, links and organizes up to ten projects. Every project reference, namespace and connection string is wired up for you.

I built it to remove the setup I kept repeating at the start of every new web project. It also keeps the same architecture across projects.

The generated projects use the companion [Strata.Utility libraries](https://github.com/mihansen-az/dotnet-utility-library-2018) for AutoMapper conventions and enum metadata.

## What it generates

```
<RootNamespace>.sln      e.g. Contoso.Billing.sln (defaults to Company.<ProjectName>)
├── Domain.Interface     contracts for domain objects
├── Domain               POCOs + T4-generated enums sourced from a lookup table
├── Data.Interface       repository contracts
├── Data                 repository implementations + data models (AutoMapper)
├── Business             business layer over the data interfaces
├── Business.Test        xUnit tests with mocked data layer        (optional)
├── Database             SQL Server database project (SSDT)        (optional)
├── Utility.AutoMapper   convention-based mapping registration
└── MVC  -or-  WebApi    ASP.NET Core front end (chosen in wizard)
```

## How it works

| Piece | Location | What it does |
|---|---|---|
| Root wizard + input form | `Wizard/…Wizard.Root` | WinForms dialog that collects the solution type, root namespace (pre-filled, editable), project name, default class name, test/database options and a connection string (validated against SQL Server). It cancels cleanly back to the New Project dialog. |
| Per-project wizards | `Wizard/…Wizard.*` | One `IWizard` for each project type. They share a `CommonWizard` base. Each one adds its own `$token$` replacements and is skipped when the user's options don't call for it. |
| Template content | `Template/` | `.vstemplate` files and tokenized source for each project. |
| Visual Studio automation | `Utility/Strata.Utility.VisualStudio` | EnvDTE code that moves the generated projects into a clean folder layout, fixes reference hint paths, sets the startup project, removes projects from Release builds and collapses Solution Explorer. |
| Template helpers | `Utility/Strata.Utility.Template` | A strongly typed wrapper over Visual Studio's replacement dictionary. Tokens are enum values, so there are no magic strings. |
| Lookup-table enums | `Template/…/Domain/Enumeration/Generated` | A T4 template that reads `ListItem` / `ListItemType` rows from the database and generates C# enums with display-name, sort-order and active attributes. Database lookups and code stay in sync. |
| Front-end pipeline | `Template/…/MVC` | Gulp tasks for compiling LESS and TypeScript, plus Bootstrap layout partials. |
| Installer | `Installer/` | VSIX packaging. |
| Working copy | `Source/` | A hand-maintained, compilable copy of the generated output, used to develop and test template changes before they are tokenized into `Template/`. |

## Techniques shown

- The Visual Studio extensibility model (`IWizard`, EnvDTE / `DTE2`, `Solution2`, VSIX packaging)
- Layered / onion architecture with interface-segregated layers and dependency injection
- Code generation with T4 templates driven by database metadata
- Attribute-driven enums and reflection helpers
- Convention-based AutoMapper configuration (`IMapFrom<T>`, `IMapTo<T>`, `IHaveCustomMappings`)
- SQL Server Data Tools (SSDT) database projects with post-deployment seed scripts

## Building

The extension targets **Visual Studio 2017** (VS SDK 15) and generates **.NET Core 2.0** projects. Those were current when it was written (2018). To build it:

1. Open `Strata.SolutionTemplate.sln` in Visual Studio with the *Visual Studio extension development* workload installed.
2. Build the `Strata.SolutionTemplate.Installer` project. This produces a `.vsix` file.
3. Run it (F5 starts the experimental instance) and choose **File → New → Project → Strata → Solution Template**.

To build with a current Visual Studio instead, retarget the projects to .NET Framework 4.8. Then replace the VS 2017 `EnvDTE` / `EnvDTE80` / `TemplateWizardInterface` references with the ones your installed Visual Studio provides (`Microsoft.VisualStudio.Interop` and `Common7\IDE\PublicAssemblies`). With those changes the full `.vsix` builds under Visual Studio 2026.

The assemblies are strong-named, because Visual Studio requires that for template wizards. The `.snk` files are included, as is common for open-source .NET. Each `.vstemplate` file refers to its wizard by public-key token, and `GetToken.bat` prints that token.

## Status

**Archived. Not maintained.** This is a snapshot of a personal project as it stood in 2018. It is preserved as written, apart from removing personal and client-specific details and fixing one small bug, so it reflects the tools and practices of that time:

- Visual Studio 2017 extensibility (VS SDK 15) and .NET Framework 4.7.1 for the wizards
- .NET Core 2.0, ASP.NET Core 2.0 and AutoMapper 6 for the generated projects
- Gulp, LESS and Bootstrap 4 for the front end

Today I'd build the same idea as a `dotnet new` template package with a current .NET LTS release. That doesn't depend on Visual Studio internals (EnvDTE), and it works from the CLI, VS Code and Rider as well as Visual Studio.

## License

[MIT](LICENSE)
