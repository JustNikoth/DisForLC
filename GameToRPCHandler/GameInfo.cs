using DisForLС.PayLoad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DisForLС.GTRPCH
{
    public class GameInfo
    {
        private short _scene = 0;
        public int
            allAgents, deployMoney = 0,
            panicAgents = 0, deadAgents = 0, agentsOnMission = 1,
            currDay,
            currEnergy = 0, maxEnergy,
            currQliphoth = 0, maxQliphoth, qliphothLevel = 1;
        public string currTrumpet = "NORMAL", storyBG = "AngelaBackground", cutsceneDay;
        public bool endOfTheDay = false;
        public Activity newPrefence = new Activity(), oldPrefence = new Activity();
        public PreviousDay previousGrade = new PreviousDay();
        public static Dictionary<string, string> backgrounds = new Dictionary<string, string>()
        {
            {"AngelaBackground","Story_Angela_BG.png"},
            {"binahBK","Story_Binah_BG.png"},
            {"binahCG","BinahBackground.png"},
            {"hokmaBK","Story_Hokma_BG.png"},
            {"hokmaBeach","Story_Outskirts_BG.png"},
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
            //{"ketherBK5","Story_Keter_5_BG.png"},//spoilers
            //{"officeBK",""}, //not founded
            //{"smokeWarBK","Story__BG.png"}, //spoilers
            {"warehouseBK_2","Story_Tiphereth_2_BG.png"},
            {"carmenBK1","Story_Carmen_BG.png"},
            {"carmenBK2","Story_Carmen_BG.png"},
            //{"day49_Ending",""}, //spoilers

            
            {"BlackCG",""}
        };

        // for overloading
        public static string[] romanNums = { "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X" };
        public short Scene
        {
            get => _scene;
            set
            {
                if (value != _scene)
                {
                    // restarting the timer if it is new day/menu/story
                    if (value < 2 || 4 < value)
                        //this value dont do anything xD
                        newPrefence.timeSteps.Start = 69;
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
                    //make sure to not overwrite ending scene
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

        /// <summary>
        /// Updating info about the last successful day
        /// </summary>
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

        /// <summary>
        /// Changing and updating scenes
        /// </summary>
        public void Update()
        {
            switch (Scene)
            {
                case 0: //menu
                    newPrefence.assets.LargeImage = "default";
                    newPrefence.details = "staring into menu";
                    newPrefence.state = null;
                    return;
                case 1: //deploy
                    newPrefence.assets.LargeImage = "default";
                    newPrefence.details = FormatForRPC($"Day: {currDay}",
                                                        $"Agents: {allAgents} [{deployMoney} LOBSs]");
                    if (previousGrade.imported && previousGrade.day == currDay - 1)
                        newPrefence.state = FormatForRPC($"Grade: {previousGrade.grade}",
                                                        $"Agents: {previousGrade.promoted}/{previousGrade.deadAgents} (promoted/died)",
                                                        $"{previousGrade.lobRecieved} LOBs recieved");
                    return;
                case 2: //game
                    newPrefence.assets.LargeImage = "default";
                    newPrefence.details = FormatForRPC($"Day: {currDay}",
                                                        $"Agents on mission {AliveAgents}");
                    newPrefence.state = FormatForRPC($"Enkephalin [{currEnergy}/{maxEnergy}]",
                                                        $"Qliphoth {romanNums[qliphothLevel - 1]} [{currQliphoth}/{maxQliphoth}]");
                    return;
                case 3: //trumpet
                    newPrefence.assets.LargeImage = "firstedgy";
                    if (currTrumpet == "LEVEL2") newPrefence.assets.LargeImage = "secondedgy";
                    else if (currTrumpet == "LEVEL3") newPrefence.assets.LargeImage = "thirddedgy";
                    newPrefence.details = FormatForRPC($"Day: {currDay}",
                                                        $"Agents {AliveAgents}/{panicAgents}/{deadAgents} (alive/panic/dead)");
                    newPrefence.state = FormatForRPC($"Enkephalin [{currEnergy}/{maxEnergy}]",
                                                        $"Qliphoth {qliphothLevel} [{currQliphoth}/{maxQliphoth}]");
                    return;
                case 4: //endDay
                    newPrefence.details = $"End of the Day {currDay}";
                    newPrefence.state = FormatForRPC($"Rank: {previousGrade.grade}",
                                                        $"Agents promoted: {previousGrade.promoted},ㅤdied: {previousGrade.deadAgents}",
                                                        $"LOBs recieved: {previousGrade.lobRecieved}");
                    return;
                case 5: //story
                    newPrefence.assets.LargeImage = ProcessURL(storyBG);
                    //curPrefence.details = "Talking with";
                    newPrefence.details = "Day " + cutsceneDay;
                    newPrefence.state = null;
                    return;
            }

        }

        /// <summary>
        /// Loads background images
        /// </summary>
        public string ProcessURL(string source)
        {
            if (source == "officeBK") return "https://tiphereth.zasz.su/static/assets/lc/story_cg/officeBK.png";
            if (source == "smokeWarBK") return "https://static.wikia.nocookie.net/lobotomycorp/images/d/d9/SmokeWarBK-resources.assets-2010.png/revision/latest/scale-to-width-down/1000?cb=20190617123314&path-prefix=ru";
            string bk = "Story_Angela_BG.png";
            backgrounds.TryGetValue(source, out bk);
            if (bk == "") return "defa";
            return "https://lobotomycorporation.wiki.gg/images/" + bk;
        }

        /// <summary>
        /// If on an one line more than 25+ sumbols, rpc will do line break.
        /// This method formating list (each element for line)
        /// </summary>
        public string FormatForRPC(params string[] obj)
        {
            int line = 25;
            StringBuilder sb = new StringBuilder("");
            for (int i = 0; i < obj.Length - 1; i++)
            {
                sb.Append(obj[i]);
                sb.Append('ㅤ', Math.Max(line - obj[i].Length, 0) + (int)(obj[i].Length / 2.34f));
            }
            sb.Append(obj.Last());
            return sb.ToString();
        }
    }
}
