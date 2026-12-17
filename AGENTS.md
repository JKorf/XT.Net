# Working on XT.Net

Consumer guidance belongs to the [XT.Net skill](.claude/skills/xt-net/SKILL.md); [llms.txt](llms.txt) is its discovery index. This file describes repository development.

## Layout and conventions

- [Public client interfaces](XT.Net/Interfaces/Clients) and [implementations](XT.Net/Clients): spot and futures REST, socket subscriptions, V1 compatibility, and Shared API V2 adapters.
- [Models and options](XT.Net/Objects), [enums](XT.Net/Enums), and [converters](XT.Net/Converters): wire models, configuration, enum mappings, and JSON source-generation metadata.
- [DI extensions](XT.Net/ExtensionMethods), [local order books](XT.Net/SymbolOrderBooks), [tests](XT.Net.UnitTests), and [examples](Examples/README.md).

Follow neighboring endpoints for request construction, signing, validation, result handling, cancellation, nullable annotations, and XML documentation. Use `ConfigureAwait(false)` on library awaits as required by the analyzer. Update public interfaces with implementations, wire models with serialization metadata, and Shared API adapters with accurate capability options. Update relevant request/response fixtures when behavior changes.

Keep spot, USDT-M, and Coin-M REST product semantics distinct; futures sockets share one root. Preserve token/listen-key lifecycle and public API compatibility. Validate every target in the [project](XT.Net/XT.Net.csproj). Keep unrelated dependencies, release settings, and generated output outside focused changes.

## Build and validation

Use the SDK configured in [CI](.github/workflows/dotnet.yml). From the repository root:

```powershell
dotnet restore XT.Net.sln
dotnet build XT.Net.sln --no-restore
dotnet test XT.Net.UnitTests/XT.Net.UnitTests.csproj --no-build --filter "FullyQualifiedName~AiExampleCompileTests"
```

Debug normally builds only `netstandard2.0` and `net11.0`. Validate all declared target frameworks and the package with:

```powershell
dotnet build XT.Net/XT.Net.csproj -c Release -p:BuildAllFrameworks=true
dotnet pack XT.Net/XT.Net.csproj -c Release --no-build
```

`Documentation/AiExampleCompileTests.cs` compiles standalone examples without running their exchange operations. Run relevant fixture tests for implementation changes. Live REST/socket integration fixtures have execution gates; shared REST integration uses `ManualRun` or `INTEGRATION=1`. Do not enable live tests for documentation validation. Build the [complete example solution](Examples/Examples.sln) without running it; some examples change live account state when executed with valid credentials.

## Implementation conventions

The REST client exposes `UsdtFuturesApi`, `CoinFuturesApi`, `SpotApi`. The WebSocket client exposes `FuturesApi`, `SpotApi`. Route REST methods to the matching topic (`Account`, `ExchangeData`, `Trading`) where available.

- Use CRLF line endings.
- Use `IEnumerable<T>` for collection inputs and arrays (`T[]`) for collection outputs and model properties. Preserve existing public signatures.
- Use `SharedApi` for new shared capabilities. Preserve `SharedClient` compatibility. Verify capability support, trading modes and parameter rules against each native implementation.
- Register new wire types in [XTSourceGenerationContext](XT.Net/Converters/XTSourceGenerationContext.cs).
- Extend [RestRequestTests](XT.Net.UnitTests/RestRequestTests.cs) and the matching [endpoint fixtures](XT.Net.UnitTests/Endpoints/) when REST behavior changes.
- Extend [SocketSubscriptionTests](XT.Net.UnitTests/SocketSubscriptionTests.cs) and the matching [subscription fixtures](XT.Net.UnitTests/Subscriptions/) for stream changes.

## Naming

Use these terms for new public C# names when they describe the same concept. Preserve XT's exact field names and values in JSON mappings, requests, and XML documentation.

| XT term | Library term |
| --- | --- |
| Market or Instrument | Symbol |
| Currency | Asset |
| Amount or Size (when Size denotes a quantity) | Quantity |
| Chain | Network |
| Execution or Fill | Trade |
| Commission | Fee |

## Enums

- Use an enum for a bounded set of strings or integers that represent categories or states.
- Use `string` for open-ended network names in parameters and models. Preserve the exact spelling and casing because supported networks change frequently.
- Annotate the enum with `[JsonConverter(typeof(EnumConverter<ENUMTYPE>))]`, replacing `ENUMTYPE` with the enum's name.
- Map each member with `[Map("STRINGORINTVALUE")]`. Quote integer codes too, for example `[Map("1")]`.
- Write each member's XML summary as `["<c>JSONVALUE</c>"] VALUEDESCRIPTION`. Use the exact mapped value, including casing.

## Models

- Use `int` or `long` for whole numbers. Choose the type that covers the field's maximum range.
- Use `DateTime` for timestamps, including those encoded as integers.
- Use `decimal` for any numeric field that can have a fractional part, even when the API sends it as a JSON string.
- Use nullable annotations (`?`) for response properties that may be null, omitted, or empty. A count can usually be non-nullable because zero is a valid count. Use `decimal?` for `LastTradePrice` when no trade price is available, since zero would represent an actual price.
- Use `ArrayConverter<T>` when a JSON array represents a single C# object. Map each position with `[ArrayProperty(index)]`, as in [XTOrderBook.cs](XT.Net/Objects/Models/XTOrderBook.cs).
- Write each property's XML summary as `["<c>JSONVALUE</c>"] VALUEDESCRIPTION`, using the JSON field name for `JSONVALUE`.

## Endpoints

Keep API-wide serialization defaults in [XTExchange](XT.Net/XTExchange.cs). Build parameters with `new Parameters(XTExchange._parameterSerializationSettings)`. The defaults use numeric decimals and numeric Unix milliseconds.

Pass typed values directly to `parameters.Add`. Override serialization when adding a field only if its wire format differs from the applicable defaults.

Make optional API parameters nullable and default them to `null`. End every endpoint signature with `CancellationToken ct = default` and forward `ct` to the underlying call.

Keep parameters in this order, skipping groups that do not apply.

1. Symbol type or product category
2. Symbol
3. ID filters
4. Other value filters
5. Timestamp filters
6. Limit, offset, and other pagination filters
7. Cancellation token

Use `/// <inheritdoc />` on the concrete method. Document the REST interface method with the following template. Include one `<param>` per parameter in signature order, using the C# parameter name in `name` and the exact API field name in `<c>`.

```csharp
/// <summary>
/// ENDPOINT DESCRIPTION
/// <para>
/// Docs:<br />
/// <a href="ENDPOINTDOCUMENTATIONURL" /><br />
/// Endpoint:<br />
/// ENDPOINTMETHOD ENDPOINTPATH<br />
/// </para>
/// </summary>
/// <param name="type">["<c>JSONFIELDNAME</c>"] PARAMETERDESCRIPTION</param>
/// <param name="ct">Cancellation token</param>
```

For WebSocket subscriptions, document the native stream pattern in the endpoint block. Document callback parameters, cancellation and the returned subscription for streams.

## Documentation ownership

Keep routing in `.claude/skills/xt-net/references/api-surfaces.md`, focused snippets in `references/usage.md`, and operational considerations in `references/safety.md`. `SKILL.md` routes to those references, `CLAUDE.md` imports this file, and `llms.txt` is a short link index.

Pack `.claude/skills/**` under `skills/`, without appending `%(RecursiveDir)`. Validate relative links/anchors and compile changed snippets/examples. Inspect the archive for exactly five skill files under `skills/xt-net/`, matching source bytes. Label repository-source/example links inside the skill as checkout-only so the packaged guidance remains usable independently.
