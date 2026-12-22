#!/bin/sh
set -eu
cd "$(dirname "$0")"
dotnet run --project tests
dotnet build src -p:RazorCompileOnBuild=true --no-incremental
dotnet format whitespace src --verify-no-changes --no-restore
dotnet format whitespace tests --verify-no-changes --no-restore
