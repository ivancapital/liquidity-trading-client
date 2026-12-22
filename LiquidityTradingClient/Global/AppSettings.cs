using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

using LiquidityTradingClient.Models;
using LiquidityTradingClient.Helpers;

namespace LiquidityTradingClient.Global
{
    public class AppSettings
    {
        public const string SETTINGS_FILENAME = "settings.ini";
        public static string ServerAddress = "http://185.117.73.117:3310";
        public static string SocketServerAddress = "http://185.117.73.117:3311";
        public static string EncryptionKey = "";
        public static string EncryptionIv = "77ed4bd8f61c1069"; // default key
        public static string ActiveSessionKey = null;
        public static List<ClientAccount> ClientAccounts = new List<ClientAccount>();

        public static void LoadSettings()
        {
            try
            {
                string settings = File.ReadAllText(SETTINGS_FILENAME);
                JObject jsonObj = JObject.Parse(settings);

                ServerAddress = (string)jsonObj["ServerAddress"];
                SocketServerAddress = (string)jsonObj["SocketServerAddress"];
                ActiveSessionKey = (string)jsonObj["ActiveSessionKey"];
                EncryptionIv = (string)jsonObj["EncryptionIv"];

                if (jsonObj["Accounts"] != null)
                {
                    ClientAccounts = jsonObj["Accounts"].ToObject<List<ClientAccount>>();

                    foreach (var account in ClientAccounts)
                    {
                        foreach (var script in account.DiscoveryScripts)
                        {
                            script.Status = script.Status == ScriptStatus.EXECUTING ? ScriptStatus.RUNNING : script.Status;
                            script.Discovering = false;
                        }

                        foreach (var script in account.ExecutionScripts)
                            script.Running = false;

                        if (ActiveSessionKey == account.SessionKey)
                            DataCenter.ActiveAccount = account;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public static void SaveSettings()
        {
            try
            { 
                JObject jsonObj = new JObject();

                jsonObj["ServerAddress"] = ServerAddress;
                jsonObj["SocketServerAddress"] = SocketServerAddress;
                jsonObj["ActiveSessionKey"] = ActiveSessionKey;
                jsonObj["EncryptionIv"] = EncryptionIv;

                var accounts = JArray.Parse(JsonConvert.SerializeObject(ClientAccounts));
                jsonObj["Accounts"] = accounts;

                File.WriteAllText(SETTINGS_FILENAME, jsonObj.ToString());
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public static ClientAccount GetClientAccount(string sessionKey)
        {
            return ClientAccounts.Find(a => a.SessionKey == sessionKey);
        }

        public static ClientAccount GetClientAccountByExchange(LiquidityExchangeType exchange)
        {
            return ClientAccounts.Find(a => a.Exchange == exchange);
        }
    }
}
