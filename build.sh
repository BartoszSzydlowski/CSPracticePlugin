#!/usr/bin/env bash
# Builds, tests and packages the plugin the same way the GitHub release does.
# The zip lands in artifacts/CSPracticePlugin.zip. The version is not read or
# checked here: the release workflow does that and names the release zip.
#
# Usage: ./build.sh [--skip-tests]
set -euo pipefail

cd "$(dirname "$0")"

configuration=Release
artifacts=artifacts
skip_tests=false

usage() {
	cat <<'EOF'
Usage: ./build.sh [--skip-tests]

  --skip-tests  build and package without running the tests
EOF
}

for arg in "$@"; do
	case "$arg" in
		--skip-tests) skip_tests=true ;;
		-h | --help) usage; exit 0 ;;
		*) echo "Unknown option: $arg" >&2; usage >&2; exit 2 ;;
	esac
done

echo "==> Building CSPracticePlugin ($configuration)"
dotnet restore CSPracticePlugin.sln
dotnet build CSPracticePlugin.sln --configuration "$configuration" --no-restore

if [ "$skip_tests" = true ]; then
	echo "==> Skipping tests"
else
	echo "==> Testing"
	dotnet test --solution CSPracticePlugin.sln --configuration "$configuration" --no-build
fi

echo "==> Packaging"
output="CSPracticePlugin/bin/$configuration/net10.0"
stage="$artifacts/package"
plugin_dir="$stage/addons/counterstrikesharp/plugins/CSPracticePlugin"
zip_name="CSPracticePlugin.zip"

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
