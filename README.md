# Dapr Building Block APIs

This repo contains Dapr applications to demonstrate several Dapr building block APIs and the built-in resiliency capabilities.

> Running the DemoTime demos in this repo is recommended since this gives more context about:
>
> - The Dapr OSS project
> - State Management API
> - Service Invocation API
> - Pub/Sub API
> - Resiliency policies
> - Dapr Workflow

## Table of Contents

- [Prequisites](#prerequisites)
- [Running the unit tests](#running-the-unit-tests)
- [Running the demos with DemoTime](#running-the-demos-with-demotime)
- [Inspect the apps with the Dapr Dev Dashboard](#inspect-the-apps-with-the-dapr-dev-dashboard)
- [Diagrid](#diagrid)
- [Resources](#resources)

## Prerequisites

Ensure you have these installed on your machine:

- [.NET 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- The [Dapr CLI](https://docs.dapr.io/getting-started/install-dapr-cli/) 1.19.1 with the 1.19.2 runtime. If you have an older Dapr installed, start clean:

    ```bash
    dapr uninstall --all
    dapr init --runtime-version 1.19.2
    dapr --version
    ```

    `dapr --version` should show CLI version 1.19.1 and runtime version 1.19.2.
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- [VSCode](https://code.visualstudio.com/) - Although other IDEs can be used to view the code, some VSCode specific extensions are used (such as [DemoTime](https://marketplace.visualstudio.com/items?itemName=eliostruyf.vscode-demo-time)) to help guide you through the slides and the codebase.
- For *Demo 1b* and *Demo 2* a Postgres database is required that can be installed via docker:

    ```bash
    docker pull postgres:latest
    docker run --name postgres -e POSTGRES_PASSWORD=postgres123 -d postgres -p 5432:5432 
    ```

1. Clone this repo to your local machine.
2. Open the cloned repo in VSCode and accept the suggested VSCode extensions.

## Running the unit tests

The `BuildingBlockApis.Tests` project tests the workflow, its activities and the endpoints of all demo apps with a substituted `DaprClient`, so no Dapr sidecar or Docker is needed:

```bash
dotnet test --project BuildingBlockApis.Tests
```

## Running the demos with DemoTime

Click the play button in the DEMO TIME panel in the explorer to start the slides and demos.

Progress through the slides and demos by clicking the DEMO TIME icon in the status bar or the next step in the DEMO TIME panel in the explorer.

**Demo 1a, 1b, 2**
![State Management](/.demo/slides/images/dapr-kv-2.png)

**Demo 3**
![Service Invocation](/.demo/slides/images/dapr-s2s-3.png)

**Demo 4**
![Pub/Sub](/.demo/slides/images/dapr-pubsub-3.png)

**Demo 5**
![Workflow](/.demo/slides/images/dapr-workflow-engine.png)

## Inspect the apps with the Dapr Dev Dashboard

The [Dapr Dev Dashboard](https://github.com/diagridio/dev-dashboard) is a local dev tool that shows the Dapr apps running on your machine. Look at the apps and components of the demo you run, such as the `workflowservice` app of Demo 5 and its workflow instance.

Install it on macOS or Linux:

```sh
curl -sSL https://raw.githubusercontent.com/diagridio/dev-dashboard/main/scripts/install.sh | sh
```

Or on Windows (PowerShell):

```powershell
iwr -useb https://raw.githubusercontent.com/diagridio/dev-dashboard/main/scripts/install.ps1 | iex
```

Start it while the demo is running:

```sh
diagrid-dev-dashboard
```

It opens your browser at `http://localhost:9090`.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/diagridio/dev-dashboard/main/docs/images/applications-dark.png">
  <img alt="Dapr Dev Dashboard: applications" src="https://raw.githubusercontent.com/diagridio/dev-dashboard/main/docs/images/applications-light.png">
</picture>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/diagridio/dev-dashboard/main/docs/images/components-dark.png">
  <img alt="Dapr Dev Dashboard: components" src="https://raw.githubusercontent.com/diagridio/dev-dashboard/main/docs/images/components-light.png">
</picture>


### Diagrid

If you're running Dapr Workflow applications in production check out [Diagrid](https://www.diagrid.io/catalyst), the enterprise platform for Dapr Workflow and Agentic AI.

![Diagrid](/.demo/slides/images/diagrid-catalyst.png)

## Resources

- [Learn Dapr with Dapr University](https://diagrid.io/dapr-university/)
- [Dapr Docs: Service Invocation](https://docs.dapr.io/developing-applications/building-blocks/service-invocation/)
- [Dapr Docs: State Management](https://docs.dapr.io/developing-applications/building-blocks/state-management/)
- [Dapr Docs: Pub/Sub](https://docs.dapr.io/developing-applications/building-blocks/pubsub/)
- [Dapr Docs: Resiliency](https://docs.dapr.io/operations/resiliency/)
- [Dapr Docs: Workflow](https://docs.dapr.io/developing-applications/building-blocks/workflow/workflow-overview/)
