using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ImageMagick;
using Newtonsoft.Json;
namespace TTHelper
{
    public class TTHelperConfig
    {
        public static readonly string OwnedPath = "OwnedTem.json";
        public static readonly string KnownEnemiesPath = "KnownEnemies.json";
        public static readonly string TeamPath = "Team.json";
        public static readonly string RoutinesPath = "Routines.json";
        public static readonly string SubConfigPath = "SubConfig.json";
        public static readonly string LifetimeCounter = "LifetimeCounter.json"; 
        public TTHelperConfig()
        {
            routines = new List<Routine>();
            rightLevelImages = new Dictionary<int, MagickImage>();
            knowntemtem = ReadTemtem2();
            knownTechniques = ReadTechniques2();
            
            //todo merge rematch + known enemies? 
            LoadTeam();

            known_enemies = ReadRematchTems();
            LoadRoutines();
            LoadTemImages();
            LoadLevelImages();
            LoadSubConfig();
            LoadLifetime();
            paused = false;
            last_seen_level = 35;
            ResetRunCounter();
            swapped_tem = new Dictionary<Guid, Guid>();
            tempswapuntilbattle = false;
        }
        public Dictionary<string, int> lifetime_counter { get; set; }
        [JsonIgnore]
        public Dictionary<string, int> run_counter { get; set; }

        public void ResetRunCounter()
        {
            run_counter = new Dictionary<string, int>();
            run_counter.Add("Total", 0);
            run_counter.Add("Kept 50s", 0);
            run_counter.Add("Released Tem", 0);
        }

        public List<Routine> routines { get; set; }
        public List<Guid> team_ids { get; set; }
        public List<TemTem> owned_tems { get; set; }
        public List<TemTem> known_enemies { get; set; }
        public List<TemTem> currentTeam { get; set; }
        public SubConfig sub_config { get; set; }
        [JsonIgnore]
        public int RunMinutes { get; set; }
        [JsonIgnore]
        public int AFKMinutes { get; set; }
        [JsonIgnore]
        public DateTime nextAFKTime { get; set; }
        [JsonIgnore]
        public DateTime time_started { get; set; }
        [JsonIgnore]
        public Routine currentRoutine { get; set; }
        [JsonIgnore]
        public bool paused { get; set; }
        [JsonIgnore]
        public int shinylowthrows { get; set; } = 0;
        [JsonIgnore]
        public ScreenFinder.screen current_screen { get; set; }
        [JsonIgnore]
        public List<TemTem> current_enemies { get; set; }
        [JsonIgnore]
        public Dictionary<string, TemTem> knowntemtem { get; set; }
        [JsonIgnore]
        public Dictionary<string, Technique> knownTechniques { get; set; }
        [JsonIgnore]
        public List<TemTem> knownEnemies { get; set; }
        [JsonIgnore]
        public Dictionary<int, MagickImage> rightLevelImages { get; set; }
        [JsonIgnore]
        public int last_seen_level { get; set; }
        [JsonIgnore]
        public System.Drawing.Color? minimap_bush_color { get; set; }
        [JsonIgnore]
        public bool tempswapuntilbattle { get; set; }
        [JsonIgnore]
        public Dictionary<Guid,Guid> swapped_tem { get; set; }

        

        public double? log_out_duration { get; set; }
        public double? log_out_timer { get; set; }
        public DateTime? NextLogOutTime { get; set; }
        public DateTime? NextLogInTime { get; set; }

        public DateTime? sub_until { get; set; }

        private Dictionary<string, TemTem> ReadTemtem()
        {
            string temfile = "TemTable.txt";
            string tvfile = "TemTVs.txt";
            List<string> lines = System.IO.File.ReadAllLines(temfile).ToList();
            TemTem currentt = new TemTem();
            Dictionary<string, TemTem> tems = new Dictionary<string, TemTem>();
            int counter = 0;
            foreach (string line in lines)
            {
                if (line.Contains("/tr"))
                {
                    tems.Add(currentt.name, currentt);
                    currentt = new TemTem();
                    counter = 0;
                    continue;
                }
                if (line.Contains("tbody") || string.IsNullOrEmpty(line) || line.Contains("<tr") || line.StartsWith("</td"))
                    continue;

                if (line.StartsWith("<td"))
                {
                    if (counter == 1)
                    {
                        //find the name
                        string titlestring = "title=\"";
                        int index = line.IndexOf(titlestring) + titlestring.Length;
                        int indexpost = line.IndexOf("\"", index);
                        string name = line.Substring(index, indexpost - index);
                        currentt.name = name;
                    }
                    else if (counter == 2 || counter == 3)
                    {
                        if (line.Contains("colspan"))//1 typer
                        {
                            counter++;
                        }
                        string titlestring = "title=\"";
                        int index = line.IndexOf(titlestring) + titlestring.Length;
                        int indexpost = line.IndexOf("\"", index);
                        string type = line.Substring(index, indexpost - index).Split(' ')[0];
                        if (type == "Temtem")
                        {
                            //unknown
                            counter++;
                            continue;
                        }
                        TemTem.temtype hardtype = (TemTem.temtype)Enum.Parse(typeof(TemTem.temtype), type);
                        if (counter == 2)
                            currentt.type1 = hardtype;
                        else
                            currentt.type2 = hardtype;

                    }
                    else
                    {
                        if (line.Contains("data-sort"))
                            continue;
                        int value = int.Parse(line.Substring(4));
                        switch (counter)
                        {
                            case 0:
                                {
                                    currentt.number = value;
                                    break;
                                }
                            case 4:
                                {
                                    currentt.base_stats.HP = value;
                                    break;
                                }
                            case 5:
                                {
                                    currentt.base_stats.STA = value;
                                    break;
                                }
                            case 6:
                                {
                                    currentt.base_stats.SPD = value;
                                    break;
                                }
                            case 7:
                                {
                                    currentt.base_stats.ATK = value;
                                    break;
                                }
                            case 8:
                                {
                                    currentt.base_stats.DEF = value;
                                    break;
                                }
                            case 9:
                                {
                                    currentt.base_stats.SPATK = value;
                                    break;
                                }
                            case 10:
                                {
                                    currentt.base_stats.SPDEF = value;
                                    break;
                                }
                        }
                    }
                    counter++;
                }
            }

            lines = System.IO.File.ReadAllLines(tvfile).ToList();
            string currentName = "";
            counter = 0;
            foreach (string line in lines)
            {
                if (line.Contains("/tr"))
                {
                    counter = 0;
                }
                if (line.Contains("tbody") || string.IsNullOrEmpty(line) || line.Contains("<tr") || line.StartsWith("</td"))
                    continue;

                if (line.StartsWith("<td"))
                {
                    if (counter == 1)
                    {
                        //find the name
                        string titlestring = "title=\"";
                        int index = line.IndexOf(titlestring) + titlestring.Length;
                        int indexpost = line.IndexOf("\"", index);
                        currentName = line.Substring(index, indexpost - index);
                    }
                    if (line.Contains("+"))
                    {
                        string rest = line.Substring(4).Replace(",", "").Replace(" +", "+");
                        //detect reversed?
                        if (rest.StartsWith("+"))
                        {
                            rest = rest.Replace("+", " +").Trim();
                            List<string> bits = rest.Split(' ').ToList();
                            rest = "";
                            for (int i = 0; i < bits.Count; i += 2)
                            {
                                rest += bits[i + 1] + bits[i] + " ";
                            }
                            rest = rest.Trim();
                        }
                        string[] tvs = rest.Split(' ');
                        foreach (string tv in tvs)
                        {
                            string tv3 = tv.Trim().Split('+')[0];
                            int value = int.Parse(tv.Split('+')[1]);
                            switch (tv3)
                            {
                                case "STA":
                                    {
                                        tems[currentName].TVs.Add(Stats.stat_type.STA);
                                        break;
                                    }
                                case "ATK":
                                    {
                                        tems[currentName].TVs.Add(Stats.stat_type.ATK);
                                        break;
                                    }
                                case "SPD":
                                    {
                                        tems[currentName].TVs.Add(Stats.stat_type.SPD);
                                        break;
                                    }
                                case "SPATK":
                                    {
                                        tems[currentName].TVs.Add(Stats.stat_type.SPATK);
                                        break;
                                    }
                                case "HP":
                                    {
                                        tems[currentName].TVs.Add(Stats.stat_type.HP);
                                        break;
                                    }
                                case "SPDEF":
                                    {
                                        tems[currentName].TVs.Add(Stats.stat_type.SPDEF);
                                        break;
                                    }
                                case "DEF":
                                    {
                                        tems[currentName].TVs.Add(Stats.stat_type.DEF);
                                        break;
                                    }

                            }

                        }
                    }
                    counter++;
                }

            }
            return tems;
        }

        private Dictionary<string, TemTem> ReadTemtem2()
        {
            string temfile = "TemTable2.txt";
            string tvfile = "TemTVs2.txt";
            string catchFile = "TemCatchRate.txt";
            List<string> lines = System.IO.File.ReadAllLines(temfile).ToList();
            TemTem currentt = new TemTem();
            Dictionary<string, TemTem> tems = new Dictionary<string, TemTem>();
            int counter = 0;
            foreach (string line in lines)
            {
                if (line.Contains("<th"))
                    continue;
                if (line.Contains("/tr") && !string.IsNullOrEmpty(currentt.name))
                {
                    tems.Add(currentt.name, currentt);
                    currentt = new TemTem();
                    counter = 0;
                    continue;
                }
                if (line.Contains("tbody") || string.IsNullOrEmpty(line) || line.Contains("<tr") || line.StartsWith("</td"))
                    continue;

                if (line.StartsWith("<td"))
                {
                    if (counter == 1)
                    {
                        //find the name
                        string titlestring = "title=\"";
                        int index = line.IndexOf(titlestring) + titlestring.Length;
                        int indexpost = line.IndexOf("\"", index);
                        string name = line.Substring(index, indexpost - index);
                        currentt.name = name;
                    }
                    else if (counter == 2 || counter == 3)
                    {
                        if (line.Contains("colspan"))//1 typer
                        {
                            counter++;
                        }
                        string titlestring = "title=\"";
                        int index = line.IndexOf(titlestring) + titlestring.Length;
                        int indexpost = line.IndexOf("\"", index);
                        string type = line.Substring(index, indexpost - index).Split(' ')[0];
                        if (type == "Temtem")
                        {
                            //unknown
                            counter++;
                            continue;
                        }
                        TemTem.temtype hardtype = (TemTem.temtype)Enum.Parse(typeof(TemTem.temtype), type);
                        if (counter == 2)
                            currentt.type1 = hardtype;
                        else
                            currentt.type2 = hardtype;

                    }
                    else
                    {
                        if (line.Contains("data-sort"))
                            continue;
                        int value = int.Parse(line.Replace("#","").Substring(4));
                        switch (counter)
                        {
                            case 0:
                                {
                                    currentt.number = value;
                                    break;
                                }
                            case 4:
                                {
                                    currentt.base_stats.HP = value;
                                    break;
                                }
                            case 5:
                                {
                                    currentt.base_stats.STA = value;
                                    break;
                                }
                            case 6:
                                {
                                    currentt.base_stats.SPD = value;
                                    break;
                                }
                            case 7:
                                {
                                    currentt.base_stats.ATK = value;
                                    break;
                                }
                            case 8:
                                {
                                    currentt.base_stats.DEF = value;
                                    break;
                                }
                            case 9:
                                {
                                    currentt.base_stats.SPATK = value;
                                    break;
                                }
                            case 10:
                                {
                                    currentt.base_stats.SPDEF = value;
                                    break;
                                }
                            case 11:
                                {
                                    //sum check?
                                    if(currentt.base_stats.ATK+currentt.base_stats.DEF
                                        +currentt.base_stats.HP+currentt.base_stats.SPATK
                                        +currentt.base_stats.SPD+currentt.base_stats.SPDEF
                                        +currentt.base_stats.STA != value)
                                    {

                                    }
                                    break;
                                }
                        }
                    }
                    counter++;
                }
            }

            lines = System.IO.File.ReadAllLines(tvfile).ToList();
            string currentName = "";
            counter = 0;
            foreach (string line in lines)
            {
                if (line.Contains("/tr"))
                {
                    counter = 0;
                }
                if (line.Contains("tbody") || string.IsNullOrEmpty(line) || line.Contains("<tr") || line.StartsWith("</td"))
                    continue;

                if (line.StartsWith("<td"))
                {
                    if (counter == 1)
                    {
                        //find the name
                        string titlestring = "title=\"";
                        int index = line.IndexOf(titlestring) + titlestring.Length;
                        int indexpost = line.IndexOf("\"", index);
                        currentName = line.Substring(index, indexpost - index);
                    }
                    if (line.Contains("+"))
                    {
                        string rest = line.Substring(4).Replace(",", "").Replace(" +", "+");
                        //detect reversed?
                        if (rest.StartsWith("+"))
                        {
                            rest = rest.Replace("+", " +").Trim();
                            List<string> bits = rest.Split(' ').ToList();
                            rest = "";
                            for (int i = 0; i < bits.Count; i += 2)
                            {
                                rest += bits[i + 1] + bits[i] + " ";
                            }
                            rest = rest.Trim();
                        }
                        string[] tvs = rest.Split(' ');
                        foreach (string tv in tvs)
                        {
                            string tv3 = tv.Trim().Split('+')[0];
                            int value = int.Parse(tv.Split('+')[1]);
                            switch (tv3)
                            {
                                case "STA":
                                    {
                                        tems[currentName].TVs.Add(Stats.stat_type.STA);
                                        break;
                                    }
                                case "ATK":
                                    {
                                        tems[currentName].TVs.Add(Stats.stat_type.ATK);
                                        break;
                                    }
                                case "SPD":
                                    {
                                        tems[currentName].TVs.Add(Stats.stat_type.SPD);
                                        break;
                                    }
                                case "SPATK":
                                    {
                                        tems[currentName].TVs.Add(Stats.stat_type.SPATK);
                                        break;
                                    }
                                case "HP":
                                    {
                                        tems[currentName].TVs.Add(Stats.stat_type.HP);
                                        break;
                                    }
                                case "SPDEF":
                                    {
                                        tems[currentName].TVs.Add(Stats.stat_type.SPDEF);
                                        break;
                                    }
                                case "DEF":
                                    {
                                        tems[currentName].TVs.Add(Stats.stat_type.DEF);
                                        break;
                                    }

                            }

                        }
                    }
                    counter++;
                }

            }

            lines = System.IO.File.ReadAllLines(catchFile).ToList();
            currentName = "";
            counter = 0;
            foreach (string line in lines)
            {
                if (line.Contains("/tr"))
                {
                    counter = 0;
                }
                if (line.Contains("tbody") || string.IsNullOrEmpty(line) || line.Contains("<tr") || line.StartsWith("</td"))
                    continue;

                if (line.StartsWith("<td"))
                {
                    if (counter == 1)
                    {
                        //find the name
                        string titlestring = "title=\"";
                        int index = line.IndexOf(titlestring) + titlestring.Length;
                        int indexpost = line.IndexOf("\"", index);
                        currentName = line.Substring(index, indexpost - index);
                    }
                    else if (counter == 3 || counter == 4)
                    {
                        string titlestring = "value=\"";
                        int index = line.IndexOf(titlestring) + titlestring.Length;
                        int indexpost = line.IndexOf("\"", index);
                        string catchrate = line.Substring(index, indexpost - index);
                        if(catchrate.Contains("href"))
                        {
                            counter++;
                            continue;
                        }
                        tems[currentName].CatchRate = Convert.ToInt32(catchrate);
                    }
                    counter++;
                }

            }

            return tems;
        }

        private List<TemTem> ReadRematchTems()
        {
            string temfile = "rematch.txt";
            List<string> lines = System.IO.File.ReadAllLines(temfile).ToList();
            TemTem currentt = new TemTem();
            List<TemTem> tems = new List<TemTem>();
            int counter = 0;
            foreach (string line in lines)
            {
                if (line.Contains("<th"))
                    continue;

                if(line.Contains("temtemPortrait background"))
                {
                    if(!string.IsNullOrEmpty(currentt.name))
                    {
                        tems.Add(currentt);
                        currentt = new TemTem();
                        counter = 0;
                    }


                    //name
                    string titlestring = "title=\"";
                    int index = line.IndexOf(titlestring) + titlestring.Length;
                    int indexpost = line.IndexOf("\"", index);
                    string name = line.Substring(index, indexpost - index);
                    if(name.Contains("("))
                    {
                        //handling variable digital bs 
                        name = name.Substring(0, name.IndexOf('(')).Trim();
                    }
                    currentt = knowntemtem[name].copy();

                }
                else if(line.Contains("vertical-align:middle"))
                {
                    //item 
                    string titlestring = "title=\"";
                    int index = line.IndexOf(titlestring) + titlestring.Length;
                    int indexpost = line.IndexOf("\"", index);
                    string name = line.Substring(index, indexpost - index);
                    currentt.Gear = name;
                }
                else if(line.Contains("height:4em;"))
                {
                    if(counter == 0 )
                    {
                        string titlestring = "title=\"";
                        int index = line.IndexOf(titlestring) + titlestring.Length;
                        int indexpost = line.IndexOf("\"", index);
                        string name = line.Substring(index, indexpost - index);
                        currentt.trait = name;
                        counter++;
                    }
                    else if(counter == 1)
                    {

                    }
                    
                }
                else if(line.Contains("rowspan=\"2\""))
                {
                    //moves!
                    string titlestring = "title=\"";
                    int index = line.IndexOf(titlestring) + titlestring.Length;
                    int indexpost = line.IndexOf("\"", index);
                    string name = line.Substring(index, indexpost - index);
                    currentt.moves.Add(knownTechniques[name]);
                }
                else if(line.Contains("TVs"))
                {
                    counter = 10;
                }
                else if(counter>=10 && counter <=16 && line.StartsWith("<td"))
                {
                    string num = line.Substring(line.LastIndexOf('>')+1);
                    int value = int.Parse(num);
                    switch (counter++)
                    {
                        case 10:
                            {
                                currentt.TV_trained[Stats.stat_type.HP] = value;
                                currentt.FillSvs(50);
                                break;
                            }
                        case 11:
                            {
                                currentt.TV_trained[Stats.stat_type.STA] = value;
                                break;
                            }
                        case 12:
                            {
                                currentt.TV_trained[Stats.stat_type.SPD] = value;
                                break;
                            }
                        case 13:
                            {
                                currentt.TV_trained[Stats.stat_type.ATK] = value;
                                break;
                            }
                        case 14:
                            {
                                currentt.TV_trained[Stats.stat_type.DEF] = value;
                                break;
                            }
                        case 15:
                            {
                                currentt.TV_trained[Stats.stat_type.SPATK] = value;
                                break;
                            }
                        case 16:
                            {
                                currentt.TV_trained[Stats.stat_type.SPDEF] = value;
                                currentt.level = 100;
                                currentt.FillInCurrentStats(50);
                                break;
                            }
                    }
                }
            }
            tems.Add(currentt);
            return tems;
        }

        private Dictionary<string, Technique> ReadTechniques()
        {
            Dictionary<string, Technique> ret = new Dictionary<string, Technique>();
            string temfile = "TemTechniques.txt";
            List<string> lines = System.IO.File.ReadAllLines(temfile).ToList();
            Technique currentmove = new Technique();
            int counter = 0;
            foreach (string line in lines)
            {
                if (line.StartsWith("<td"))
                {
                    if (counter < 3 || counter == 6)
                    {
                        string titlestring = "title=\"";
                        int index = line.IndexOf(titlestring) + titlestring.Length;
                        int indexpost = line.IndexOf("\"", index);
                        string title = line.Substring(index, indexpost - index);
                        switch (counter)
                        {
                            case 0:
                                {
                                    currentmove.name = title;
                                    break;
                                }
                            case 1:
                                {
                                    currentmove.movetype = (TemTem.temtype)Enum.Parse(typeof(TemTem.temtype), title.Split(' ')[0]);
                                    break;
                                }
                            case 2:
                                {
                                    currentmove.move_class = (Technique.MoveClass)Enum.Parse(typeof(Technique.MoveClass), title);
                                    break;
                                }
                            case 6:
                                {
                                    currentmove.priority = int.Parse(title.Split('_')[0]);
                                    break;
                                }
                        }
                    }
                    else
                    {

                        int index = line.IndexOf(">") + 1;
                        string value = line.Substring(index);
                        int number = 0;
                        if (value == "-")
                        {

                        }
                        else
                            number = int.Parse(value);
                        switch (counter)
                        {
                            case 3:
                                {
                                    currentmove.dmg = number;
                                    if(currentmove.dmg == 0)
                                    {
                                        if (currentmove.name == "Cozy Net" || currentmove.name == "Crystal Deluge" || currentmove.name == "Jinxed Whisper" || currentmove.name == "Narcoleptic Hit" ||
                                            currentmove.name == "Haito Uchi" || currentmove.name == "Hypnosis" || currentmove.name == "Lullaby" || currentmove.name== "Slow Down")
                                        {
                                            currentmove.status_effect1 = Technique.StatusEffect.asleep;
                                            currentmove.status_1_turns = 2;
                                        }
                                        if (currentmove.name == "Cold Breeze" || currentmove.name == "Cold Geyser" || currentmove.name == "Ice Shuriken" || currentmove.name == "Iced Stalactite" ||
                                            currentmove.name == "Tsunami" || currentmove.name == "Waterjet" || currentmove.name == "Winter Call")
                                        {
                                            currentmove.status_effect1 = Technique.StatusEffect.just_cold;
                                            currentmove.status_1_turns = 3;
                                        }
                                        if (currentmove.name == "Blue Screen")
                                        {
                                            currentmove.status_effect1 = Technique.StatusEffect.frozen;
                                            currentmove.status_1_turns = 2;
                                        }
                                        if (currentmove.name == "Cozy Net" )
                                        {
                                            currentmove.status_1_turns = 2;
                                            currentmove.status_effect2 = Technique.StatusEffect.trapped;
                                            currentmove.status_2_turns = 3;
                                        }
                                        if (currentmove.name == "Cage" || currentmove.name == "Chains Hit" || currentmove.name == "Electromagnetism"
                                            || currentmove.name == "Gust" || currentmove.name == "Hallucination" || currentmove.name == "Outgrowth"
                                            || currentmove.name == "Paralyzing Poison" || currentmove.name == "Slime" || currentmove.name == "Petrify"
                                            || currentmove.name == "Quartz Dirt" || currentmove.name == "Resin Trap")
                                        {
                                            currentmove.status_effect1 = Technique.StatusEffect.trapped;
                                            currentmove.status_1_turns = 2;
                                        }
                                    }
                                    break;
                                }
                            case 4:
                                {
                                    currentmove.stam = number;
                                    break;
                                }
                            case 5:
                                {
                                    currentmove.hold = number;
                                    break;
                                }
                        }
                    }

                    counter++;

                }
                if (line.Contains("/tr"))
                {
                    ret.Add(currentmove.name, currentmove);
                    currentmove = new Technique();
                    counter = 0;
                    continue;
                }
                if (line.Contains("tbody") || string.IsNullOrEmpty(line) || line.StartsWith("</td"))
                    continue;
            }
            return ret;
        }

        private Dictionary<string, Technique> ReadTechniques2()
        {
            Dictionary<string, Technique> ret = new Dictionary<string, Technique>();
            string temfile = "TemTechniques2.txt";
            List<string> lines = System.IO.File.ReadAllLines(temfile).ToList();
            Technique currentmove = new Technique();
            int counter = 0;
            foreach (string line in lines)
            {
                
                if(currentmove.name=="Zen Meditation")
                {

                }

                if (line.StartsWith("<td"))
                {
                    if (counter < 3 || counter == 6)
                    {
                        string titlestring = "title=\"";
                        int index = line.IndexOf(titlestring) + titlestring.Length;
                        int indexpost = line.IndexOf("\"", index);
                        string title = line.Substring(index, indexpost - index);
                        switch (counter)
                        {
                            case 0:
                                {
                                    currentmove.name = title;
                                    break;
                                }
                            case 1:
                                {
                                    currentmove.movetype = (TemTem.temtype)Enum.Parse(typeof(TemTem.temtype), title.Split(' ')[0]);
                                    break;
                                }
                            case 2:
                                {
                                    currentmove.move_class = (Technique.MoveClass)Enum.Parse(typeof(Technique.MoveClass), title);
                                    break;
                                }
                            case 6:
                                {
                                    currentmove.priority = int.Parse(title.Split('_')[0]);
                                    break;
                                }
                        }
                    }
                    else
                    {

                        int index = line.IndexOf(">") + 1;
                        string value = line.Substring(index);
                        int number = 0;
                        if (counter == 7)
                        {
                            if(string.IsNullOrEmpty(value))
                            {

                            }
                            if (value.Contains("<"))
                                value = value.Substring(0, value.IndexOf("<"));
                            //targetting
                            currentmove.target_type = (Technique.TargetType)Enum.Parse(typeof(Technique.TargetType), value.Replace(" ", ""));

                        }
                        else
                        {


                            if (value == "-")
                            {

                            }
                            else
                                number = int.Parse(value);
                            switch (counter)
                            {
                                case 3:
                                    {
                                        currentmove.dmg = number;
                                        if (currentmove.dmg == 0)
                                        {
                                            if (currentmove.name == "Cozy Net" || currentmove.name == "Crystal Deluge" || currentmove.name == "Jinxed Whisper" || currentmove.name == "Narcoleptic Hit" ||
                                                currentmove.name == "Haito Uchi" || currentmove.name == "Hypnosis" || currentmove.name == "Lullaby" || currentmove.name == "Slow Down")
                                            {
                                                currentmove.status_effect1 = Technique.StatusEffect.asleep;
                                                currentmove.status_1_turns = 2;
                                            }
                                            if (currentmove.name == "Cold Breeze" || currentmove.name == "Cold Geyser" || currentmove.name == "Ice Shuriken" || currentmove.name == "Iced Stalactite" ||
                                                currentmove.name == "Tsunami" || currentmove.name == "Waterjet" || currentmove.name == "Winter Call")
                                            {
                                                currentmove.status_effect1 = Technique.StatusEffect.just_cold;
                                                currentmove.status_1_turns = 3;
                                            }
                                            if (currentmove.name == "Blue Screen")
                                            {
                                                currentmove.status_effect1 = Technique.StatusEffect.frozen;
                                                currentmove.status_1_turns = 2;
                                            }
                                            if (currentmove.name == "Cozy Net")
                                            {
                                                currentmove.status_1_turns = 2;
                                                currentmove.status_effect2 = Technique.StatusEffect.trapped;
                                                currentmove.status_2_turns = 3;
                                            }
                                            if (currentmove.name == "Cage" || currentmove.name == "Chains Hit" || currentmove.name == "Electromagnetism"
                                                || currentmove.name == "Gust" || currentmove.name == "Hallucination" || currentmove.name == "Outgrowth"
                                                || currentmove.name == "Paralyzing Poison" || currentmove.name == "Slime" || currentmove.name == "Petrify"
                                                || currentmove.name == "Quartz Dirt" || currentmove.name == "Resin Trap")
                                            {
                                                currentmove.status_effect1 = Technique.StatusEffect.trapped;
                                                currentmove.status_1_turns = 2;
                                            }
                                        }
                                        break;
                                    }
                                case 4:
                                    {
                                        currentmove.stam = number;
                                        break;
                                    }
                                case 5:
                                    {
                                        currentmove.hold = number;
                                        break;
                                    }
                            }
                        }
                    }

                    counter++;

                }
                if (line.Contains("/tr") && !string.IsNullOrWhiteSpace(currentmove.name))
                {
                    ret.Add(currentmove.name, currentmove);
                    currentmove = new Technique();
                    counter = 0;
                    continue;
                }
                if (line.Contains("tbody") || string.IsNullOrEmpty(line) || line.StartsWith("</td"))
                    continue;
            }
            return ret;
        }

        public void SaveTeam()
        {
            string stringset = JsonConvert.SerializeObject(team_ids, new JsonSerializerSettings()
            {
                Formatting = Formatting.Indented,
                //TypeNameHandling = TypeNameHandling.Objects,
                //TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full,
            });
            System.IO.File.WriteAllText(TeamPath, stringset);
            owned_tems = owned_tems.GroupBy(p => p.id).Select(p => p.First()).ToList();
            stringset = JsonConvert.SerializeObject(owned_tems, new JsonSerializerSettings()
            {
                Formatting = Formatting.Indented,
                //TypeNameHandling = TypeNameHandling.Objects,
                //TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full,
            });
            System.IO.File.WriteAllText(OwnedPath, stringset);
            //stringset = JsonConvert.SerializeObject(known_enemies, new JsonSerializerSettings()
            //{
            //    Formatting = Formatting.Indented,
            //    //TypeNameHandling = TypeNameHandling.Objects,
            //    //TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full,
            //});
            //System.IO.File.WriteAllText(KnownEnemiesPath, stringset);
        }

        public void LoadTeam()
        {
            if (System.IO.File.Exists(OwnedPath))
            {
                string stringset = System.IO.File.ReadAllText(TeamPath);
                team_ids = JsonConvert.DeserializeObject<List<Guid>>(stringset, new JsonSerializerSettings()
                {
                    Formatting = Formatting.Indented,
                    TypeNameHandling = TypeNameHandling.Objects,
                    //TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full,
                });
                stringset = System.IO.File.ReadAllText(OwnedPath);
                owned_tems = JsonConvert.DeserializeObject<List<TemTem>>(stringset, new JsonSerializerSettings()
                {
                    Formatting = Formatting.Indented,
                    TypeNameHandling = TypeNameHandling.Objects,
                    //TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full,
                });
                
                currentTeam = new List<TemTem>();
                foreach (Guid g in team_ids)
                {
                    currentTeam.Add(owned_tems.FirstOrDefault(p => p.id == g));
                }
            }
            else
            {
                currentTeam = new List<TemTem>();
                team_ids = new List<Guid>();
                owned_tems = new List<TemTem>();
                
            }
            //if(System.IO.File.Exists(KnownEnemiesPath))
            //{
            //    string stringset = System.IO.File.ReadAllText(KnownEnemiesPath);
            //    known_enemies = JsonConvert.DeserializeObject<List<TemTem>>(stringset, new JsonSerializerSettings()
            //    {
            //        Formatting = Formatting.Indented,
            //        TypeNameHandling = TypeNameHandling.Objects,
            //        //TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full,
            //    });
            //}
            //else
            //{
            //    known_enemies = new List<TemTem>();
            //}
        }

        public void SaveRoutines()
        {
            string stringset = JsonConvert.SerializeObject(routines, new JsonSerializerSettings()
            {
                Formatting = Formatting.Indented,
                //TypeNameHandling = TypeNameHandling.Objects,
                //TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full,
            });
            System.IO.File.WriteAllText(RoutinesPath, stringset);
        }

        public void LoadRoutines()
        {
            if (System.IO.File.Exists(RoutinesPath))
            {
                string stringset = System.IO.File.ReadAllText(RoutinesPath);
                routines = JsonConvert.DeserializeObject<List<Routine>>(stringset, new JsonSerializerSettings()
                {
                    Formatting = Formatting.Indented,
                    TypeNameHandling = TypeNameHandling.Objects,
                    //TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full,
                });
                //SaveRoutines();
            }
            else
            {
                routines = new List<Routine>();
                Routine route = new Routine()
                {
                    name = "TV attack/spd",
                    keep_all = false,
                    tv_type = Stats.stat_type.ATK,
                    tv_type_2 = Stats.stat_type.SPD,

                };
                routines.Add(route);
                Routine route2 = new Routine()
                {
                    keep_all = true,
                    name = "Normal Capture Test",
                };
                WildTemConfig wtc = new WildTemConfig()
                {
                    temtem = knowntemtem["Banapi"],
                    action = WildTemConfig.Action.capturecommon,
                };
                WildTemConfig wtc2 = new WildTemConfig()
                {
                    temtem = knowntemtem["Raiber"],
                    action = WildTemConfig.Action.capturecommon,
                };
                WildTemConfig wtc3 = new WildTemConfig()
                {
                    temtem = knowntemtem["Pewki"],
                    action = WildTemConfig.Action.evrun,

                };
                route2.wildtems.Add(wtc);
                route2.wildtems.Add(wtc2);
                route2.wildtems.Add(wtc3);
                routines.Add(route2);
                SaveRoutines();
            }
        }

        public void SaveSubConfig()
        {
            string stringset = JsonConvert.SerializeObject(sub_config, new JsonSerializerSettings()
            {
                Formatting = Formatting.Indented,
                //TypeNameHandling = TypeNameHandling.Objects,
                //TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full,
            });
            System.IO.File.WriteAllText(SubConfigPath, stringset);
        }

        public void LoadSubConfig()
        {
            if (System.IO.File.Exists(SubConfigPath))
            {
                string stringset = System.IO.File.ReadAllText(SubConfigPath);
                sub_config = JsonConvert.DeserializeObject<SubConfig>(stringset, new JsonSerializerSettings()
                {
                    Formatting = Formatting.Indented,
                    TypeNameHandling = TypeNameHandling.Objects,
                    //TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full,
                });
            }
            else
            {
                sub_config = new SubConfig()
                {
                    has_tem_vial = true,
                    tem_vial_location = 1,
                };
            }
        }

        public void SaveLifetime()
        {
            string stringset = JsonConvert.SerializeObject(lifetime_counter, new JsonSerializerSettings()
            {
                Formatting = Formatting.Indented,
                //TypeNameHandling = TypeNameHandling.Objects,
                //TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full,
            });
            System.IO.File.WriteAllText(LifetimeCounter, stringset);
        }

        public void LoadLifetime()
        {
            if (System.IO.File.Exists(LifetimeCounter))
            {
                string stringset = System.IO.File.ReadAllText(LifetimeCounter);
                lifetime_counter = JsonConvert.DeserializeObject<Dictionary<string, int>>(stringset, new JsonSerializerSettings()
                {
                    Formatting = Formatting.Indented,
                    TypeNameHandling = TypeNameHandling.Objects,
                    //TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full,
                });
            }
            else
            {
                lifetime_counter = new Dictionary<string, int>();
            }
        }

        public void LoadTemImages()
        {
            //List<TemTem> remove = new List<TemTem>();
            foreach (TemTem t in knowntemtem.Values)
            {

                if (System.IO.File.Exists(t.GetImagePathLeft()))
                {
                    t.image_left = new TemTemImage();
                    t.image_left.image = new MagickImage();
                    t.image_left.image.Read(t.GetImagePathLeft());
                }
                else
                {

                }
                if (System.IO.File.Exists(t.GetImagePathRight()))
                {
                    t.image_right = new TemTemImage();
                    t.image_right.image = new MagickImage();
                    t.image_right.image.Read(t.GetImagePathRight());
                }
                else
                {

                }
            }
        }

        public void SaveTemImages()
        {
            //List<TemTem> remove = new List<TemTem>();
            foreach (TemTem t in knowntemtem.Values)
            {
                if (t.image_left != null && t.image_left.need_save)
                {
                    t.image_left.need_save = false;
                    t.image_left.image.Write(t.GetImagePathLeft());
                }
                if (t.image_right != null && t.image_right.need_save)
                {
                    t.image_right.need_save = false;
                    t.image_right.image.Write(t.GetImagePathRight());
                }
            }
        }

        public void LoadLevelImages()
        {
            for (int i = 0; i <= 100; i++)
            {
                //string leftp = "Images/Left/" + i+".png";
                string rightp = "Images/" + i + ".png";

                if (System.IO.File.Exists(rightp))
                {
                    rightLevelImages.Add(i, new MagickImage());
                    rightLevelImages[i].Read(rightp);
                }
            }
        }
        public void SaveLevelImage(MagickImage img, int level)
        {
            //string leftp = "Images/Left/" + i+".png";
            string rightp = "Images/" + level + ".png";

            img.Write(rightp);
            if (!rightLevelImages.ContainsKey(level))
                rightLevelImages.Add(level, img);
            else
                rightLevelImages[level] = img;
        }

        public void LoggingInSetTimers(Random r)
        {
            if (!this.log_out_timer.HasValue || !this.log_out_duration.HasValue || this.log_out_timer < 1 || this.log_out_duration < .3d)
            {
                Debug.WriteLine("Not Logging in/out");
                return;
            }
                

            double added = r.Next(-30, 30) / 60d;
            double hoursIn = this.log_out_timer.Value + added;
            double hoursOut = this.log_out_duration.Value * (hoursIn / this.log_out_timer.Value);   // ratio
            Debug.WriteLine("Logging in for :" + hoursIn + " hours. Then out for : " + hoursOut);
            this.NextLogOutTime = DateTime.Now.AddHours(hoursIn);
            this.NextLogInTime = this.NextLogOutTime.Value.AddHours(hoursOut);

            //double minhours = 2;
            //double maxhours = 6.8d;
            //int difference = (int)((maxhours - minhours) * 100);
            //int added = r.Next(2, difference);
            //double realhours = minhours + added / 100d;
            //double hoursOut = realhours / this.log_out_timer.Value * this.log_out_duration;
            //Debug.WriteLine("Logging in for :" + realhours + " hours. Then out for : " + hoursOut);
            //this.NextLogOutTime = DateTime.Now.AddHours(realhours);
            //this.NextLogInTime = this.NextLogOutTime.Value.AddHours(hoursOut);
        }

    }

    public class SubConfig
    {
        public int tem_vial_location { get; set; }
        public int smoke_bomb_location { get; set; }
        public int scent_location { get; set; }
        public bool has_tem_vial { get; set; }
        public ulong owner_discord_id { get; set; }
        public int temcards_left { get; set; }
        public TurnAction.SubAction last_card_used { get; set; }
        public int tem_release_goal { get; set; } = 0;
        public int last_long_release { get; set; } = 0;
        public string last_routine_name { get; set; } = "";

        public Color KoishLowerTail { get; set; }
        public bool learned_lower { get; set; }
        public Color KoishMiddleTail { get; set; }
        public bool learned_middle { get; set; }
        public Color KoishUpperTail { get; set; }
        public bool learned_upper { get; set; }

        [JsonIgnore]
        public DateTime last_koish_time { get; set; } = DateTime.Now;
        [JsonIgnore]
        public bool koish_learn_discord { get; set; } = false;
        public TemTem.temtype KoishType { get; set; }

        public DateTime koish_last_gotten { get; set; }
        
    }

}
