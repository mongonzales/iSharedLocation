---
name: unit-test
description: Automatically create or update unit tests for new or modified functions
---

# Unit Test Skill

When invoked, this skill will:

1. **Identify changed or new functions** - Look at the most recent changes (staged or unstaged) to find new or modified public methods/functions in the codebase.

2. **Determine the correct test project** - Map source files to their test projects:
   - `src/iSharedLocation.Api/**` → `tests/iSharedLocation.Api.Tests/`
   - `src/iSharedLocation.Web/**` → `tests/iSharedLocation.Web.Tests/`
   - `src/iSharedLocation.Shared/**` → `tests/iSharedLocation.Api.Tests/` (shared models tested via API tests)

3. **Generate unit tests** following these conventions:
   - Use **xUnit** as the test framework
   - Use the **Arrange-Act-Assert** pattern
   - Test class naming: `{ClassName}Tests` (e.g., `SessionServiceTests`)
   - Test method naming: `{MethodName}_Should{ExpectedBehavior}_When{Condition}` (e.g., `CreateSession_ShouldReturnSession_WhenValidInput`)
   - Each public method should have at minimum:
     - One **happy path** test
     - One **edge case** test (null input, empty string, boundary values)
     - One **error case** test (if the method can fail)
   - Use `[Fact]` for single-case tests, `[Theory]` with `[InlineData]` for parameterized tests
   - Mock external dependencies using a mocking library if needed

4. **Run the tests** to verify they pass:
   ```bash
   dotnet test --filter "FullyQualifiedName~{TestClassName}" --verbosity normal
   ```

5. **Report results** - Show which tests were created and their pass/fail status.

## Example test structure:

```csharp
using Xunit;

namespace iSharedLocation.Api.Tests.Services;

public class SessionServiceTests
{
    private readonly SessionService _service = new();

    [Fact]
    public void CreateSession_ShouldReturnSession_WhenValidInput()
    {
        // Arrange
        var name = "Test Session";
        var creator = "TestUser";

        // Act
        var result = _service.CreateSession(name, creator, 60);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(name, result.Name);
        Assert.Equal(creator, result.CreatorName);
        Assert.True(result.IsActive);
    }
}
```
