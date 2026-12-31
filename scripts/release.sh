#!/usr/bin/env bash
set -euo pipefail

die() {
    printf 'Error: %s\n' "$*" >&2
    exit 1
}

if [[ $# -ne 1 ]]; then
    printf 'Usage: %s <MAJOR.MINOR.PATCH>\n' "${0##*/}" >&2
    exit 2
fi

version="${1#v}"
if [[ ! "$version" =~ ^(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)$ ]]; then
    die "Invalid version '$1'. Use a version such as 0.1.0."
fi

tag="v$version"
remote="origin"

command -v git >/dev/null || die "Git is not installed."
command -v dotnet >/dev/null || die "The .NET SDK is not installed."

root="$(git rev-parse --show-toplevel 2>/dev/null)" ||
    die "Run this script inside the GraphiCS Git repository."

cd "$root"

# Override with GRAPHICS_PROJECT if the project uses another layout.
project="${GRAPHICS_PROJECT:-GraphiCS.csproj}"
if [[ ! -f "$project" && "$project" == "GraphiCS.csproj" ]]; then
    project="GraphiCS/GraphiCS.csproj"
fi
[[ -f "$project" ]] || die "Project file not found: $project"

[[ -z "$(git status --porcelain)" ]] ||
    die "Commit or stash your changes before creating a release."

commit="$(git rev-parse --verify HEAD)"
git cat-file -e "$commit:.github/workflows/publish.yml" 2>/dev/null ||
    die "The publishing workflow (.github/workflows/publish.yml) must be committed first."

git remote get-url "$remote" >/dev/null 2>&1 ||
    die "Git remote '$remote' does not exist."

if git show-ref --verify --quiet "refs/tags/$tag"; then
    die "Tag $tag already exists locally."
fi

if git ls-remote --exit-code --refs --tags "$remote" "refs/tags/$tag" >/dev/null; then
    die "Tag $tag already exists on $remote."
else
    status=$?
    [[ "$status" -eq 2 ]] || die "Unable to check remote tags."
fi

package_dir="$(mktemp -d)"
trap 'rm -rf -- "$package_dir"' EXIT

printf 'Building and packing GraphiCS %s...\n' "$version"
dotnet pack "$project" --configuration Release \
    --output "$package_dir" "-p:PackageVersion=$version"

[[ -s "$package_dir/GraphiCS.$version.nupkg" ]] ||
    die "The expected GraphiCS.$version.nupkg was not generated."

[[ "$(git rev-parse HEAD)" == "$commit" ]] ||
    die "HEAD changed during the build."
[[ -z "$(git status --porcelain)" ]] ||
    die "The working tree changed during the build. Check your .gitignore or generated files."

printf 'Creating release tag %s...\n' "$tag"
git tag -a "$tag" "$commit" -m "Release $tag"

printf 'Pushing tag %s to %s...\n' "$tag" "$remote"
if ! git push "$remote" "refs/tags/$tag"; then
    printf 'Push failed. The local tag was retained; after resolving the issue, retry:\n' >&2
    printf '  git push %s refs/tags/%s\n' "$remote" "$tag" >&2
    exit 1
fi

printf 'Release tag %s pushed successfully. GitHub Actions will handle publishing.\n' "$tag"
