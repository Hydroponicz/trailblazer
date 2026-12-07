# Development workflow

## Branches
| Branch | Purpose | How changes get in |
|---|---|---|
| `main` | **Stable**: what players get on Steam | Pull request from `preview` only (or `hotfix/*`) |
| `preview` | **In development**: new, not fully tested features | Pull requests from feature branches |
| `feature/<name>` | One feature, e.g. `feature/terrain` | Your own commits |
| `hotfix/<name>` | Urgent fix to the stable game | Branch off `main`, PR into `main`, then merge `main` back into `preview` |

Both `main` and `preview` are protected: no force-pushes and no deleting them.
`main` also requires a pull request with a passing build.

## Day-to-day
1. Start from the latest preview:
   `git checkout preview && git pull`
2. Create a feature branch:
   `git checkout -b feature/terrain`
3. Commit and push, then open a pull request into **`preview`**.
4. When the **Build** check is green, merge it.
5. Playtest the `preview` branch.

## Releasing to stable
1. Open a pull request **`preview` → `main`**, titled like `Release v0.2.0`.
2. Merge it when the build is green and the playtest went well.
3. Tag the release on `main`:
   `git checkout main && git pull && git tag v0.2.0 && git push origin v0.2.0`
4. Export from `main` and upload to Steam (the `default` beta branch on Steam).

Versioning: `v0.x.y` until Early Access. Bump **x** for new features and **y** for fixes.

## Steam note
Steam has beta branches too. Later we can upload `preview` builds to a Steam
beta branch called `preview`, so testers can opt in. That mirrors this git setup.

## CI
`.github/workflows/build.yml` compiles the C# code on every push and pull request to
`main` and `preview`. It also blocks pull requests into `main` that don't come
from `preview` or `hotfix/*`.
