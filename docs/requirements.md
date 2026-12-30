# PaxBdd requirements: v0.1

A small library for writing BDD-style specifications that run as ordinary xUnit v3 tests.

## Target syntax

```csharp
public class PlacingAnOrder : Specification
{
    private OrderService service = null!;
    private Order order = null!;

    [Given] public async Task AServiceWithStock() =>
        service = await OrderService.CreateAsync(stock: 10);

    [When] public async Task AnOrderIsPlaced() =>
        order = await service.PlaceAsync(quantity: 3);

    [Then] public void TheOrderIsAccepted() =>
        order.Status.ShouldBe(OrderStatus.Accepted);

    [Then] public async Task TheStockIsReduced() =>
        (await service.GetStockAsync()).ShouldBe(7);
}
```

## Behaviour

| # | Requirement |
|---|---|
| R1 | `[Given]` runs, then `[When]`, then `[Then]`, all on the same instance. Each is complete before the next starts. |
| R2 | Each `[Then]` is its own test, reported separately. One failing does not affect the others. |
| R3 | Each `[Then]` gets a fresh instance, so `[Given]` and `[When]` run once per `[Then]`. This is xUnit's normal behaviour. |
| R4 | If `[Given]` or `[When]` throws, sync or async, every `[Then]` fails with the original exception. |
| R5 | `[Given]`, `[When]` and `[Then]` each support `void`, `Task` and `ValueTask`, in any mix. |
| R6 | Async work is awaited, never blocked on. |
| R7 | A `[Given]` or `[When]` must be public and declared as `void`, `Task` or `ValueTask`; otherwise it is a clear error. This includes `Task<T>` and `ValueTask<T>`, because the result would be lost. An `async void` step is also a clear error, because its failure could be missed. |
| R8 | At most one `[Given]` and one `[When]` per class. Either can be left out. More than one is a clear error that names the duplicates, because order would be ambiguous, and no step runs. |
| R9 | PascalCase names, no underscores needed. Test names display as words, for example "The order is accepted". |
| R10 | A specification can clean up synchronously with `IDisposable` or asynchronously by overriding `DisposeAsync`. Cleanup runs once after `[Then]`, is awaited, and still runs if `[Given]` or `[When]` fails. If both a step and cleanup fail, the step's exception is reported and an xUnit warning includes the cleanup exception. |
| R11 | Each `[Then]` writes its specification to test output as `Given`, `When` and `Then` sentences. A specification of a different type run within another test does not write to that test's output. Running another instance of the same type is not supported. Missing setup steps are omitted, and all sentences are written even if a setup step fails. Step method names are displayed as words with a lower-case first word unless it starts with an acronym; an explicitly set `[Then]` display name is used unchanged. |

## Conventions

- One `[Then]` per observable outcome.
- `[Then]` methods only observe: no state changes, no reliance on order.

## Constraints

- `net10.0` only.
- xUnit v3 on Microsoft Testing Platform. Must work from the command line, in Visual Studio Test Explorer and in the ReSharper test runner.
- No PaxBdd runner or runner plugin. No custom discoverer, test case or test framework, so a new ReSharper version never needs a new PaxBdd version.
- The library's only runtime dependency is `xunit.v3.extensibility.core`.
- Assertions use Shouldly 4.x, in test and sample projects only.

## Out of scope

Running `[Given]` and `[When]` once per class, a `[Cleanup]` attribute, MSpec `It` fields, `Behaves_like`, contexts shared across classes, nested or inherited contexts, parameterised specifications, and an exception-catching helper.