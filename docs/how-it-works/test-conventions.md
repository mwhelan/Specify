# Test conventions

How tests in this repository are written. Follow this page when you add or change a test, and check a change against it before you approve it.

These are the conventions as they stand. They can change, but only on purpose: change this page first, in its own pull request, and then the tests. Do not bring in a new library, attribute, naming style or comment habit as part of other work.

Some existing tests do not follow this page. Where a test and this page disagree, this page is right. Do not copy the test.

## Libraries

- TUnit.
- AwesomeAssertions for every assertion. No other assertion library.
- To check that a test double was called, use NSubstitute's own `Received()` and `DidNotReceive()`.
- NSubstitute when a test needs a test double of its own. Moq and FakeItEasy appear only where Specify's adapter for that library is the thing being tested.
- An expected exception is asserted by putting the call in an `Action` and then using `action.Should().Throw<TException>()`.
- "The same object" is asserted with `Should().BeSameAs` and `Should().NotBeSameAs`.

## Where tests live

- `src/tests/Specify.Tests` holds the unit tests. Its folders mirror `src/app/Specify`.
- `src/tests/Specify.IntegrationTests` holds the tests that run against the real containers and mocking libraries.
- Shared stub types live in `src/tests/Specify.Tests/Stubs`. Do not nest stub types inside a test class.
- A test class is named for what it tests and ends in `Tests`, for example `UserStoryTests`.
- When the same tests must run for each mocking library or each container, write them once in an abstract generic class whose name ends in `TestsFor<T>`, and add one small derived class for each, for example `MockFactoryTestsFor<T>` and `DryMoqMockingContainerGetTests`. Where one library behaves differently from the others, the test for that behaviour goes in that library's derived class. A class that runs tests declared in a base class carries `[InheritsTests]`, and an override of an inherited test carries `[Test]`. TUnit does not run the test without them.

## The subject under test

- The object a test class is about is held in a private field named `SUT`, in capitals:

  ```csharp
  private WithdrawCashUserStory SUT;
  ```

  `SUT` is a convention of Specify itself. Ignore any analyzer suggestion to rename it. The TUnit warning `TUnit0018`, about a test assigning instance data, is switched off in the test projects for the same reason: a test may assign `SUT` in its first line.
- Assign `SUT` in `[Before(Test)]` when every test starts from the same subject. Assign it in the first line of the test when the tests need different ones.
- A test class has one `SUT`. Do not use a local variable named `sut` or `subject`.
- A test class that is itself a Specify scenario does not declare the field: `ScenarioFor<TSut>` supplies `SUT`.

## Naming tests

- Every test name says `should`.
- Start with the member being tested when the class covers several: `SetType_should_register_type_if_SUT_not_set`.
- Start with `should` when the class is about one thing: `should_have_default_title_prefix_if_none_is_provided`.
- Words are lower case and separated by underscores. Member and type names keep their own casing.
- Not a full sentence that starts with A, An or The, and not PascalCase.

## Inside a test

- Tests are short: most are under ten lines, with one or two assertions.
- No branching in a test: no `if`, no `switch`, no loop over cases.
- The attributes in use are `[Test]`, `[Arguments]`, `[Before(Test)]`, `[After(Test)]`, `[InheritsTests]` and `[NotInParallel]`. No categories, no `[Matrix]`, no other parallel attributes.
- TUnit runs tests at the same time. A test that changes static or process-wide state, or whose result depends on it, carries `[NotInParallel]` with no key, so that it runs alone. That state includes BDDfy's configuration, the logging gateway, the Specify host, `Config` and static counters.
- No comments and no XML doc comments. The one exception: a test that records behaviour known to be wrong has a single line above it, `// Right behaviour: ...`, so that nobody reads the test as the intended behaviour.
- No reflection into private members, of Specify or of any other library. The one exception is `BddfyConfigurationScope`, which restores BDDfy's configuration after a test that starts Specify up, because BDDfy has no public way to undo what start-up adds. Do not add another.
- Private helper methods in a test class are fine.

## C# style

- Block namespaces.
- `var` for locals.
- Private fields are `_camelCase`, except `SUT`.
- No regions.
