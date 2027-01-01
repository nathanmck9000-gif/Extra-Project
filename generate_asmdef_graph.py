import json
import re
import subprocess
from pathlib import Path


# --------------------------------------------------
# Configuration
# --------------------------------------------------

# Assemblies to exclude from the clean graph
EXCLUDED_NAME_PARTS = [
    "editor",
    "unitask"
]

def should_exclude(name):
    name = name.lower()

    return any(
        excluded in name
        for excluded in EXCLUDED_NAME_PARTS
    )

PROJECT_ROOT = Path(__file__).resolve().parent

SEARCH_DIRECTORIES = [
    PROJECT_ROOT / "Assets",
    PROJECT_ROOT / "Packages",
]

DOT_FILE = PROJECT_ROOT / "assembly-dependencies-clean.dot"
SVG_FILE = PROJECT_ROOT / "assembly-dependencies-clean.svg"
PDF_FILE = PROJECT_ROOT / "assembly-dependencies-clean.pdf"


# --------------------------------------------------
# Helpers
# --------------------------------------------------

def read_guid(meta_file):
    """Read the GUID from a Unity .meta file."""
    if not meta_file.exists():
        return None

    content = meta_file.read_text(encoding="utf-8")
    match = re.search(r"^guid:\s*(\S+)", content, re.MULTILINE)

    return match.group(1) if match else None


def escape_dot(value):
    """Escape text for Graphviz labels."""
    return str(value).replace("\\", "\\\\").replace('"', '\\"')


def get_node_color(name):
    """Assign colors to common assembly categories."""
    lower = name.lower()

    if "editor" in lower:
        return "#FCE4B2"

    if "contracts" in lower or "interfaces" in lower:
        return "#D9EAD3"

    if "core" in lower:
        return "#CFE2F3"

    return "#DDEBF7"


# --------------------------------------------------
# Find assembly definitions
# --------------------------------------------------

assemblies = []

for directory in SEARCH_DIRECTORIES:
    if not directory.exists():
        continue

    for asmdef_file in directory.rglob("*.asmdef"):
        try:
            data = json.loads(
                asmdef_file.read_text(encoding="utf-8-sig")
            )

            name = data.get("name")

            if not name:
                continue

            guid = read_guid(
                asmdef_file.with_suffix(".asmdef.meta")
            )

            assemblies.append({
                "name": name,
                "guid": guid,
                "references": data.get("references", []),
                "path": str(asmdef_file.relative_to(PROJECT_ROOT))
            })

        except (json.JSONDecodeError, OSError) as error:
            print(f"Could not read {asmdef_file}: {error}")


if not assemblies:
    raise SystemExit("No assembly definitions found!")


# --------------------------------------------------
# Create lookup dictionaries
# --------------------------------------------------

# Keep all assemblies available for resolving references.
all_assemblies = assemblies.copy()

by_name = {
    assembly["name"]: assembly
    for assembly in all_assemblies
}

by_guid = {
    assembly["guid"]: assembly
    for assembly in all_assemblies
    if assembly["guid"]
}

# Create filtered assembly collection.
assemblies = [
    assembly
    for assembly in all_assemblies
    if not should_exclude(assembly["name"])
]


# --------------------------------------------------
# Build dependency relationships
# --------------------------------------------------

edges = set()
unresolved = set()

for assembly in assemblies:
    for reference in assembly["references"]:

        dependency = None

        # Unity GUID-based references
        if reference.startswith("GUID:"):
            guid = reference[5:]
            dependency = by_guid.get(guid)

        # Assembly name-based references
        else:
            dependency = by_name.get(reference)

        if dependency:
            # Ignore references to excluded assemblies.
            if should_exclude(dependency["name"]):
                continue

            if dependency["name"] != assembly["name"]:
                edges.add((
                    dependency["name"],
                    assembly["name"]
                ))
        else:
            unresolved.add(reference)

# --------------------------------------------------
# Generate Graphviz DOT file
# --------------------------------------------------


lines = [
    "digraph AssemblyDependencies {",

    # Overall graph layout
    '    graph [',
    '        rankdir=TB,',
    '        bgcolor="white",',
    '        nodesep=0.8,',
    '        ranksep=1.2,',
    '        splines=ortho,',
    '        overlap=false,',
    '        concentrate=true,',
    '        newrank=true,',
    '        outputorder=edgesfirst',
    '    ];',

    # Assembly nodes
    '    node [',
    '        shape=box,',
    '        style="rounded,filled",',
    '        fontname="Segoe UI",',
    '        fontsize=11,',
    '        color="#64748B",',
    '        margin="0.2,0.15"',
    '    ];',

    # Dependency arrows
    '    edge [',
    '        color="#94A3B8",',
    '        arrowsize=0.65,',
    '        penwidth=1.1,',
    '        arrowhead=vee',
    '    ];',

    ""
]

# Give every assembly a unique internal Graphviz ID.
node_ids = {
    assembly["name"]: f"node_{index}"
    for index, assembly in enumerate(assemblies)
}

# Add all nodes, including assemblies without dependencies.
for assembly in assemblies:
    node_id = node_ids[assembly["name"]]
    name = escape_dot(assembly["name"])
    color = get_node_color(assembly["name"])

    lines.append(
        f'    {node_id} [label="{name}", fillcolor="{color}"];'
    )

lines.append("")

# Add dependency arrows.
for dependency, dependent in sorted(edges):
    source = node_ids[dependency]
    target = node_ids[dependent]

    lines.append(f"    {source} -> {target};")

lines.append("}")

DOT_FILE.write_text("\n".join(lines), encoding="utf-8")


# --------------------------------------------------
# Render SVG and PDF
# --------------------------------------------------

for output_file, format_name in [
    (SVG_FILE, "svg"),
    (PDF_FILE, "pdf")
]:
    subprocess.run(
        [
            "dot",
            f"-T{format_name}",
            str(DOT_FILE),
            "-o",
            str(output_file)
        ],
        check=True
    )


# --------------------------------------------------
# Report
# --------------------------------------------------

print("\nAssembly dependency graph generated!")
print(f"Assemblies found: {len(assemblies)}")
print(f"Dependencies found: {len(edges)}")

print(f"\nSVG: {SVG_FILE}")
print(f"PDF: {PDF_FILE}")
print(f"DOT: {DOT_FILE}")

if unresolved:
    print("\nReferences not resolved to project asmdefs:")
    for reference in sorted(unresolved):
        print(f"  - {reference}")

print("\nDone!")
