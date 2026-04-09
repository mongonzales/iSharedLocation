---
name: commit
description: Create a standardized git commit following Conventional Commits specification
---

# Standardized Commit Message Skill

When invoked, this skill will create a well-formatted git commit following the **Conventional Commits** specification.

## Process:

1. **Analyze staged changes** by running:
   ```bash
   git status
   git diff --cached --stat
   git diff --cached
   ```

2. **Determine the commit type** based on the changes:
   | Type | When to Use |
   |------|------------|
   | `feat` | A new feature or capability |
   | `fix` | A bug fix |
   | `docs` | Documentation only changes |
   | `style` | Code style changes (formatting, whitespace) |
   | `refactor` | Code change that neither fixes a bug nor adds a feature |
   | `test` | Adding or modifying tests |
   | `chore` | Build process, dependencies, tooling changes |
   | `ci` | CI/CD configuration changes |
   | `perf` | Performance improvements |

3. **Determine the scope** from the files changed:
   - `api` - Changes in `src/iSharedLocation.Api/`
   - `web` - Changes in `src/iSharedLocation.Web/`
   - `shared` - Changes in `src/iSharedLocation.Shared/`
   - `tests` - Changes in `tests/`
   - `ci` - Changes in `.github/`
   - Multiple scopes: use comma-separated (e.g., `api,web`)

4. **Generate the commit message** in this format:
   ```
   <type>(<scope>): <short description>

   [optional body with more details]

   [optional footer]
   ```

5. **Rules for the short description:**
   - Use imperative mood ("add" not "added" or "adds")
   - Don't capitalize the first letter
   - No period at the end
   - Maximum 72 characters

6. **Create the commit:**
   ```bash
   git add <relevant files>
   git commit -m "<formatted message>"
   ```

## Examples:

```
feat(api): add session expiration cleanup endpoint
fix(web): resolve map marker not updating on refresh
test(api): add unit tests for SessionService.CreateSession
refactor(shared): extract location validation to separate method
ci: add code coverage reporting to CI pipeline
docs: update README with API endpoint documentation
chore: update NuGet packages to latest versions
```

## Breaking changes:
If the change introduces a breaking change, add `!` after the type/scope:
```
feat(api)!: change session token format to JWT
```
And include `BREAKING CHANGE:` in the footer.
