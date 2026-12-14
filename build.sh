#!/usr/bin/env bash
# Builds, tests and packages the plugin the same way the GitHub release does.
# The zip lands in artifacts/CSPracticePlugin-v<version>.zip, where <version>
# is ModuleVersion in CSPracticePlugin/MainPlugin.cs.
#
# Usage: ./build.sh [--skip-tests] [--print-version]
set -euo pipefail

cd "$(dirname "$0")"

configuration=Release
main_plugin=CSPracticePlugin/MainPlugin.cs
artifacts=artifacts
skip_tests=false
print_version=false

usage() {
	cat <<'EOF'
Usage: ./build.sh [--skip-tests] [--print-version]

  --skip-tests     build and package without running the tests
  --print-version  print ModuleVersion from MainPlugin.cs and exit
EOF
}

for arg in "$@"; do
	case "$arg" in
		--skip-tests) skip_tests=true ;;
		--print-version) print_version=true ;;
		-h | --help) usage; exit 0 ;;
		*) echo "Unknown option: $arg" >&2; usage >&2; exit 2 ;;
	esac
done

read_version() {
	local version
	version=$(sed -nE 's/.*ModuleVersion[[:space:]]*=>[[:space:]]*"([^"]+)".*/\1/p' "$main_plugin")

	if [ -z "$version" ] || [ "$(printf '%s\n' "$version" | wc -l)" -ne 1 ]; then
		echo "Expected exactly one 'ModuleVersion => \"x.y.z\"' in $main_plugin." >&2
		return 1
	fi
	if ! [[ "$version" =~ ^[0-9]+\.[0-9]+\.[0-9]+(-[0-9A-Za-z.-]+)?$ ]]; then
		echo "ModuleVersion '$version' in $main_plugin is not a version like 1.2.3 or 1.2.3-beta." >&2
		return 1
	fi
	printf '%s\n' "$version"
}

version=$(read_version)

if [ "$print_version" = true ]; then
	echo "$version"
	exit 0
fi

echo "==> Building CSPracticePlugin $version ($configuration)"
dotnet restore CSPracticePlugin.sln
dotnet build CSPracticePlugin.sln --configuration "$configuration" --no-restore

if [ "$skip_tests" = true ]; then
	echo "==> Skipping tests"
else
	echo "==> Testing"
	dotnet test CSPracticePlugin.sln --configuration "$configuration" --no-build
fi

echo "==> Packaging"
output="CSPracticePlugin/bin/$configuration/net8.0"
stage="$artifacts/package"
plugin_dir="$stage/addons/counterstrikesharp/plugins/CSPracticePlugin"
zip_name="CSPracticePlugin-v$version.zip"

rm -rf "$stage" "$artifacts/$zip_name"
mkdir -p "$plugin_dir"
cp "$output/CSPracticePlugin.dll" "$plugin_dir/"
if [ -f "$output/CSPracticePlugin.pdb" ]; then
	cp "$output/CSPracticePlugin.pdb" "$plugin_dir/"
fi

if command -v zip > /dev/null; then
	(cd "$stage" && zip -qr "../$zip_name" addons)
elif command -v python3 > /dev/null; then
	(cd "$stage" && python3 -m zipfile -c "../$zip_name" addons)
else
	echo "Neither zip nor python3 is installed; cannot create $artifacts/$zip_name." >&2
	exit 1
fi
rm -rf "$stage"

echo "==> Done: $artifacts/$zip_name"
