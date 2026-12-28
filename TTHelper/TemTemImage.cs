using ImageMagick;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTHelper
{
    public class TemTemImage
    {
        [JsonIgnore]
        public MagickImage image { get; set; }
        [JsonIgnore]
        public bool need_save { get; set; }
    }
}
