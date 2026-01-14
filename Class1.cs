using DiscordRPC;
using DiscordRPC.PayLoad;
using GameStatusUI;
using Harmony;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Xml;

namespace testlogs
{
    /*class Debug
    {
        public static void Log(string path, string message)
        {
            File.AppendAllText(path+"\\Error.txt", "Probably broken stream, message: " + message + "\n");
        }
    }*/
    public class PresenceController
    {
        public static PresenceController _instance;
        public GameInfo GI;
        public static DiscordRPC.LogTools.ILogger logger;
        private ConThings client;
        private System.Threading.Timer RPCupdater;

        public void InstantUpdate()
        {
            RPCupdater.Change(0, 5000);
        }

        public bool presenceInit()
        {
            string path = Path.GetDirectoryName(Uri.UnescapeDataString(new UriBuilder(Assembly.GetExecutingAssembly().CodeBase).Path));
            if (!File.Exists(path + "\\warp\\NativeNamedPipe.dll"))
            {
                File.AppendAllText(Directory.GetParent(path.Remove(path.Length - 8)) + "\\Error.txt", "\nDiscordPresenceMod: couldnt find the Native file. try to reinstall mod or contact author");
                return false;
            }
            GI = new GameInfo();
            GI.previousGrade.Path = path+"\\warp";
            DiscordRPC.LogTools.ILogger log = null;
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
                        settings.AppendChild(conf.CreateComment("creates logger file"));
                        XmlElement temp = conf.CreateElement("logging");
                        temp.InnerText = "false";
                        settings.AppendChild(temp);
                        settings.AppendChild(conf.CreateComment("level of logging. 0 - trace(all); 1 - info(main information); 2 - warnings; 3 - errors"));
                        temp = conf.CreateElement("level");
                        temp.InnerText = "0";
                        settings.AppendChild(temp);
                        conf.Save(path + "\\config.xml");
                    }
                }
                XmlDocument doc = new XmlDocument();
                doc.Load(path + "\\config.xml");
                if (bool.Parse(doc.SelectSingleNode("configs/logging").InnerText))
                    log = new DiscordRPC.LogTools.FileLogger(path + "\\Logs.txt", (DiscordRPC.LogTools.LogLevel)int.Parse(doc.SelectSingleNode("configs/level").InnerText));
            }
            catch (ObjectDisposedException) { }
            catch (Exception){/*broken xml(((*/}

            client = new ConThings(path + "\\warp\\NativeNamedPipe.dll", log);
            logger = client.Logger;
            RPCupdater = new System.Threading.Timer(new System.Threading.TimerCallback(Execute), null, 8000, 5000);
            if(!client.Initialize()) return false;
            //started = true;
            client.SetPrefence(new Activity()
            {
                assets = new DiscordRPC.PayLoad.Assets()
                {
                    LargeImage = "fish"
                },
                details = "starting",
                timeSteps = new TimeSteps(0)
            });
            return true;
        }
        public void Execute(object bj)
        {
            GI.Update();
            if (GI.prevPrefence.Equals(GI.curPrefence)) return;
            if (GI.curPrefence == null) return;
            client.SetPrefence(GI.curPrefence);
            GI.prevPrefence = GI.curPrefence.Clone();
        }
        public void Close()
        {
            client.Dispose();
            _instance = null;
        }
    }
    public class GameInfo
    {
        private int _scene = 0;
        public int
            allAgents, deployMoney = 0,
            panicAgents = 0, deadAgents = 0, agentsOnMission = 1,
            currDay, 
            currEnergy = 0, maxEnergy, 
            currQliphoth = 0, maxQliphoth, qliphothLevel = 1;
        public string currTrumpet = "NORMAL", storyBG = "AngelaBackground", cutsceneDay;
        public bool endOfTheDay = false;
        public Activity curPrefence = new Activity(), prevPrefence = new Activity();
        public PreviousDay previousGrade = new PreviousDay();
        public static Dictionary<string, string> backgrounds = new Dictionary<string, string>()
        {
            {"AngelaBackground","Story_Angela_BG.png"},
            {"binahBK","Story_Binah_BG.png"},
            {"binahCG","BinahBackground.png"},
            {"hokmaBK","Story_Hokma_BG.png"},
            {"hokmaBeach","Story_Hokma_2_BG.png"},
            {"chesedBK","Story_Chesed_BG.png"},
            {"geburaBK","Story_Gebura_BG.png"},
            {"hodBK","Story_Hod_BG.png"},
            {"malkuthBK","Story_Malkuth_BG.png"},
            {"netzachBK","Story_Netzach_BG.png"},
            {"tipherethBK","Story_Tiphereth_BG.png"},
            {"tiphereth_bk","Story_Tiphereth_2_BG.png"},
            {"yesodBK","Story_Yesod_BG.png"},
            {"ketherBK1","Story_Keter_BG.png"},
            {"ketherBK2","Story_Keter_2_BG.png"},
            {"ketherBK3","Story_Keter_3_BG.png"},
            {"ketherBK4","Story_Keter_4_BG.png"},
            {"ketherBK5","Story_Keter_5_BG.png"},
        // 6 more unexpected(by me) bg
        // im not if it is (just guessing with given variables)
            //{"officeBK","ControlTeamBackground.png"},
            //{"warehouseBK_2","Story__BG.png"},
            {"carmenBK1","Story_Carmen_BG.png"},
            //{"carmenBK2","Story_Daat_BG.png"},
            //{"smokeWarBK","Story__BG.png"},
            //{"day49_Ending","Story_Outskirts_BG.png"},

            
            {"BlackCG",""}
        };

        public static string[] romanNums = {"I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X"};
        public int Scene
        {
            get => _scene;
            set
            {
                if(value != _scene)
                {
                    if(value < 2 || 4 < value)
                    curPrefence.timeSteps.Start = 69;
                    _scene = value;
                }
            }
        }
        public string Trumpet
        {
            set
            {
                if (value == "NORMAL")
                {
                    if (endOfTheDay) endOfTheDay = false;
                    else Scene = 2;
                }
                else
                {
                    Scene = 3;
                    PresenceController._instance.InstantUpdate();
                }
                currTrumpet = value;
            }
        }
        public int AliveAgents
        {
            get
            {
                return agentsOnMission - panicAgents - deadAgents;
            }
        }

        public void UpdatePrev()
        {
            previousGrade.day = currDay;
            previousGrade.deadAgents = deadAgents;
            if (previousGrade.Path != null) previousGrade.UpdateXml();
        }
        public void ResetScene()
        {
            panicAgents = 0;
            deadAgents = 0;
            currEnergy = 0;
            currQliphoth = 0;
            qliphothLevel = 1;
        }

        public void Update()
        {
            switch (Scene)
            {
                case 0: //menu
                    curPrefence.assets.LargeImage = "default";
                    curPrefence.details = "staring into menu";
                    curPrefence.state = null;
                    return;
                case 1: //deploy
                    curPrefence.assets.LargeImage = "default";
                    curPrefence.details = FormatForRPC($"Day: {currDay}",
                                                        $"Agents: {allAgents} [{deployMoney} LOBSs]");
                    if (previousGrade.imported && previousGrade.day == currDay - 1)
                        curPrefence.state = FormatForRPC($"Grade: {previousGrade.grade}",
                                                        $"Agents: {previousGrade.promoted}/{previousGrade.deadAgents} (promoted/died)",
                                                        $"{previousGrade.lobRecieved} LOBs recieved");
                    return;
                case 2: //game
                    curPrefence.assets.LargeImage = "default";
                    curPrefence.details = FormatForRPC($"Day: {currDay}",
                                                        $"Agents on mission {AliveAgents}");
                    curPrefence.state = FormatForRPC($"Enkephalin [{currEnergy}/{maxEnergy}]",
                                                        $"Qliphoth {romanNums[qliphothLevel-1]} [{currQliphoth}/{maxQliphoth}]");
                    return;
                case 3: //trumpet
                    curPrefence.assets.LargeImage = "firstedgy";
                    if (currTrumpet == "LEVEL2") curPrefence.assets.LargeImage = "secondedgy";
                    else if (currTrumpet == "LEVEL3") curPrefence.assets.LargeImage = "thirddedgy";
                    curPrefence.details = FormatForRPC($"Day: {currDay}",
                                                        $"Agents {AliveAgents}/{panicAgents}/{deadAgents} (alive/panic/dead)");
                    curPrefence.state = FormatForRPC($"Enkephalin [{currEnergy}/{maxEnergy}]",
                                                        $"Qliphoth {qliphothLevel} [{currQliphoth}/{maxQliphoth}]");
                    return;
                case 4: //endDay
                    curPrefence.details = $"End of the Day {currDay}";
                    curPrefence.state = FormatForRPC($"Rank: {previousGrade.grade}",
                                                        $"Agents promoted: {previousGrade.promoted},ㅤdied: {previousGrade.deadAgents}",
                                                        $"LOBs recieved: {previousGrade.lobRecieved}");
                    return;
                case 5: //story
                    curPrefence.assets.LargeImage = ProcessURL(storyBG);
                    //curPrefence.details = "Talking with";
                    curPrefence.details = "Day "+cutsceneDay;
                    curPrefence.state = null;
                    return;
            }

        }
        public string ProcessURL(string source)
        {
            string bk = "Story_Angela_BG.png";
            backgrounds.TryGetValue(source, out bk);
            if (bk == "") return "defa";
            return "https://lobotomycorporation.wiki.gg/images/" + bk;
        }

        public string FormatForRPC(params string[] obj)
        {
            int line = 25;
            StringBuilder sb = new StringBuilder("");
            for(int i = 0; i < obj.Length-1; i++)
            {
                sb.Append(obj[i]);
                sb.Append('ㅤ', Math.Max(line - obj[i].Length, 0) + (int)(obj[i].Length/2.34f));
            }
            sb.Append(obj.Last());
            return sb.ToString();
        }
    }
    public class PreviousDay
    {
        //idk how to comment this class
        //i just wrote this mess and forget ab it
        public int day = 1;
        public string grade = "S";
        public int promoted = 0, deadAgents = 0, lobRecieved = 0;
        public bool imported;
        private object l_xml = new object();

        private string _path;
        public string Path
        {
            set
            {
                if (!Directory.Exists(value))
                {
                    imported = false;
                }
                else
                {
                    _path = value + "\\previousDay.xml";
                    try { ReadOrCreate(_path); }
                    catch (Exception e) { Console.WriteLine(e.Message); }
                }
            }
            get
            {
                if (!File.Exists(_path))
                    return null;
                return "";
            }
        }

        private void ReadOrCreate(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                imported = false;
            }
            if (File.Exists(path))
            {
                try
                {
                    lock (l_xml)
                    {
                        XmlDocument doc = new XmlDocument();
                        doc.LoadXml(File.ReadAllText(path));
                        XmlNode prevDay = doc.SelectSingleNode("previousDay");
                        int.TryParse(prevDay.SelectSingleNode("day").InnerText, out day);
                        grade = prevDay.SelectSingleNode("grade").InnerText;
                        int.TryParse(prevDay.SelectSingleNode("promoted").InnerText, out promoted);
                        int.TryParse(prevDay.SelectSingleNode("deadAgents").InnerText, out deadAgents);
                        int.TryParse(prevDay.SelectSingleNode("lobs").InnerText, out lobRecieved);
                        imported = true;
                    }
                }
                catch (Exception)
                {
                    File.Delete(path);
                    CreateANewXml();
                    imported = false;
                }
            }
            else
            {
                CreateANewXml();
                imported = false;
            }
        }
        private void CreateANewXml()
        {
            lock (l_xml)
            {
                XmlDocument doc = new XmlDocument();
                doc.AppendChild(doc.CreateXmlDeclaration("1.0", "UTF-8", null));
                XmlElement prevDay = doc.CreateElement("previousDay");
                doc.AppendChild(prevDay);
                prevDay.AppendChild(doc.CreateComment("info about your last finished day"));
                AddEl(doc, prevDay, "day", day.ToString());
                AddEl(doc, prevDay, "grade", grade);
                AddEl(doc, prevDay, "promoted", promoted.ToString());
                AddEl(doc, prevDay, "deadAgents", deadAgents.ToString());
                AddEl(doc, prevDay, "lobs", lobRecieved.ToString());//, "amount of LOB recieved for previous day");
                doc.Save(_path);
            }
        }

        private static void AddEl(XmlDocument doc, XmlElement root, string name, string value, string comm = null)
        {
            if (comm != null) root.AppendChild(doc.CreateComment(comm));
            XmlElement temp = doc.CreateElement(name);
            temp.InnerText = value;
            root.AppendChild(temp);
        }

        public void UpdateXml()
        {
            lock (l_xml)
            {
                try
                {
                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml(File.ReadAllText(_path));
                    XmlElement prevDay = doc.CreateElement("previousDay");
                    prevDay.AppendChild(doc.CreateComment("info about your last finished day"));
                    AddEl(doc, prevDay, "day", day.ToString());
                    AddEl(doc, prevDay, "grade", grade);
                    AddEl(doc, prevDay, "promoted", promoted.ToString());
                    AddEl(doc, prevDay, "deadAgents", deadAgents.ToString());
                    AddEl(doc, prevDay, "lobs", lobRecieved.ToString());
                    doc.ReplaceChild(prevDay, doc.SelectSingleNode("previousDay"));
                    doc.Save(_path);
                }
                catch (Exception e)
                {
                    File.AppendAllText(_path.Remove(_path.Length - 11) + "err.txt", $"{e.Message} \n {e.GetType().FullName} \n");
                    CreateANewXml();
                }
                imported = true;
            }
        }
    }

    public class Harmony_Patch
    {
        public static Traverse[] storedFI = new Traverse[2];
        public Harmony_Patch()
        {
            PresenceController._instance = new PresenceController();
            if (!PresenceController._instance.presenceInit()) { PresenceController._instance.Close(); return; }
            HarmonyInstance harmonyInstance = HarmonyInstance.Create("Lobotomy.justnikocat.LCRichPresence");

            #region Patching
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
            #endregion

            #region Hooks
            storedFI[0] = Traverse.Create(CreatureOverloadManager.instance).Field("qliphothOverloadGauge");
            Notice.instance.Observe("OnAgentDead", new EventHooker() { EventHookerDelegate = () => PresenceController._instance.GI.deadAgents++ });
            Notice.instance.Observe("OnAgentPanic", new EventHooker() { EventHookerDelegate = () => PresenceController._instance.GI.panicAgents += 1 });
            Notice.instance.Observe("OnAgentPanicReturn", new EventHooker() { EventHookerDelegate = () => PresenceController._instance.GI.panicAgents -= 1 });
            #endregion
        }

        #region Patches
        public static void LoadingScreen_LoadTitleScene()
        {
            PresenceController._instance.GI.Scene = 0;
        }
        public static void DeployUI_Awake()
        {
            PresenceController._instance.GI.ResetScene();
            PresenceController._instance.GI.Scene = 1;
            PresenceController._instance.GI.currDay = DeployUI.instance.Day + 1;
            PresenceController._instance.GI.allAgents = AgentManager.instance.GetAllAgentCount();
            PresenceController._instance.GI.deployMoney = MoneyModel.instance.money;
        }
        public static void GlobalGame_StartGame()
        { 
            PresenceController._instance.GI.Scene = 2;
            PresenceController._instance.GI.maxQliphoth = CreatureOverloadManager.instance.qliphothOverloadMax;
            PresenceController._instance.GI.maxEnergy = (int)StageTypeInfo.instnace.GetEnergyNeed(PlayerModel.instance.GetDay());
            PresenceController._instance.GI.agentsOnMission = AgentManager.instance.GetAgentList().Count;
        }
        public static void EnergyModel_AddEnergy()
        {
            PresenceController._instance.GI.currEnergy = (int)EnergyModel.instance.GetEnergy();
        }
        public static void EnergyModel_SubEnergy()
        {
            PresenceController._instance.GI.currEnergy = (int)EnergyModel.instance.GetEnergy();
        }
        public static void CreatureOverloadManager_AddOverloadGague()
        {
            PresenceController._instance.GI.currQliphoth = (int)storedFI[0].GetValue();
            PresenceController._instance.GI.qliphothLevel = CreatureOverloadManager.instance.GetQliphothOverloadLevel();
        }
        public static void BgmManager_SetBgm(EmergencyLevel level)
        {
            PresenceController._instance.GI.Trumpet = level.ToString();
        }
        public static void ResultScreen_OnSuccessManagement()
        {
            PresenceController._instance.GI.endOfTheDay = true;
            PresenceController._instance.GI.Scene = 4;
            PresenceController._instance.GI.previousGrade.grade = ResultScreen.instance.report.Rank.text;
            PresenceController._instance.GI.previousGrade.promoted = ResultScreen.instance.report.promoted.promoted;
            PresenceController._instance.GI.previousGrade.lobRecieved = int.Parse(ResultScreen.instance.report.tortalLob.text);
            PresenceController._instance.GI.UpdatePrev();
            PresenceController._instance.InstantUpdate();
        }
        public static void StoryUI_LoadStory(StoryUI __instance)
        {
            storedFI[1] = Traverse.Create(__instance).Field("_curCmd");
            PresenceController._instance.GI.storyBG = "AngelaBackground";
            PresenceController._instance.GI.cutsceneDay = __instance.dayCount.text.Remove(0, 4);
            PresenceController._instance.GI.Scene = 5;
        }
        public static void StoryUI_Command_background()
        {
            PresenceController._instance.GI.storyBG = ((StoryScriptCommand_background)storedFI[1].GetValue()).src;
            PresenceController._instance.GI.Scene = 5;
        }

        //public static void CreatureOverloadManager_ActivateOverload()

        public static void GGG_OnApplicationQuit()
        {
            PresenceController._instance.Close();
        }
        #endregion
    }
    class EventHooker:IObserver
    {
        public Action EventHookerDelegate;
        public void OnNotice(string notice, params object[] obj)
        {
            EventHookerDelegate();
        }
    }
}
