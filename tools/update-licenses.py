#!/usr/bin/env python3
"""Writes Resources/ThirdPartyLicenses.json from the restored NuGet packages.

Run after changing package references (and after `dotnet restore`):
    python3 tools/update-licenses.py

Reads obj/project.assets.json for the package graph and each package's .nuspec in the
NuGet cache for license, authors and project URL. The settings page shows the result.
"""
import json
import os
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
ASSETS = ROOT / "obj" / "project.assets.json"
OUTPUT = ROOT / "Resources" / "ThirdPartyLicenses.json"

# Packages whose .nuspec has only a license URL (or nothing): license checked by hand.
OVERRIDES = {
    "OneOf": "MIT",
    "RtfPipe": "MIT",
    "System.Data.DataSetExtensions": "MIT",
    "XmpCore": "BSD-3-Clause",
}

# Not NuGet packages, but part of every running Kontor.
EXTRA = [
    {"name": "Inter (font, wwwroot/fonts/inter)", "version": "5.3.2", "license": "OFL-1.1",
     "licenseUrl": "https://openfontlicense.org/open-font-license-official-text/",
     "projectUrl": "https://github.com/rsms/inter", "authors": "The Inter Project Authors",
     "direct": True, "buildOnly": False},
    {"name": "Microsoft.NETCore.App (.NET runtime)", "license": "MIT",
     "licenseUrl": "https://licenses.nuget.org/MIT", "projectUrl": "https://github.com/dotnet/runtime",
     "authors": "Microsoft", "direct": True, "buildOnly": False},
    {"name": "Microsoft.AspNetCore.App (ASP.NET Core)", "license": "MIT",
     "licenseUrl": "https://licenses.nuget.org/MIT", "projectUrl": "https://github.com/dotnet/aspnetcore",
     "authors": "Microsoft", "direct": True, "buildOnly": False},
]


def tag(text, name):
    m = re.search(rf"<{name}(?:\s[^>]*)?>([^<]*)</{name}>", text)
    return m.group(1).strip() if m else None


def main():
    assets = json.loads(ASSETS.read_text(encoding="utf-8"))
    cache = Path(assets["project"]["restore"]["packagesPath"])
    framework = next(iter(assets["project"]["frameworks"].values()))
    direct = framework.get("dependencies", {})
    target = next(iter(assets["targets"].values()))

    graph = {key.split("/")[0]: set(value.get("dependencies", {})) for key, value in target.items()
             if value.get("type") == "package"}

    # Packages reachable from a runtime reference ship with the app; the rest are build tools
    # (EF Core design-time, source generators).
    runtime_roots = [name for name, dep in direct.items()
                     if dep.get("suppressParent") != "All" and name in graph]
    shipped, stack = set(), list(runtime_roots)
    while stack:
        name = stack.pop()
        if name in shipped:
            continue
        shipped.add(name)
        stack.extend(d for d in graph.get(name, ()) if d in graph)

    packages = []
    for key, lib in assets["libraries"].items():
        if lib["type"] != "package":
            continue
        name, version = key.split("/")
        nuspec_path = cache / lib["path"] / f"{name.lower()}.nuspec"
        nuspec = nuspec_path.read_text(encoding="utf-8-sig") if nuspec_path.exists() else ""

        license_expr = tag(nuspec, "license")
        license_url = tag(nuspec, "licenseUrl")
        if name in OVERRIDES:
            license_expr = OVERRIDES[name]
        if license_expr and (not license_url or "aka.ms/deprecateLicenseUrl" in license_url):
            license_url = "https://licenses.nuget.org/" + license_expr.replace(" ", "%20")

        packages.append({
            "name": name,
            "version": version,
            "license": license_expr or "",
            "licenseUrl": license_url or "",
            "projectUrl": tag(nuspec, "projectUrl") or f"https://www.nuget.org/packages/{name}/{version}",
            "authors": tag(nuspec, "authors") or "",
            "direct": name in direct,
            "buildOnly": name not in shipped,
        })

    packages.sort(key=lambda p: p["name"].lower())
    missing = [p["name"] for p in packages if not p["license"]]
    OUTPUT.write_text(json.dumps(EXTRA + packages, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    print(f"{len(packages)} packages -> {OUTPUT.relative_to(ROOT)}")
    if missing:
        print("No license expression (add to OVERRIDES):", ", ".join(missing), file=sys.stderr)


if __name__ == "__main__":
    main()
