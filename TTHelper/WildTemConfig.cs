using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTHelper
{
    public class WildTemConfig
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public Action action { get; set; }
        public TemTem temtem { get; set; }
        public int minLevel { get; set; } = 0;
        public int avgLevel { get; set; } = 0;
        public int maxLevel { get; set; } = 0;

        public enum Action
        {
            nothing = -50,
            evrun = -30,
            superrun = -31,
            capturecommon = 1,
            capturerare=2,
            capturerareplus = 3,
            capturerareplusplus = 4,
            //capturesafari = 4,
            evkill = 20,
            
        }
    }
}
