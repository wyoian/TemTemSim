using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTHelper
{
    public class Routine
    {
        public Routine()
        {
            wildtems = new List<WildTemConfig>();
            unset_default_action = WildTemConfig.Action.capturecommon;
            enable_nessla_healing = true;
            DeadToRevive = 2;
            OnlyCatchFirst = true;
            CaptureHealthPercent = .4m;
            nodoublethrow = false;
            required50s = 1;
            potentialDirections = new List<RunDirection>();
            knownColors = new List<Color>();
        }

        public string name { get; set; }
        public List<WildTemConfig> wildtems { get; set; }
        public bool keep_all { get; set; }
        public int required50s { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public Stats.stat_type? tv_type { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public Stats.stat_type? tv_type_2 { get; set; }
        public WildTemConfig.Action unset_default_action { get; set; }
        public bool enable_nessla_healing { get; set; }
        public List<RouteKeyPressEvent> runRoute { get; set; }
        public int DeadToRevive { get; set; }
        public decimal percentToHealAt { get; set; } = .2m;
        public bool OnlyCatchFirst { get; set; }
        public decimal CaptureHealthPercent { get; set; }
        public bool nodoublethrow { get; set; } = false;
        public bool freetemshaolin { get; set; } = false;
        public bool koish { get; set; } = false;
        public List<RunDirection> potentialDirections { get; set; }
        public List<Color> knownColors { get; set; }
        public bool ignore_enemy_image { get; set; } = false;
        public List<Guid> currentTeam { get; set; } = new List<Guid>();

        public override string ToString()
        {
            return this.name;
        }


        public bool isSaiPark
        {
            get
            {
                return this.name.ToLower().Contains("sai") || this.name.ToLower().Contains("safari");
            }
        }
    }
}
