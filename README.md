# OptionsDemoApi

This repository demonstrates two approaches for handling configuration in an ASP.NET Core Web API:

## Branches

### `main`

- Implements a simple API with a message service.
- The message service consumes `IConfiguration` directly and manually retrieves configuration values from the configuration providers (e.g., appsettings.json).
- This approach is straightforward but does not provide strong typing or validation for configuration values.

### `options`

- Implements the same API, but uses a POCO settings class to represent configuration values.
- The settings class is registered as an `IOptions<T>` in the program file.
- Configuration values are validated on startup, ensuring correctness before the application runs.
- This approach provides strong typing and validation, making configuration management safer and more maintainable.

## Usage

- Switch between branches to compare the two approaches.
- Review the `Program.cs` and message service implementations in each branch for details.

## Purpose

This repo is intended for developers who want to understand the differences between manual configuration retrieval and the strongly-typed, validated options pattern in ASP.NET Core.
