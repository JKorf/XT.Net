# ![XT.Net](https://raw.githubusercontent.com/JKorf/XT.Net/main/XT.Net/Icon/icon.png) XT.Net  

[![.NET](https://img.shields.io/github/actions/workflow/status/JKorf/XT.Net/dotnet.yml?style=for-the-badge)](https://github.com/JKorf/XT.Net/actions/workflows/dotnet.yml) ![License](https://img.shields.io/github/license/JKorf/XT.Net?style=for-the-badge)
![Since](https://img.shields.io/badge/since-2024-brightgreen?style=for-the-badge)

[![Docs](https://img.shields.io/badge/Docs-XT.Net-1b7f50?style=for-the-badge)](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=XT.Net)

XT.Net is a client library for accessing the [XT REST and Websocket API](https://doc.xt.com/). 

## Features
* Response data is mapped to descriptive models
* Input parameters and response values are mapped to discriptive enum values where possible
* High performance
* Automatic websocket (re)connection management 
* Client side rate limiting 
* Client side order book implementation
* Support for managing different accounts
* Extensive logging
* Support for different environments
* Easy integration with other exchange client based on the CryptoExchange.Net base library
* Native AOT support

## Documentation

The [XT.Net documentation](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=XT.Net) is the main resource for installing, configuring, and using the library.

| Resource | Description |
|--|--|
| [Client guide](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=XT.Net) | Installation, REST and WebSocket clients, authentication, dependency injection, error handling, and advanced features |
| [Examples](https://cryptoexchange.jkorf.dev/docs/exchange-clients/examples?library=XT.Net) | Common REST and WebSocket operations |
| [API reference](https://cryptoexchange.jkorf.dev/docs/exchange-clients/reference?library=XT.Net) | Client interfaces, methods, and properties |
| [Shared API guide](https://cryptoexchange.jkorf.dev/docs/shared-api) | Common interfaces and models for working with multiple exchanges |

## Supported Frameworks
The library is targeting both `.NET Standard 2.0` and `.NET Standard 2.1` for optimal compatibility, as well as the latest dotnet versions to use the latest framework features.

|.NET implementation|Version Support|
|--|--|
|.NET Core|`2.0` and higher|
|.NET Framework|`4.6.1` and higher|
|Mono|`5.4` and higher|
|Xamarin.iOS|`10.14` and higher|
|Xamarin.Android|`8.0` and higher|
|UWP|`10.0.16299` and higher|
|Unity|`2018.1` and higher|

## Install the library

### NuGet 
[![NuGet version](https://img.shields.io/nuget/v/XT.net.svg?style=for-the-badge)](https://www.nuget.org/packages/XT.Net)  [![Nuget downloads](https://img.shields.io/nuget/dt/XT.Net.svg?style=for-the-badge)](https://www.nuget.org/packages/XT.Net)

	dotnet add package XT.Net
	
### GitHub packages
XT.Net is available on [GitHub packages](https://github.com/JKorf/XT.Net/pkgs/nuget/XT.Net). You'll need to add `https://nuget.pkg.github.com/JKorf/index.json` as a NuGet package source.

### Download release
[![GitHub Release](https://img.shields.io/github/v/release/JKorf/XT.Net?style=for-the-badge&label=GitHub)](https://github.com/JKorf/XT.Net/releases)

The NuGet package files are added along side the source with the latest GitHub release which can found [here](https://github.com/JKorf/XT.Net/releases).

## How to use
*Basic request:* 
```csharp
// Get the ETH/USDT ticker via rest request
var restClient = new XTRestClient();
var tickerResult = await restClient.SpotApi.ExchangeData.GetTickersAsync("eth_usdt");
var lastPrice = tickerResult.Data.Single().LastPrice;
```
	
*Place order:*
```csharp
var restClient = new XTRestClient(opts => {
	opts.ApiCredentials = new XTCredentials("APIKEY", "APISECRET");
});

// Place Limit order to go long 0.1 for ETH at 2000
var orderResult = await restClient.UsdtFuturesApi.Trading.PlaceOrderAsync(
    "ETH_USDT",
    OrderSide.Buy,
    OrderType.Limit,
    0.1m,
    PositionSide.Long,
    2000
    );
```

*WebSocket subscription:* 
```csharp
// Subscribe to ETH/USDT ticker updates via the websocket API
var socketClient = new XTSocketClient();
var tickerSubscriptionResult = socketClient.SpotApi.SubscribeToTickerUpdatesAsync("eth_usdt", (update) => 
{
  var lastPrice = update.Data.LastPrice;
});
```

For more examples and explanations, continue with the [XT.Net documentation](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=XT.Net) or browse the [compilable repository examples](https://github.com/JKorf/XT.Net/tree/main/Examples).

## AI / LLM documentation

- [Consumer skill](.claude/skills/xt-net/SKILL.md): API routing and usage.
- [Repository development](AGENTS.md): layout, implementation conventions, and validation.
- [AI documentation index](llms.txt).
- [Compilable examples](Examples/README.md).

## Shared / unified API

The CryptoExchange.Net [Shared API V2](https://cryptoexchange.jkorf.dev/docs/shared-api) provides exchange-agnostic interfaces and models for common operations such as retrieving tickers, order books and balances, placing orders, and subscribing to market updates.

V2 uses a strict interface per capability. The `SharedApi` property on each API surface therefore exposes only the operations or subscriptions that surface actually supports. `IXTSharedApiClient` groups the exchange's Shared API surfaces for dependency injection and runtime capability lookup.

### Access a strict capability

```csharp
using XT.Net.Clients;
using CryptoExchange.Net.SharedApis;

using var restClient = new XTRestClient();
IGetTickerRest tickerClient = restClient.SpotApi.SharedApi;

var symbol = new SharedSymbol(TradingMode.Spot, "ETH", "USDT");
var result = await tickerClient.GetTickerAsync(
    new GetTickerRequest(symbol));

if (!result.Success)
{
    Console.WriteLine(result.Error);
    return;
}

Console.WriteLine(result.Data.LastPrice);
```

The request and response models belong to `CryptoExchange.Net.SharedApis`, so the same operation can accept another exchange's `IGetTickerRest` implementation. When using dependency injection, inject `IXTSharedApiClient` to access all of the exchange's Shared API surfaces or inject a capability such as `IGetTickerRest` directly. Use `GetCapability` on the aggregate when the operation, transport, or trading mode is selected at runtime.

## CryptoExchange.Net
XT.Net is based on the [CryptoExchange.Net](https://github.com/JKorf/CryptoExchange.Net) base library. Other exchange API implementations based on the CryptoExchange.Net base library are available and follow the same logic.

CryptoExchange.Net also provides [shared access to different exchange APIs](https://cryptoexchange.jkorf.dev/docs/shared-api).

|Exchange|Repository|Nuget|
|--|--|--|
|Aster|[JKorf/Aster.Net](https://github.com/JKorf/Aster.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Aster.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Aster.Net)|
|Binance|[JKorf/Binance.Net](https://github.com/JKorf/Binance.Net)|[![Nuget version](https://img.shields.io/nuget/v/Binance.net.svg?style=flat-square)](https://www.nuget.org/packages/Binance.Net)|
|BingX|[JKorf/BingX.Net](https://github.com/JKorf/BingX.Net)|[![Nuget version](https://img.shields.io/nuget/v/JK.BingX.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.BingX.Net)|
|Bitfinex|[JKorf/Bitfinex.Net](https://github.com/JKorf/Bitfinex.Net)|[![Nuget version](https://img.shields.io/nuget/v/Bitfinex.net.svg?style=flat-square)](https://www.nuget.org/packages/Bitfinex.Net)|
|Bitget|[JKorf/Bitget.Net](https://github.com/JKorf/Bitget.Net)|[![Nuget version](https://img.shields.io/nuget/v/JK.Bitget.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.Bitget.Net)|
|Bitunix|[JKorf/Bitunix.Net](https://github.com/JKorf/Bitunix.Net)|[![Nuget version](https://img.shields.io/nuget/v/Bitunix.Net.svg?style=flat-square)](https://www.nuget.org/packages/Bitunix.Net)|
|Bitstamp|[JKorf/Bitstamp.Net](https://github.com/JKorf/Bitstamp.Net)|[![Nuget version](https://img.shields.io/nuget/v/Bitstamp.Net.svg?style=flat-square)](https://www.nuget.org/packages/Bitstamp.Net)|
|Bitvavo|[JKorf/Bitvavo.Net](https://github.com/JKorf/Bitvavo.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Bitvavo.Net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Bitvavo.Net)|
|BloFin|[JKorf/BloFin.Net](https://github.com/JKorf/BloFin.Net)|[![Nuget version](https://img.shields.io/nuget/v/BloFin.net.svg?style=flat-square)](https://www.nuget.org/packages/BloFin.Net)|
|Bybit|[JKorf/Bybit.Net](https://github.com/JKorf/Bybit.Net)|[![Nuget version](https://img.shields.io/nuget/v/Bybit.net.svg?style=flat-square)](https://www.nuget.org/packages/Bybit.Net)|
|Coinbase|[JKorf/Coinbase.Net](https://github.com/JKorf/Coinbase.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Coinbase.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Coinbase.Net)|
|CoinGecko|[JKorf/CoinGecko.Net](https://github.com/JKorf/CoinGecko.Net)|[![Nuget version](https://img.shields.io/nuget/v/CoinGecko.net.svg?style=flat-square)](https://www.nuget.org/packages/CoinGecko.Net)|
|CoinW|[JKorf/CoinW.Net](https://github.com/JKorf/CoinW.Net)|[![Nuget version](https://img.shields.io/nuget/v/CoinW.net.svg?style=flat-square)](https://www.nuget.org/packages/CoinW.Net)|
|Crypto.com|[JKorf/CryptoCom.Net](https://github.com/JKorf/CryptoCom.Net)|[![Nuget version](https://img.shields.io/nuget/v/CryptoCom.net.svg?style=flat-square)](https://www.nuget.org/packages/CryptoCom.Net)|
|DeepCoin|[JKorf/DeepCoin.Net](https://github.com/JKorf/DeepCoin.Net)|[![Nuget version](https://img.shields.io/nuget/v/DeepCoin.net.svg?style=flat-square)](https://www.nuget.org/packages/DeepCoin.Net)|
|Gate.io|[JKorf/GateIo.Net](https://github.com/JKorf/GateIo.Net)|[![Nuget version](https://img.shields.io/nuget/v/GateIo.net.svg?style=flat-square)](https://www.nuget.org/packages/GateIo.Net)|
|HTX|[JKorf/HTX.Net](https://github.com/JKorf/HTX.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.HTX.net.svg?style=flat-square)](https://www.nuget.org/packages/Jkorf.HTX.Net)|
|HyperLiquid|[JKorf/HyperLiquid.Net](https://github.com/JKorf/HyperLiquid.Net)|[![Nuget version](https://img.shields.io/nuget/v/HyperLiquid.Net.svg?style=flat-square)](https://www.nuget.org/packages/HyperLiquid.Net)|
|Kraken|[JKorf/Kraken.Net](https://github.com/JKorf/Kraken.Net)|[![Nuget version](https://img.shields.io/nuget/v/KrakenExchange.net.svg?style=flat-square)](https://www.nuget.org/packages/KrakenExchange.Net)|
|Kucoin|[JKorf/Kucoin.Net](https://github.com/JKorf/Kucoin.Net)|[![Nuget version](https://img.shields.io/nuget/v/Kucoin.net.svg?style=flat-square)](https://www.nuget.org/packages/Kucoin.Net)|
|LBank|[JKorf/LBank.Net](https://github.com/JKorf/LBank.Net)|[![Nuget version](https://img.shields.io/nuget/v/LBank.net.svg?style=flat-square)](https://www.nuget.org/packages/LBank.Net)|
|Lighter|[JKorf/Lighter.Net](https://github.com/JKorf/Lighter.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Lighter.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Lighter.Net)|
|Mexc|[JKorf/Mexc.Net](https://github.com/JKorf/Mexc.Net)|[![Nuget version](https://img.shields.io/nuget/v/JK.Mexc.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.Mexc.Net)|
|OKX|[JKorf/OKX.Net](https://github.com/JKorf/OKX.Net)|[![Nuget version](https://img.shields.io/nuget/v/JK.OKX.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.OKX.Net)|
|Pionex|[JKorf/Pionex.Net](https://github.com/JKorf/Pionex.Net)|[![Nuget version](https://img.shields.io/nuget/v/Pionex.net.svg?style=flat-square)](https://www.nuget.org/packages/Pionex.Net)|
|Polymarket|[JKorf/Polymarket.Net](https://github.com/JKorf/Polymarket.Net)|[![Nuget version](https://img.shields.io/nuget/v/Polymarket.net.svg?style=flat-square)](https://www.nuget.org/packages/Polymarket.Net)|
|Tapbit|[JKorf/Tapbit.Net](https://github.com/JKorf/Tapbit.Net)|[![Nuget version](https://img.shields.io/nuget/v/Tapbit.net.svg?style=flat-square)](https://www.nuget.org/packages/Tapbit.Net)|
|Toobit|[JKorf/Toobit.Net](https://github.com/JKorf/Toobit.Net)|[![Nuget version](https://img.shields.io/nuget/v/Toobit.net.svg?style=flat-square)](https://www.nuget.org/packages/Toobit.Net)|
|Weex|[JKorf/Weex.Net](https://github.com/JKorf/Weex.Net)|[![Nuget version](https://img.shields.io/nuget/v/Weex.net.svg?style=flat-square)](https://www.nuget.org/packages/Weex.Net)|
|Upbit|[JKorf/Upbit.Net](https://github.com/JKorf/Upbit.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Upbit.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Upbit.Net)|
|WhiteBit|[JKorf/WhiteBit.Net](https://github.com/JKorf/WhiteBit.Net)|[![Nuget version](https://img.shields.io/nuget/v/WhiteBit.net.svg?style=flat-square)](https://www.nuget.org/packages/WhiteBit.Net)|

When using multiple of these API's the [CryptoClients.Net](https://github.com/JKorf/CryptoClients.Net) package can be used instead which combines this and the other packages and allows easy access to all exchange API's.

## Discord
[![Nuget version](https://img.shields.io/discord/847020490588422145?style=for-the-badge)](https://discord.gg/MSpeEtSY8t)  
A Discord server is available [here](https://discord.gg/MSpeEtSY8t). For discussion and/or questions around the CryptoExchange.Net and implementation libraries, feel free to join.

## Supported functionality

### Spot REST
|API|Supported|Location|
|--|--:|--|
|Market|✓|`restClient.SpotApi.ExchangeData`|
|Order|✓|`restClient.SpotApi.Trading`|
|Trade|✓|`restClient.SpotApi.Trading`|
|Balance|✓|`restClient.SpotApi.Account`|
|Deposit/Withdrawal|✓|`restClient.SpotApi.Account`|
|Transfer|✓|`restClient.SpotApi.Account`|

### Spot Websocket
|API|Supported|Location|
|--|--:|--|
|Public|✓|`socketClient.SpotApi`|
|Private|✓|`socketClient.SpotApi`|

### USDT-M Futures REST
|API|Supported|Location|
|--|--:|--|
|Market data|✓|`restClient.UsdtFuturesApi.ExchangeData`|
|Quote collection|✓|`restClient.UsdtFuturesApi.ExchangeData`|
|Order|✓|`restClient.UsdtFuturesApi.Trading`|
|Entrust|✓|`restClient.UsdtFuturesApi.Trading`|
|User|✓|`restClient.UsdtFuturesApi.Account` / `restClient.UsdtFuturesApi.Trading`|

### COIN-M Futures REST
|API|Supported|Location|
|--|--:|--|
|Market data|✓|`restClient.CoinFuturesApi.ExchangeData`|
|Quote collection|✓|`restClient.CoinFuturesApi.ExchangeData`|
|Order|✓|`restClient.CoinFuturesApi.Trading`|
|Entrust|✓|`restClient.CoinFuturesApi.Trading`|
|User|✓|`restClient.CoinFuturesApi.Account` / `restClient.CoinFuturesApi.Trading`|

### Futures Websocket
|API|Supported|Location|
|--|--:|--|
|Public|✓|`socketClient.FuturesApi`|
|Private|✓|`socketClient.FuturesApi`|

### Margin
|API|Supported|Location|
|--|--:|--|
|*|X||

### Copy Trading
|API|Supported|Location|
|--|--:|--|
|*|X||

## Support the project
Any support is greatly appreciated.

### Referal
If you do not yet have an account please consider using this referal link to sign up:  
[Link](https://www.xt.com/en/accounts/register?ref=1HRM5J)

### Donate
Make a one time donation in a crypto currency of your choice. If you prefer to donate in a different currency or network send me a message.
   
**USDT (TRX)**  TKigKeJPXZYyMVDgMyXxMf17MWYia92Rjd 

### Sponsor
Alternatively, sponsor me on Github using [Github Sponsors](https://github.com/sponsors/JKorf). 

## Disclaimer

XT.Net is developed with care, and efforts are made to address issues as they’re discovered. Bugs can still occur. To the extent permitted by applicable law, no responsibility is accepted for any loss of funds arising from use of the library.

XT.Net may include a default client reference on supported order requests. XT may use this reference to provide compensation that supports ongoing development and maintenance. The reference serves as attribution at no additional cost to you.

## Release notes
* Version 4.13.0 - 17 Dec 2026
    * Updated CryptoExchange.Net to v13.9.0
    * Updated Shared API implementations to Lazy to reduce overhead when not used
    * Added CoinGeckoName to XTAsset model

* Version 4.12.0 - 15 Dec 2026
    * Updated CryptoExchange.Net to version 13.8.0
    * Added UpperLimit, LowerLimit to XTFundingRate model
    * Added open interest properties to XTFuturesSymbol, XTFuturesSymbolInfo and XTOpenInterest models
    * Fixed Spot websocket API connection

* Version 4.11.0 - 08 Dec 2026
    * Updated CryptoExchange.Net to v13.6.0
    * Added XTClientOrderBookFactory and IClientOrderBookFactory DI service
    * Added Shared API SubscribeIncrementalOrderBookOptions implementations
    * Updated default Shared API order book limits to the max available limit
    * Fixed some order book update property mapping

* Version 4.10.0 - 27 Nov 2026
    * Updated CryptoExchange.Net to v13.4.0
    * Fixed Futures API websocket connection
    * Fixed Shared API inverse symbol TradingMode parsing

* Version 4.9.0 - 17 Nov 2026
    * Updated CryptoExchange.Net to v13.3.0
    * Added forceClose parameter to GetClosedOrdersAsync request
    * Added UpdatedTime property to XTFuturesOrder

* Version 4.8.0 - 23 Oct 2026
    * Updated CryptoExchange.Net to v13.2.2

* Version 4.7.0 - 30 Sep 2026
    * Updated CryptoExchange.Net to V13.1.0
    * Added DailyOrderLimit to SymbolFilterType

* Version 4.6.0 - 24 Sep 2026
    * Updated CryptoExchange.Net to v13.0.0
    * Shared APIs
      * Added SharedApi V2 support
      * Added `.SharedApi` property to clients
      * Added `(I)XTSharedApiClient` containing all V2 SharedApi references
      * Added `SharedApi` to `XTOptions` to provide SharedApi related options
      * Added GetUserFundingHistoryAsync implementation to Shared Futures REST API
      * Added GetFundingInfoAsync implementation to Shared Futures REST API
      * Added EditFuturesOrderAsync implementation to Shared Futures REST API
      * Added CancelAllFuturesOrdersAsync implementation to Shared Futures REST API
      * Added CancelAllFuturesSymbolOrdersAsync implementation to Shared Futures REST API
      * Added PlaceMultipleFuturesOrdersAsync implementation to Shared Futures REST API
      * Added GetAllIndexPricesAsync and GetIndexPriceAsync implementation to Shared Futures REST API
      * Added GetAllMarkPricesAsync and GetMarkPriceAsync implementation to Shared Futures REST API
      * Added GetLedgerAsync implementation to Shared Futures REST API
      * Added GetLeverageTiersAsync implementation to Shared Futures REST API
      * Added SubscribeToIndexPriceUpdatesAsync implementation to Shared Futures Socket API
      * Added SubscribeToMarkPriceUpdatesAsync implementation to Shared Futures Socket API
      * Added EditSpotOrderAsync implementation to Shared Spot REST API
      * Added CancelAllSpotOrdersAsync implementation to Shared Spot REST API
      * Added CancelAllSpotSymbolOrdersAsync implementation to Shared Spot REST API
      * See https://cryptoexchange.jkorf.dev/docs/shared-api?sharedApiVersion=v2 for more info about the V2 update and https://github.com/JKorf/CryptoExchange.Net/blob/master/docs/SHARED_API_V2_MIGRATION.md for migrating from V1
      * SharedApi V1 will still be supported 
    * Rate limiting
      * Added rate limit admission callback to client options to allow rate limit admission ruling on request definition
      * Added `WithRateLimitAdmissionAsync` to client to allow rate limit admission ruling on a specific request
      * Update rate limit safety margin logic
      * Fixed some rate limit calculation issues
    * Request coalescing
      * Sending identical public GET requests on the same client at the same time will only send a single request to the server and use the same response
      * Coalescing is enabled by default and can be disabled with the `RequestCoalescingEnabled` client option
    * Added PartiallyCanceled to OrderStatus Enum
    * Added OpenOrderFeeFrozen to XTFutuersBalanceUpdate model
    * Updated AveragePrice to nullable in XTFuturesOrder model
    * Updated UnrealizedPnl to nullable in XTPosition model
    * Fixed REST Futures API CancelAllOrdersAsync request when not providing a symbol
    * Fixed `id` parameter not getting send with Futures GetAccountBillsAsync
    * Fixed Futures SubscribeToFundingRateUpdatesAsync subscribing to incorrect topic

* Version 4.5.0 - 21 Aug 2026
    * Updated to CryptoExchange.Net v12.5.0
    * Added MaxTradeQuantity, MakerFeePercentage, TakerFeePercentage, MaxLongLeverage, MaxShortLeverage, UpperPriceLimitPercentage, LowerPriceLimitPercentage to SharedFuturesSymbol mapping

* Version 4.4.0 - 14 Aug 2026
    * Added restClient.UsdtFuturesApi.Account.GetLeverageInfoAsync and Trading.GetUserTradeDetailsAsync endpoints
    * Updated network parameter to optional for GetDepositHistoryAsync and GetWithdrawalHistoryAsync endpoints
    * Updated error mapping to output message code for unmapped errors
    * Fixed restClient.UsdtFuturesApi.Trading.GetOpenOrdersAsync endpoint

* Version 4.3.0 - 29 Jul 2026
    * Updated CryptoExchange.Net to version 12.4.0
    * Added calculation of AveragePrice on Shared order models if data is available and AveragePrice is not set
    * Added DebuggerDisplay attributes to Result models
    * Added AveragePrice property to SharedQuantity model
    * Added BusinessNameDefault property to XTFuturesSymbol model
    * Updated SharedFuturesTicker, SharedSpotTicker, SharedTrade and SharedKline to use SharedOrderQuantity for volumes/quantities

* Version 4.2.0 - 21 Jul 2026
    * Updated CryptoExchange.Net to v12.2.0 
    * Added SpotSymbolCatalog to Shared ISpotSymbolRestClient interface
    * Added FuturesSymbolCatalog to Shared IFuturesSymbolRestClient interface
    * Added BaseAssetType, BaseAssetSubType, QuoteAssetType and QuoteAssetSubType to GetSymbolsRequest model
    * Added DisplayName to SharedSpotSymbol and SharedFuturesSymbol models
    * Added BaseAssetType, BaseAssetSubType, QuoteAssetType and QuoteAssetSubType to SharedSpotSymbol and SharedFuturesSymbol models
    * Added DebuggerDisplay attributes to Shared models
    * Updated NeedsMemo on XTAsset to nullable

* Version 4.1.0 - 09 Jul 2026
    * Updated CryptoExchange.Net to v12.1.0
    * Updated response models based on observed returned values
    * Fixed documentation links

* Version 4.0.0 - 29 Jun 2026
    * Result types:
      * (Web)CallResult types are replaced by HttpResult, WebSocketResult and QueryResult with the same logic
      * WebSocketResult and QueryResult now return additional info for websocket operations
      * Updated result types to record type
      * Removed implicit result type conversion to bool, `if (result)` no longer works, instead use `if (result.Success)`
      * Fixed result object nullability hinting, for example Data might be null if Success isn't checked for true
    * Clients:
      * Added ToString overrides on base API types
      * Added Exchange property on BaseApiClient
      * Added ApiCredentials property on Api clients
      * Updated ILogger source from client name to topic specific client name
      * Removed logging from client creation
      * Fixed issue in SocketApiClient.GetSocketConnection causing requests to always wait the full max 10 seconds when there was a reconnecting socket
    * Shared APIs:
      * Added missing dedicated option types
      * Added Discover method on ISharedClient interface, returning info on supported capabilities and operations
      * Added ResetStaticExchangeParameters method on ExchangeParameters
      * Added Status property to SharedWithdrawal model
      * Added TradingModes property to SharedBalance model
      * Updated Shared ExchangeParameters parameter names to be case insensitive
      * Updated code comments
      * Replaced ExchangeResult with ExchangeCallResult type
      * Removed TradingMode from the response model, only maintained on models where it makes sense
      * Removed IListenKey support, listen keys now rely on internal management
      * Fixed Shared Futures GetOpenFuturesOrdersAsync not returning partially filled orders
    * Added futures GetOpenOrdersAsync endpoint
    * Added async streaming on UserDataTracker items with StreamUpdatesAsync
    * Added cancellation token support to UserDataTracker starting
    * Added SupportedEnvironments property to PlatformInfo
    * Added Clear() method on UserClientProvider to clear all cached clients
    * Added setter to XTExchange.RateLimiter to allow custom rate limit settings
    * Updated user subscription overloads without listenkey, now uses internal token manager
    * Various small performance improvements
    * Fixed websocket connection attempts counting towards rate limit even when server could not be reached
