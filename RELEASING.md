# Releasing

Pushing a version tag on `master` publishes the package to nuget.org. Stable tags (`v5.0.0`) publish a stable version; tags with a suffix (`v5.1.0-beta.1`) publish a prerelease.

## One-time setup

1. On nuget.org, open your username menu, then **Trusted Publishing**, and add a policy:
   - Repository owner: `johnfager`
   - Repository: `AsYouLikeIt.Sdk.Common`
   - Workflow file: `release.yml`
   - Environment: `nuget`
2. In the GitHub repo, go to **Settings → Environments**, create an environment named `nuget`, and add yourself as a required reviewer.
3. Add a repository secret `NUGET_USER` with your nuget.org profile name (not your email).

## Each release

1. Merge the release's PRs to `master`.
2. In `CHANGELOG.md`, rename `Unreleased` to the version and date (for example `## [5.0.0] - 2026-12-10`), add a new empty `Unreleased` section, and merge that PR.
3. Tag the merge commit and push the tag:

   ```
   git checkout master && git pull
   git tag v5.0.0
   git push origin v5.0.0
   ```

4. The **Release** workflow builds, tests and packs with the tag's version, then waits for you to approve the `nuget` environment. After approval it pushes to nuget.org and creates a GitHub release with the `.nupkg` attached.

## Choosing the version

- Patch (`5.0.1`): bug fixes only.
- Minor (`5.1.0`): new, backward-compatible API.
- Major (`6.0.0`): anything marked **Breaking** in the changelog.
- Prerelease (`5.1.0-beta.1`): try a build from nuget.org before committing to it.

`PackageValidationBaselineVersion` in the csproj is the last published stable version (now `5.0.0`). The build fails if a change breaks that version's public API. For a planned major release, mark the break **Breaking** in the changelog and update the baseline to the new version after it ships. Until then, list the intended breaks in a `CompatibilitySuppressions.xml` file (`dotnet pack -p:ApiCompatGenerateSuppressionFile=true` creates it).
