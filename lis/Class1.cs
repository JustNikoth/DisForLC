using Harmony;
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Xml;
using UnityEngine;
using System.Threading;
using System.Runtime.InteropServices;
using DiscordRPC.PayLoad;
using Lachee.IO;

namespace testlogs
{
    class Debug
    {
        public static void Log(string path, string message)
        {
            File.AppendAllText(path+"\\Error.txt", "Probably broken stream, message: " + message + "\n");
        }
    }
    public class PresenceController
    {
        public enum Opcode
        {
            menu,
            deploy,
            prepare,
            energy,
            qliphoth,
            trumpet,
            panic,
            dead,
            endDay,
            story,
            closing
        }
        private static Process disRPCProcess;
        private static StreamWriter disStream;
        private static bool closed = false;//, started = false;
        

        public delegate IntPtr CreateClient();
        public delegate void Close(IntPtr client);
        public static string path;
        private static void log(params object[] o)
        {
            foreach(object ob in o)
                File.AppendAllText(path + "\\gay.txt", $"\n{ob}");
        }

        public static void presenceInit()
        {
            path = Path.GetDirectoryName(Uri.UnescapeDataString(new UriBuilder(Assembly.GetExecutingAssembly().CodeBase).Path));

            try
            {
                NamedPipeClientStream np = new NamedPipeClientStream(".", "discord-ipc-0", path);
                np.Connect();
                log(np.IsConnected);
                //PipeFrame pf = new PipeFrame(DiscordRPC.PayLoad.Opcode.Handshake, (new Handshake("1415850308315250698")).Serialize());
                //pf.WriteStream(np);
                //Thread.Sleep(10000);
                //pf.ReadStream(np);
                //File.AppendAllText(path + "\\gay.txt", $"\n{pf.Massage}");
            }
            catch (Exception e)
            {
                File.AppendAllText(path + "\\gay.txt", $"\n{e.Message}");
            }
            

            /*string path = Path.GetDirectoryName(Uri.UnescapeDataString(new UriBuilder(Assembly.GetExecutingAssembly().CodeBase).Path));
            if (!Directory.Exists(path))
            {
                File.AppendAllText(Directory.GetParent(path.Remove(path.Length - 8)) + "\\Error.txt", "\nDiscordPresenceMod: couldnt find the wrapper folder. try to reinstall mod or contact author");
                closed = true;
                return;
            }
            bool createWindow = true;
            string fileLogging = "false";
            try
            {
                if (!File.Exists(path + "\\config.xml"))
                {
                    lock (new object())
                    {
                        XmlDocument conf = new XmlDocument();
                        conf.AppendChild(conf.CreateXmlDeclaration("1.0", "UTF-8", null));
                        XmlElement settings = conf.CreateElement("configs");
                        conf.AppendChild(settings);
                        settings.AppendChild(conf.CreateComment("show console window of wrapper or dont"));
                        XmlElement temp = conf.CreateElement("showConsole");
                        temp.InnerText = "true";
                        settings.AppendChild(temp);
                        settings.AppendChild(conf.CreateComment("will logging to a file (if the console is enabled, it will leave an empty window)"));
                        temp = conf.CreateElement("fileLogger");
                        temp.InnerText = "false";
                        settings.AppendChild(temp);
                        conf.Save(path + "\\config.xml");
                    }
                }
                XmlDocument doc = new XmlDocument();
                doc.Load(path + "\\config.xml");
                bool.TryParse(doc.SelectSingleNode("configs/showConsole").InnerText, out createWindow);
                fileLogging = doc.SelectSingleNode("configs/fileLogger").InnerText;
            }
            catch (ObjectDisposedException) { }
            catch (Exception) {*//*broken xml(((*//*}
            disRPCProcess = new Process()
            {
                StartInfo = {
                    FileName = path+"\\Wrapper\\Wrapper.exe",
                    RedirectStandardInput = true,
                    UseShellExecute = false,
                    Arguments = path + "\\Wrapper " + fileLogging,
                    CreateNoWindow = !createWindow
                }
            };
            disRPCProcess.Start();
            disStream = disRPCProcess.StandardInput;
            SendInfo(Opcode.menu);*/
            //started = true;
        }
        public static void SendInfo(Opcode opcode, params object[] args)
        {
            if (closed) return;
            string mess = $"{(int)opcode}";
            foreach (object o in args) mess += $".{o}";
            try
            {
                disStream.WriteLine(mess);
            }
            catch (Exception e)
            {

            }
        }
        public static void State(string mess)
        {
            try
            {
                disStream.WriteLine(mess);
            }
            catch (Exception e)
            {

            }
        }
        public static void CloseTheWrapper()
        {
            SendInfo(Opcode.closing);
            disRPCProcess.Kill();
            disRPCProcess.Dispose();
        }
    }

    public class Harmony_Patch
    {
        public static Traverse[] storedFI = new Traverse[1];
        public Harmony_Patch()
        {
            HarmonyInstance harmonyInstance = HarmonyInstance.Create("Lobotomy.justnikocat.LCRichPresence");
            /*{ 
            harmonyInstance.Patch(
                typeof(GlobalGameManager).GetMethod("Start", AccessTools.all),
                new HarmonyMethod(typeof(Harmony_Patch).GetMethod("GlobalGameManager_Start")),
                null,
            null);

            harmonyInstance.Patch(
                typeof(GlobalGameManager).GetMethod("Update", AccessTools.all),
                null,
                new HarmonyMethod(typeof(Harmony_Patch).GetMethod("GlobalGameManager_Update")),
            null);

            harmonyInstance.Patch(
                typeof(GameManager).GetMethod("ReturnToTitle", AccessTools.all),
                new HarmonyMethod(typeof(Harmony_Patch).GetMethod("GameManager_ReturnToTitle")),
                null,
            null);

            harmonyInstance.Patch(
                typeof(EnergyController).GetMethod("OnStageStart", AccessTools.all),
                new HarmonyMethod(typeof(Harmony_Patch).GetMethod("EnergyController_OnStageStart")),
                null,
            null);

            harmonyInstance.Patch(
                typeof(EnergyModel).GetMethod("AddEnergy", AccessTools.all),
                null,
                new HarmonyMethod(typeof(Harmony_Patch).GetMethod("EnergyModel_AddEnergy")),
            null);

            harmonyInstance.Patch(
                typeof(DeployUI).GetMethod("Awake", AccessTools.all),
                null,
                new HarmonyMethod(typeof(Harmony_Patch).GetMethod("DeployUI_Awake")),
            null);
            }*/

            /*{
                harmonyInstance.Patch(
                    typeof(LoadingScreen).GetMethod(nameof(LoadingScreen.LoadTitleScene), AccessTools.all),
                    null,
                    new HarmonyMethod(typeof(Harmony_Patch).GetMethod("LoadingScreen_LoadTitleScene")),
                null);
                harmonyInstance.Patch(
                    typeof(DeployUI).GetMethod("Awake", AccessTools.all),
                    null,
                    new HarmonyMethod(typeof(Harmony_Patch).GetMethod("DeployUI_Awake")),
                null);
                harmonyInstance.Patch(
                    typeof(GameManager).GetMethod("StartGame", AccessTools.all),
                    null,
                    new HarmonyMethod(typeof(Harmony_Patch).GetMethod("GlobalGame_StartGame")),
                null);
                harmonyInstance.Patch(
                    typeof(EnergyModel).GetMethod(nameof(EnergyModel.AddEnergy), AccessTools.all),
                    null,
                    new HarmonyMethod(typeof(Harmony_Patch).GetMethod("EnergyModel_AddEnergy")),
                null);
                harmonyInstance.Patch(
                    typeof(EnergyModel).GetMethod(nameof(EnergyModel.SubEnergy), AccessTools.all),
                    null,
                    new HarmonyMethod(typeof(Harmony_Patch).GetMethod("EnergyModel_SubEnergy")),
                null);
                harmonyInstance.Patch(
                    typeof(CreatureOverloadManager).GetMethod(nameof(CreatureOverloadManager.AddOverloadGague), AccessTools.all),
                    null,
                    new HarmonyMethod(typeof(Harmony_Patch).GetMethod("CreatureOverloadManager_AddOverloadGague")),
                null);
                harmonyInstance.Patch(
                    typeof(BgmManager).GetMethod(nameof(BgmManager.SetBgm), AccessTools.all),
                    null,
                    new HarmonyMethod(typeof(Harmony_Patch).GetMethod("BgmManager_SetBgm")),
                null);
                harmonyInstance.Patch(
                    typeof(ResultScreen).GetMethod(nameof(ResultScreen.OnSuccessManagement), AccessTools.all),
                    null,
                    new HarmonyMethod(typeof(Harmony_Patch).GetMethod("ResultScreen_OnSuccessManagement")),
                null);
                harmonyInstance.Patch(
                    typeof(StoryUI).GetMethod("Command_background", AccessTools.all),
                    null,
                    new HarmonyMethod(typeof(Harmony_Patch).GetMethod("StoryUI_Command_background")),
                null);
                harmonyInstance.Patch(
                    typeof(StoryUI).GetMethod("LoadStory", AccessTools.all),
                    new HarmonyMethod(typeof(Harmony_Patch).GetMethod("StoryUI_LoadStory")),
                    null,
                null);
                harmonyInstance.Patch(
                    typeof(GlobalGameManager).GetMethod("OnApplicationQuit", AccessTools.all),
                    new HarmonyMethod(typeof(Harmony_Patch).GetMethod("GGG_OnApplicationQuit")),
                    null,
                null);
            }*/
            /*{
                storedFI[0] = Traverse.Create(CreatureOverloadManager.instance).Field("qliphothOverloadGauge");
                EventHooker evt = new EventHooker();
                Notice.instance.Observe("OnAgentDead", evt);
                Notice.instance.Observe("OnAgentPanic", evt);
                Notice.instance.Observe("OnAgentPanicReturn", evt);
            }*/

            PresenceController.presenceInit();

        }

        public static void LoadingScreen_LoadTitleScene()
        {
            PresenceController.SendInfo(PresenceController.Opcode.menu);
        }
        public static void DeployUI_Awake()
        {
            PresenceController.SendInfo(PresenceController.Opcode.deploy, 
                DeployUI.instance.Day+1, 
                MoneyModel.instance.money, 
                AgentManager.instance.GetAllAgentCount()
            );
        }
        public static void GlobalGame_StartGame()
        {
            PresenceController.SendInfo(PresenceController.Opcode.prepare, 
                CreatureOverloadManager.instance.qliphothOverloadMax, 
                StageTypeInfo.instnace.GetEnergyNeed(PlayerModel.instance.GetDay()), 
                AgentManager.instance.GetAgentList().Count
            );
        }
        public static void EnergyModel_AddEnergy()
        {
            PresenceController.SendInfo(PresenceController.Opcode.energy, EnergyModel.instance.GetEnergy());
        }
        public static void EnergyModel_SubEnergy()
        {
            PresenceController.SendInfo(PresenceController.Opcode.energy, EnergyModel.instance.GetEnergy());
        }
        public static void CreatureOverloadManager_AddOverloadGague()
        {
            PresenceController.SendInfo(PresenceController.Opcode.qliphoth, 
                storedFI[0].GetValue(), 
                CreatureOverloadManager.instance.GetQliphothOverloadLevel()
            );
        }
        public static void BgmManager_SetBgm(EmergencyLevel level)
        {
            PresenceController.SendInfo(PresenceController.Opcode.trumpet, level);
        }
        public static void ResultScreen_OnSuccessManagement()
        {
            PresenceController.SendInfo(PresenceController.Opcode.endDay,
                ResultScreen.instance.report.Rank.text,
                ResultScreen.instance.report.promoted.promoted,
                ResultScreen.instance.report.tortalLob.text
            );
        }
        public static void StoryUI_LoadStory(StoryUI __instance)
        {
            PresenceController.SendInfo(PresenceController.Opcode.story, __instance.dayCount.text.Remove(0,4));
        }
        public static void StoryUI_Command_background(StoryUI __instance)
        {
            PresenceController.SendInfo(PresenceController.Opcode.story, ((StoryScriptCommand_background)Traverse.Create(__instance).Field("_curCmd").GetValue()).src);
        }

        //public static void CreatureOverloadManager_ActivateOverload()

        public static void GGG_OnApplicationQuit()
        {
            PresenceController.CloseTheWrapper();
        }
    }


    class EventHooker:IObserver
    {
        public void OnNotice(string notice, params object[] obj)
        {
            if(notice == "OnAgentDead")
            {
                PresenceController.SendInfo(PresenceController.Opcode.dead);
            }
            else if(notice == "OnAgentPanic")
            {
                PresenceController.SendInfo(PresenceController.Opcode.panic, 1);
            }
            else if(notice == "OnAgentPanicReturn")
            {
                PresenceController.SendInfo(PresenceController.Opcode.panic, -1);
            }
        }
    }
}
