
using LiquidityTradingClient.Forms;
using LiquidityTradingClient.Global;
using LiquidityTradingClient.Helpers;
using LiquidityTradingClient.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SocketIOClient;

namespace LiquidityTradingClient.Services
{
    public class LiquidityTradingService
    {
        static string LOGIN_URL = $"{AppSettings.ServerAddress}/api/session/login";
        static string START_SESSION_URL = $"{AppSettings.ServerAddress}/api/session/start";
        static string STOP_SESSION_URL = $"{AppSettings.ServerAddress}/api/session/stop";
        static string SYMBOL_ALL_PRICES_URL = $"{AppSettings.ServerAddress}/api/symbol/allPrices";
        static string DISCOVER_SYMBOL_URL = $"{AppSettings.ServerAddress}/api/script/discover";
        static string ALL_SCRIPT_URL = $"{AppSettings.ServerAddress}/api/script/allScripts";
        static string RUN_SCRIPT_URL = $"{AppSettings.ServerAddress}/api/script/run";
        static string STOP_SCRIPT_URL = $"{AppSettings.ServerAddress}/api/script/stop";
        static string REMOVE_SCRIPT_URL = $"{AppSettings.ServerAddress}/api/script/remove";
        static string SCRIPT_VARIABLES_URL = $"{AppSettings.ServerAddress}/api/script/variables";
        static string POSITION_LIST_URL = $"{AppSettings.ServerAddress}/api/trade/positions";
        static string OPEN_ORDER_LIST_URL = $"{AppSettings.ServerAddress}/api/trade/openOrders";
        static string EXECUTE_ORDER_URL = $"{AppSettings.ServerAddress}/api/trade/executeOrder";
        static string CANCEL_ORDER_URL = $"{AppSettings.ServerAddress}/api/trade/cancelOrder";
        static string TRADE_HISTORY_URL = $"{AppSettings.ServerAddress}/api/trade/tradeHistory";
        static string ACCOUNT_DETAILS_URL = $"{AppSettings.ServerAddress}/api/account/accountDetails";
        static string ACCOUNT_INFO_URL = $"{AppSettings.ServerAddress}/api/account/accountInfo";
        static string ACCOUNT_FUTURES_PNL_URL = $"{AppSettings.ServerAddress}/api/account/futuresPnl";
        static string FUTURES_LEVERAGE_URL = $"{AppSettings.ServerAddress}/api/account/leverage";
        static string TRANSFER_URL = $"{AppSettings.ServerAddress}/api/account/transfer";
        static string WITHDRAW_URL = $"{AppSettings.ServerAddress}/api/account/withdraw";
        static string CREATE_ACCOUNT_URL = $"{AppSettings.ServerAddress}/api/margin/createAccount";
        static string DISABLE_ACCOUNT_URL = $"{AppSettings.ServerAddress}/api/margin/disableAccount";
        static string MARGIN_TRANSFER_URL = $"{AppSettings.ServerAddress}/api/margin/transfer";
        static string BORROW_URL = $"{AppSettings.ServerAddress}/api/margin/borrow";
        static string REPAY_URL = $"{AppSettings.ServerAddress}/api/margin/repay";
        static string MAX_BORROW_URL = $"{AppSettings.ServerAddress}/api/margin/maxBorrow";

        const string EXEUCTION_SCRIPT_EVENT = "executionScriptEvent";
        const string DISCOVERY_SCRIPT_EVENT = "discoveryScriptEvent";
        const string BINANCE_FUTURES_EVENT = "binanceFuturesEvent";

        public static bool ServerConnected = false;

        public static async Task<bool> Initialize()
        {
            var socketClient = new SocketIOClient.SocketIO(
                AppSettings.SocketServerAddress, new SocketIOOptions());

            socketClient.OnConnected += (sender, e) =>
            {
                OnServerConnected(true);
            };

            socketClient.OnDisconnected += (sender, e) =>
            {
                OnServerConnected(false);
            };

            socketClient.On(EXEUCTION_SCRIPT_EVENT, response =>
            {
                string jsonData = response.GetValue<string>();
                var jObject = JObject.Parse(jsonData);
                var sessionId = jObject["sessionId"].ToString();

                if (DataCenter.ActiveAccount == null || DataCenter.ActiveAccount.SessionKey != sessionId)
                    return;

                var script = JsonConvert.DeserializeObject<ExecutiveScript>(jObject["script"].ToString());

                MainForm.GetInstance().GetAutoTradePane().OnScriptUpdated(script);
            });

            socketClient.On(DISCOVERY_SCRIPT_EVENT, response =>
            {
                string jsonData = response.GetValue<string>();
                var jObject = JObject.Parse(jsonData);
                var name = jObject["name"].ToString();
                var sessionId = jObject["sessionId"].ToString();

                if (DataCenter.ActiveAccount.SessionKey != sessionId)
                    return;

                if (jObject["error"] != null)
                {
                    MainForm.GetInstance().GetDiscoveryPane().UpdateDiscoveredResult(name, null, jObject["error"].ToString());
                }
                else
                {
                    var results = JsonConvert.DeserializeObject<List<List<string>>>(jObject["results"].ToString());
                    MainForm.GetInstance().GetDiscoveryPane().UpdateDiscoveredResult(name, results);
                }
            });

            try
            {
                await socketClient.ConnectAsync();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static void OnServerConnected(bool connected)
        {
            ServerConnected = connected;

            var mainForm = MainForm.GetInstance();
            if (mainForm != null)
                mainForm.SetServerStatus(ServerConnected);
        }

        public static async Task<string> Login(string encryptionKey)
        {
            HttpClient client = new HttpClient();

            var content = new FormUrlEncodedContent(new[] {
                new KeyValuePair<string, string>("password", Utils.ConvertToBase64String(encryptionKey))
            });
            var response = await client.PostAsync(LOGIN_URL, content);
            var jsonString = await response.Content.ReadAsStringAsync();

            if (jsonString.StartsWith("{\"error\""))
            {
                var jObject = JObject.Parse(jsonString);
                throw new Exception(jObject["error"].ToString());
            }

            return jsonString;
        }

        public static async Task<string> StartService(string exchange, string apiKey, 
            string apiSecret, string apiPass = "")
        {
            HttpClient client = new HttpClient();

            JObject parameter = new JObject();
            parameter["exchange"] = exchange;
            parameter["apiKey"] = apiKey;
            parameter["apiSecret"] = apiSecret;
            parameter["apiPass"] = apiPass;

            var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
            var content = new FormUrlEncodedContent(new[] {
                new KeyValuePair<string, string>("data", Utils.ConvertToBase64String(data))
            });
            var response = await client.PostAsync(START_SESSION_URL, content);

            var jsonString = await response.Content.ReadAsStringAsync();

            if (jsonString.StartsWith("{\"error\""))
            {
                var jObject = JObject.Parse(jsonString);
                throw new Exception(jObject["error"].ToString());
            }

            return JObject.Parse(jsonString)["sessionKey"].ToString();
        }

        public static async Task<bool> StopService(string sessionKey)
        {
            HttpClient client = new HttpClient();

            JObject parameter = new JObject();
            parameter["sessionKey"] = sessionKey;

            var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
            var content = new FormUrlEncodedContent(new[] {
                new KeyValuePair<string, string>("data", Utils.ConvertToBase64String(data))
            });
            var response = await client.PostAsync(STOP_SESSION_URL, content);

            var jsonString = await response.Content.ReadAsStringAsync();

            if (jsonString.StartsWith("{\"error\""))
            {
                var jObject = JObject.Parse(jsonString);
                throw new Exception(jObject["error"].ToString());
            }

            return true;
        }

        public static async Task<JObject> GetAllPrices(string sessionKey, string tradeType)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;
                parameter["tradeType"] = tradeType;

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var url = $"{SYMBOL_ALL_PRICES_URL}?data={Utils.ConvertToBase64String(data)}";
                var response = await client.GetAsync(url);

                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return JObject.Parse(jsonString);
            }
        }

        public static async Task<bool> DiscoverSymbols(string sessionKey, string tradeType, 
            string script, string result, string symbols, string name)
        {
            HttpClient client = new HttpClient();
            JObject parameter = new JObject();
            parameter["sessionKey"] = sessionKey;
            parameter["tradeType"] = tradeType;
            parameter["script"] = script;
            parameter["result"] = result;
            parameter["symbols"] = symbols;
            parameter["name"] = name;

            var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
            var content = new FormUrlEncodedContent(new []
            {
                new KeyValuePair<string, string>("data", Utils.ConvertToBase64String(data))
            });

            try
            {
                var response = await client.PostAsync(DISCOVER_SYMBOL_URL, content);
                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return true;
            }
            catch (Exception e)
            {
                string errorMessage = e.Message;
                if (e.InnerException != null)
                    errorMessage += $"  Inner Exception: {e.InnerException.GetType().Name} - {e.InnerException.Message}";

                throw new Exception(errorMessage);
            }
        }

        public static async Task<List<ExecutiveScript>> GetAllScripts(string sessionKey)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var url = $"{ALL_SCRIPT_URL}?data={Utils.ConvertToBase64String(data)}";
                var response = await client.GetAsync(url);

                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return JsonConvert.DeserializeObject<List<ExecutiveScript>>(jsonString);
            }
        }

        public static async Task<ExecutiveScript> RunScript(string sessionKey, ExecutiveScript script)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;
                parameter["script"] = JObject.FromObject(new ServerExecutiveScript(script));

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var content = new FormUrlEncodedContent(new[] {
                    new KeyValuePair<string, string>("data", Utils.ConvertToBase64String(data))
                });
                var response = await client.PostAsync(RUN_SCRIPT_URL, content);

                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return JsonConvert.DeserializeObject<ExecutiveScript>(jsonString);
            }
        }

        public static async Task<bool> RemoveScript(string sessionKey, string scriptId)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;
                parameter["scriptId"] = scriptId;

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var url = $"{REMOVE_SCRIPT_URL}?data={Utils.ConvertToBase64String(data)}";
                var response = await client.GetAsync(url);

                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return true;
            }
        }

        public static async Task<bool> StopScript(string sessionKey, string scriptId)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;
                parameter["scriptId"] = scriptId;

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var url = $"{STOP_SCRIPT_URL}?data={Utils.ConvertToBase64String(data)}";
                var response = await client.GetAsync(url);

                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return true;
            }
        }

        public static async Task<string> GetAccountDetails(string sessionKey, string tradeType, string symbols)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;
                parameter["tradeType"] = tradeType;
                parameter["symbols"] = symbols;

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var url = $"{ACCOUNT_DETAILS_URL}?data={Utils.ConvertToBase64String(data)}";
                var response = await client.GetAsync(url);

                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return jsonString;
            }
        }

        public static async Task<SpotAccountInfo> GetAccountInfo(string sessionKey, string asset)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;
                parameter["tradeType"] = Constants.ConvertTradeTypeToString(LiquidityTradeType.SPOT);
                parameter["asset"] = asset;

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var url = $"{ACCOUNT_INFO_URL}?data={Utils.ConvertToBase64String(data)}";
                var response = await client.GetAsync(url);

                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return JsonConvert.DeserializeObject<SpotAccountInfo>(jsonString);
            }
        }

        public static async Task<FuturesPnl> GetAccountFuturesPnl(string sessionKey)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var url = $"{ACCOUNT_FUTURES_PNL_URL}?data={Utils.ConvertToBase64String(data)}";
                var response = await client.GetAsync(url);

                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return JsonConvert.DeserializeObject<FuturesPnl>(jsonString);
            }
        }

        public static async Task<List<Position>> GetPositionList(string sessionKey, string tradeType)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;
                parameter["tradeType"] = tradeType;

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var url = $"{POSITION_LIST_URL}?data={Utils.ConvertToBase64String(data)}";
                var response = await client.GetAsync(url);

                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return JsonConvert.DeserializeObject<List<Position>>(jsonString);
            }
        }

        public static async Task<List<OpenOrder>> GetOpenOrderList(string sessionKey, string tradeType, string symbol)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;
                parameter["tradeType"] = tradeType;
                parameter["symbol"] = symbol;

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var url = $"{OPEN_ORDER_LIST_URL}?data={Utils.ConvertToBase64String(data)}";
                var response = await client.GetAsync(url);

                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return JsonConvert.DeserializeObject<List<OpenOrder>>(jsonString);
            }
        }

        public static async Task<bool> ExecuteOrder(string sessionKey, string tradeType,
            string symbol, string orderSide, string orderType, decimal price, decimal quantity)
        {
            HttpClient client = new HttpClient();
            JObject parameter = new JObject();
            parameter["sessionKey"] = sessionKey;
            parameter["tradeType"] = tradeType;
            parameter["symbol"] = symbol;
            parameter["orderSide"] = orderSide;
            parameter["orderType"] = orderType;
            parameter["price"] = price;
            parameter["quantity"] = quantity;

            var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("data", Utils.ConvertToBase64String(data))
            });

            var response = await client.PostAsync(EXECUTE_ORDER_URL, content);
            var jsonString = await response.Content.ReadAsStringAsync();

            if (jsonString.StartsWith("{\"error\""))
            {
                var jObject = JObject.Parse(jsonString);
                throw new Exception(jObject["error"].ToString());
            }

            return true;
        }

        public static async Task<bool> CancelOrder(string sessionKey, string tradeType, string symbol, string orderId, bool isAlgo = false)
        {
            HttpClient client = new HttpClient();
            JObject parameter = new JObject();
            parameter["sessionKey"] = sessionKey;
            parameter["tradeType"] = tradeType;
            parameter["symbol"] = symbol;
            parameter["orderId"] = orderId;
            parameter["isAlgo"] = isAlgo;

            var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("data", Utils.ConvertToBase64String(data))
            });

            var response = await client.PostAsync(CANCEL_ORDER_URL, content);
            var jsonString = await response.Content.ReadAsStringAsync();

            if (jsonString.StartsWith("{\"error\""))
            {
                var jObject = JObject.Parse(jsonString);
                throw new Exception(jObject["error"].ToString());
            }

            return true;
        }

        public static async Task<List<TradeHistory>> GetTradeHistory(string sessionKey, int limit = 100)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;
                parameter["limit"] = limit;

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var url = $"{TRADE_HISTORY_URL}?data={Utils.ConvertToBase64String(data)}";
                var response = await client.GetAsync(url);

                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return JsonConvert.DeserializeObject<List<TradeHistory>>(jsonString);
            }
        }

        public static async Task<bool> TransferFund(string sessionKey, string type, string asset, decimal amount)
        {
            HttpClient client = new HttpClient();
            JObject parameter = new JObject();
            parameter["sessionKey"] = sessionKey;
            parameter["type"] = type;
            parameter["asset"] = asset;
            parameter["amount"] = amount;

            var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("data", Utils.ConvertToBase64String(data))
            });

            var response = await client.PostAsync(TRANSFER_URL, content);
            var jsonString = await response.Content.ReadAsStringAsync();

            if (jsonString.StartsWith("{\"error\""))
            {
                var jObject = JObject.Parse(jsonString);
                throw new Exception(jObject["error"].ToString());
            }

            return true;
        }

        public static async Task<bool> WithdrawFund(string sessionKey, string asset, string network, string address, decimal amount)
        {
            HttpClient client = new HttpClient();
            JObject parameter = new JObject();
            parameter["sessionKey"] = sessionKey;
            parameter["asset"] = asset;
            parameter["network"] = network;
            parameter["address"] = address;
            parameter["amount"] = amount;

            var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("data", Utils.ConvertToBase64String(data))
            });

            var response = await client.PostAsync(WITHDRAW_URL, content);
            var jsonString = await response.Content.ReadAsStringAsync();

            if (jsonString.StartsWith("{\"error\""))
            {
                var jObject = JObject.Parse(jsonString);
                throw new Exception(jObject["error"].ToString());
            }

            return true;
        }

        public static async Task<string> GetScriptVariables(string sessionKey, string scriptId)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;
                parameter["scriptId"] = scriptId;

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var url = $"{SCRIPT_VARIABLES_URL}?data={Utils.ConvertToBase64String(data)}";
                var response = await client.GetAsync(url);

                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return jsonString;
            }
        }

        public static async Task<string> SetScriptVariables(string sessionKey, string scriptId, string variables)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;
                parameter["scriptId"] = scriptId;
                parameter["variables"] = variables;

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("data", Utils.ConvertToBase64String(data))
                });

                var response = await client.PostAsync(SCRIPT_VARIABLES_URL, content);
                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return jsonString;
            }
        }

        public static async Task<List<LeverageInfo>> GetLeverageInfo(string sessionKey, string symbol)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;
                parameter["symbol"] = symbol;

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var url = $"{FUTURES_LEVERAGE_URL}?data={Utils.ConvertToBase64String(data)}";
                var response = await client.GetAsync(url);

                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return JsonConvert.DeserializeObject<List<LeverageInfo>>(jsonString);
            }
        }

        public static async Task<string> SetLeverage(string sessionKey, string symbol, string leverage)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;
                parameter["symbol"] = symbol;
                parameter["leverage"] = leverage;

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("data", Utils.ConvertToBase64String(data))
                });

                var response = await client.PostAsync(FUTURES_LEVERAGE_URL, content);
                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return jsonString;
            }
        }

        public static async Task<string> CreateMarginAccount(string sessionKey, string baseAsset, string quoteAsset)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;
                parameter["base"] = baseAsset;
                parameter["quote"] = quoteAsset;

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var url = $"{CREATE_ACCOUNT_URL}?data={Utils.ConvertToBase64String(data)}";
                var response = await client.GetAsync(url);
                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return jsonString;
            }
        }

        public static async Task<string> DisableMarginAccount(string sessionKey, string symbol)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;
                parameter["symbol"] = symbol;

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var url = $"{DISABLE_ACCOUNT_URL}?data={Utils.ConvertToBase64String(data)}";
                var response = await client.GetAsync(url);
                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return jsonString;
            }
        }

        public static async Task<string> IsolatedMarginTransfer(string sessionKey, string asset, string symbol,
                                                                string transFrom, string transTo, string amount)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;
                parameter["asset"] = asset;
                parameter["symbol"] = symbol;
                parameter["transFrom"] = transFrom;
                parameter["transTo"] = transTo;
                parameter["amount"] = amount;

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var url = $"{MARGIN_TRANSFER_URL}?data={Utils.ConvertToBase64String(data)}";
                var response = await client.GetAsync(url);
                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return jsonString;
            }
        }

        public static async Task<string> MarginBorrow(string sessionKey, string symbol, string asset, string amount)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;
                parameter["symbol"] = symbol;
                parameter["asset"] = asset;
                parameter["amount"] = amount;

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var url = $"{BORROW_URL}?data={Utils.ConvertToBase64String(data)}";
                var response = await client.GetAsync(url);
                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return jsonString;
            }
        }

        public static async Task<string> MarginRepay(string sessionKey, string symbol, string asset, string amount)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;
                parameter["symbol"] = symbol;
                parameter["asset"] = asset;
                parameter["amount"] = amount;

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var url = $"{REPAY_URL}?data={Utils.ConvertToBase64String(data)}";
                var response = await client.GetAsync(url);
                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return jsonString;
            }
        }

        public static async Task<string> MarginMaxBorrow(string sessionKey, string isolatedSymbol, string asset)
        {
            using (HttpClient client = new HttpClient())
            {
                JObject parameter = new JObject();
                parameter["sessionKey"] = sessionKey;
                parameter["isolatedSymbol"] = isolatedSymbol;
                parameter["asset"] = asset;

                var data = Utils.EncryptData(parameter.ToString(), AppSettings.EncryptionKey, AppSettings.EncryptionIv);
                var url = $"{MAX_BORROW_URL}?data={Utils.ConvertToBase64String(data)}";
                var response = await client.GetAsync(url);
                var jsonString = await response.Content.ReadAsStringAsync();

                if (jsonString.StartsWith("{\"error\""))
                {
                    var jObject = JObject.Parse(jsonString);
                    throw new Exception(jObject["error"].ToString());
                }

                return jsonString;
            }
        }
    }
}
