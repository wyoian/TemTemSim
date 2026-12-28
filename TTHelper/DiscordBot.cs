using System.Collections.Generic;
using System.Diagnostics;

namespace TTHelper
{
    // Stand-in for the real Discord bot, which isn't in this repo because it had private info in it.
    // Nothing gets sent, messages just go to the debug output.
    public class DiscordBot
    {
        public ulong owner_id { get; set; }
        public List<string> UnProcessedMessages { get; set; } = new List<string>();

        public DiscordBot(ulong owner)
        {
            owner_id = owner;
        }

        public void SendMessage(string message)
        {
            Debug.WriteLine(message);
        }

        public void SendImage(string path, string message)
        {
            Debug.WriteLine(message + " (" + path + ")");
        }
    }
}