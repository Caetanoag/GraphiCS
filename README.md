# GraphiCS

## Overview

GraphiCS is a C# library for scientific computing, computer graphics, and numerical simulations.

Currently under development, new features are added as needed for my personal projects.

If you have any suggestions, tips, or questions, feel free to open an issue in this repository.

## Installation

GraphiCS is distributed through GitHub Packages.

Add the package source using the .NET CLI:

```bash
dotnet nuget add source \
    https://nuget.pkg.github.com/Caetanoag/index.json \
    --name GraphiCS
```

Create a GitHub personal access token (classic) with the `read:packages` permission and configure your credentials:

```bash
export NuGetPackageSourceCredentials_GraphiCS="Username=YOUR_USERNAME;Password=YOUR_TOKEN"
```

Install GraphiCS:

```bash
dotnet add package GraphiCS \
    --source https://nuget.pkg.github.com/Caetanoag/index.json
```

See the [GitHub Packages documentation](https://docs.github.com/en/packages/working-with-a-github-packages-registry/working-with-the-nuget-registry) for further information.

## License

Distributed under the [MIT License](./LICENSE).