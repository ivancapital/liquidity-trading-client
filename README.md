# Liquidity Trading Client

A Windows desktop client (C# / Windows Forms, .NET 9) for crypto trading. It covers trade planning, market scanning, manual trading and script-based automated trading.

The client is a front end for a separate **Liquidity Trading server**, which is not part of this repository. The server holds the exchange sessions, places orders and runs scripts. The client cannot log in or trade without it.

> **Warning:** this application works with live exchange accounts. Spot, margin and futures orders, transfers and withdrawals are sent as soon as you click the button, without a confirmation prompt. Running scripts can also place orders.

## Features

| Tab | What it does |
| --- | --- |
| **Mental Training** | Slideshow of trading-discipline reminders. |
| **Trade Plan** | Record market analysis, entry, take profit, stop loss and size, then answer a weighted checklist to get a trade score and a sizing suggestion. Plans are kept in memory only and are lost when the app closes. |
| **Discover** | Run condition scripts against selected symbols at an interval and list the matches, with optional desktop notifications. |
| **Manual Trade** | Trade futures, spot and isolated margin. View positions, open orders and trade history, set TP/SL and leverage, calculate position size, transfer and withdraw funds, and borrow or repay margin. |
| **Auto Trade** | Create, run and stop execution scripts on the server. View their logs and trades, and edit the variables of a running script. |

A side panel lists all symbols, with search, favorites and marked symbols with notes. For Binance accounts it also shows open interest value (in millions) and the number of daily candles available, up to the API's default limit.

### Screenshots

**Trade Plan:** market analysis, trade details and the scored checklist

![Trade Plan tab with market analysis inputs, trade details and a trade score](images/3.png)

**Manual Trade:** positions, open orders, trade history and the futures order panel

![Manual Trade tab with positions, open orders, trade history and the futures order panel](images/2.png)

**Auto Trade:** the execution script list and script editor

![Auto Trade tab with the execution script editor open](images/1.png)

### Exchanges

The account form offers Binance, OKX, Hyperliquid, MEXC, Kraken, Bybit, Coinbase, Gate, Bitget, BingX, LBank, Crypto.com, KuCoin, Lighter, Aster, edgeX and Paradex. Which of these work, and with which features, depends on the server.

## Getting started

### Requirements

- Windows
- .NET SDK 9.0 or later. If you use a newer SDK, also install the .NET 9 Desktop Runtime to run the app.
- Access to a running Liquidity Trading server, and its password
- Optional: a Visual Studio version that supports .NET 9, with the **.NET desktop development** workload

### Build and run

From the repository root:

```powershell
cd LiquidityTradingClient
dotnet build LiquidityTradingClient.sln
dotnet run --project LiquidityTradingClient.csproj
```

Or open `LiquidityTradingClient/LiquidityTradingClient.sln` in Visual Studio and press F5.

### First launch

1. Set the server addresses if you are not using the built-in defaults (see [Configuration](#configuration)).
2. Log in with the server password. The login hash depends on the current time, so keep the PC clock accurate.
3. If no account is active, the account settings window opens. Choose an exchange, enter its API credentials and click **Start**.
4. Check that the **Server** indicator is green.

To add, switch or remove accounts later, use **File > Settings**. Credentials can be exported to, and imported from, a password-encrypted `.mtk` file.

## Configuration

Settings are stored as JSON in `settings.ini`, in the **working directory** the app is started from. The file is written when settings change and when the app closes. If it is missing, defaults from `Global/AppSettings.cs` are used.

| Key | Description |
| --- | --- |
| `ServerAddress` | Base URL of the server's HTTP API |
| `SocketServerAddress` | URL of the server's Socket.IO endpoint |
| `EncryptionIv` | AES initialization vector: 16 characters, must match the server |
| `ActiveSessionKey` | Session key of the active account |
| `Accounts` | Accounts with their session keys, favorites, marked symbols and scripts |

To use your own server, close the app and create or edit the file. Include the first three keys, because a missing key replaces its default with an empty value:

```json
{
  "ServerAddress": "http://localhost:3310",
  "SocketServerAddress": "http://localhost:3311",
  "EncryptionIv": "<16-character IV>"
}
```

## Scripts

Both script editors list the available functions. Double-click one to insert it. Scripts are evaluated on the server, so the server defines the exact language and behavior.

**Discovery scripts** contain a condition and a JSON result format that defines the output columns:

```json
{
  "price": "current_price()"
}
```

**Execution scripts** have an `init` function for setup and a `main` function that is called at each interval:

```text
// initialize parameters & variables
function init

end function

// main function to be called at specified intervals
function main

end function
```

| Group | Examples |
| --- | --- |
| Market values | `current_price`, `close`, `volume`, `open_interest`, `funding_rate`, `liquidation_price`, `order_book_bid_quantity` |
| Indicators | `moving_average`, `bollinger_bands`, `bb_deviation` |
| Account and positions | `account_info`, `position_info`, `position_pnl`, `open_order_info` |
| Actions (execution scripts only) | `execute_order`, `cancel_order`, `close_positions`, `add_log`, `send_telegram_message` |

Timeframes are `m1`, `m5`, `m15`, `m30`, `h1`, `h2`, `h4`, `h6`, `h12` and `d1`.

Discovery scripts are scheduled by the client, so they stop when it closes. Execution scripts run on the server: **closing the client does not send a stop request**, so stop them in the **Auto Trade** tab first if you want them to end. Scripts of both kinds can be imported and exported as JSON.

## Architecture

```text
Liquidity Trading Client
  |-- HTTP ---------> Liquidity Trading server ---> exchanges
  |<-- Socket.IO ---- script updates and discovery results
  |-- HTTPS --------> Binance public API (open interest, daily candles)
```

- `Services/LiquidityTradingService.cs` contains all calls to the server. Apart from login, request parameters are AES-encrypted with a key returned at login.
- `Global/DataCenter.cs` holds the shared in-memory state: symbols and the active account.
- `Global/AppSettings.cs` loads and saves `settings.ini`.

### Project structure

```text
LiquidityTradingClient/
|-- Components/    Reusable UI helpers (list sorting, password prompt)
|-- Containers/    Main tabs and the symbol panel
|-- Forms/         Login, main window, account settings, script editors
|-- Global/        Settings, shared state, constants, review checklist
|-- Helpers/       Encryption, formatting and sound utilities
|-- Models/        Data models and enums
|-- Resources/     Images and alert sounds
|-- Services/      Server and Binance API clients
`-- Program.cs     Entry point
```

Main dependencies are [Binance.Net](https://www.nuget.org/packages/Binance.Net) and [SocketIOClient](https://www.nuget.org/packages/SocketIOClient). There are currently no automated tests.

## Security

- **Use HTTPS for the server, or a VPN or other trusted network.** The default addresses use plain HTTP, and the login response contains the encryption key. Anyone able to read that traffic can decrypt later requests, including exchange API credentials.
- **Never commit or share `settings.ini`.** It contains session keys in plain text. It is listed in `.gitignore`, so do not force-add it.
- **Limit API key permissions.** Enable only what you need, use IP allowlisting where available, and leave withdrawals disabled unless required.

## Troubleshooting

| Problem | What to check |
| --- | --- |
| Login fails | Server address, password, PC clock and firewall |
| **Server** indicator is red | `SocketServerAddress` and whether its port is reachable |
| Settings or accounts seem to be missing | The app was started from a different working directory, so it is using another `settings.ini` |
| **Manual Trade** data does not refresh | The **Server** and **Request** indicators; click **Start Request** if requests are paused |
