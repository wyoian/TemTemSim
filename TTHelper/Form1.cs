using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using MouseKeyboardActivityMonitor;
using MouseKeyboardActivityMonitor.WinApi;
using System.Media;
using ImageMagick;
using WindowsInput;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Drawing.Imaging;


namespace TTHelper
{
    public partial class Form1 : Form
    {
        public TTHelperConfig helper;

        Color lastc;

        bool pausekeyhit = false;
        bool recording = false;
        public List<RouteKeyPressEvent> recordingroute;
        private MouseKeyboardActivityMonitor.KeyboardHookListener keyboardListener;
        private static Graphics graphics = null;
        private static IntPtr hdc = IntPtr.Zero;
        private static IntPtr dstHdc = IntPtr.Zero;
        private Random rand = new Random();
        private DiscordBot discord;
        private readonly string TemTemExeLocation = @"D:\Games\Steam\steamapps\common\Temtem\Temtem.exe";
        public Point pointkoishbobber = new Point(959, 860);
        public Point pointkoishbobber2 = new Point(959, 984);
        public Color colorkoishbobberred = Color.FromArgb(255, 230, 25, 53);//  Color.FromArgb(255, 238,21,48);
        private FixedSizedQueue<DateTime> lastactions = new FixedSizedQueue<DateTime>()
        {
            Limit = 10,
        };

        public DateTime last_card_used { get; set; } = DateTime.Now;
        public bool variable_card_use { get; set; } = false;
        private FixedSizedQueue<List<TurnAction>> lastturnactions = new FixedSizedQueue<List<TurnAction>>()
        {
            Limit = 3,
        };
        Point PMinimapCenter;
        List<RunDirection> potentialDirections = new List<RunDirection>();
        int HandleBattleCounter = 0;

        [DllImport("user32.dll")]
        internal static extern uint SendInput(uint nInputs, [MarshalAs(UnmanagedType.LPArray), In] INPUT[] pInputs, int cbSize);

        internal struct INPUT
        {
            public UInt32 Type;
            public MOUSEKEYBDHARDWAREINPUT Data;
        }

        [StructLayout(LayoutKind.Explicit)]
        internal struct MOUSEKEYBDHARDWAREINPUT
        {
            [FieldOffset(0)]
            public MOUSEINPUT Mouse;
        }

        internal struct MOUSEINPUT
        {
            public Int32 X;
            public Int32 Y;
            public UInt32 MouseData;
            public UInt32 Flags;
            public UInt32 Time;
            public IntPtr ExtraInfo;
        }
        [DllImport("user32.dll")]
        static extern bool ClientToScreen(IntPtr hWnd, ref Point lpPoint);

        [DllImport("user32.dll")]
        public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll")]
        static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey, byte bAlpha, uint dwFlags);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        static extern bool GetCursorPos(ref Point lpPoint);

        [DllImport("user32.dll")]
        static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("gdi32.dll", CharSet = CharSet.Auto, SetLastError = true, ExactSpelling = true)]
        public static extern int BitBlt(IntPtr hDC, int x, int y, int nWidth, int nHeight, IntPtr hSrcDC, int xSrc, int ySrc, int dwRop);

        [DllImport("dwmapi.dll")]
        public static extern void DwmExtendFrameIntoClientArea(IntPtr hWnd, ref int[] pMargins);

        [DllImport("user32.dll", EntryPoint = "FindWindow")]
        private static extern IntPtr FindWindow(string lp1, string lp2);

        [DllImport("user32.dll", ExactSpelling = true, CharSet = CharSet.Auto)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        public const UInt32 SWP_NOSIZE = 0x0001;
        public const UInt32 SWP_NOMOVE = 0x0002;
        public const UInt32 TOPMOST_FLAGS = SWP_NOMOVE | SWP_NOSIZE;
        public static IntPtr HWND_TOPMOST = new IntPtr(-1);

        public Form1()
        {
            helper = new TTHelperConfig();
            discord = new DiscordBot(helper.sub_config.owner_discord_id);
            //Point pleft = new Point(1748, 154);old further alway
            //Point pup = new Point(1765, 138);
            //Point pright = new Point(1780, 154);
            //Point pdown = new Point(1765, 171);
            //PMinimapCenter = new Point(1765, 154);


            #region directions
            PMinimapCenter = new Point(1764, 154);

            #endregion
            #region commentedshit
            //RunColorLoop();

            //InGameLoop();
            //findNonDeadTem();

            //Bitmap pokename = GetNameImageLeft();
            //MagickImage img = new MagickImage(pokename);
            //img.Negate();
            //pokename = img.ToBitmap();
            //pokename.Save("Test2.jpg", System.Drawing.Imaging.ImageFormat.Jpeg);
            //using (var api = OcrApi.Create())
            //{

            //    api.Init(Languages.English );

            //    string plainText = api.GetTextFromImage(pokename);


            //    pokename = GetNameImageRight();
            //    plainText = api.GetTextFromImage(pokename);
            //}


            //AutoOcr ocr = new AutoOcr();
            //AdvancedOcr ocr2 = new AdvancedOcr()
            //{
            //    AcceptedOcrCharacters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz",
            //};
            //OcrResult result = ocr2.Read(pokename);

            //result = ocr2.Read(pokename);


            //GetNameImageLeft();



            #endregion


            keyboardListener = new KeyboardHookListener(new GlobalHooker());
            keyboardListener.Enabled = true;
            keyboardListener.KeyDown += KeyboardListener_KeyDown;
            keyboardListener.KeyUp += KeyboardListener_KeyUp;
            InitializeComponent();
            RebindTemTemLists();
            RebindRoutines();
            RebindTeam();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(1, 1);
            this.txtTemVial.Text = helper.sub_config.tem_vial_location.ToString();
            this.txtDiscord.Text = helper.sub_config.owner_discord_id.ToString();
            this.txtSmoke.Text = helper.sub_config.smoke_bomb_location.ToString();
            this.txtScent.Text = helper.sub_config.scent_location.ToString();

            this.txtReleaseGoal.Text = helper.sub_config.tem_release_goal.ToString();
            this.txtTemCards.Text = helper.sub_config.temcards_left.ToString();
            if (!string.IsNullOrEmpty(helper.sub_config.last_routine_name))
            {
                Routine match = helper.routines.FirstOrDefault(p => p.name == helper.sub_config.last_routine_name);
                if (match != null)
                    this.ddlCurrentRoutine.SelectedItem = match;
            }
            btnSaveChanges.Enabled = false;
            BackgroundWorker lifeworker = new BackgroundWorker();
            lifeworker.DoWork += InGameLoop;
            lifeworker.RunWorkerAsync();

            //Testing region
            #region testing
            //var typ =  GetKoishType(new DateTime(2022, 11, 28));
            //typ = GetKoishType(new DateTime(2022, 12, 4));
            //typ = GetKoishType(new DateTime(2022, 12, 5));
            //typ = GetKoishType(new DateTime(2023, 2, 20));
            //List<TemTem> enemies = new List<TemTem>();
            //enemies.Add(this.helper.knowntemtem.FirstOrDefault(p => p.Key == "Osukai").Value.copy());
            //enemies.Add(this.helper.knowntemtem.FirstOrDefault(p => p.Key == "Osukai").Value.copy());
            //enemies.FirstOrDefault().level = 67;
            //enemies.Last().level = 67;

            ////TemTem shao1 = enemies.FirstOrDefault();
            ////shao1.current_health_percent = .335m;
            ////shao1.CatchRate = 100;
            ////double catchrate = shao1.GetCatchRate(TemTem.CardType.TemCard, 1.5 * 1.5, 1.1, 1);

            //Routine r = helper.routines.FirstOrDefault(p => p.name.Contains("Osuk"));

            //helper.currentRoutine = r;
            //HandleCurrentBattle(enemies);

            #endregion

            this.Show();
        }

        public List<RunDirection> GetKnownDirections()
        {
            List<RunDirection> ret = new List<RunDirection>();
            Point pleft = new Point(1750, 154);//new closer
            Point pup = new Point(1764, 140);
            Point pright = new Point(1778, 154);
            Point pdown = new Point(1764, 168);
            ret.Add(new RunDirection()
            {
                key1 = WindowsInput.Native.VirtualKeyCode.UP,
                p1 = pup,
                direction = RunDirection.Direction.N
            });
            ret.Add(new RunDirection()
            {
                key1 = WindowsInput.Native.VirtualKeyCode.LEFT,
                p1 = pleft,
                direction = RunDirection.Direction.W
            });
            ret.Add(new RunDirection()
            {
                key1 = WindowsInput.Native.VirtualKeyCode.RIGHT,
                p1 = pright,
                direction = RunDirection.Direction.E,
            });
            ret.Add(new RunDirection()
            {
                key1 = WindowsInput.Native.VirtualKeyCode.DOWN,
                p1 = pdown,
                direction = RunDirection.Direction.S,
            });
            ret.Add(new RunDirection()
            {
                key1 = WindowsInput.Native.VirtualKeyCode.UP,
                key2 = WindowsInput.Native.VirtualKeyCode.RIGHT,
                p1 = new Point(pright.X, pup.Y),
                direction = RunDirection.Direction.NE
            });
            ret.Add(new RunDirection()
            {
                key1 = WindowsInput.Native.VirtualKeyCode.UP,
                key2 = WindowsInput.Native.VirtualKeyCode.LEFT,
                p1 = new Point(pleft.X, pup.Y),
                direction = RunDirection.Direction.NW,

            });
            ret.Add(new RunDirection()
            {
                key1 = WindowsInput.Native.VirtualKeyCode.DOWN,
                key2 = WindowsInput.Native.VirtualKeyCode.RIGHT,
                p1 = new Point(pright.X, pdown.Y),
                direction = RunDirection.Direction.SE,
            });
            ret.Add(new RunDirection()
            {
                key1 = WindowsInput.Native.VirtualKeyCode.DOWN,
                key2 = WindowsInput.Native.VirtualKeyCode.LEFT,
                p1 = new Point(pleft.X, pdown.Y),
                direction = RunDirection.Direction.SW,
            });
            return ret;
        }

        public void RebindTeam(bool needinvoke = false)
        {
            StringBuilder sb = new StringBuilder();

            foreach (TemTem t in helper.currentTeam)
            {
                sb.AppendLine(t.name + " - " + (t.dead ? "Dead" : "Alive"));
            }
            if (needinvoke)
                txtTeamStatus.Invoke((MethodInvoker)delegate
                {
                    txtTeamStatus.Text = sb.ToString();

                });
            else
                txtTeamStatus.Text = sb.ToString();
        }

        public void RebindTemTemLists()
        {
            ddlRight.DataSource = helper.knowntemtem.Values.OrderBy(p => p.name).ToList();
            ddlRight.DisplayMember = "name";
            ddlRight.ValueMember = "name";
            ddlRight.SelectedIndex = -1;
            ddlLeft.DataSource = helper.knowntemtem.Values.OrderBy(p => p.name).ToList();
            ddlLeft.DisplayMember = "name";
            ddlLeft.ValueMember = "name";
            ddlLeft.SelectedIndex = -1;
        }

        public bool isActive(bool dodiscord = true)
        {
            if (dodiscord)
                ProcessDiscordMessages();
            return helper.currentRoutine != null && !helper.paused;
        }

        public void ProcessDiscordMessages(string manual = "")
        {
            if (discord.UnProcessedMessages.Count > 0 || !string.IsNullOrEmpty(manual))
            {
                while (discord.UnProcessedMessages.Count > 0 || !string.IsNullOrEmpty(manual))
                {
                    string msg = manual;
                    manual = "";
                    if (string.IsNullOrEmpty(msg))
                        msg = discord.UnProcessedMessages.First();
                    discord.UnProcessedMessages.Remove(msg);
                    try
                    {
                        string realmsg = msg.ToString();
                        string numberstr = "";
                        if (realmsg.Split(' ').Count() > 1)
                        {
                            numberstr = realmsg.Split(' ')[1];
                            realmsg = realmsg.Split(' ')[0];
                        }
                        switch (realmsg.ToLower().Trim())
                        {
                            case "commands":
                                {
                                    discord.SendMessage("pause, unpause, koish, logout, login, screen {%}, goal {#}, cards {#}, status, sleep, subscribe, discord, routines, start {routine}, restock, front, vial, heal");
                                    break;
                                }
                            case "pause":
                                {
                                    discord.SendMessage("Pausing");
                                    this.helper.paused = true;
                                    break;
                                }
                            case "usevial":
                            case "vial":
                                {
                                    this.helper.sub_config.has_tem_vial = false;
                                    break;
                                }
                            case "heal":
                                {
                                    this.helper.sub_config.has_tem_vial = true;
                                    this.UseTemVial();
                                    break;
                                }
                            case "unpause":
                                {
                                    discord.SendMessage("Unpausing");
                                    this.helper.paused = false;
                                    break;
                                }
                            case "koish":
                                {
                                    discord.SendImage("koish.png", "koish");
                                    break;
                                }
                            case "die":
                            case "stop":
                            case "logout":
                                {
                                    //discord.SendMessage("Logging out");
                                    bool logged = Logout();
                                    discord.SendMessage("Logout successful");

                                    break;
                                }
                            case "restart":
                            case "login":
                                {
                                    discord.SendMessage("Logging in");
                                    Login();
                                    break;
                                }
                            case "screen":
                                {
                                    if (msg.Contains(' '))
                                    {
                                        try
                                        {
                                            int x = int.Parse(msg.Split(' ')[1]);
                                            SendScreen("Screen %", x);
                                        }
                                        catch (Exception e)
                                        {
                                            SendScreen("Screen");
                                        }
                                    }
                                    else
                                    {
                                        SendScreen("Screen");
                                    }

                                    break;
                                }
                            case "goal":
                                {
                                    if (msg.Contains(' '))
                                    {
                                        try
                                        {
                                            int x = int.Parse(msg.Split(' ')[1]);
                                            this.helper.sub_config.tem_release_goal = x;
                                            continue;
                                        }
                                        catch (Exception e)
                                        {
                                            discord.SendMessage("Goal needs a number after space");
                                        }
                                    }
                                    else
                                        discord.SendMessage("Goal needs a number after space");
                                    break;
                                }
                            case "cards":
                                {
                                    if (msg.Contains(' '))
                                    {
                                        try
                                        {
                                            int x = int.Parse(msg.Split(' ')[1]);
                                            this.helper.sub_config.temcards_left = x;
                                            continue;
                                        }
                                        catch (Exception e)
                                        {
                                            discord.SendMessage("cards needs a number after space");
                                        }

                                    }
                                    else
                                        discord.SendMessage("cards needs a number after space");

                                    break;
                                }
                            case "stream":
                                {
                                    SendKey("l", true, true);
                                    break;
                                }
                            case "status":
                                {
                                    if (!isActive(false))
                                    {
                                        discord.SendMessage("Not active");
                                        break;
                                    }
                                    string currentStatus = this.lblCurrentRoutine.Text;
                                    StringBuilder sb = new StringBuilder();
                                    sb.AppendLine("Status: " + currentStatus + "\r\n" + GetRichText(true));
                                    sb.AppendLine("Time Ran: " + (int)DateTime.Now.Subtract(helper.time_started).TotalHours + " hours " + DateTime.Now.Subtract(helper.time_started).Minutes + " minutes");
                                    if (helper.run_counter.ContainsKey("Total"))
                                    {
                                        int temPerHour = (int)(helper.run_counter["Total"] * 1d / DateTime.Now.Subtract(helper.time_started).TotalHours);
                                        sb.AppendLine("Tem/h : " + temPerHour);
                                    }
                                    if (helper.sub_config.tem_release_goal > 0)
                                    {
                                        sb.AppendLine("Goal: " + helper.sub_config.tem_release_goal);
                                    }
                                    sb.AppendLine("Cards: " + helper.sub_config.temcards_left);
                                    if (helper.RunMinutes != -1)
                                    {
                                        int runtime = (int)DateTime.Now.Subtract(helper.time_started).TotalMinutes;
                                        sb.AppendLine("Minutes Till Full Stop: " + (helper.RunMinutes - runtime));

                                    }
                                    if (helper.NextLogOutTime.HasValue)
                                    {
                                        sb.AppendLine("Minutes Till Next Log Out: " + ((int)helper.NextLogOutTime.Value.Subtract(DateTime.Now).TotalMinutes).ToString());

                                    }
                                    else if (helper.NextLogInTime.HasValue)
                                    {
                                        sb.AppendLine("Logged Out: Minutes Till Next Log In: " + ((int)helper.NextLogInTime.Value.Subtract(DateTime.Now).TotalMinutes).ToString());
                                    }
                                    sb.AppendLine("Minutes Till Next AFK: " + ((int)helper.nextAFKTime.Subtract(DateTime.Now).TotalMinutes).ToString());
                                    discord.SendMessage(sb.ToString());
                                    break;
                                }
                            case "sleep":
                                {
                                    discord.SendMessage("Sleeping for " + numberstr + " seconds");
                                    System.Threading.Thread.Sleep(Convert.ToInt32(numberstr) * 1000);
                                    break;
                                }
                            case "subscribe":
                                {
                                    discord.SendMessage("Subscribed for " + numberstr + " seconds");
                                    helper.sub_until = DateTime.Now.AddSeconds(Convert.ToInt32(numberstr));
                                    break;
                                }
                            case "discord":
                            case "killdiscord":
                                {
                                    discord.SendMessage("Killing Discord Service");
                                    TerminateDiscord();
                                    System.Threading.Thread.Sleep(3000);
                                    break;
                                }
                            case "routines":
                            case "routine":
                                {
                                    discord.SendMessage(string.Join(", ", helper.routines.Select(p => p.name)));
                                    break;
                                }
                            case "start":
                                {
                                    if (msg.Contains(' '))
                                    {
                                        try
                                        {
                                            int index = msg.IndexOf(' ');
                                            string therest = msg.Substring(index).Trim().ToLower();
                                            bool runroutine = false;
                                            if (therest.EndsWith("!"))
                                            {
                                                runroutine = true;
                                                therest = therest.Replace("!", "");
                                            }
                                            Routine route = helper.routines.FirstOrDefault(p => p.name.ToLower().Trim() == therest);
                                            if (route != null)
                                            {
                                                if (helper.currentRoutine != route)
                                                {
                                                    ddlCurrentRoutine.Invoke((MethodInvoker)delegate
                                                    {
                                                        this.ddlCurrentRoutine.SelectedItem = route;
                                                    });
                                                    if (runroutine && route.runRoute != null && route.runRoute.Count > 0)
                                                    {
                                                        HandleRunRoute(route.runRoute, true);
                                                    }
                                                }
                                                btnStartStop_ClickInvoke();
                                            }
                                            continue;
                                        }
                                        catch (Exception e)
                                        {
                                            discord.SendMessage("No Routine matched, try \"routines\"");
                                        }
                                    }
                                    break;
                                }
                            case "restock":
                                {
                                    Routine route = helper.routines.FirstOrDefault(p => p.name.ToLower().Trim() == "restock");
                                    bool waspaused = false;
                                    if (this.helper.paused)
                                        this.helper.paused = false;
                                    HandleRunRoute(route.runRoute, true);
                                    if (waspaused)
                                        this.helper.paused = true;
                                    break;
                                }
                            case "alttab":
                            case "select":
                            case "front":
                                {
                                    discord.SendMessage("Bringing Temtem Window to front");
                                    SetActiveWindow();
                                    System.Threading.Thread.Sleep(3000);
                                    break;
                                }
                        }
                    }
                    catch (Exception e)
                    {
                        discord.SendMessage("Invalid Command or Command Value");
                    }

                }
                discord.UnProcessedMessages = new List<string>();
            }
        }

        public void SendScreen(string msg, double downscalepercent = 25)
        {
            Bitmap b = CaptureImage(new Point(0, 0), new Point(1920, 1080));
            MagickImage m = new MagickImage(b);
            m.Resize(new Percentage(downscalepercent));
            m.Write("Temp_Discord_Upload.png");
            discord.SendImage("Temp_Discord_Upload.png", msg);
        }

        public string WaitDiscordReply(int wait_seconds = 150)
        {
            int counter = 0;
            discord.UnProcessedMessages.Clear();
            while (counter++ < wait_seconds)//seconds
            {
                System.Threading.Thread.Sleep(1000);
                if (discord.UnProcessedMessages.Count > 0)
                {
                    string msg = discord.UnProcessedMessages.FirstOrDefault();
                    discord.UnProcessedMessages.Remove(msg);
                    return msg;
                }
            }
            return "";
        }

        public void ResetStatusesInvoke()
        {
            lblLeftStatus.Invoke((MethodInvoker)delegate
            {
                lblLeftStatus.Text = "";

            });
            lblRightStatus.Invoke((MethodInvoker)delegate
            {
                lblRightStatus.Text = "";

            });
            lblLeftLvl.Invoke((MethodInvoker)delegate
            {
                lblLeftLvl.Text = "";

            });
            lblRightLvl.Invoke((MethodInvoker)delegate
            {
                lblRightLvl.Text = "";

            });
            pictureLeft.Invoke((MethodInvoker)delegate
            {
                pictureLeft.Image = null;

            });
            pictureRight.Invoke((MethodInvoker)delegate
            {
                pictureRight.Image = null;

            });
        }
        [STAThread]
        public void InGameLoop(object sender, DoWorkEventArgs eee)
        {
            bool wasinoverworld = false;
            bool wasinbattle = false;
            int outoftemtimer = 0;
            int unknowntimer = 0;
            FixedSizedQueue<DateTime> lasterrors = new FixedSizedQueue<DateTime>() { Limit = 3 };
            System.Threading.Thread.Sleep(6666);
            while (true)
            {
                try
                {
                    if (isActive())
                    {
                        //check timer

                        if (DateTime.Now > helper.NextLogOutTime)
                        {
                            Logout();
                        }
                        else if (DateTime.Now > helper.NextLogInTime)
                        {
                            Login();
                        }
                        else if (DateTime.Now > helper.nextAFKTime)
                        {
                            //go afk for... 1-2 minutes?
                            SetMainStatus("Going AFK");
                            DateTime next = DateTime.Now.AddSeconds(rand.Next(60, 120));
                            while (DateTime.Now < next)
                            {
                                System.Threading.Thread.Sleep(2000);
                                ProcessDiscordMessages();
                            }

                            helper.nextAFKTime = DateTime.Now.AddMinutes(helper.AFKMinutes * (1 + (rand.NextDouble() - .5)));
                            continue;
                        }
                        else
                        {
                            int runtime = (int)DateTime.Now.Subtract(helper.time_started).TotalMinutes;
                            if (runtime > helper.RunMinutes && helper.RunMinutes != -1)
                            {
                                Logout(true);
                                helper.currentRoutine = null;
                                ddlCurrentRoutine.Invoke((MethodInvoker)delegate
                                {
                                    ddlCurrentRoutine.SelectedIndex = -1;
                                });
                                SetMainStatus("Timed Out");

                                System.Threading.Thread.Sleep(10 * 1000);


                                Environment.Exit(100);
                                continue;
                            }
                            else
                            {
                                txtMinutesRun.Invoke((MethodInvoker)delegate
                                {
                                    txtMinutesRun.Text = (helper.RunMinutes - runtime).ToString();
                                });
                            }
                            string active = GetActiveWindowTitle()?.ToLower();
                            if (active == "temtem")// || true)
                            {
                                switch (GetCurrentScreen())
                                {
                                    case ScreenFinder.screen.battlemove:
                                        {
                                            unknowntimer = 0;
                                            List<TemTem> enemies = new List<TemTem>();
                                            if (!wasinbattle)
                                            {
                                                wasinbattle = true;
                                                lastturnactions = new FixedSizedQueue<List<TurnAction>>() { Limit = 3 };
                                                HandleBattleCounter = 0;
                                                SetMainStatus("Started Battle");
                                                wasinoverworld = false;
                                                if (!isActive())
                                                {
                                                    enemies = GetEnemies(InBattle());
                                                    foreach (TemTem t in enemies)
                                                    {
                                                        IncrementCounters(t.name);
                                                    }
                                                }
                                            }
                                            if (isActive())
                                            {

                                                HandleCurrentBattle(GetEnemies(InBattle()));
                                            }
                                            break;
                                        }
                                    case ScreenFinder.screen.overworld:
                                        {
                                            unknowntimer = 0;
                                            if (!wasinoverworld)
                                            {
                                                SetMainStatus("Entered Overworld");
                                                foreach (Guid key in helper.swapped_tem.Keys)
                                                {
                                                    TemTem t1 = helper.currentTeam.FirstOrDefault(p => p.id == key);
                                                    TemTem t2 = helper.currentTeam.FirstOrDefault(p => p.id == helper.swapped_tem[key]);
                                                    int index1 = helper.currentTeam.IndexOf(t1);
                                                    int index2 = helper.currentTeam.IndexOf(t2);
                                                    helper.currentTeam[index1] = t2;
                                                    helper.currentTeam[index2] = t1;
                                                }
                                                helper.swapped_tem = new Dictionary<Guid, Guid>();

                                                helper.tempswapuntilbattle = false;
                                                ResetStatusesInvoke();
                                                if (isActive())
                                                {
                                                    CheckDeadTem();
                                                    if (helper.currentTeam.Count(p => p.dead) >= helper.currentRoutine.DeadToRevive)
                                                        //|| helper.currentTeam.Any(p => p.current_health_percent !=0 && p.current_health_percent <= helper.currentRoutine.percentToHealAt))
                                                    {
                                                        if (helper.sub_config.has_tem_vial && isActive())
                                                        {
                                                            UseTemVial();
                                                        }
                                                        else if (helper.currentRoutine.runRoute != null && helper.currentRoutine.runRoute.Count > 1)
                                                        {
                                                            HandleRunRoute(helper.currentRoutine.runRoute);
                                                        }
                                                        else
                                                        {
                                                            discord.SendMessage("Need to heal and can't");
                                                            SendScreen("Need Heal Screen");
                                                            //Logout();
                                                            helper.paused = true;
                                                        }
                                                    }
                                                    else if (helper.sub_config.temcards_left <= 4 && helper.currentRoutine.runRoute != null && helper.currentRoutine.runRoute.Count > 0)
                                                    {
                                                        HandleRunRoute(helper.currentRoutine.runRoute);
                                                    }
                                                    else if (helper.sub_config.temcards_left < 2)
                                                    {
                                                        discord.SendMessage("Out of Cards, pausing");
                                                        helper.paused = true;
                                                    }

                                                }
                                                wasinoverworld = true;

                                            }
                                            if (isActive())
                                            {
                                                if (helper.currentRoutine.koish)
                                                {
                                                    int attempts = 0;
                                                    while (GetCurrentScreen() == ScreenFinder.screen.overworld)
                                                    {
                                                        //Fish! 
                                                        if (attempts++ > 6)
                                                        {
                                                            InputSimulator sim = new InputSimulator();
                                                            sim.Keyboard.KeyDown(WindowsInput.Native.VirtualKeyCode.VK_W);
                                                            System.Threading.Thread.Sleep(1200);
                                                            sim.Keyboard.KeyUp(WindowsInput.Native.VirtualKeyCode.VK_W);
                                                            System.Threading.Thread.Sleep(222);
                                                            sim.Keyboard.KeyDown(WindowsInput.Native.VirtualKeyCode.VK_S);
                                                            System.Threading.Thread.Sleep(1900);
                                                            sim.Keyboard.KeyUp(WindowsInput.Native.VirtualKeyCode.VK_S);
                                                            System.Threading.Thread.Sleep(222);
                                                        }
                                                        SendKey("f");

                                                        DateTime started = DateTime.Now;
                                                        Debug.WriteLine("Initial Fish");
                                                        System.Threading.Thread.Sleep(1700);

                                                        //scan for red bobber location.
                                                        Bitmap bobimg = CaptureImage(new Point(959, 855), new Point(960, 990));
                                                        MagickImage bobimgM = new MagickImage(bobimg);
                                                        bobimgM.Write("bobber.png");
                                                        Point pbobb = new Point(0, 0);
                                                        int diff = 100;
                                                        Color bobbtempcolor = new Color();
                                                        for (int x = 0; x < bobimg.Width; x++)
                                                        {
                                                            for (int y = 0; y < bobimg.Height; y++)
                                                            {
                                                                int diff2 = GetDifference(bobimg.GetPixel(x, y), colorkoishbobberred);
                                                                if (diff2 < diff && diff2 < 55)
                                                                {
                                                                    diff = diff2;
                                                                    pbobb = new Point(955 + x, 855 + y);
                                                                    bobbtempcolor = bobimg.GetPixel(x, y);
                                                                }

                                                            }
                                                        }
                                                        if (pbobb.X == 0)
                                                        {
                                                            //Debug.WriteLine("Didnt find bobber. Waiting then restarting?");
                                                            continue;
                                                        }
                                                        else
                                                        {
                                                            //Debug.WriteLine("Bobber at :" + pbobb.ToString());// find bobber. Waiting then restarting?");
                                                        }

                                                        //detect red bobber?
                                                        System.Threading.Thread.Sleep(150);
                                                        int countpresses = 0;
                                                        while (DateTime.Now.Subtract(started).TotalSeconds < 8 && countpresses < 3)
                                                        {

                                                            Color bobb = GetColorAt(pbobb);
                                                            diff = GetDifference(bobb, bobbtempcolor);
                                                            //diff = Math.Min(diff,GetDifference(bobb2, colorkoishbobberred));
                                                            double seconds = DateTime.Now.Subtract(started).TotalSeconds;
                                                            //Debug.WriteLine(seconds.ToString(".##")+ " - "+diff );
                                                            if (diff > 160)
                                                            {
                                                                System.Threading.Thread.Sleep(100);
                                                                SendKey("f");
                                                                //Debug.WriteLine(seconds.ToString(".##") + "Press F Bobber color missing diff: "+diff);
                                                                countpresses++;
                                                                System.Threading.Thread.Sleep(1000);
                                                            }
                                                            //else
                                                            //Debug.WriteLine(seconds.ToString(".##") + " See Bobber diff : " + diff);
                                                        }
                                                        System.Threading.Thread.Sleep(1800);
                                                    }
                                                }
                                                else
                                                {
                                                    if (!helper.minimap_bush_color.HasValue || GetDifference(Color.Black, helper.minimap_bush_color.Value) < 3)
                                                    {
                                                        Color bush = LearnBushColor(ArrowDirection.Up);
                                                        if (chkLearnColor.Checked || helper.currentRoutine.knownColors.Count == 0)
                                                        {
                                                            if (!helper.currentRoutine.knownColors.Any(p => GetDifference(p, bush) < 5))
                                                            {
                                                                helper.currentRoutine.knownColors.Add(bush);
                                                                helper.minimap_bush_color = bush;
                                                                helper.SaveRoutines();
                                                            }
                                                            else
                                                            {
                                                                helper.minimap_bush_color = helper.currentRoutine.knownColors.OrderBy(p => GetDifference(p, bush)).FirstOrDefault();
                                                            }
                                                        }
                                                        else
                                                        {
                                                            helper.minimap_bush_color = helper.currentRoutine.knownColors.OrderBy(p => GetDifference(p, bush)).FirstOrDefault();
                                                        }
                                                    }
                                                    DateTime timerstarted = DateTime.Now;
                                                    SetMainStatus("Walking in the overworld");
                                                    InputSimulator sim = new InputSimulator();
                                                    while (GetCurrentScreen() == ScreenFinder.screen.overworld && isActive())
                                                    {
                                                        //directions!
                                                        int counter = 0;
                                                        int maxMS = 3000;
                                                        potentialDirections = OrderDirections(helper.currentRoutine.potentialDirections);//.OrderBy(p => rand.Next(1, 10000)).ToList();
                                                        bool didanything = false;
                                                        if (DateTime.Now.Subtract(timerstarted).TotalSeconds > 100)
                                                        {
                                                            sim.Keyboard.KeyPress(WindowsInput.Native.VirtualKeyCode.ESCAPE);
                                                            sim.Mouse.LeftButtonClick();
                                                            throw new Exception("Too long trying to find a battle");
                                                        }
                                                        foreach (RunDirection rd in potentialDirections)
                                                        {
                                                            if (!isActive())
                                                            {
                                                                break;
                                                            }
                                                            else
                                                            {
                                                                if (GetDifference(GetColorAt(rd.p1), helper.minimap_bush_color.Value) < 10
                                                                    && GetCurrentScreen() == ScreenFinder.screen.overworld
                                                                    && isActive())
                                                                {
                                                                    if (helper.currentRoutine.knownColors.Count() == 0)
                                                                    {
                                                                        helper.currentRoutine.knownColors.Add(helper.minimap_bush_color.Value);
                                                                        helper.SaveRoutines();
                                                                    }
                                                                    if (rd.key2.HasValue)
                                                                        sim.Keyboard.KeyDown(rd.key2.Value);
                                                                    sim.Keyboard.KeyDown(rd.key1);
                                                                    System.Threading.Thread.Sleep(rand.Next(22, 66));

                                                                    while (GetDifference(GetColorAt(rd.p1), helper.minimap_bush_color.Value) < 10
                                                                        && GetCurrentScreen() == ScreenFinder.screen.overworld)
                                                                    {
                                                                        if (!isActive())
                                                                        {
                                                                            break;
                                                                        }
                                                                        counter++;
                                                                        System.Threading.Thread.Sleep(30);
                                                                        if (counter * 30 >= maxMS)
                                                                            break;
                                                                    }
                                                                    sim.Keyboard.KeyUp(rd.key1);
                                                                    if (rd.key2.HasValue)
                                                                        sim.Keyboard.KeyUp(rd.key2.Value);
                                                                    didanything = true;
                                                                }
                                                            }
                                                            if (!(GetCurrentScreen() == ScreenFinder.screen.overworld && isActive()))
                                                                break;
                                                        }
                                                        if (!didanything && isActive())
                                                        {
                                                            //System.Threading.Thread.Sleep(2000);
                                                            //this shouldn't be necessary
                                                            foreach (RunDirection rd in potentialDirections.Where(p => p.key2.HasValue))
                                                            {
                                                                int x = rd.p1.X;
                                                                int y = rd.p1.Y;
                                                                Point pdiag = new Point(x, y);
                                                                if (GetDifference(GetColorAt(pdiag), helper.minimap_bush_color.Value) < 10)
                                                                {

                                                                    sim.Keyboard.KeyDown(rd.key1);
                                                                    System.Threading.Thread.Sleep(rand.Next(22, 66));
                                                                    sim.Keyboard.KeyDown(rd.key2.Value);
                                                                    System.Threading.Thread.Sleep(rand.Next(22, 66));
                                                                    while (GetDifference(GetColorAt(pdiag), helper.minimap_bush_color.Value) < 10
                                                                       && GetCurrentScreen() == ScreenFinder.screen.overworld)
                                                                    {
                                                                        if (!isActive())
                                                                        {
                                                                            break;
                                                                        }
                                                                        counter++;
                                                                        System.Threading.Thread.Sleep(30);
                                                                        if (counter * 30 >= 1000)
                                                                            break;
                                                                    }
                                                                    sim.Keyboard.KeyUp(rd.key1);
                                                                    sim.Keyboard.KeyUp(rd.key2.Value);
                                                                    didanything = true;
                                                                }

                                                            }
                                                            if (!didanything && GetCurrentScreen() == ScreenFinder.screen.overworld)
                                                                throw new Exception("Didnt do any running?");
                                                        }
                                                    }
                                                }

                                            }
                                            break;
                                        }
                                    case ScreenFinder.screen.battleunknown:
                                        {
                                            if (isActive())
                                            {
                                                unknowntimer++;
                                                if (unknowntimer * 1000 > 15 * 1000)
                                                {
                                                    InputSimulator sim = new InputSimulator();
                                                    sim.Keyboard.KeyPress(WindowsInput.Native.VirtualKeyCode.ESCAPE);
                                                    DateTime timer = DateTime.Now;
                                                    while (GetCurrentScreen() == ScreenFinder.screen.unknown)
                                                    {
                                                        //Press Escape;

                                                        System.Threading.Thread.Sleep(rand.Next(8000, 9000));
                                                        if (DateTime.Now.Subtract(timer).TotalSeconds > 45 && GetCurrentScreen() == ScreenFinder.screen.unknown)
                                                            throw new Exception("Too long in unknown?");
                                                        sim.Keyboard.KeyPress(WindowsInput.Native.VirtualKeyCode.ESCAPE);
                                                    }
                                                }
                                            }
                                            System.Threading.Thread.Sleep(1000);
                                            break;
                                        }
                                    case ScreenFinder.screen.caughttem:
                                        {
                                            unknowntimer = 0;
                                            if (isActive())
                                                HandleCaughtTem();
                                            break;
                                        }
                                    case ScreenFinder.screen.deadtem:
                                        {
                                            unknowntimer = 0;
                                            if (isActive())
                                                HandleDeadTem();
                                            break;
                                        }
                                    case ScreenFinder.screen.experience:
                                        {
                                            unknowntimer = 0;
                                            if (isActive())
                                                SendKey("f");
                                            System.Threading.Thread.Sleep(2000);
                                            break;
                                        }
                                    case ScreenFinder.screen.unknown:
                                        {
                                            if (isActive())
                                            {
                                                unknowntimer++;
                                                if (unknowntimer * 1000 > 15 * 1000)
                                                {
                                                    InputSimulator sim = new InputSimulator();
                                                    sim.Keyboard.KeyPress(WindowsInput.Native.VirtualKeyCode.ESCAPE);
                                                    DateTime timer = DateTime.Now;
                                                    while (GetCurrentScreen() == ScreenFinder.screen.unknown)
                                                    {
                                                        //Press Escape;

                                                        System.Threading.Thread.Sleep(rand.Next(8000, 9000));
                                                        if (DateTime.Now.Subtract(timer).TotalSeconds > 45 && GetCurrentScreen() == ScreenFinder.screen.unknown)
                                                            throw new Exception("Too long in unknown?");
                                                        sim.Keyboard.KeyPress(WindowsInput.Native.VirtualKeyCode.ESCAPE);
                                                    }
                                                }
                                            }
                                            SetMainStatus("Somewhere else");
                                            wasinoverworld = false;
                                            wasinbattle = false;
                                            break;
                                        }
                                }
                            }
                            else
                            {
                                //Set active temtem after a timer?
                                if (!helper.NextLogInTime.HasValue)
                                {
                                    if (outoftemtimer++ > 120)//2 minutes?
                                    {
                                        outoftemtimer = 0;
                                        SetActiveWindow();
                                        System.Threading.Thread.Sleep(5000);
                                        active = GetActiveWindowTitle()?.ToLower();
                                        if (active != "temtem")
                                            throw new Exception("We stuck outside the game and its open?");
                                    }

                                }
                            }
                        }
                    }
                    else
                    {
                        string active = GetActiveWindowTitle()?.ToLower();
                        if (active == "temtem")// || true)
                        {
                            switch (GetCurrentScreen())
                            {
                                case ScreenFinder.screen.battlemove:
                                    {
                                        List<TemTem> enemies = new List<TemTem>();
                                        if (!wasinbattle)
                                        {
                                            wasinbattle = true;
                                            SetMainStatus("Started Battle");
                                            wasinoverworld = false;

                                            enemies = GetEnemies(InBattle());
                                            foreach (TemTem t in enemies)
                                            {
                                                IncrementCounters(t.name);
                                            }

                                        }
                                        break;

                                    }
                                case ScreenFinder.screen.overworld:
                                    {
                                        wasinoverworld = true;
                                        wasinbattle = false;
                                        break;
                                    }

                            }

                        }
                    }
                    if (helper.paused)
                    {
                        SetMainStatus("Paused");
                    }
                    System.Threading.Thread.Sleep(1000);
                }
                catch (Exception e)
                {
                    lasterrors.Enqueue(DateTime.Now);
                    Debug.WriteLine(e.Message + e.StackTrace);
                    if (lasterrors.q.Count == lasterrors.Limit)
                    {
                        if (DateTime.Now.Subtract(lasterrors.q.Peek()).TotalMinutes < 9)
                        {
                            //DIE if 3 errors within 5 minutes.
                            discord.SendMessage("Forced Quit from errors");
                            SendScreen("Quit Screen", 50);
                            Logout(true);
                            this.helper.paused = true;
                            Environment.Exit(100);
                        }
                        else
                        {
                            discord.SendMessage("Error: " + e.Message);
                        }
                    }
                    else
                    {
                        discord.SendMessage("Error: " + e.Message);
                    }
                    MakePingNoise();
                    System.Threading.Thread.Sleep(3000);
                }
            }
        }

        public List<RunDirection> OrderDirections(List<RunDirection> input)
        {
            List<RunDirection> ret = new List<RunDirection>();
            if (rand.Next(1, 100) > 50)
            {
                RunDirection first = input.OrderByDescending(p => (int)p.direction == rand.Next(0, 8)).FirstOrDefault();
                ret.Add(first);
                ret.AddRange(input.Where(p => p.direction != first.direction).OrderByDescending(p => (int)p.direction > (int)first.direction).ThenBy(p => (int)p.direction));
                return ret;
            }
            else
            {
                RunDirection first = input.OrderByDescending(p => (int)p.direction == rand.Next(0, 8)).FirstOrDefault();
                ret.Add(first);
                ret.AddRange(input.Where(p => p.direction != first.direction).OrderByDescending(p => (int)p.direction < (int)first.direction).ThenByDescending(p => (int)p.direction));
                return ret;
            }

        }

        public void HandleCurrentBattle(List<TemTem> enemies)
        {
            SetMainStatus("Figuring out plan");
            List<WildTemConfig> actions = new List<WildTemConfig>();
            HandleBattleCounter++;
            if (HandleBattleCounter > 4)
            {
                discord.SendMessage("Unexpected high turn counter :" + HandleBattleCounter);
                if (HandleBattleCounter > 10)
                {
                    discord.SendMessage("Auto paused due to high turn counter:" + HandleBattleCounter);
                    this.helper.paused = true;
                    return;
                }
            }
            foreach (TemTem t in helper.currentTeam)
            {
                t.OutOfBattleReset();
            }
            foreach (TemTem enemy in enemies)
            {

                if (enemy.IsShiny)
                {
                    //set the other tem to ignore?
                    SetMainStatus("SHINY????");
                    for (int i = 0; i < 4; i++)
                    {
                        List<TemTem> retry = GetEnemies(InBattle());
                        if (!retry.Any(p => p.name == "Unknown"))
                        {
                            //not a shiny, reset...
                            return;
                        }
                        System.Threading.Thread.Sleep(15 * 1000);
                    }

                    //always capture ones we haven't seen before?
                    //lets try to match??
                    List<TemTem> KnownMatchingTems = helper.knowntemtem.Where(p => helper.currentRoutine.wildtems.Any(x => x.temtem.number == p.Value.number)).Select(p => p.Value).ToList();
                    List<int> widths = KnownMatchingTems.Where(p => p.image_left != null).Select(p => p.image_left.image.Width).ToList();
                    widths.AddRange(KnownMatchingTems.Where(p => p.image_right != null).Select(p => p.image_right.image.Width).ToList());
                    widths = widths.Distinct().ToList();
                    bool matched = false;
                    foreach (int width in widths)
                    {
                        MagickImage tryshinyimg = new MagickImage(enemy.left ? GetNameImageLeft(width) : GetNameImageRight(width));
                        foreach (TemTem t in KnownMatchingTems)
                        {
                            if (TemtemMatch(tryshinyimg, t, enemy.left))
                            {
                                Debug.WriteLine("Matched Shiny :" + t.name);
                                enemy.base_stats = t.base_stats.Copy();
                                enemy.type1 = t.type1;
                                enemy.type2 = t.type2;
                                enemy.number = t.number;
                                enemy.name = "Shiny " + t.name;
                                enemy.level = helper.currentRoutine.wildtems.FirstOrDefault(p => p.temtem.name == t.name).minLevel;
                                matched = true;
                                break;
                            }
                        }
                    }
                    if (!matched)
                    {
                        enemy.base_stats = new Stats()
                        {
                            HP = 15,
                            DEF = 15,
                            SPDEF = 15,
                            ATK = 15,
                            SPATK = 15,
                            SPD = 15,
                            STA = 15,
                        };
                        enemy.type1 = TemTem.temtype.Neutral;
                    }

                    if (enemy.level != -1)
                    {
                        enemy.level = (int)helper.currentRoutine.wildtems.Average(p => p.avgLevel);
                    }
                    else
                        enemy.level = helper.last_seen_level - 5;
                    actions.Add(new WildTemConfig()
                    {
                        action = WildTemConfig.Action.capturerareplus,
                        temtem = enemy,
                    });
                    MakePingNoise();
                    discord.SendMessage("Shiny Check " + enemy.name);
                    System.Threading.Thread.Sleep(1111);
                    MakePingNoise();
                    System.Threading.Thread.Sleep(1111);
                    MakePingNoise();
                    System.Threading.Thread.Sleep(1111);
                    MakePingNoise();
                    discord.SendMessage("Shiny Check 2");
                    System.Threading.Thread.Sleep(1111);

                    string fileloc = "Images/Unknowns/" + DateTime.Now.ToShortDateString().Replace('/', '_') + "_" + DateTime.Now.ToShortTimeString().Replace(' ', '_').Replace(':', '_') + "_" + DateTime.Now.Millisecond + ".png";
                    enemy.image_left.image.Write(fileloc);
                    Point p1 = new Point(800, 15);
                    Point p2 = new Point(1722, 700);
                    MagickImage img = new MagickImage(CaptureImage(p1, p2));
                    img.Write("Temp_Discord_Upload.png");
                    discord.SendImage("Temp_Discord_Upload.png", "SHINY?");
                    MakePingNoise();
                    System.Threading.Thread.Sleep(1111);

                    MakePingNoise();
                    bool hadreply = false;
                    for (int i = 0; i < 4; i++)
                    {
                        discord.SendMessage("Shiny Check. Yes for Shiny, no for not, mine/pause to handle manually " + i);
                        string reply = WaitDiscordReply(15 * 30);
                        if (!string.IsNullOrEmpty(reply))
                        {
                            hadreply = true;
                            reply = reply.ToLower().Trim();
                            if (reply == "yes")
                            {
                                actions.Last().temtem.name = "SHINY";
                                discord.SendMessage("Handing Shiny");
                            }
                            else if (reply == "no")
                            {
                                discord.SendMessage("Not Shiny :(");
                                actions.Last().temtem.name = "Unknown_Not_Shiny";
                                actions.Last().action = WildTemConfig.Action.evrun;

                            }
                            else if (reply == "mine" || reply == "pause")
                            {
                                discord.SendMessage("Pausing to allow manual Shiny");
                                helper.paused = true;
                                return;
                            }
                            break;
                        }
                    }
                    if (!hadreply)
                    {
                        discord.SendMessage("Handling Shiny after 1 hour timeout");
                    }
                }
                else
                {
                    if (helper.currentRoutine.wildtems.Any(p => p.temtem.name == enemy.name))
                    {

                        WildTemConfig conf = helper.currentRoutine.wildtems.FirstOrDefault(p => p.temtem.name == enemy.name);
                        if (enemy.level < conf.minLevel || enemy.level > conf.maxLevel)
                            enemy.level = conf.avgLevel;
                        WildTemConfig newconf = new WildTemConfig()
                        {
                            action = conf.action,
                            temtem = enemy,

                        };
                        actions.Add(newconf);
                    }
                    else if (helper.currentRoutine.tv_type.HasValue)
                    {
                        bool oktokill = true;
                        foreach (Stats.stat_type stat in enemy.TVs)
                        {
                            if (helper.currentRoutine.tv_type.Value != stat)
                            {
                                //check the other
                                if (!helper.currentRoutine.tv_type_2.HasValue || helper.currentRoutine.tv_type_2.Value != stat)
                                {
                                    oktokill = false;
                                    break;
                                }
                            }
                        }
                        if (oktokill)
                            actions.Add(new WildTemConfig()
                            {
                                action = WildTemConfig.Action.evkill,
                                temtem = enemy
                            });
                        else
                            actions.Add(new WildTemConfig()
                            {
                                action = WildTemConfig.Action.evrun,
                                temtem = enemy
                            });
                    }
                    else
                    {
                        actions.Add(new WildTemConfig()
                        {
                            action = helper.currentRoutine.unset_default_action,
                            temtem = enemy
                        });
                    }
                }
                IncrementCounters(enemy.name);
            }

            //if we have any shiny, set to run from all non shinies to prioritize capture. 
            //2023 - isnt this scary? what if we run? should we kill other? is kill scary with unknown aoes?
            if (actions.Any(p => p.temtem.IsShiny))
            {
                foreach (WildTemConfig action in actions.Where(p => !p.temtem.IsShiny))
                {
                    action.action = WildTemConfig.Action.evkill;
                }
            }
            //handle actions
            int unknowntimer = 0;
            int sleepms = 200;
            int wasinbattle = 0;
            bool firstcycle = true;
            int turncounter = 0;
            while (!helper.paused && helper.currentRoutine != null)
            {
                string active = GetActiveWindowTitle()?.ToLower();
                if (active == "temtem")// || true)
                    switch (GetCurrentScreen())
                    {
                        case ScreenFinder.screen.battlemove:
                            {
                                turncounter++;
                                if (variable_card_use)
                                {
                                    SetCards(--helper.sub_config.temcards_left);
                                    variable_card_use = false;
                                }

                                SetMainStatus("Selecting Moves");
                                if (!isActive())
                                    return;
                                List<TurnAction> turnactions = new List<TurnAction>();
                                if (!firstcycle)
                                {
                                    //refresh enemies... OOF?
                                    List<bool> enemiesAlive = InBattle();
                                    enemies = GetEnemies(enemiesAlive, enemies, true);
                                    helper.currentTeam.Where(p => !p.dead).FirstOrDefault().current_health_percent = GetLeftHealthPercent();
                                    helper.currentTeam.Where(p => !p.dead).Skip(1).FirstOrDefault().current_health_percent = GetRightHealthPercent();
                                    if (enemies.Count != actions.Count)
                                    {
                                        if (enemies.Count > actions.Count)
                                        {
                                            throw new Exception("Logic error");
                                        }
                                        if (!enemiesAlive[0])
                                            actions.RemoveAt(0);
                                        else
                                            actions.RemoveAt(1);
                                        //someone died/captured. remove their action. 
                                        actions[0].temtem = enemies[0];
                                    }
                                    else
                                    {
                                        //actions should always be in order with enemies?
                                        actions[0].temtem = enemies[0];
                                        if (enemies.Count > 1)
                                            actions[1].temtem = enemies[1];
                                    }
                                }
                                else
                                {
                                    //is the first cycle!
                                    if (helper.currentRoutine.freetemshaolin)
                                    {
                                        //manual move selection 


                                    }
                                    else if (helper.currentRoutine.koish)
                                    {
                                        //Jesus christ its jason borne coder goes here 
                                        var target = KoishMatches(enemies);

                                        //SEND ES1CAPE to back out of the move 1 selection. or maybe right click 
                                        InputSimulator sim = new InputSimulator();
                                        sim.Keyboard.KeyPress(WindowsInput.Native.VirtualKeyCode.ESCAPE);
                                        System.Threading.Thread.Sleep(280);
                                        bool supermatch = false;
                                        if (target != TurnAction.Target.none)
                                        {
                                            discord.SendMessage("Koish matches. Pause to handle, no for not a match. Yes to let ai handle it poorly");
                                            SendScreen("Koish", 100);
                                            System.Threading.Thread.Sleep(5000);
                                            discord.SendMessage("Koish matches. Pause to handle, no for not a match. Yes to let ai handle it poorly");
                                            Debug.WriteLine("Matched Koish " + target.ToString());
                                            string reply = WaitDiscordReply(200);
                                            if (!string.IsNullOrEmpty(reply))
                                            {
                                                if (reply.ToLower().Trim() == "pause")
                                                {
                                                    this.helper.paused = true;
                                                    return;
                                                }
                                                else if (reply.ToLower().Trim().Contains("no"))
                                                {
                                                    target = TurnAction.Target.none;
                                                }
                                                else if (reply.ToLower().Trim().Contains("yes"))
                                                {
                                                    supermatch = true;
                                                }
                                            }
                                        }
                                        if (target != TurnAction.Target.none)
                                        {
                                            //match?
                                            actions = new List<WildTemConfig>();
                                            if (target == TurnAction.Target.enemy_left || target == TurnAction.Target.enemy_right)
                                            {
                                                actions.Add(new WildTemConfig()
                                                {
                                                    action = supermatch ? WildTemConfig.Action.capturerareplusplus : WildTemConfig.Action.capturerare,
                                                    avgLevel = 47,
                                                    minLevel = 44,
                                                    maxLevel = 50,
                                                    temtem = enemies.FirstOrDefault(p => target == TurnAction.Target.enemy_left ? p.left : !p.left),
                                                });
                                                actions.FirstOrDefault().temtem.type1 = TemTem.temtype.Water;
                                                actions.FirstOrDefault().temtem.type2 = helper.sub_config.KoishType;
                                                actions.FirstOrDefault().temtem.level = 44;
                                                actions.FirstOrDefault().temtem.trait = "Iridescence";
                                                if (enemies.Count > 1)
                                                {
                                                    actions.Add(new WildTemConfig()
                                                    {
                                                        action = WildTemConfig.Action.evkill,
                                                        avgLevel = 47,
                                                        minLevel = 44,
                                                        maxLevel = 50,
                                                        temtem = enemies.FirstOrDefault(p => target == TurnAction.Target.enemy_left ? !p.left : p.left),
                                                    });
                                                    actions.Last().temtem.type1 = TemTem.temtype.Water;
                                                    actions.Last().temtem.type2 = helper.sub_config.KoishType;
                                                    actions.Last().temtem.level = 50;
                                                    actions.Last().temtem.trait = "Iridescence";
                                                }

                                            }
                                        }
                                    }
                                }
                                #region freetemshoulin Actually Hazrat
                                if (helper.currentRoutine.freetemshaolin)
                                {
                                    if (enemies.Any(p => p.name.ToLower().Contains("unknown")) || enemies.Any(p => p.name.ToLower().Contains("shiny")))
                                    {
                                        //let regular shiny handle?
                                    }
                                    else
                                    {
                                        TemTem mastione = helper.currentTeam.FirstOrDefault(p => !p.dead && p.number == 87);
                                        TemTem shuine = helper.currentTeam.FirstOrDefault(p => !p.dead && p.number == 122);
                                        #region newhazrat
                                        if (turncounter == 1)
                                        {
                                            if (enemies.All(p => p.name == "Shaolite"))
                                            {
                                                turnactions.Add(new TurnAction()
                                                {
                                                    action = TurnAction.TurnActionenum.run,
                                                    action_taker = mastione,
                                                    target = TurnAction.Target.none

                                                });
                                                turnactions.Add(new TurnAction()
                                                {
                                                    action = TurnAction.TurnActionenum.run,
                                                    action_taker = shuine,
                                                    target = TurnAction.Target.none

                                                });
                                            }
                                            else
                                            {
                                                if (enemies.Count > 1)
                                                {
                                                    if(enemies.Any(p => p.name == "Shaolite"))
                                                    {
                                                        TemTem shao = enemies.FirstOrDefault(p => p.name == "Shaolite");
                                                        turnactions.Add(new TurnAction()
                                                        {
                                                            technique = mastione.moves.FirstOrDefault(p => p.name == "Lava Wave"),
                                                            action_taker = mastione,
                                                            target_TemTem = shao
                                                        });
                                                        turnactions.Add(new TurnAction()
                                                        {
                                                            technique = shuine.moves.FirstOrDefault(p => p.name == "Water Cannon"),
                                                            action_taker = shuine,
                                                            target_TemTem = enemies.FirstOrDefault(p => p.name != "Shaolite"),
                                                        });
                                                    }
                                                    else
                                                    {
                                                        turnactions.Add(new TurnAction()
                                                        {

                                                            technique = mastione.moves.FirstOrDefault(p => p.name == "Water Blade"),
                                                            action_taker = mastione,
                                                            target_TemTem = enemies.FirstOrDefault()
                                                        });
                                                        turnactions.Add(new TurnAction()
                                                        {

                                                            technique = shuine.moves.FirstOrDefault(p => p.name == "Water Cannon"),
                                                            action_taker = shuine,
                                                            target_TemTem = enemies.Last()
                                                        });
                                                    }
                                                }
                                                else
                                                {
                                                    turnactions.Add(new TurnAction()
                                                    {
                                                        action = TurnAction.TurnActionenum.wait,
                                                        action_taker = mastione,
                                                        target = TurnAction.Target.none,
                                                    });
                                                    turnactions.Add(new TurnAction()
                                                    {
                                                        //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                        technique = shuine.moves.FirstOrDefault(p => p.name == "Water Cannon"),
                                                        action_taker = shuine,
                                                        target_TemTem = enemies.Last()
                                                    });
                                                }
                                            }
                                        }
                                        else if (turncounter == 2)
                                        {
                                            turnactions.Add(new TurnAction()
                                            {
                                                technique = mastione.moves.FirstOrDefault(p => p.name == "Cage"),
                                                action_taker = mastione,
                                                target = TurnAction.Target.none,
                                            });
                                            turnactions.Add(new TurnAction()
                                            {
                                                technique = shuine.moves.FirstOrDefault(p => p.name == "Relax"),
                                                action_taker = shuine,
                                                target = TurnAction.Target.none,
                                            });
                                        }
                                        else if (turncounter == 3)
                                        {
                                            var enemy = enemies.OrderByDescending(p => p.name == "Hazrat").ThenBy(p => p.current_health_percent).FirstOrDefault();
                                            turnactions.Add(new TurnAction()
                                            {
                                                action_taker = helper.currentTeam[0],
                                                action = TurnAction.TurnActionenum.item,
                                                sub_action = TurnAction.SubAction.temcard,
                                                target_TemTem = enemy,

                                            });
                                            turnactions.Add(new TurnAction()
                                            {
                                                action_taker = helper.currentTeam[1],
                                                action = TurnAction.TurnActionenum.item,
                                                sub_action = TurnAction.SubAction.temcard,
                                                target_TemTem = enemy,
                                            });
                                        }
                                        else if (turncounter >= 4)
                                        {
                                            turnactions.Add(new TurnAction()
                                            {
                                                action = TurnAction.TurnActionenum.run,
                                                action_taker = mastione,
                                                target = TurnAction.Target.none

                                            });
                                            turnactions.Add(new TurnAction()
                                            {
                                                action = TurnAction.TurnActionenum.run,
                                                action_taker = shuine,
                                                target = TurnAction.Target.none
                                            });
                                        }

                                        #endregion
                                        #region shaolite
                                        //if (turncounter == 1)
                                        //{
                                        //    TemTem oceara = helper.currentTeam.FirstOrDefault(p => !p.dead && p.number == 115);
                                        //    TemTem momo = helper.currentTeam.FirstOrDefault(p => !p.dead && p.number == 99);

                                        //    if (enemies.All(p => p.name == "Hazrat"))
                                        //    {
                                        //        turnactions.Add(new TurnAction()
                                        //        {
                                        //            action = TurnAction.TurnActionenum.run,
                                        //            action_taker = oceara,
                                        //            target = TurnAction.Target.none

                                        //        });
                                        //        turnactions.Add(new TurnAction()
                                        //        {
                                        //            action = TurnAction.TurnActionenum.run,
                                        //            action_taker = momo,
                                        //            target = TurnAction.Target.none

                                        //        });
                                        //    }
                                        //    else
                                        //    {
                                        //        turnactions.Add(new TurnAction()
                                        //        {
                                        //            //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                        //            technique = oceara.moves.FirstOrDefault(p => p.name == "Tsunami"),
                                        //            action_taker = oceara,
                                        //            target = TurnAction.Target.enemy_right,

                                        //        });
                                        //        turnactions.Add(new TurnAction()
                                        //        {
                                        //            //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                        //            //technique = oceara.moves.FirstOrDefault(p => p.name == "Tsunami"),
                                        //            action_taker = momo,
                                        //            action = TurnAction.TurnActionenum.swap,
                                        //            sub_action = TurnAction.SubAction.swap3
                                        //        });
                                        //    }
                                        //}
                                        //else if (turncounter == 2)
                                        //{

                                        //    TemTem oceara = helper.currentTeam.FirstOrDefault(p => !p.dead && p.number == 115);
                                        //    TemTem barnshee = helper.currentTeam.Where(p => !p.dead && p.number == 53).FirstOrDefault();

                                        //    turnactions.Add(new TurnAction()
                                        //    {
                                        //        action = TurnAction.TurnActionenum.item,
                                        //        action_taker = oceara,
                                        //        target = TurnAction.Target.enemy_doesnt_matter,
                                        //        sub_action = TurnAction.SubAction.temcard,
                                        //    });
                                        //    turnactions.Add(new TurnAction()
                                        //    {
                                        //        action = TurnAction.TurnActionenum.item,
                                        //        action_taker = barnshee,
                                        //        target = TurnAction.Target.enemy_doesnt_matter,
                                        //        sub_action = TurnAction.SubAction.temcard,
                                        //    });
                                        //}
                                        //else if (turncounter >= 3)
                                        //{
                                        //    turnactions.Add(new TurnAction()
                                        //    {
                                        //        action = TurnAction.TurnActionenum.run,
                                        //        action_taker = helper.currentTeam.FirstOrDefault()
                                        //    });
                                        //    turnactions.Add(new TurnAction()
                                        //    {
                                        //        action = TurnAction.TurnActionenum.run,
                                        //        action_taker = helper.currentTeam.Skip(1).FirstOrDefault()
                                        //    });
                                        //}

                                        #endregion
                                        #region hazrat
                                        //if (turncounter == 1)
                                        //{
                                        //    TemTem oceara = helper.currentTeam.FirstOrDefault(p => !p.dead && p.number == 115);
                                        //    TemTem momo = helper.currentTeam.FirstOrDefault(p => !p.dead && p.number == 99);

                                        //    if (enemies.All(p => p.name == "Shaolite"))
                                        //    {
                                        //        turnactions.Add(new TurnAction()
                                        //        {
                                        //            action = TurnAction.TurnActionenum.run,
                                        //            action_taker = oceara,
                                        //            target = TurnAction.Target.none

                                        //        });
                                        //        turnactions.Add(new TurnAction()
                                        //        {
                                        //            action = TurnAction.TurnActionenum.run,
                                        //            action_taker = momo,
                                        //            target = TurnAction.Target.none

                                        //        });
                                        //    }
                                        //    else
                                        //    {
                                        //        turnactions.Add(new TurnAction()
                                        //        {
                                        //            //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                        //            technique = oceara.moves.FirstOrDefault(p => p.name == "Tsunami"),
                                        //            action_taker = oceara,
                                        //            target = TurnAction.Target.enemy_right,

                                        //        });
                                        //        turnactions.Add(new TurnAction()
                                        //        {
                                        //            //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                        //            //technique = oceara.moves.FirstOrDefault(p => p.name == "Tsunami"),
                                        //            action_taker = momo,
                                        //            action = TurnAction.TurnActionenum.swap,
                                        //            sub_action = TurnAction.SubAction.swap3
                                        //        });
                                        //    }
                                        //}
                                        //else if (turncounter == 2)
                                        //{
                                        //    TemTem oceara = helper.currentTeam.FirstOrDefault(p => !p.dead && p.number == 115);
                                        //    TemTem barnshee = helper.currentTeam.Where(p => !p.dead && p.number == 53).FirstOrDefault();

                                        //    //Kill the lower hp enemy. 
                                        //    if (enemies.Count > 1)
                                        //    {
                                        //        TemTem enemy = enemies.OrderBy(p => p.current_health_percent).FirstOrDefault();
                                        //        Debug.WriteLine("Killing enemy : " + enemy.name + " " + (enemy.left ? "Left" : "Right") + " hp: " + enemy.current_health_percent);
                                        //        turnactions.Add(new TurnAction()
                                        //        {
                                        //            //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                        //            technique = oceara.moves.FirstOrDefault(p => p.name == "Water Blade"),
                                        //            action_taker = oceara,
                                        //            target = enemies.OrderByDescending(p => p.current_health_percent).FirstOrDefault().left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right
                                        //        });
                                        //        turnactions.Add(new TurnAction()
                                        //        {
                                        //            action = TurnAction.TurnActionenum.wait,
                                        //            action_taker = barnshee,
                                        //            target = TurnAction.Target.none,

                                        //        });
                                        //    }
                                        //    else
                                        //    {
                                        //        turnactions.Add(new TurnAction()
                                        //        {
                                        //            action = TurnAction.TurnActionenum.wait,
                                        //            action_taker = oceara,
                                        //            target = TurnAction.Target.none,

                                        //        });
                                        //        turnactions.Add(new TurnAction()
                                        //        {
                                        //            action = TurnAction.TurnActionenum.wait,
                                        //            action_taker = barnshee,
                                        //            target = TurnAction.Target.none,

                                        //        });
                                        //    }
                                        //}
                                        //else if (turncounter == 3)
                                        //{
                                        //    TemTem oceara = helper.currentTeam.FirstOrDefault(p => !p.dead && p.number == 115);
                                        //    TemTem barnshee = helper.currentTeam.Where(p => !p.dead && p.number == 53).FirstOrDefault();
                                        //    var enemy = enemies.OrderByDescending(p => p.name == "Hazrat").ThenByDescending(p => p.current_health_percent).FirstOrDefault();
                                        //    Technique iceshuriken = oceara.moves.FirstOrDefault(p => p.name == "Ice Shuriken");
                                        //    decimal survive = enemy.percentSurvive(oceara, iceshuriken);
                                        //    if (survive > 70)
                                        //    {
                                        //        turnactions.Add(new TurnAction()
                                        //        {
                                        //            //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                        //            technique = iceshuriken,
                                        //            action_taker = oceara,
                                        //            target_TemTem = enemy,

                                        //        });
                                        //    }
                                        //    else
                                        //    {
                                        //        turnactions.Add(new TurnAction()
                                        //        {
                                        //            action = TurnAction.TurnActionenum.wait,
                                        //            action_taker = oceara,
                                        //            target = TurnAction.Target.none,

                                        //        });
                                        //    }
                                        //    turnactions.Add(new TurnAction()
                                        //    {
                                        //        //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                        //        technique = barnshee.moves.FirstOrDefault(p => p.name == "Relax"),
                                        //        action_taker = barnshee,
                                        //        target = TurnAction.Target.none,

                                        //    });
                                        //}
                                        //else if (turncounter == 4)
                                        //{
                                        //    var enemy = enemies.OrderByDescending(p => p.name == "Hazrat").ThenBy(p => p.current_health_percent).FirstOrDefault();
                                        //    turnactions.Add(new TurnAction()
                                        //    {
                                        //        action_taker = helper.currentTeam[0],
                                        //        action = TurnAction.TurnActionenum.item,
                                        //        sub_action = TurnAction.SubAction.temcard,
                                        //        target_TemTem = enemy,

                                        //    });
                                        //    turnactions.Add(new TurnAction()
                                        //    {
                                        //        action_taker = helper.currentTeam[1],
                                        //        action = TurnAction.TurnActionenum.item,
                                        //        sub_action = TurnAction.SubAction.temcard,
                                        //        target_TemTem = enemy,
                                        //    });
                                        //}
                                        //else if (turncounter >= 5)
                                        //{
                                        //    //run?
                                        //    turnactions.Add(new TurnAction()
                                        //    {
                                        //        action = TurnAction.TurnActionenum.run,
                                        //        action_taker = helper.currentTeam.FirstOrDefault()
                                        //    });
                                        //    turnactions.Add(new TurnAction()
                                        //    {
                                        //        action = TurnAction.TurnActionenum.run,
                                        //        action_taker = helper.currentTeam.Skip(1).FirstOrDefault()
                                        //    });
                                        //}
                                        #endregion
                                    }
                                }
                                else if (helper.currentRoutine.koish)
                                {

                                }
                                #endregion 
                                firstcycle = false;
                                wasinbattle++;
                                if (wasinbattle > 7)
                                {
                                    //stuck? try waiting. 
                                    System.Threading.Thread.Sleep(2000);
                                    SendKey(((int)(TurnAction.TurnActionenum.wait)).ToString());
                                    System.Threading.Thread.Sleep(rand.Next(300, 500));
                                    SendKey(((int)(TurnAction.TurnActionenum.wait)).ToString());
                                    System.Threading.Thread.Sleep(12000);
                                    wasinbattle = 1;
                                    if (GetCurrentScreen() == ScreenFinder.screen.battlemove)
                                    {
                                        throw new Exception("Super stuck");
                                    }
                                }
                                #region HandleBattleNormalAction
                                if (turnactions.Count == 0)
                                {
                                    if (helper.currentTeam.Count(p => !p.dead) >= 2)
                                    {
                                        //we have 2 tem. 
                                        TemTem t1 = helper.currentTeam.FirstOrDefault(p => !p.dead);
                                        TemTem t2 = helper.currentTeam.Where(p => !p.dead).Skip(1).FirstOrDefault();
                                        if (helper.tempswapuntilbattle)
                                        {
                                            TemTem ttemp = t1;
                                            t1 = t2;
                                            t2 = ttemp;
                                        }
                                        //actions are listed from left to right
                                        if (actions.Count > 1)
                                        {
                                            //if both capture common.0f kill one?
                                            if (helper.currentRoutine.OnlyCatchFirst && actions[0].action == WildTemConfig.Action.capturecommon && actions[1].action == WildTemConfig.Action.capturecommon)
                                            {
                                                actions[1].action = WildTemConfig.Action.evkill;
                                            }
                                            if ((int)actions[0].action / 10 != (int)actions[1].action / 10)//if not double same FAMILY
                                            {
                                                if (actions.Any(p => p.action == WildTemConfig.Action.superrun) && !actions.Any(p => p.temtem.IsShiny))
                                                {
                                                    turnactions.Add(new TurnAction()
                                                    {
                                                        action = TurnAction.TurnActionenum.run,
                                                        action_taker = t1,
                                                        target = TurnAction.Target.none
                                                    });
                                                    turnactions.Add(new TurnAction()
                                                    {
                                                        action = TurnAction.TurnActionenum.run,
                                                        action_taker = t2,
                                                        target = TurnAction.Target.none
                                                    });
                                                }
                                                else if (actions.Any(p => p.action == WildTemConfig.Action.evkill))
                                                {
                                                    WildTemConfig action = actions.FirstOrDefault(p => p.action == WildTemConfig.Action.evkill);
                                                    //lets kill this temtem. Make sure we don't overkill it?
                                                    WildTemConfig othertem = actions.FirstOrDefault(p => p.action != WildTemConfig.Action.evkill);
                                                    //get highest single dmg move from our team. if its < 100% kill
                                                    //use both temtem to kill it, 
                                                    //ensure slower teamtem doesn't 1 shot the other enemy. If it does, wait

                                                    List<MoveSetResult> simulatedMoves = FightSimulationResult.RunSim(new List<TemTem> { t1, t2 }, true, action.temtem);//.OrderBy(p => p.survivalPercent).ThenByDescending(p => p.dmg).ThenBy(p => p.technique2==null).ThenByDescending(p => p.priority).thenby(p => p.stam)
                                                    if (simulatedMoves.Any(p => p.survivalPercent < .9m))
                                                    {
                                                        //if any single moves can 1 shot always
                                                        if (simulatedMoves.Any(p => p.survivalPercent == 0 && p.technique2 == null))
                                                        {
                                                            MoveSetResult touse = simulatedMoves.OrderByDescending(p => p.speedSum).ThenByDescending(p => p.stam).FirstOrDefault(p => p.technique2 == null && p.survivalPercent == 0);
                                                            //solo solved!
                                                            turnactions.Add(new TurnAction()
                                                            {
                                                                //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                technique = touse.technique,
                                                                action_taker = touse.attacker,
                                                                target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                            });
                                                            TemTem remaining = touse.attacker == t1 ? t2 : t1;
                                                            turnactions.Add(Solve1v1(remaining, othertem, othertem.temtem.left));
                                                        }
                                                        else
                                                        {
                                                            MoveSetResult touse = simulatedMoves.OrderBy(p => p.survivalPercent).ThenBy(p => p.dmg).ThenByDescending(p => p.priority).ThenBy(p => p.stam).FirstOrDefault();
                                                            decimal t1speedmulti = touse.technique.priority * .5m;
                                                            decimal t2speedmulti = touse.technique2.priority * .5m;
                                                            TemTem faster = t1.current_stats.SPD * t1speedmulti >= t2.current_stats.SPD * t2speedmulti ? t1 : t2;
                                                            TemTem slower = t1.current_stats.SPD * t1speedmulti >= t2.current_stats.SPD * t2speedmulti ? t2 : t1;
                                                            Technique fastersmove = touse.attacker == faster ? touse.technique : touse.technique2;
                                                            Technique slowermove = touse.attacker == faster ? touse.technique2 : touse.technique;
                                                            MoveSetResult solomove = simulatedMoves.FirstOrDefault(p => p.attacker == faster && p.technique == fastersmove);
                                                            //we always will add the faster?
                                                            turnactions.Add(new TurnAction()
                                                            {
                                                                //action = (TurnAction.TurnActionenum)(faster.moves.IndexOf(fastersmove) + 1),
                                                                technique = fastersmove,
                                                                action_taker = faster,
                                                                target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                            });
                                                            if (solomove.survivalPercent < 1)
                                                            {
                                                                //if the first move can 1 shot ever. 
                                                                if (solomove.survivalPercent == 0)
                                                                {
                                                                    //we shouldn't be here
                                                                    throw new Exception("we selected a dua move when a solo move can always 1 shot?");
                                                                }
                                                                //if the other move can ever 1 shot the second enemy. 
                                                                decimal survivalpercentOther = othertem.temtem.percentSurvive(slower, slowermove);
                                                                if (survivalpercentOther == 1)//if this move never 1 shot the enemy, we can use it. 
                                                                {
                                                                    turnactions.Add(new TurnAction()
                                                                    {
                                                                        //action = (TurnAction.TurnActionenum)(slower.moves.IndexOf(slowermove) + 1),
                                                                        technique = slowermove,
                                                                        action_taker = slower,
                                                                        target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                    });
                                                                }
                                                                else
                                                                {
                                                                    turnactions.Add(Solve1v1(slower, othertem, othertem.temtem.left));
                                                                }

                                                            }
                                                            else//we never 1 shot with the one move. so just add the second action and go
                                                            {
                                                                turnactions.Add(new TurnAction()
                                                                {
                                                                    //action = (TurnAction.TurnActionenum)(slower.moves.IndexOf(slowermove) + 1),
                                                                    technique = slowermove,
                                                                    action_taker = slower,
                                                                    target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                });
                                                            }
                                                        }
                                                    }

                                                    else
                                                    {
                                                        //highest dmg one where moves.stamcost < 32
                                                        simulatedMoves = simulatedMoves.Where(p => p.stam <= 32).OrderBy(p => p.survivalPercent).ThenByDescending(p => p.dmg).ToList();
                                                        MoveSetResult touse = simulatedMoves.FirstOrDefault();
                                                        turnactions.Add(new TurnAction()
                                                        {
                                                            //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                            technique = touse.technique,
                                                            action_taker = touse.attacker,
                                                            target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                        });
                                                        turnactions.Add(new TurnAction()
                                                        {
                                                            //action = (TurnAction.TurnActionenum)(touse.attacker2.moves.IndexOf(touse.technique2) + 1),
                                                            technique = touse.technique2,
                                                            action_taker = touse.attacker2,
                                                            target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                        });
                                                    }
                                                }
                                                else if (actions.Any(p => p.action == WildTemConfig.Action.capturecommon || p.action == WildTemConfig.Action.capturerareplus || p.action == WildTemConfig.Action.capturerare || p.action == WildTemConfig.Action.capturerareplusplus))
                                                {
                                                    //this should only be possible to reach when run + capture. 

                                                    WildTemConfig action = actions.OrderByDescending(p => (int)p.action).FirstOrDefault();// p => p.action == WildTemConfig.Action.capturecommon || p.action == WildTemConfig.Action.capturerareplus || p.action == WildTemConfig.Action.capturerare || p.action == WildTemConfig.Action.capturerare);
                                                    TurnAction.SubAction subaction = TurnAction.CardFromWildAction(action.action);// == WildTemConfig.Action.capturerareplus ? TurnAction.SubAction.temcardplus : TurnAction.SubAction.temcard;
                                                    if (helper.currentRoutine.isSaiPark)
                                                        subaction = TurnAction.SubAction.temcardsaipark;
                                                    WildTemConfig othertem = actions.FirstOrDefault(p => p != action);
                                                    if (othertem.action != WildTemConfig.Action.evrun)
                                                    {
                                                        throw new Exception("Shouldn't be here logically");
                                                    }
                                                    if (action.temtem.IsShiny)
                                                    {
                                                        if (action.temtem.current_health_percent < .6m)
                                                        {
                                                            turnactions.Add(new TurnAction()
                                                            {
                                                                action = TurnAction.TurnActionenum.item,
                                                                sub_action = subaction,
                                                                action_taker = t1,
                                                                target_TemTem = action.temtem,
                                                            });
                                                            turnactions.Add(new TurnAction()
                                                            {
                                                                action = TurnAction.TurnActionenum.item,
                                                                sub_action = subaction,
                                                                action_taker = t2,
                                                                target_TemTem = action.temtem,
                                                            });
                                                        }
                                                        else
                                                        {

                                                            List<MoveSetResult> results = FightSimulationResult.RunSim(new List<TemTem> { t1, t2 }, true, action.temtem).Where(p => p.survivalPercent == 1).ToList();
                                                            //find the weakest technique?
                                                            int hp = action.temtem.current_health;
                                                            //shoot for 50%?
                                                            results = results.Where(p => p.dmg < hp * .6m).OrderByDescending(p => p.dmg).ToList();
                                                            if (results.Count > 0)
                                                            {
                                                                MoveSetResult touse = results.First();
                                                                turnactions.Add(new TurnAction()
                                                                {
                                                                    //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                    technique = touse.technique,
                                                                    action_taker = touse.attacker,
                                                                    target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,

                                                                });
                                                                if (touse.attacker2 != null)
                                                                {
                                                                    turnactions.Add(new TurnAction()
                                                                    {
                                                                        //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                        technique = touse.technique2,
                                                                        action_taker = touse.attacker2,
                                                                        target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,

                                                                    });
                                                                }
                                                                else
                                                                {
                                                                    turnactions.Add(new TurnAction()
                                                                    {
                                                                        action = TurnAction.TurnActionenum.wait,
                                                                        action_taker = touse.attacker == t1 ? t2 : t1,
                                                                    });
                                                                }

                                                            }
                                                            else
                                                            {
                                                                //if we have no moves, just throw cards?
                                                                //BLEH. 
                                                                //lets check capture rate 

                                                                double capturePercent = action.temtem.GetCatchRate(TemTem.CardFromSubAction(subaction), 1, 1.1, 15);

                                                                if (capturePercent > .5)
                                                                {
                                                                    turnactions.Add(new TurnAction()
                                                                    {
                                                                        action = TurnAction.TurnActionenum.item,
                                                                        sub_action = subaction,
                                                                        action_taker = t1,
                                                                        target_TemTem = action.temtem,
                                                                    });
                                                                    turnactions.Add(new TurnAction()
                                                                    {
                                                                        action = TurnAction.TurnActionenum.item,
                                                                        sub_action = subaction,
                                                                        action_taker = t2,
                                                                        target_TemTem = action.temtem,
                                                                    });
                                                                }
                                                                else // chance of double miss really high. lets try statuses.
                                                                {
                                                                    //try to sleep? 
                                                                    TemTem faster = t1.current_stats.SPD > t2.current_stats.SPD ? t1 : t2;
                                                                    TemTem slower = t1.current_stats.SPD > t2.current_stats.SPD ? t2 : t1;
                                                                    List<Technique> bothmoves = faster.GetStatusMoves(false, true, null, false, action.temtem);
                                                                    bothmoves.AddRange(slower.GetStatusMoves(false, true, null, false, action.temtem));
                                                                    bothmoves = bothmoves.OrderByDescending(p => p.GetMyStatusCatchRateMultiplier()).ToList();
                                                                    Technique touse = bothmoves.FirstOrDefault();
                                                                    if (touse != null)
                                                                    {
                                                                        if (bothmoves.Count(p => p.name == touse.name) > 1)
                                                                        {
                                                                            //just use 1. 
                                                                            turnactions.Add(new TurnAction()
                                                                            {
                                                                                //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                                technique = touse,
                                                                                action_taker = faster,
                                                                                target_TemTem = action.temtem,

                                                                            });
                                                                            turnactions.Add(new TurnAction()
                                                                            {
                                                                                action = TurnAction.TurnActionenum.wait,
                                                                                action_taker = slower,
                                                                                target = TurnAction.Target.none,
                                                                            });
                                                                        }
                                                                        else
                                                                        {
                                                                            TemTem user = faster.moves.Any(p => p.name == touse.name) ? faster : slower;
                                                                            turnactions.Add(new TurnAction()
                                                                            {
                                                                                //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                                technique = touse,
                                                                                action_taker = user,
                                                                                target_TemTem = action.temtem,

                                                                            });
                                                                            turnactions.Add(new TurnAction()
                                                                            {
                                                                                action = TurnAction.TurnActionenum.wait,
                                                                                action_taker = user == faster ? slower : faster,
                                                                                target = TurnAction.Target.none,
                                                                            });

                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        if (helper.currentRoutine.isSaiPark)
                                                                        {
                                                                            Debug.WriteLine("in saipark, low capture chance, cant get higher chance. Human handle");
                                                                            SendScreen("Need human intervention cant capture and don't want to waste sai cards", 50);
                                                                            this.helper.paused = true;
                                                                            return;
                                                                        }
                                                                        else
                                                                        {
                                                                            if (this.helper.shinylowthrows++ > 6)
                                                                            {
                                                                                Debug.WriteLine("Cant self catch shiny. low capture chance, Thrown 12+ cards. Human handle");
                                                                                SendScreen("Cant self catch shiny. low capture chance, Thrown 12+ cards. Human handle", 50);
                                                                                this.helper.paused = true;
                                                                                return;
                                                                            }
                                                                            else
                                                                            {
                                                                                turnactions.Add(new TurnAction()
                                                                                {
                                                                                    action = TurnAction.TurnActionenum.item,
                                                                                    action_taker = faster,
                                                                                    sub_action = subaction,
                                                                                    target_TemTem = action.temtem,
                                                                                });
                                                                                turnactions.Add(new TurnAction()
                                                                                {
                                                                                    action = TurnAction.TurnActionenum.item,
                                                                                    action_taker = slower,
                                                                                    sub_action = subaction,
                                                                                    target_TemTem = action.temtem,
                                                                                });
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        //we aren't killing the other, so we just need to focus capturing the 1
                                                        //TODO rewrite to check capture rate?
                                                        if (action.temtem.current_health_percent <= helper.currentRoutine.CaptureHealthPercent)
                                                        {
                                                            turnactions.Add(new TurnAction()
                                                            {
                                                                action = TurnAction.TurnActionenum.item,
                                                                sub_action = subaction,
                                                                action_taker = t1,
                                                                target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                            });
                                                            turnactions.Add(new TurnAction()
                                                            {
                                                                action = TurnAction.TurnActionenum.item,
                                                                sub_action = subaction,
                                                                action_taker = t2,
                                                                target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                            });
                                                        }
                                                        else
                                                        {
                                                            //Find a way to lower its health between our mons. 
                                                            decimal desiredsurvival = .8m;
                                                            List<MoveSetResult> simulatedMoves = FightSimulationResult.RunSim(new List<TemTem>() { t1, t2 }, true, action.temtem).Where(p => p.survivalPercent > .8m).OrderBy(p => (desiredsurvival - p.survivalPercent)).ThenByDescending(p => p.dmg).ToList();
                                                            //find the best Single use. 
                                                            MoveSetResult touse = simulatedMoves.Where(p => p.attacker2 == null).FirstOrDefault();
                                                            if (touse == null)
                                                            {
                                                                throw new Exception("Cant find a move to use");
                                                            }
                                                            if (touse.dmg >= action.temtem.current_health / 2)
                                                            {
                                                                //acceptible dmg solo to do half current hp?
                                                                turnactions.Add(new TurnAction()
                                                                {
                                                                    //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                    technique = touse.technique,
                                                                    action_taker = touse.attacker,
                                                                    target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,

                                                                });
                                                                TemTem other = touse.attacker == t1 ? t2 : t1;
                                                                turnactions.Add(Solve1v1(other, othertem, othertem.temtem.left));
                                                            }
                                                            else
                                                            {
                                                                MoveSetResult doubleuse = simulatedMoves.Where(p => p.attacker2 != null).FirstOrDefault();
                                                                turnactions.Add(new TurnAction()
                                                                {
                                                                    //action = (TurnAction.TurnActionenum)(doubleuse.attacker.moves.IndexOf(doubleuse.technique) + 1),
                                                                    technique = doubleuse.technique,
                                                                    action_taker = doubleuse.attacker,
                                                                    target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,

                                                                });
                                                                turnactions.Add(new TurnAction()
                                                                {
                                                                    //action = (TurnAction.TurnActionenum)(doubleuse.attacker2.moves.IndexOf(doubleuse.technique2) + 1),
                                                                    technique = doubleuse.technique2,
                                                                    action_taker = doubleuse.attacker2,
                                                                    target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                });
                                                            }
                                                        }
                                                    }
                                                }
                                                else //run? 
                                                {
                                                    //because we required different actions and we shouldn't be able to get split with only 1 remaning actions. 
                                                    throw new Exception("We shouldn't be able to get here");
                                                    turnactions.Add(new TurnAction()
                                                    {
                                                        action = TurnAction.TurnActionenum.run,
                                                        action_taker = t1,
                                                    });
                                                    turnactions.Add(new TurnAction()
                                                    {
                                                        action = TurnAction.TurnActionenum.run,
                                                        action_taker = t2,
                                                    });
                                                }

                                            }
                                            else // same action yay
                                            {
                                                if (actions.Any(p => p.action == WildTemConfig.Action.evkill))
                                                {
                                                    WildTemConfig action = actions.First();
                                                    //lets kill this temtem. Overkill is fine
                                                    WildTemConfig othertem = actions.Last();

                                                    List<MoveSetResult> simulatedMoves = FightSimulationResult.RunSim(new List<TemTem>() { t1, t2 }, false, action.temtem, othertem.temtem).OrderBy(p => p.technique2 == null).ThenByDescending(p => p.dmg + p.dmg2).ToList();
                                                    //any single moves always 1 shot?
                                                    if (simulatedMoves.Any(p => p.survivalPercent == 0 && p.survivalPercent2 == 0))
                                                    {
                                                        MoveSetResult touse = simulatedMoves.Where(p => p.survivalPercent == 0 && p.survivalPercent2 == 0).OrderByDescending(p => p.dmg + p.dmg2).FirstOrDefault();
                                                        turnactions.Add(new TurnAction()
                                                        {
                                                            technique = touse.technique,
                                                            action_taker = touse.attacker,
                                                            target = touse.defender.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right
                                                        });
                                                        if (touse.attacker2 != null) // is left correct? defender 1 incase we needed double hits to kill? 
                                                        {
                                                            turnactions.Add(new TurnAction()
                                                            {
                                                                technique = touse.technique2,
                                                                action_taker = touse.attacker2,
                                                                target = touse.defender.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right
                                                            });
                                                        }
                                                        else
                                                        {
                                                            turnactions.Add(new TurnAction()
                                                            {
                                                                action_taker = touse.attacker == t1 ? t2 : t1,
                                                                action = TurnAction.TurnActionenum.wait,
                                                                target = TurnAction.Target.none,

                                                            });
                                                        }
                                                    }
                                                    else if (simulatedMoves.Any(p => p.survivalPercent == 0 && p.technique2 == null))
                                                    {
                                                        MoveSetResult touse = simulatedMoves.Where(p => p.survivalPercent == 0 && p.technique2 == null).OrderByDescending(p => p.dmg + p.dmg2).ThenByDescending(p => p.priority).ThenBy(p => p.stam).FirstOrDefault();
                                                        turnactions.Add(new TurnAction()
                                                        {
                                                            //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                            technique = touse.technique,
                                                            action_taker = touse.attacker,
                                                            target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                        });
                                                        TemTem remaining = touse.attacker == t1 ? t2 : t1;
                                                        turnactions.Add(Solve1v1(remaining, othertem, othertem.temtem.left));
                                                    }
                                                    else if (simulatedMoves.Any(p => p.survivalPercent == 0))
                                                    {
                                                        //if any duo moves can kill always. 
                                                        MoveSetResult touse = simulatedMoves.Where(p => p.survivalPercent == 0).OrderByDescending(p => p.priority).ThenBy(p => p.stam).FirstOrDefault();
                                                        turnactions.Add(new TurnAction()
                                                        {
                                                            //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                            technique = touse.technique,
                                                            action_taker = touse.attacker,
                                                            target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                        });
                                                        turnactions.Add(new TurnAction()
                                                        {
                                                            //action = (TurnAction.TurnActionenum)(touse.attacker2.moves.IndexOf(touse.technique2) + 1),
                                                            technique = touse.technique2,
                                                            action_taker = touse.attacker2,
                                                            target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                        });
                                                    }
                                                    else
                                                    {
                                                        //max dmg
                                                        MoveSetResult touse = simulatedMoves.OrderByDescending(p => p.dmg + p.dmg2).FirstOrDefault();
                                                        turnactions.Add(new TurnAction()
                                                        {
                                                            //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                            technique = touse.technique,
                                                            action_taker = touse.attacker,
                                                            target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                        });
                                                        if (touse.attacker2 != null)
                                                            turnactions.Add(new TurnAction()
                                                            {
                                                                //action = (TurnAction.TurnActionenum)(touse.attacker2.moves.IndexOf(touse.technique2) + 1),
                                                                technique = touse.technique2,
                                                                action_taker = touse.attacker2,
                                                                target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                            });
                                                        else
                                                            turnactions.Add(new TurnAction()
                                                            {
                                                                //action = (TurnAction.TurnActionenum)(touse.attacker2.moves.IndexOf(touse.technique2) + 1),
                                                                action = TurnAction.TurnActionenum.wait,
                                                                action_taker = touse.attacker == t1 ? t2 : t1,
                                                                target = TurnAction.Target.none,
                                                            });
                                                    }

                                                }
                                                else if (actions.Any(p => p.action == WildTemConfig.Action.capturecommon || p.action == WildTemConfig.Action.capturerareplus || p.action == WildTemConfig.Action.capturerare || p.action == WildTemConfig.Action.capturerareplusplus))
                                                {
                                                    //very similar to above capture except with extra turn we also try to injure. Solve 1v1 should solve. 
                                                    WildTemConfig action = actions.OrderByDescending(p => (int)p.action).ThenBy(p => p.temtem.current_health_percent).First();

                                                    //lets kill this temtem. Make sure we don't overkill it?
                                                    WildTemConfig othertem = actions.OrderByDescending(p => (int)p.action).ThenBy(p => p.temtem.current_health_percent).Last();

                                                    if (turnactions.Count == 0)
                                                    {
                                                        if (actions.Any(p => p.temtem.IsShiny))
                                                        {
                                                            action = actions.FirstOrDefault(p => p.temtem.IsShiny);//handle shiny first?
                                                            othertem = actions.Where(p => p != action).FirstOrDefault();
                                                        }
                                                        TurnAction.SubAction subaction = TurnAction.CardFromWildAction(action.action);// == WildTemConfig.Action.capturerareplus ? TurnAction.SubAction.temcardplus : TurnAction.SubAction.temcard;
                                                        if (this.helper.currentRoutine.name.ToLower().Contains("sai") || this.helper.currentRoutine.name.ToLower().Contains("safari"))
                                                            subaction = TurnAction.SubAction.temcardsaipark;
                                                        if (action.temtem.IsShiny)
                                                        {
                                                            if (action.temtem.current_health_percent <= .6m)
                                                            {
                                                                turnactions.Add(new TurnAction()
                                                                {
                                                                    action = TurnAction.TurnActionenum.item,
                                                                    sub_action = subaction,
                                                                    action_taker = t1,
                                                                    target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                });
                                                                turnactions.Add(new TurnAction()
                                                                {
                                                                    action = TurnAction.TurnActionenum.item,
                                                                    sub_action = subaction,
                                                                    action_taker = t2,
                                                                    target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                });
                                                            }
                                                            else
                                                            {
                                                                List<MoveSetResult> results = FightSimulationResult.RunSim(new List<TemTem> { t1, t2 }, true, action.temtem).Where(p => p.survivalPercent == 1).ToList();
                                                                //find the weakest technique?
                                                                int hp = action.temtem.current_health;
                                                                //shoot for 50%?
                                                                results = results.Where(p => p.dmg < hp * .6m).OrderByDescending(p => p.dmg).ToList();
                                                                if (results.Count > 0)
                                                                {
                                                                    MoveSetResult touse = results.First();
                                                                    turnactions.Add(new TurnAction()
                                                                    {
                                                                        //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                        technique = touse.technique,
                                                                        action_taker = touse.attacker,
                                                                        target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,

                                                                    });
                                                                    if (touse.attacker2 != null)
                                                                    {
                                                                        turnactions.Add(new TurnAction()
                                                                        {
                                                                            //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                            technique = touse.technique2,
                                                                            action_taker = touse.attacker2,
                                                                            target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,

                                                                        });
                                                                    }
                                                                    else
                                                                    {
                                                                        turnactions.Add(new TurnAction()
                                                                        {
                                                                            action = TurnAction.TurnActionenum.wait,
                                                                            action_taker = touse.attacker == t1 ? t2 : t1,
                                                                        });
                                                                    }

                                                                }
                                                                else
                                                                {
                                                                    //if we have no moves, just throw cards?
                                                                    //BLEH. 
                                                                    //lets check capture rate 

                                                                    double capturePercent = action.temtem.GetCatchRate(TemTem.CardFromSubAction(subaction), 1, 1.1, 15);

                                                                    if (capturePercent > .5)
                                                                    {
                                                                        turnactions.Add(new TurnAction()
                                                                        {
                                                                            action = TurnAction.TurnActionenum.item,
                                                                            sub_action = subaction,
                                                                            action_taker = t1,
                                                                            target_TemTem = action.temtem,
                                                                        });
                                                                        turnactions.Add(new TurnAction()
                                                                        {
                                                                            action = TurnAction.TurnActionenum.item,
                                                                            sub_action = subaction,
                                                                            action_taker = t2,
                                                                            target_TemTem = action.temtem,
                                                                        });
                                                                    }
                                                                    else // chance of double miss really high. lets try statuses.
                                                                    {
                                                                        //try to sleep? 
                                                                        TemTem faster = t1.current_stats.SPD > t2.current_stats.SPD ? t1 : t2;
                                                                        TemTem slower = t1.current_stats.SPD > t2.current_stats.SPD ? t2 : t1;
                                                                        List<Technique> bothmoves = faster.GetStatusMoves(false, true, null, false, action.temtem);
                                                                        bothmoves.AddRange(slower.GetStatusMoves(false, true, null, false, action.temtem));
                                                                        bothmoves = bothmoves.OrderByDescending(p => p.GetMyStatusCatchRateMultiplier()).ToList();
                                                                        Technique touse = bothmoves.FirstOrDefault();
                                                                        if (touse != null)
                                                                        {
                                                                            if (bothmoves.Count(p => p.name == touse.name) > 1)
                                                                            {
                                                                                //just use 1. 
                                                                                turnactions.Add(new TurnAction()
                                                                                {
                                                                                    //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                                    technique = touse,
                                                                                    action_taker = faster,
                                                                                    target_TemTem = action.temtem,

                                                                                });
                                                                                turnactions.Add(new TurnAction()
                                                                                {
                                                                                    action = TurnAction.TurnActionenum.wait,
                                                                                    action_taker = slower,
                                                                                    target = TurnAction.Target.none,
                                                                                });
                                                                            }
                                                                            else
                                                                            {
                                                                                TemTem user = faster.moves.Any(p => p.name == touse.name) ? faster : slower;
                                                                                turnactions.Add(new TurnAction()
                                                                                {
                                                                                    //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                                    technique = touse,
                                                                                    action_taker = user,
                                                                                    target_TemTem = action.temtem,

                                                                                });
                                                                                turnactions.Add(new TurnAction()
                                                                                {
                                                                                    action = TurnAction.TurnActionenum.wait,
                                                                                    action_taker = user == faster ? slower : faster,
                                                                                    target = TurnAction.Target.none,
                                                                                });

                                                                            }
                                                                        }
                                                                        else
                                                                        {
                                                                            if (helper.currentRoutine.isSaiPark)
                                                                            {
                                                                                Debug.WriteLine("in saipark, low capture chance, cant get higher chance. Human handle");
                                                                                SendScreen("Need human intervention cant capture and don't want to waste sai cards", 50);
                                                                                this.helper.paused = true;
                                                                                return;
                                                                            }
                                                                            else
                                                                            {
                                                                                if (this.helper.shinylowthrows++ > 6)
                                                                                {
                                                                                    Debug.WriteLine("Cant self catch shiny. low capture chance, Thrown 12+ cards. Human handle");
                                                                                    SendScreen("Cant self catch shiny. low capture chance, Thrown 12+ cards. Human handle", 50);
                                                                                    this.helper.paused = true;
                                                                                    return;
                                                                                }
                                                                                else
                                                                                {
                                                                                    turnactions.Add(new TurnAction()
                                                                                    {
                                                                                        action = TurnAction.TurnActionenum.item,
                                                                                        action_taker = faster,
                                                                                        sub_action = subaction,
                                                                                        target_TemTem = action.temtem,
                                                                                    });
                                                                                    turnactions.Add(new TurnAction()
                                                                                    {
                                                                                        action = TurnAction.TurnActionenum.item,
                                                                                        action_taker = slower,
                                                                                        sub_action = subaction,
                                                                                        target_TemTem = action.temtem,
                                                                                    });
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            //we are capturing both
                                                            if (actions.Any(p => p.temtem.current_health_percent < helper.currentRoutine.CaptureHealthPercent))
                                                            {
                                                                //check for useable status moves?
                                                                action = actions.OrderBy(p => p.temtem.current_health_percent).First();
                                                                othertem = actions.OrderBy(p => p.temtem.current_health_percent).Last();
                                                                double capturePercent = action.temtem.GetCatchRate(TemTem.CardFromSubAction(subaction), 1, 1.1, 15);
                                                                double capturePercent2 = othertem.temtem.GetCatchRate(TemTem.CardFromSubAction(subaction), 1, 1.1, 15);
                                                                if (capturePercent > .7 && capturePercent2 > .7)
                                                                {
                                                                    turnactions.Add(new TurnAction()
                                                                    {
                                                                        action = TurnAction.TurnActionenum.item,
                                                                        sub_action = subaction,
                                                                        action_taker = t1,
                                                                        target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                    });
                                                                    turnactions.Add(new TurnAction()
                                                                    {
                                                                        action = TurnAction.TurnActionenum.item,
                                                                        sub_action = subaction,
                                                                        action_taker = t2,
                                                                        target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                    });
                                                                }
                                                                if (capturePercent >= .9)
                                                                {
                                                                    //solve the other 2v1? who do we send to a 1v1?
                                                                    List<MoveSetResult> simulatedMoves = FightSimulationResult.RunSim(new List<TemTem>() { t1, t2 }, true, othertem.temtem)
                                                                    .Where(p => p.survivalPercent > .8m && p.attacker2 == null).OrderByDescending(p => p.dmg).ToList();
                                                                    MoveSetResult touse = simulatedMoves.FirstOrDefault();
                                                                    if (touse != null)
                                                                    {

                                                                        turnactions.Add(new TurnAction()
                                                                        {
                                                                            //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                            technique = touse.technique,
                                                                            action_taker = touse.attacker,
                                                                            target_TemTem = othertem.temtem
                                                                        });
                                                                        turnactions.Add(new TurnAction()
                                                                        {
                                                                            action = TurnAction.TurnActionenum.item,
                                                                            sub_action = subaction,
                                                                            action_taker = touse.attacker == t1 ? t2 : t1,
                                                                            target_TemTem = action.temtem,
                                                                        });

                                                                    }
                                                                    else
                                                                    {
                                                                        //uhh... huh? this shouldn't happen really. 
                                                                        //throw another card?
                                                                        //yea this shouldn't happen. 
                                                                        turnactions.Add(new TurnAction()
                                                                        {
                                                                            action = TurnAction.TurnActionenum.item,
                                                                            sub_action = subaction,
                                                                            action_taker = t1,
                                                                            target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                        });
                                                                        turnactions.Add(Solve1v1(t2, othertem, othertem.temtem.left));
                                                                    }
                                                                }
                                                                else if (capturePercent >= .56) //double miss is 19% chance. 80% chance success
                                                                {
                                                                    //throw both cards?
                                                                    turnactions.Add(new TurnAction()
                                                                    {
                                                                        action = TurnAction.TurnActionenum.item,
                                                                        sub_action = subaction,
                                                                        action_taker = t1,
                                                                        target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                    });
                                                                    turnactions.Add(new TurnAction()
                                                                    {
                                                                        action = TurnAction.TurnActionenum.item,
                                                                        sub_action = subaction,
                                                                        action_taker = t2,
                                                                        target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                    });
                                                                }
                                                                else // chance of double miss really high. lets try statuses.
                                                                {
                                                                    //try to sleep? 



                                                                    TemTem faster = t1.current_stats.SPD > t2.current_stats.SPD ? t1 : t2;
                                                                    TemTem slower = t1.current_stats.SPD > t2.current_stats.SPD ? t2 : t1;
                                                                    Technique.StatusEffect statusfound = Technique.StatusEffect.none;
                                                                    Technique.StatusEffect statusfound2 = Technique.StatusEffect.none;
                                                                    bool alert = action.temtem.status1 == Technique.StatusEffect.alerted || action.temtem.status2 == Technique.StatusEffect.alerted;
                                                                    List<Technique> fastermoves = faster.GetStatusMoves(false, true, null, false, action.temtem);
                                                                    if (fastermoves.Count > 0)
                                                                    {

                                                                        Technique sleep = fastermoves.OrderByDescending(p => p.GetMyStatusCatchRateMultiplier()).FirstOrDefault();
                                                                        //we can use another move?
                                                                        //see if we need more dmg for capture rate?
                                                                        //we are inside of HP threshhold already... 
                                                                        TurnAction act = new TurnAction()
                                                                        {
                                                                            technique = sleep,
                                                                            action_taker = faster,
                                                                            target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right
                                                                        };
                                                                        turnactions.Add(act);
                                                                        //turnactions.Add(Solve1v1(slower, othertem, othertem.temtem.left));
                                                                        statusfound = sleep.status_effect1;
                                                                        statusfound2 = sleep.status_effect2;
                                                                        break;
                                                                    }
                                                                    else
                                                                    {
                                                                        turnactions.Add(new TurnAction()
                                                                        {
                                                                            action = TurnAction.TurnActionenum.item,
                                                                            sub_action = subaction,
                                                                            action_taker = faster,
                                                                            target_TemTem = action.temtem,
                                                                        });
                                                                    }
                                                                    if (statusfound == Technique.StatusEffect.none || statusfound2 == Technique.StatusEffect.none)
                                                                    {
                                                                        fastermoves = slower.GetStatusMoves(false, true, null, false);
                                                                        if (fastermoves.Count > 0)
                                                                        {
                                                                            Technique sleep = fastermoves.OrderByDescending(p => p.GetMyStatusCatchRateMultiplier()).FirstOrDefault();
                                                                            TurnAction act = new TurnAction()
                                                                            {
                                                                                technique = sleep,
                                                                                action_taker = slower,
                                                                                target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right
                                                                            };
                                                                            turnactions.Add(act);
                                                                            //turnactions.Add(Solve1v1(slower, othertem, othertem.temtem.left));
                                                                            statusfound2 = sleep.status_effect1;
                                                                            break;
                                                                        }
                                                                        else
                                                                        {
                                                                            turnactions.Add(new TurnAction()
                                                                            {
                                                                                action = TurnAction.TurnActionenum.item,
                                                                                sub_action = subaction,
                                                                                action_taker = slower,
                                                                                target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                            });

                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        //see if slower also has statuses for other tem.
                                                                        fastermoves = slower.GetStatusMoves(false, true, null, false, othertem.temtem);
                                                                        if (fastermoves.Count > 0)
                                                                        {
                                                                            Technique sleep = fastermoves.OrderByDescending(p => p.GetMyStatusCatchRateMultiplier()).FirstOrDefault();
                                                                            //we can use another move?
                                                                            //see if we need more dmg for capture rate?
                                                                            //we are inside of HP threshhold already... 
                                                                            TurnAction act = new TurnAction()
                                                                            {
                                                                                technique = sleep,
                                                                                action_taker = slower,
                                                                                target_TemTem = othertem.temtem
                                                                            };
                                                                            turnactions.Add(act);
                                                                            //turnactions.Add(Solve1v1(slower, othertem, othertem.temtem.left));
                                                                            break;
                                                                        }
                                                                        else
                                                                        {
                                                                            turnactions.Add(new TurnAction()
                                                                            {
                                                                                action = TurnAction.TurnActionenum.item,
                                                                                sub_action = subaction,
                                                                                action_taker = slower,
                                                                                target_TemTem = action.temtem
                                                                            });
                                                                        }
                                                                        //check if status is sleep and im faster? if im not i can solve the other 1v1? 
                                                                    }
                                                                }
                                                            }
                                                            else
                                                            {
                                                                //Find a way to lower its health between our mons. 
                                                                decimal desiredsurvival = .8m;
                                                                List<MoveSetResult> simulatedMoves = FightSimulationResult.RunSim(new List<TemTem>() { t1, t2 }, false, action.temtem, othertem.temtem)
                                                                    .Where(p => p.survivalPercent > desiredsurvival && (p.survivalPercent2 == -1 || p.survivalPercent2 > desiredsurvival)).ToList();

                                                                MoveSetResult aoemove = simulatedMoves.Where(p => p.dmg2 != 0).OrderByDescending(p => p.hpDmgPercent + p.hpDmgPercent2).FirstOrDefault();
                                                                if (aoemove != null)
                                                                {
                                                                    turnactions.Add(new TurnAction()
                                                                    {
                                                                        //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                        technique = aoemove.technique,
                                                                        action_taker = aoemove.attacker,
                                                                        target = TurnAction.Target.enemy_doesnt_matter,
                                                                    });
                                                                    if (aoemove.attacker2 != null)
                                                                        turnactions.Add(new TurnAction()
                                                                        {
                                                                            //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                            technique = aoemove.technique2,
                                                                            action_taker = aoemove.attacker2,
                                                                            target = aoemove.defender2.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right
                                                                        });
                                                                    else
                                                                        turnactions.Add(new TurnAction()
                                                                        {
                                                                            //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                            technique = aoemove.technique2,
                                                                            action_taker = aoemove.attacker2,
                                                                            target = aoemove.defender.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right
                                                                        });
                                                                }
                                                                else
                                                                {
                                                                    MoveSetResult touse = simulatedMoves.OrderByDescending(p => p.dmg).Where(p => p.attacker2 == null).FirstOrDefault();//TODO FIXME aoes?
                                                                    if (touse != null)
                                                                    {
                                                                        if (touse.dmg >= action.temtem.current_health / 2)
                                                                        {
                                                                            //acceptible dmg solo to do half current hp?
                                                                            turnactions.Add(new TurnAction()
                                                                            {
                                                                                //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                                technique = touse.technique,
                                                                                action_taker = touse.attacker,
                                                                                target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                            });
                                                                            TemTem other = touse.attacker == t1 ? t2 : t1;
                                                                            if (touse.dmg2 != 0)
                                                                                turnactions.Add(Solve1v1(other, othertem, othertem.temtem.left));
                                                                            else
                                                                                turnactions.Add(new TurnAction()
                                                                                {
                                                                                    action = TurnAction.TurnActionenum.wait,
                                                                                    action_taker = other,
                                                                                    target = othertem.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                                });
                                                                        }
                                                                        else
                                                                        {
                                                                            MoveSetResult doubleuse = simulatedMoves.Where(p => p.attacker2 != null).FirstOrDefault();
                                                                            turnactions.Add(new TurnAction()
                                                                            {
                                                                                //action = (TurnAction.TurnActionenum)(doubleuse.attacker.moves.IndexOf(doubleuse.technique) + 1),
                                                                                technique = doubleuse.technique,
                                                                                action_taker = doubleuse.attacker,
                                                                                target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,

                                                                            });
                                                                            turnactions.Add(new TurnAction()
                                                                            {
                                                                                //action = (TurnAction.TurnActionenum)(doubleuse.attacker2.moves.IndexOf(doubleuse.technique2) + 1),
                                                                                technique = doubleuse.technique2,
                                                                                action_taker = doubleuse.attacker2,
                                                                                target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                            });
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        turnactions.Add(new TurnAction()
                                                                        {
                                                                            action = TurnAction.TurnActionenum.item,
                                                                            sub_action = subaction,
                                                                            action_taker = t1,
                                                                            target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                        });
                                                                        turnactions.Add(new TurnAction()
                                                                        {
                                                                            action = TurnAction.TurnActionenum.item,
                                                                            sub_action = subaction,
                                                                            action_taker = t2,
                                                                            target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                        });
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    if (t1.number == 123// t1.name == "Nessla"
                                                        && t2.number == 123// t2.name == "Nessla"
                                                        && helper.currentRoutine.enable_nessla_healing
                                                        && (GetSelfLeftHealthPercent() < .8m || GetSelfRightHealthPercent() < .8m))
                                                    {
                                                        if (!helper.currentRoutine.tv_type.HasValue)
                                                        {
                                                            //can we heal? :/
                                                            //faster one self target
                                                            TemTem faster = t1.current_stats.SPD >= t2.current_stats.SPD ? t1 : t2;
                                                            TemTem slower = t1.current_stats.SPD >= t2.current_stats.SPD ? t2 : t1;
                                                            if (faster.moves.Any(p => p.name == "Chain Lightning"))
                                                            {
                                                                if (slower.moves.Any(p => p.name == "Chain Lightning"))
                                                                    turnactions.Add(new TurnAction()
                                                                    {
                                                                        //action = (TurnAction.TurnActionenum)(faster.moves.IndexOf(faster.moves.FirstOrDefault(p => p.name == "Chain Lightning")) + 1),
                                                                        technique = faster.moves.FirstOrDefault(p => p.name == "Chain Lightning"),
                                                                        action_taker = faster,
                                                                        target = TurnAction.Target.self_right,
                                                                    });
                                                                else
                                                                    turnactions.Add(new TurnAction()
                                                                    {
                                                                        //action = (TurnAction.TurnActionenum)(faster.moves.IndexOf(faster.moves.FirstOrDefault(p => p.name == "Chain Lightning")) + 1),
                                                                        technique = faster.moves.FirstOrDefault(p => p.name == "Chain Lightning"),
                                                                        action_taker = faster,
                                                                        target = (rand.Next(1, 100) < 50 ? TurnAction.Target.enemy_left : TurnAction.Target.self_right),

                                                                    });
                                                            }
                                                            else
                                                            {
                                                                turnactions.Add(new TurnAction()
                                                                {
                                                                    action = TurnAction.TurnActionenum.wait,
                                                                    action_taker = faster,
                                                                });
                                                            }
                                                            if (slower.moves.Any(p => p.name == "Chain Lightning"))
                                                            {
                                                                turnactions.Add(new TurnAction()
                                                                {
                                                                    //action = (TurnAction.TurnActionenum)(slower.moves.IndexOf(slower.moves.FirstOrDefault(p => p.name == "Chain Lightning")) + 1),
                                                                    technique = slower.moves.FirstOrDefault(p => p.name == "Chain Lightning"),
                                                                    action_taker = slower,
                                                                    target = TurnAction.Target.enemy_left,
                                                                });
                                                            }
                                                            else
                                                            {
                                                                turnactions.Add(new TurnAction()
                                                                {
                                                                    action = TurnAction.TurnActionenum.wait,
                                                                    action_taker = slower,
                                                                });
                                                            }
                                                            if (turnactions.All(p => p.action == TurnAction.TurnActionenum.wait))
                                                            {
                                                                //throw new Exception("Why we waiting, both nessla no heal move?");
                                                                //stupid setup. just run. 
                                                                SetMainStatus("Cant heal no chain lightning?");
                                                                turnactions = new List<TurnAction>();
                                                                turnactions.Add(new TurnAction()
                                                                {
                                                                    action = TurnAction.TurnActionenum.run,
                                                                    action_taker = t1,

                                                                });
                                                                turnactions.Add(new TurnAction()
                                                                {
                                                                    action = TurnAction.TurnActionenum.run,
                                                                    action_taker = t2,

                                                                });
                                                            }
                                                        }
                                                        else
                                                        {
                                                            turnactions.Add(new TurnAction()
                                                            {
                                                                action = TurnAction.TurnActionenum.run,
                                                                action_taker = t1,

                                                            });
                                                            turnactions.Add(new TurnAction()
                                                            {
                                                                action = TurnAction.TurnActionenum.run,
                                                                action_taker = t2,

                                                            });
                                                            //both target self right?
                                                        }
                                                    }
                                                    else
                                                    {
                                                        //run?
                                                        turnactions.Add(new TurnAction()
                                                        {
                                                            action = TurnAction.TurnActionenum.run,
                                                            action_taker = t1,

                                                        });
                                                        turnactions.Add(new TurnAction()
                                                        {
                                                            action = TurnAction.TurnActionenum.run,
                                                            action_taker = t2,

                                                        });
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            //Just 2v1. TODO move this to its own method maybe? 
                                            WildTemConfig action = actions.FirstOrDefault();
                                            switch (action.action)
                                            {
                                                case WildTemConfig.Action.evkill:
                                                    {
                                                        if (t1.number == 123// t1.name == "Nessla"
                                                            && t2.number == 123// t2.name == "Nessla"
                                                            && helper.currentRoutine.enable_nessla_healing
                                                            && (GetSelfLeftHealthPercent() < .8m || GetSelfRightHealthPercent() < .8m))
                                                        {

                                                            if (t1.moves.Any(p => p.name == "Chain Lightning"))
                                                            {
                                                                turnactions.Add(new TurnAction()
                                                                {
                                                                    //action = (TurnAction.TurnActionenum)(t1.moves.IndexOf(t1.moves.FirstOrDefault(p => p.name == "Chain Lightning")) + 1),
                                                                    technique = t1.moves.FirstOrDefault(p => p.name == "Chain Lightning"),
                                                                    action_taker = t1,
                                                                    target = TurnAction.Target.self_right,
                                                                });
                                                            }
                                                            else
                                                            {
                                                                turnactions.Add(new TurnAction()
                                                                {
                                                                    action = TurnAction.TurnActionenum.wait,
                                                                    action_taker = t1,
                                                                });
                                                            }
                                                            if (t2.moves.Any(p => p.name == "Chain Lightning"))
                                                            {
                                                                turnactions.Add(new TurnAction()
                                                                {
                                                                    //action = (TurnAction.TurnActionenum)(t2.moves.IndexOf(t2.moves.FirstOrDefault(p => p.name == "Chain Lightning")) + 1),
                                                                    technique = t2.moves.FirstOrDefault(p => p.name == "Chain Lightning"),
                                                                    action_taker = t2,

                                                                });
                                                            }
                                                            else
                                                            {
                                                                turnactions.Add(new TurnAction()
                                                                {
                                                                    action = TurnAction.TurnActionenum.wait,
                                                                    action_taker = t2,
                                                                });
                                                            }
                                                            if (turnactions.All(p => p.action == TurnAction.TurnActionenum.wait))
                                                            {
                                                                //throw new Exception("Why we waiting, both nessla no heal move?");
                                                                //stupid setup. just run. 
                                                                SetMainStatus("Cant heal no chain lightning?");
                                                                turnactions = new List<TurnAction>();
                                                            }
                                                        }
                                                        if (turnactions.Count == 0)
                                                        {
                                                            List<MoveSetResult> simulatedMoves = FightSimulationResult.RunSim(new List<TemTem>() { t1, t2 }, false, action.temtem).OrderBy(p => p.survivalPercent).ThenByDescending(p => p.priority).ThenBy(p => p.dmg).ToList();
                                                            MoveSetResult touse = simulatedMoves.FirstOrDefault();
                                                            turnactions.Add(new TurnAction()
                                                            {
                                                                //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                technique = touse.technique,
                                                                action_taker = touse.attacker,
                                                                target = TurnAction.Target.enemy_doesnt_matter
                                                            });
                                                            if (touse.attacker2 == null)
                                                                turnactions.Add(new TurnAction()
                                                                {
                                                                    //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                    action = TurnAction.TurnActionenum.wait,
                                                                    action_taker = touse.attacker == t1 ? t2 : t1,

                                                                });
                                                            else
                                                                turnactions.Add(new TurnAction()
                                                                {
                                                                    //action = (TurnAction.TurnActionenum)(touse.attacker2.moves.IndexOf(touse.technique2) + 1),
                                                                    technique = touse.technique2,
                                                                    action_taker = touse.attacker2,
                                                                    target = TurnAction.Target.enemy_doesnt_matter
                                                                });
                                                        }
                                                        break;
                                                    }
                                                case WildTemConfig.Action.capturecommon:
                                                case WildTemConfig.Action.capturerare:
                                                case WildTemConfig.Action.capturerareplus:
                                                case WildTemConfig.Action.capturerareplusplus:
                                                    {
                                                        if (action.action == WildTemConfig.Action.capturecommon
                                                            && t1.number == 123// t1.name == "Nessla"
                                                            && t2.number == 123// t2.name == "Nessla"
                                                            && helper.currentRoutine.enable_nessla_healing
                                                            && enemies[0].current_health_percent == 1
                                                            && (GetSelfLeftHealthPercent() < .8m || GetSelfRightHealthPercent() < .8m))
                                                        {
                                                            if (!helper.currentRoutine.tv_type.HasValue)
                                                            {
                                                                //can we heal? :/
                                                                //faster one self target
                                                                TemTem faster = t1.current_stats.SPD >= t2.current_stats.SPD ? t1 : t2;
                                                                TemTem slower = t1.current_stats.SPD >= t2.current_stats.SPD ? t2 : t1;
                                                                if (faster.moves.Any(p => p.name == "Chain Lightning"))
                                                                {
                                                                    if (slower.moves.Any(p => p.name == "Chain Lightning"))
                                                                        turnactions.Add(new TurnAction()
                                                                        {
                                                                            //action = (TurnAction.TurnActionenum)(faster.moves.IndexOf(faster.moves.FirstOrDefault(p => p.name == "Chain Lightning")) + 1),
                                                                            technique = faster.moves.FirstOrDefault(p => p.name == "Chain Lightning"),
                                                                            action_taker = faster,
                                                                            target = TurnAction.Target.self_right,
                                                                        });
                                                                    else
                                                                        turnactions.Add(new TurnAction()
                                                                        {
                                                                            //action = (TurnAction.TurnActionenum)(faster.moves.IndexOf(faster.moves.FirstOrDefault(p => p.name == "Chain Lightning")) + 1),
                                                                            technique = faster.moves.FirstOrDefault(p => p.name == "Chain Lightning"),
                                                                            action_taker = faster,
                                                                            target = (rand.Next(1, 100) < 50 ? TurnAction.Target.none : TurnAction.Target.self_right),

                                                                        });
                                                                }
                                                                else
                                                                {
                                                                    turnactions.Add(new TurnAction()
                                                                    {
                                                                        action = TurnAction.TurnActionenum.wait,
                                                                        action_taker = faster,
                                                                    });
                                                                }
                                                                if (slower.moves.Any(p => p.name == "Chain Lightning"))
                                                                {
                                                                    turnactions.Add(new TurnAction()
                                                                    {
                                                                        //action = (TurnAction.TurnActionenum)(slower.moves.IndexOf(slower.moves.FirstOrDefault(p => p.name == "Chain Lightning")) + 1),
                                                                        technique = slower.moves.FirstOrDefault(p => p.name == "Chain Lightning"),
                                                                        action_taker = slower,
                                                                    });
                                                                }
                                                                else
                                                                {
                                                                    turnactions.Add(new TurnAction()
                                                                    {
                                                                        action = TurnAction.TurnActionenum.wait,
                                                                        action_taker = slower,
                                                                    });
                                                                }
                                                                if (turnactions.All(p => p.action == TurnAction.TurnActionenum.wait))
                                                                {
                                                                    //throw new Exception("Why we waiting, both nessla no heal move?");
                                                                    //stupid setup. just run. 
                                                                    SetMainStatus("Cant heal no chain lightning?");
                                                                    turnactions = new List<TurnAction>();

                                                                }
                                                            }
                                                        }
                                                        if (turnactions.Count == 0)
                                                        {

                                                            TurnAction.SubAction subaction = TurnAction.CardFromWildAction(action.action);// action.action == WildTemConfig.Action.capturerareplus ? TurnAction.SubAction.temcardplus : TurnAction.SubAction.temcard; ;

                                                            if (action.temtem.IsShiny)
                                                            {
                                                                if (action.temtem.current_health_percent <= .6m)
                                                                {
                                                                    turnactions.Add(new TurnAction()
                                                                    {
                                                                        action = TurnAction.TurnActionenum.item,
                                                                        sub_action = TurnAction.SubAction.temcardplus,
                                                                        action_taker = t1,

                                                                    });
                                                                    turnactions.Add(new TurnAction()
                                                                    {
                                                                        action = TurnAction.TurnActionenum.item,
                                                                        sub_action = TurnAction.SubAction.temcardplus,
                                                                        action_taker = t2,

                                                                    });
                                                                }
                                                                else
                                                                {
                                                                    List<MoveSetResult> results = FightSimulationResult.RunSim(new List<TemTem>() { t1, t2 }, false, action.temtem).Where(p => p.survivalPercent == 1).ToList();
                                                                    //find the weakest technique?
                                                                    int hp = action.temtem.current_health;
                                                                    //shoot for 50%?
                                                                    results = results.Where(p => p.dmg < hp * .6m).OrderByDescending(p => p.dmg).ToList();
                                                                    if (results.Count > 0)
                                                                    {
                                                                        MoveSetResult touse = results.First();
                                                                        turnactions.Add(new TurnAction()
                                                                        {
                                                                            //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                            technique = touse.technique,
                                                                            action_taker = touse.attacker,
                                                                            target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,

                                                                        });
                                                                        if (touse.attacker2 != null)
                                                                        {
                                                                            turnactions.Add(new TurnAction()
                                                                            {
                                                                                //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                                technique = touse.technique2,
                                                                                action_taker = touse.attacker2,
                                                                                target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,

                                                                            });
                                                                        }
                                                                        else
                                                                        {
                                                                            turnactions.Add(new TurnAction()
                                                                            {
                                                                                action = TurnAction.TurnActionenum.wait,
                                                                                action_taker = touse.attacker == t1 ? t2 : t1,
                                                                            });
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        //if we have no moves, just throw cards?
                                                                        turnactions.Add(new TurnAction()
                                                                        {
                                                                            action = TurnAction.TurnActionenum.item,
                                                                            sub_action = TurnAction.SubAction.temcardplus,
                                                                            action_taker = t1,
                                                                            target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                        });
                                                                        turnactions.Add(new TurnAction()
                                                                        {
                                                                            action = TurnAction.TurnActionenum.item,
                                                                            sub_action = TurnAction.SubAction.temcardplus,
                                                                            action_taker = t2,
                                                                            target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                        });
                                                                    }
                                                                }
                                                            }
                                                            else
                                                            {
                                                                //we are capturing 1 solo
                                                                if (action.temtem.current_health_percent <= helper.currentRoutine.CaptureHealthPercent)
                                                                {
                                                                    turnactions.Add(new TurnAction()
                                                                    {
                                                                        action = TurnAction.TurnActionenum.item,
                                                                        sub_action = subaction,
                                                                        action_taker = t1,
                                                                        target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                    });
                                                                    turnactions.Add(new TurnAction()
                                                                    {
                                                                        action = TurnAction.TurnActionenum.item,
                                                                        sub_action = subaction,
                                                                        action_taker = t2,
                                                                        target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                    });
                                                                }
                                                                else
                                                                {
                                                                    //Find a way to lower its health between our mons. 
                                                                    decimal desiredsurvival = .8m;
                                                                    List<MoveSetResult> simulatedMoves = FightSimulationResult.RunSim(new List<TemTem>() { t1, t2 }, false, action.temtem).Where(p => p.survivalPercent > desiredsurvival).OrderByDescending(p => p.dmg).ToList();
                                                                    //find the best Single use. 
                                                                    MoveSetResult touse = simulatedMoves.FirstOrDefault();
                                                                    if (touse != null)
                                                                    {
                                                                        if (touse.attacker2 != null)
                                                                        {
                                                                            //acceptible dmg solo to do half current hp?
                                                                            turnactions.Add(new TurnAction()
                                                                            {
                                                                                //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                                action_taker = touse.attacker,
                                                                                technique = touse.technique,

                                                                            });
                                                                            turnactions.Add(new TurnAction()
                                                                            {
                                                                                //action = (TurnAction.TurnActionenum)(touse.attacker2.moves.IndexOf(touse.technique2) + 1),
                                                                                action_taker = touse.attacker2,
                                                                                technique = touse.technique2,
                                                                            });
                                                                        }
                                                                        else
                                                                        {
                                                                            turnactions.Add(new TurnAction()
                                                                            {
                                                                                //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                                                                action_taker = touse.attacker,
                                                                                technique = touse.technique,
                                                                                target_TemTem = action.temtem,
                                                                            });
                                                                            turnactions.Add(new TurnAction()
                                                                            {
                                                                                action = TurnAction.TurnActionenum.wait,
                                                                                action_taker = touse.attacker == t1 ? t2 : t1,
                                                                                target = TurnAction.Target.none,
                                                                            });
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        //throw cards?
                                                                        turnactions.Add(new TurnAction()
                                                                        {
                                                                            action = TurnAction.TurnActionenum.item,
                                                                            sub_action = subaction,
                                                                            action_taker = t1,
                                                                            target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                        });
                                                                        turnactions.Add(new TurnAction()
                                                                        {
                                                                            action = TurnAction.TurnActionenum.item,
                                                                            sub_action = subaction,
                                                                            action_taker = t2,
                                                                            target = action.temtem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                                                        });
                                                                    }
                                                                }
                                                            }
                                                        }
                                                        break;
                                                    }
                                                case WildTemConfig.Action.evrun:
                                                case WildTemConfig.Action.superrun:
                                                    {

                                                        //run?
                                                        turnactions.Add(new TurnAction()
                                                        {
                                                            action = TurnAction.TurnActionenum.run,
                                                            action_taker = t1,

                                                        });
                                                        turnactions.Add(new TurnAction()
                                                        {
                                                            action = TurnAction.TurnActionenum.run,
                                                            action_taker = t2,

                                                        });
                                                    }
                                                    break;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        TemTem t1 = helper.currentTeam.FirstOrDefault(p => !p.dead);
                                        if (actions.Count > 1)//1v2
                                        {
                                            WildTemConfig primaryaction = actions.OrderByDescending(p => (int)p.action).FirstOrDefault();

                                            //this should mean we try to kill, then we try to capture, then we run. 
                                            turnactions.Add(Solve1v1(t1, primaryaction, primaryaction.temtem.left));
                                        }
                                        else //1v1
                                        {
                                            turnactions.Add(Solve1v1(t1, actions.First(), false));
                                        }
                                    }
                                }
                                #endregion
                                if (!isActive())
                                    return;
                                HandleActions(turnactions, enemies);
                                unknowntimer = 0;
                                break;
                            }
                        case ScreenFinder.screen.caughttem:
                            {
                                if (isActive())
                                    HandleCaughtTem();
                                unknowntimer = 0;
                                break;
                            }
                        case ScreenFinder.screen.deadtem:
                            {
                                if (isActive())
                                    HandleDeadTem();
                                unknowntimer = 0;
                                break;
                            }
                        case ScreenFinder.screen.overworld:
                            {
                                return;
                            }
                        case ScreenFinder.screen.experience:
                            {
                                if (isActive())
                                    SendKey("f");
                                System.Threading.Thread.Sleep(2000);
                                unknowntimer = 0;
                                break;
                            }
                        case ScreenFinder.screen.battleunknown:
                            {
                                if (isActive())
                                {
                                    unknowntimer++;
                                    if (unknowntimer * sleepms > 15 * 1000)
                                    {
                                        InputSimulator sim = new InputSimulator();
                                        sim.Keyboard.KeyPress(WindowsInput.Native.VirtualKeyCode.ESCAPE);
                                        DateTime timer = DateTime.Now;
                                        int counter = 1;
                                        while (GetCurrentScreen() == ScreenFinder.screen.battleunknown && isActive())
                                        {
                                            System.Threading.Thread.Sleep(rand.Next(1200, 1400));
                                            if (DateTime.Now.Subtract(timer).TotalSeconds > 45 && GetCurrentScreen() == ScreenFinder.screen.battleunknown)
                                                throw new Exception("Too long in unknown?");
                                            if (counter++ % 5 == 0)
                                                sim.Keyboard.KeyPress(WindowsInput.Native.VirtualKeyCode.ESCAPE);
                                            //Press Escape every ~6 seconds
                                        }
                                    }
                                }

                                break;
                            }
                        case ScreenFinder.screen.unknown:
                            {
                                if (isActive())
                                {
                                    unknowntimer++;
                                    if (unknowntimer * sleepms > 15 * 1000)
                                    {
                                        InputSimulator sim = new InputSimulator();
                                        sim.Keyboard.KeyPress(WindowsInput.Native.VirtualKeyCode.ESCAPE);
                                        DateTime timer = DateTime.Now;
                                        int counter = 1;
                                        while (GetCurrentScreen() == ScreenFinder.screen.unknown && isActive())
                                        {

                                            System.Threading.Thread.Sleep(rand.Next(1200, 1400));
                                            if (DateTime.Now.Subtract(timer).TotalSeconds > 45 && GetCurrentScreen() == ScreenFinder.screen.unknown)
                                                throw new Exception("Too long in unknown?");
                                            if (counter++ % 5 == 0)
                                                sim.Keyboard.KeyPress(WindowsInput.Native.VirtualKeyCode.ESCAPE);
                                            //Press Escape every ~6 seconds
                                        }
                                    }
                                }
                                break;
                            }
                    }
                System.Threading.Thread.Sleep(sleepms);
            }

            //throw new Exception("how did we get here, bad routine setup?");
        }

        public void HandleRunRoute(List<RouteKeyPressEvent> route, bool noRestockFirst = false)
        {
            discord.SendMessage("Handling Run Route");
            helper.sub_config.temcards_left = 99;
            SetCards(99);
            HealTem();
            if (!noRestockFirst && route.Any(p => p.key == Keys.M))
            {
                HandleRunRoute(helper.routines.FirstOrDefault(p => p.name == "Restock").runRoute, true);
                //System.Threading.Thread.Sleep(8000);
            }
            else if (!noRestockFirst)
            {
                UseSmoke();
            }

            List<LiteralKeyEvent> orderedEvents = new List<LiteralKeyEvent>();
            DateTime firsttouch = route.First().downtime.AddMilliseconds(-500);
            foreach (RouteKeyPressEvent rkp in route)
            {
                if (rkp.key != Keys.R)
                {
                    orderedEvents.Add(new LiteralKeyEvent() { down = true, key = rkp.key, ms_after = rkp.downtime.Subtract(firsttouch).TotalMilliseconds });
                    orderedEvents.Add(new LiteralKeyEvent() { down = false, key = rkp.key, ms_after = rkp.uptime.Value.Subtract(firsttouch).TotalMilliseconds });
                }
                else
                {
                    orderedEvents.Add(new LiteralKeyEvent() { down = true, key = rkp.key, ms_after = rkp.downtime.Subtract(firsttouch).TotalMilliseconds });
                }
            }
            orderedEvents = orderedEvents.OrderBy(p => p.ms_after).ToList();
            DateTime start = DateTime.Now;
            double msskipped = 0;
            //MS skipped is for skipping the extra time gained by doing actions that don't take time in recording, Like using items, healing, etc. 
            InputSimulator sim = new InputSimulator();
            foreach (LiteralKeyEvent ev in orderedEvents)
            {
                double currentms = DateTime.Now.Subtract(start).TotalMilliseconds - msskipped;
                if (currentms < ev.ms_after)
                {
                    System.Threading.Thread.Sleep((int)(ev.ms_after - currentms));
                }
                else
                {
                    MakePingNoise();
                }
                WindowsInput.Native.VirtualKeyCode topress = WindowsInput.Native.VirtualKeyCode.VK_H;//idk safe default?
                switch (ev.key)
                {
                    case Keys.S:
                        {
                            topress = WindowsInput.Native.VirtualKeyCode.VK_S;
                            break;
                        }
                    case Keys.W:
                        {
                            topress = WindowsInput.Native.VirtualKeyCode.VK_W;
                            break;
                        }
                    case Keys.A:
                        {
                            topress = WindowsInput.Native.VirtualKeyCode.VK_A;
                            break;
                        }
                    case Keys.D:
                        {
                            topress = WindowsInput.Native.VirtualKeyCode.VK_D;
                            break;
                        }
                    case Keys.Escape:
                        {
                            topress = WindowsInput.Native.VirtualKeyCode.ESCAPE;
                            break;
                        }
                    case Keys.F:
                        {
                            topress = WindowsInput.Native.VirtualKeyCode.VK_F;
                            break;
                        }
                    case Keys.M:
                        {
                            topress = WindowsInput.Native.VirtualKeyCode.VK_M;
                            break;
                        }
                    case Keys.X:
                        {
                            topress = WindowsInput.Native.VirtualKeyCode.VK_X;
                            break;
                        }
                    case Keys.R:
                        {
                            DateTime timeskip = DateTime.Now;
                            UseScent();
                            msskipped += DateTime.Now.Subtract(timeskip).TotalMilliseconds;
                            continue;
                        }
                }
                if (ev.down)
                {
                    sim.Keyboard.KeyDown(topress);
                }
                else
                {
                    sim.Keyboard.KeyUp(topress);
                }
            }

            if (!noRestockFirst)
            {
                SendScreen("Run Route Complete");
            }
        }


        public void HandleDeadTem()
        {
            SetMainStatus("Handling Dead TemTem");
            List<int> alivetem = findNonDeadTem();//first one is who died. 
                                                  //second one is where to pick
            if (alivetem.Count == 2)
            {
                if (alivetem[0] == 0)
                    helper.tempswapuntilbattle = true;
                MoveMouseHuman(GetDeadTemPointList()[alivetem[1]]);
                System.Threading.Thread.Sleep(rand.Next(50, 75));
                ClickHere();
            }
            else //we have 4 tem. 2 dead 2 alive. 
            {
                MoveMouseHuman(GetDeadTemPointList()[alivetem[2]]);
                System.Threading.Thread.Sleep(rand.Next(50, 75));
                ClickHere();
                System.Threading.Thread.Sleep(rand.Next(444, 555));
                MoveMouseHuman(GetDeadTemPointList()[alivetem[3]]);
                System.Threading.Thread.Sleep(rand.Next(50, 75));
                ClickHere();
            }
            System.Threading.Thread.Sleep(rand.Next(4111, 4444));
        }

        public void HandleCaughtTem()
        {
            SetMainStatus("Determining if we keep a temtem");
            Point psave = new Point(rand.Next(-60, 60) + 872, 782 + rand.Next(-20, 20));
            Point prelease = new Point(rand.Next(-60, 60) + 1022, 782 + rand.Next(-20, 20));
            Point confirm = new Point(rand.Next(-70, 70) + 853, 652 + rand.Next(-20, 20));

            if (variable_card_use)
            {
                double seconds = DateTime.Now.Subtract(last_card_used).TotalSeconds;
                if (seconds > 12.5)
                    SetCards(--helper.sub_config.temcards_left);
                variable_card_use = false;
            }

            if (helper.currentRoutine.keep_all || helper.currentRoutine.koish)
            {
                SetMainStatus("Keeping normal tem");
                MoveMouseHuman(psave);
                System.Threading.Thread.Sleep(rand.Next(50, 75));
                ClickHere();
                IncrementCounters("Kept Tems", false);
                return;
            }

            List<Point> pointstats = new List<Point>();
            pointstats.Add(new Point(1477, 385));
            pointstats.Add(new Point(1477, 427));
            pointstats.Add(new Point(1477, 465));
            pointstats.Add(new Point(1477, 509));
            pointstats.Add(new Point(1477, 546));
            pointstats.Add(new Point(1477, 583));
            pointstats.Add(new Point(1477, 623));
            Color c50 = Color.FromArgb(27, 210, 211);//
            int fifties = 0;
            foreach (Point stat in pointstats)
            {
                if (maxDifferenceLessThan(GetColorAt(stat), c50, 6))
                {
                    fifties++;// = true;
                }
            }
            Debug.WriteLine(fifties + " 50s");
            if (fifties >= helper.currentRoutine.required50s)
            {
                SetMainStatus("Keeping tem with a 50");
                MoveMouseHuman(psave);
                System.Threading.Thread.Sleep(rand.Next(50, 75));
                ClickHere();
                IncrementCounters("Kept 50s", false);
            }
            else
            {
                SetMainStatus("Releasing tem with no 50s");
                MoveMouseHuman(prelease);
                System.Threading.Thread.Sleep(rand.Next(50, 75));
                ClickHere();
                System.Threading.Thread.Sleep(rand.Next(255, 333));
                MoveMouseHuman(confirm);
                System.Threading.Thread.Sleep(rand.Next(50, 75));
                ClickHere();
                IncrementCounters("Released Tem", false);
                if (helper.run_counter["Released Tem"] > helper.sub_config.tem_release_goal && helper.sub_config.tem_release_goal > 0)
                {
                    SetMainStatus("Quitting cause reached goal");
                    helper.sub_config.tem_release_goal = -1;
                    helper.sub_config.last_long_release = helper.lifetime_counter["Released Tem"];
                    helper.SaveSubConfig();
                    Logout(true);
                    this.helper.currentRoutine = null;
                    this.helper.paused = true;

                }
            }
            System.Threading.Thread.Sleep(rand.Next(600, 800));

        }

        public TurnAction Solve1v1(TemTem attacker, WildTemConfig config, bool left)
        {
            switch (config.action)
            {
                case WildTemConfig.Action.evkill:
                    {
                        List<MoveSetResult> moves = FightSimulationResult.RunSim(attacker, true, config.temtem);
                        if (moves.Any(p => p.survivalPercent == 0))
                        {
                            MoveSetResult touse = moves.Where(p => p.survivalPercent == 0).OrderByDescending(p => p.dmg).FirstOrDefault();
                            return (new TurnAction()
                            {
                                //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                technique = touse.technique,
                                action_taker = touse.attacker,
                                target = left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                            });
                        }
                        else
                        {
                            //highest dmg?
                            MoveSetResult touse = moves.OrderByDescending(p => p.dmg).ThenByDescending(p => p.priority).ThenBy(p => p.stam).FirstOrDefault();
                            if (touse == null)
                                return new TurnAction()
                                {
                                    action = TurnAction.TurnActionenum.wait,
                                    action_taker = attacker,
                                    target = TurnAction.Target.none,
                                };
                            return (new TurnAction()
                            {
                                //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                technique = touse.technique,
                                action_taker = touse.attacker,
                                target = left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                            });
                        }
                    }
                case WildTemConfig.Action.evrun:
                    {
                        //do nothing
                        return new TurnAction()
                        {
                            action = TurnAction.TurnActionenum.wait,
                            action_taker = attacker,
                        };
                    }
                //case WildTemConfig.Action.capture50s:
                case WildTemConfig.Action.capturecommon:
                case WildTemConfig.Action.capturerare:
                case WildTemConfig.Action.capturerareplus:
                case WildTemConfig.Action.capturerareplusplus:
                    {
                        TurnAction.SubAction subaction = TurnAction.CardFromWildAction(config.action);// == WildTemConfig.Action.capturerareplus ? TurnAction.SubAction.temcardplus : TurnAction.SubAction.temcard; ;
                        //find highest dmg that does't kill X percent of the time. 
                        //define x as normal vs shiny

                        if (config.temtem.IsShiny)
                        {
                            if (config.temtem.current_health_percent < .6m)
                            {
                                return new TurnAction()
                                {
                                    action = TurnAction.TurnActionenum.item,
                                    sub_action = subaction,
                                    action_taker = attacker,
                                    target_TemTem = config.temtem,
                                };
                            }
                            else
                            {
                                List<MoveSetResult> results = FightSimulationResult.RunSim(attacker, true, config.temtem).Where(p => p.survivalPercent == 1).ToList();
                                //find the weakest technique?
                                int hp = config.temtem.current_health;
                                //shoot for 50%?
                                results = results.Where(p => p.dmg < hp * .6m).OrderByDescending(p => p.dmg).ToList();
                                if (results.Count > 0)
                                {
                                    MoveSetResult touse = results.First();
                                    return (new TurnAction()
                                    {
                                        //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                        technique = touse.technique,
                                        action_taker = touse.attacker,
                                        target = left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right

                                    });
                                }
                                else
                                {
                                    double capturePercent = config.temtem.GetCatchRate(TemTem.CardFromSubAction(subaction), 1, 1.1, 15);
                                    if (capturePercent > .6)
                                    {
                                        return (new TurnAction()
                                        {
                                            action = TurnAction.TurnActionenum.item,
                                            sub_action = TurnAction.SubAction.temcardplus,
                                            action_taker = attacker,
                                            target = left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right
                                        });
                                    }
                                    else
                                    {
                                        List<Technique> fastermoves = attacker.GetStatusMoves(false, true, null, false, config.temtem);
                                        if (fastermoves.Count > 0)
                                        {
                                            Technique sleep = fastermoves.OrderByDescending(p => p.GetMyStatusCatchRateMultiplier()).FirstOrDefault();
                                            if (sleep != null)
                                            {
                                                return new TurnAction()
                                                {
                                                    technique = sleep,
                                                    target_TemTem = config.temtem,
                                                    action_taker = attacker,

                                                };
                                            }
                                            else
                                            {
                                                return (new TurnAction()
                                                {
                                                    action = TurnAction.TurnActionenum.item,
                                                    sub_action = TurnAction.SubAction.temcardplus,
                                                    action_taker = attacker,
                                                    target = left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right
                                                });
                                            }
                                            //we can use another move?
                                            //see if we need more dmg for capture rate?
                                            //we are inside of HP threshhold already... 
                                        }
                                        else
                                        {
                                            return (new TurnAction()
                                            {
                                                action = TurnAction.TurnActionenum.item,
                                                sub_action = TurnAction.SubAction.temcardplus,
                                                action_taker = attacker,
                                                target = left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right
                                            });
                                        }
                                    }
                                    //if we have no moves, just throw cards?
                                }
                            }
                        }
                        else
                        {
                            if (config.temtem.current_health_percent < .4m)
                            {
                                return (new TurnAction()
                                {
                                    action = TurnAction.TurnActionenum.item,
                                    sub_action = subaction,
                                    action_taker = attacker,
                                    target = left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,
                                });
                            }
                            else
                            {
                                decimal desiredsurvival = .8m;
                                List<MoveSetResult> simulatedMoves = FightSimulationResult.RunSim(attacker, true, config.temtem).Where(p => p.survivalPercent > desiredsurvival).OrderByDescending(p => p.dmg).ToList();
                                //find the best Single use. 
                                MoveSetResult touse = simulatedMoves.FirstOrDefault();
                                if (touse != null)
                                {
                                    //acceptible dmg solo to do half current hp?
                                    return (new TurnAction()
                                    {
                                        //action = (TurnAction.TurnActionenum)(touse.attacker.moves.IndexOf(touse.technique) + 1),
                                        technique = touse.technique,
                                        action_taker = touse.attacker,
                                        target = left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right,

                                    });
                                }
                                else
                                {
                                    double capturePercent = config.temtem.GetCatchRate(TemTem.CardFromSubAction(subaction), 1, 1.1, 15);
                                    if (capturePercent > .5)
                                    {
                                        return (new TurnAction()
                                        {
                                            action = TurnAction.TurnActionenum.item,
                                            sub_action = TurnAction.SubAction.temcardplus,
                                            action_taker = attacker,
                                            target = left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right
                                        });
                                    }
                                    else
                                    {
                                        List<Technique> fastermoves = attacker.GetStatusMoves(false, true, null, false, config.temtem);
                                        if (fastermoves.Count > 0)
                                        {
                                            Technique sleep = fastermoves.OrderByDescending(p => p.GetMyStatusCatchRateMultiplier()).FirstOrDefault();
                                            if (sleep != null)
                                            {
                                                return new TurnAction()
                                                {
                                                    technique = sleep,
                                                    target_TemTem = config.temtem,
                                                    action_taker = attacker,

                                                };
                                            }
                                            else
                                            {
                                                return (new TurnAction()
                                                {
                                                    action = TurnAction.TurnActionenum.item,
                                                    sub_action = TurnAction.SubAction.temcardplus,
                                                    action_taker = attacker,
                                                    target = left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right
                                                });
                                            }
                                            //we can use another move?
                                            //see if we need more dmg for capture rate?
                                            //we are inside of HP threshhold already... 
                                        }
                                        else
                                        {
                                            if (attacker.moves.Any(p => p.status_effect1 == Technique.StatusEffect.asleep))
                                            {
                                                return (new TurnAction()
                                                {
                                                    action = TurnAction.TurnActionenum.wait,
                                                    action_taker = attacker,
                                                    target = TurnAction.Target.none
                                                });
                                            }
                                            return (new TurnAction()
                                            {
                                                action = TurnAction.TurnActionenum.item,
                                                sub_action = subaction,
                                                action_taker = attacker,
                                                target_TemTem = config.temtem,
                                            });
                                        }
                                    }
                                }
                            }

                        }
                    }
                case WildTemConfig.Action.nothing:
                    {
                        break;
                    }
                case WildTemConfig.Action.superrun:
                    {
                        Debug.WriteLine("This shouldn't really happen?");
                        return new TurnAction()
                        {
                            action_taker = attacker,
                            target = TurnAction.Target.none,
                            action = TurnAction.TurnActionenum.run,
                        };
                        break;
                    }

            }
            throw new Exception("How did we get here");
        }

        public Point FindPointTarget(TurnAction.Target t)
        {
            Point penemyleft = new Point(rand.Next(-60, 60) + 1275, rand.Next(-60, 60) + 336);
            Point penemyright = new Point(rand.Next(-60, 60) + 1427, rand.Next(-60, 60) + 623);
            Point pselfLeft = new Point(rand.Next(-60, 60) + 639, rand.Next(-60, 60) + 269);
            Point pselfRight = new Point(rand.Next(-60, 60) + 576, rand.Next(-60, 60) + 576);
            Point penemyMiddle = new Point((penemyleft.X + penemyright.X) / 2, (penemyleft.Y + penemyright.Y) / 2);
            switch (t)
            {
                case TurnAction.Target.enemy_left:
                    {
                        return penemyleft;
                    }
                case TurnAction.Target.enemy_right:
                    {
                        return penemyright;
                    }
                case TurnAction.Target.self_left:
                    {
                        return pselfLeft;
                    }
                case TurnAction.Target.self_right:
                    {
                        return pselfRight;
                    }
                case TurnAction.Target.none:
                    {
                        return new Point(1, 1);
                    }
                case TurnAction.Target.enemy_doesnt_matter:
                    {
                        return penemyMiddle;
                    }
            }
            return new Point(1, 1);

        }

        public void HandleActions(List<TurnAction> turnactions, List<TemTem> enemies)
        {

            foreach (TurnAction ta in turnactions)
            {
                if (ta.needsTarget() && ta.target == TurnAction.Target.none && ta.target_TemTem != null)
                {
                    ///fix targetting?
                    ta.target = ta.target_TemTem.left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right;
                }
                Debug.WriteLine(ta.ToString());
            }
            bool allsame = lastturnactions.q.Count > 0;
            foreach (List<TurnAction> pastactions in lastturnactions.q)
            {
                if (turnactions.First() != pastactions.First() || turnactions.Last() != pastactions.Last())
                {
                    allsame = false;
                    break;
                }
            }

            if (allsame)
            {
                //Debug.WriteLine("All actions have been the same last 3 turns. transforming to run unless we have a shiny");
                discord.SendMessage("All actions have been the same last 3 turns. transforming to run unless we have a shiny");
                if (enemies.Any(p => p.IsShiny))
                {
                    discord.SendMessage("Same action 3 turns in a row on shiny, would you like to handle?");
                    System.Threading.Thread.Sleep(5000);
                    discord.SendMessage("Same action 3 turns in a row on shiny, would you like to handle?");
                    string repl = WaitDiscordReply(300);
                    if (string.IsNullOrEmpty(repl))
                    {
                        Logout(true);
                        return;
                    }
                    if (repl.ToLower() == "yes")
                    {
                        helper.paused = true;
                        return;
                    }
                    if (repl.ToLower() == "no")
                    {
                        lastturnactions = new FixedSizedQueue<List<TurnAction>>() { Limit = 3 };
                    }

                }
                else
                {
                    List<TurnAction> newactions = new List<TurnAction>();
                    newactions.Add(new TurnAction()
                    {
                        action = TurnAction.TurnActionenum.run,
                        action_taker = turnactions.First().action_taker,
                        target = TurnAction.Target.none,

                    });
                    newactions.Add(new TurnAction()
                    {
                        action = TurnAction.TurnActionenum.run,
                        action_taker = turnactions.Last().action_taker,
                        target = TurnAction.Target.none,

                    });

                }

            }
            lastturnactions.Enqueue(turnactions);


            if ((turnactions.Any(p => p.needsTarget() && p.target == TurnAction.Target.enemy_left) && !enemies.Any(p => p.left))
                || (turnactions.Any(p => p.needsTarget() && p.target == TurnAction.Target.enemy_right) && !enemies.Any(p => !p.left))
                || (turnactions.Any(p => p.needsTarget() && p.target == TurnAction.Target.none) && enemies.Count > 1))
            {
                throw new Exception("Targetting bad when no left?");
            }
            if (helper.currentRoutine.nodoublethrow)
            {
                if (turnactions.Count > 1 && turnactions.All(p => p.action == TurnAction.TurnActionenum.item))
                {
                    turnactions.Last().action = TurnAction.TurnActionenum.wait;
                }
            }
            //System.Threading.Thread.Sleep(3000);
            if (!isActive())
                return;

            //no running if we not running in other slot. 
            if (turnactions.Any(p => p.action == TurnAction.TurnActionenum.run))
            {
                if (turnactions.Any(p => p.action != TurnAction.TurnActionenum.run))
                {
                    turnactions.FirstOrDefault(p => p.action == TurnAction.TurnActionenum.run).action = TurnAction.TurnActionenum.wait;
                }
            }


            turnactions = turnactions.OrderBy(p => helper.currentTeam.IndexOf(p.action_taker)).ToList();
            int counter = 0;
            foreach (TurnAction a1 in turnactions)
            {
                TemTem t1 = helper.currentTeam.FirstOrDefault(p => p.Equals(a1.action_taker));
                if (a1.technique != null)
                {
                    a1.action = (TurnAction.TurnActionenum)(a1.action_taker.moves.IndexOf(a1.technique) + 1);

                    //its a move, see if we need to reset holds. 
                    t1.UsedMove(a1.technique);
                    if (a1.technique.status_effect1 != Technique.StatusEffect.none)
                    {
                        TemTem enemy = enemies.FirstOrDefault();
                        if (a1.technique.isTargetAoe())
                        {
                            enemies.ForEach(p => p.ApplyTechnique(a1.technique));
                        }
                        else if (enemies.Count == 1)
                        {
                            enemies.FirstOrDefault().ApplyTechnique(a1.technique);
                        }
                        else
                        {
                            enemy = enemies.FirstOrDefault(p => a1.target == TurnAction.Target.enemy_left ? p.left : !p.left);
                            enemy.ApplyTechnique(a1.technique);
                        }
                    }
                }
                else
                {
                    //snare. double self wait stupid why is this here. 
                    t1.forced_wait = false;
                }

                //enum matches the keys! 
                string key1 = ((int)a1.action).ToString();
                SendKey(key1);
                last_card_used = DateTime.Now;
                System.Threading.Thread.Sleep(rand.Next(222, 266));
                if (helper.paused)
                    return;

                if (a1.action == TurnAction.TurnActionenum.swap)
                {
                    System.Threading.Thread.Sleep(rand.Next(150, 220));
                    if (helper.paused)
                        return;
                    //TODO FIXME selection of swap 
                    helper.tempswapuntilbattle = true;
                    Point swap = GetDeadTemPointList()[(int)a1.sub_action.Value];
                    MoveMouseHuman(swap);
                    System.Threading.Thread.Sleep(rand.Next(150, 220));
                    ClickHere();
                    if (!helper.swapped_tem.ContainsKey(a1.action_taker.id))
                    {
                        helper.swapped_tem.Add(a1.action_taker.id, helper.currentTeam[(int)a1.sub_action.Value].id);
                    }

                    //????? swap them? even if we didnta dd swapped item?
                    helper.currentTeam[helper.currentTeam.IndexOf(a1.action_taker)] = helper.currentTeam[(int)a1.sub_action.Value];
                    helper.currentTeam[(int)a1.sub_action.Value] = a1.action_taker;

                    //for (int i = 3; i < (int)a1.sub_action.Value; i++)
                    //{
                    //    SendKey("s");
                    //    System.Threading.Thread.Sleep(rand.Next(55, 111));
                    //}

                    //SendKey("f");
                    System.Threading.Thread.Sleep(rand.Next(150, 220));
                    if (helper.paused)
                        return;

                    continue;
                }

                if (a1.action == TurnAction.TurnActionenum.item)
                {
                    if (counter++ == 0 || enemies.Count > 1)
                        SetCards(--helper.sub_config.temcards_left);
                    else
                        variable_card_use = true;
                    SendKey("7");
                    System.Threading.Thread.Sleep(rand.Next(150, 220));
                    if (helper.paused)
                        return;
                    if (a1.sub_action == helper.sub_config.last_card_used)
                    {

                    }
                    else if (a1.sub_action == TurnAction.SubAction.temcard)
                    {
                        SendKey("e");
                        System.Threading.Thread.Sleep(rand.Next(150, 220));
                    }
                    else if (a1.sub_action == TurnAction.SubAction.temcardplus)
                    {
                        SendKey("e");
                        System.Threading.Thread.Sleep(rand.Next(150, 220));
                        SendKey("s");
                        System.Threading.Thread.Sleep(rand.Next(150, 220));

                    }
                    else if (a1.sub_action == TurnAction.SubAction.temcardplusplus)
                    {
                        SendKey("e");
                        System.Threading.Thread.Sleep(rand.Next(150, 220));
                        SendKey("s");
                        System.Threading.Thread.Sleep(rand.Next(55, 99));
                        SendKey("s");
                        System.Threading.Thread.Sleep(rand.Next(150, 220));

                    }
                    else if (a1.sub_action == TurnAction.SubAction.temcardsaipark)
                    {
                        SendKey("e");
                        System.Threading.Thread.Sleep(rand.Next(150, 220));
                        SendKey("s");
                        System.Threading.Thread.Sleep(rand.Next(55, 99));
                        SendKey("s");
                        System.Threading.Thread.Sleep(rand.Next(55, 99));
                        SendKey("s");
                        System.Threading.Thread.Sleep(rand.Next(150, 220));

                    }
                    SendKey("f");
                    last_card_used = DateTime.Now;
                    if (a1.sub_action != helper.sub_config.last_card_used)
                    {
                        helper.sub_config.last_card_used = a1.sub_action.Value;
                        helper.SaveSubConfig();
                    }

                    System.Threading.Thread.Sleep(rand.Next(150, 220));
                    if (helper.paused)
                        return;
                }

                Point movemouseto = FindPointTarget(a1.target);
                if (movemouseto.X != 1 && enemies.Count > 1 && a1.target != TurnAction.Target.enemy_doesnt_matter)//null check
                {

                    MoveMouseHuman(movemouseto);
                    System.Threading.Thread.Sleep(rand.Next(150, 220));
                    if (helper.paused)
                        return;
                    ClickHere();
                    last_card_used = DateTime.Now;
                    System.Threading.Thread.Sleep(rand.Next(150, 220));
                    if (helper.paused)
                        return;

                }
                else if (((int)a1.action <= 4 && a1.target != TurnAction.Target.none) || a1.target == TurnAction.Target.enemy_doesnt_matter)
                {
                    //gotta target middle if a move. 
                    System.Threading.Thread.Sleep(rand.Next(400, 600));
                    //try to target middle 
                    SendKey("f");
                    last_card_used = DateTime.Now;
                    //MoveMouseHuman(new Point(rand.Next(-33, 33) + 1397, rand.Next(-33, 33) + 560));
                    System.Threading.Thread.Sleep(rand.Next(150, 220));
                    //SendKey("f");
                    if (helper.paused)
                        return;
                    System.Threading.Thread.Sleep(rand.Next(150, 220));
                    if (helper.paused)
                        return;
                }
                t1.RecoverTurnStaminaEndOfTurnCleanup();
            }
            enemies.ForEach(p => p.RecoverTurnStaminaEndOfTurnCleanup());
            System.Threading.Thread.Sleep(3333);
        }

        public void UseScent()
        {
            InputSimulator sim = new InputSimulator();
            //Hit Tab?
            sim.Keyboard.KeyPress(WindowsInput.Native.VirtualKeyCode.TAB);
            System.Threading.Thread.Sleep(rand.Next(400, 650));
            //Hit right
            SendKey("d");
            System.Threading.Thread.Sleep(rand.Next(120, 160));
            //hit down
            SendKey("s");
            System.Threading.Thread.Sleep(rand.Next(120, 160));
            //hit f
            SendKey("f");
            System.Threading.Thread.Sleep(rand.Next(444, 555));
            //move to vial tab
            SendKey("e");
            System.Threading.Thread.Sleep(rand.Next(120, 160));
            if (!isActive())
                return;
            //go down a ways. setting
            for (int i = 1; i < helper.sub_config.scent_location; i++)
            {
                SendKey("s");
                System.Threading.Thread.Sleep(rand.Next(30, 60));
            }
            System.Threading.Thread.Sleep(rand.Next(140, 220));
            SendKey("f");
            System.Threading.Thread.Sleep(rand.Next(140, 220));
            SendKey("f");
            System.Threading.Thread.Sleep(rand.Next(600, 900));
            //escape?
            sim.Keyboard.KeyPress(WindowsInput.Native.VirtualKeyCode.ESCAPE);
            System.Threading.Thread.Sleep(rand.Next(333, 655));

        }

        public void UseSmoke()
        {
            if (!isActive())
                return;
            InputSimulator sim = new InputSimulator();
            //Hit Tab?
            sim.Keyboard.KeyPress(WindowsInput.Native.VirtualKeyCode.TAB);
            System.Threading.Thread.Sleep(rand.Next(400, 650));
            //Hit right
            SendKey("d");
            System.Threading.Thread.Sleep(rand.Next(120, 160));
            //hit down
            SendKey("s");
            System.Threading.Thread.Sleep(rand.Next(120, 160));
            //hit f
            SendKey("f");
            System.Threading.Thread.Sleep(rand.Next(400, 500));
            //move to vial tab
            SendKey("e");
            System.Threading.Thread.Sleep(rand.Next(120, 160));
            //go down a ways. setting
            for (int i = 1; i < helper.sub_config.smoke_bomb_location; i++)
            {
                SendKey("s");
                System.Threading.Thread.Sleep(rand.Next(55, 66));
            }
            System.Threading.Thread.Sleep(rand.Next(140, 220));
            SendKey("f");
            System.Threading.Thread.Sleep(rand.Next(333, 444));
            SendKey("f");
            System.Threading.Thread.Sleep(rand.Next(600, 900));
            //escape?
            //sim.Keyboard.KeyPress(WindowsInput.Native.VirtualKeyCode.ESCAPE);
            System.Threading.Thread.Sleep(rand.Next(444, 655));

        }

        public void UseTemVial()
        {
            InputSimulator sim = new InputSimulator();
            //Hit Tab?
            MoveMouse(rand.Next(-15, 15) + 1863, rand.Next(-15, 15) + 246);
            ClickHere();
            System.Threading.Thread.Sleep(rand.Next(666, 777));
            //Hit right
            SendKey("f");
            System.Threading.Thread.Sleep(rand.Next(333, 444));
            //hit down
            SendKey("f");

            sim.Keyboard.KeyPress(WindowsInput.Native.VirtualKeyCode.ESCAPE);
            HealTem();
            helper.sub_config.has_tem_vial = false;
        }

        [STAThread]
        public List<TemTem> GetEnemies(List<bool> leftright, List<TemTem> enemies = null, bool justhealth = false)
        {
            SetMainStatus("Finding Enemies");
            List<TemTem> ret = new List<TemTem>();
            if (this.helper.currentRoutine != null && this.helper.currentRoutine.ignore_enemy_image)
            {
                WildTemConfig wildte = helper.currentRoutine.wildtems.FirstOrDefault();

                ret.Add(wildte.temtem.copy());
                ret.Last().level = wildte.avgLevel;
                ret.Last().current_health_percent = 1;
                ret.Add(wildte.temtem.copy());
                ret.Last().level = wildte.avgLevel;
                ret.Last().current_health_percent = 1;
                return ret;
            }

            if (justhealth && enemies != null)
            {
                if (leftright[0])
                    enemies.First().current_health_percent = GetLeftHealthPercent();
                else if (enemies.Count > 1)
                    enemies.RemoveAt(0);
                if (leftright[1])
                    enemies.Last().current_health_percent = GetRightHealthPercent();
                else if (enemies.Count > 1)
                    enemies.RemoveAt(1);
                return enemies;
            }
            TemTem matchleft = null;
            List<TemTem> orderedmatch = helper.knowntemtem.Values.OrderByDescending(p => helper.currentRoutine != null ? helper.currentRoutine.wildtems.Select(x => x.temtem.number).Contains(p.number) : true).ToList();
            if (leftright[0])
            {
                //gotta check left too
                Bitmap leftname = GetNameImageLeft();
                MagickImage leftmagick = new MagickImage(leftname);

                foreach (TemTem t in orderedmatch)
                {
                    if (TemtemMatch(leftmagick, t, true))
                    {
                        matchleft = t.copy();
                        lblLeftStatus.Invoke((MethodInvoker)delegate
                        {
                            lblLeftStatus.Text = "Matched " + t.name;
                            lblLeftStatus.ForeColor = System.Drawing.Color.Green;
                        });
                        string weak = string.Join(" ", t.GetEffectivenesses().Where(p => p.Value != 1).OrderByDescending(p => p.Value).Select(p => p.Key.ToString().Substring(0, 3) + "(" + p.Value + ")"));
                        lblLeftWeakness.Invoke((MethodInvoker)delegate
                        {
                            lblLeftWeakness.Text = weak;
                            lblLeftWeakness.ForeColor = System.Drawing.Color.Green;
                        });
                        break;
                    }
                }
                if (matchleft != null)//todofixme
                {
                    ret.Add(matchleft);
                    orderedmatch = orderedmatch.OrderByDescending(p => p.id == matchleft.id).ToList();
                }
                else
                {
                    //ddlLeft.Enabled = true;
                    ddlLeft.Invoke((MethodInvoker)delegate
                    {
                        ddlLeft.Enabled = true;
                    });
                    pictureLeft.Invoke((MethodInvoker)delegate
                    {
                        pictureLeft.Image = leftname;
                    });
                    lblLeftStatus.Invoke((MethodInvoker)delegate
                    {
                        lblLeftStatus.Text = "No Match Found";
                        lblLeftStatus.ForeColor = System.Drawing.Color.Red;
                    });
                    MakePingNoise();
                    ret.Add(new TemTem()
                    {
                        name = "Unknown",
                        image_left = new TemTemImage() { image = leftmagick }
                    });
                }
                ret.Last().left = true;
                ret.Last().level = GetLeftLevel();
                ret.Last().current_health_percent = GetLeftHealthPercent();
            }
            else
            {
                lblLeftLvl.Invoke((MethodInvoker)delegate
                {
                    lblLeftLvl.Text = "";
                    lblLeftLvl.ForeColor = System.Drawing.Color.Red;
                });
                lblLeftStatus.Invoke((MethodInvoker)delegate
                {
                    lblLeftStatus.Text = "";
                    lblLeftStatus.ForeColor = System.Drawing.Color.Red;
                });
            }
            if (leftright[1])
            {
                Bitmap rightname = GetNameImageRight();
                MagickImage rightmagic = new MagickImage(rightname);
                TemTem match = null;
                foreach (TemTem t in helper.knowntemtem.Values.OrderByDescending(p => helper.currentRoutine != null ? helper.currentRoutine.wildtems.Select(x => x.temtem.number).Contains(p.number) : true)) //.Where(p => p.image_left != null && p.image_left.image.Width == leftname.Width))
                {
                    if (TemtemMatch(rightmagic, t, false))
                    {
                        match = t.copy();
                        lblRightStatus.Invoke((MethodInvoker)delegate
                        {
                            lblRightStatus.Text = "Matched " + t.name;
                            lblRightStatus.ForeColor = System.Drawing.Color.Green;
                        });
                        string weak = string.Join(" ", t.GetEffectivenesses().Where(p => p.Value != 1).OrderByDescending(p => p.Value).Select(p => p.Key.ToString().Substring(0, 3) + "(" + p.Value + ")"));
                        lblRightWeakness.Invoke((MethodInvoker)delegate
                        {
                            lblRightWeakness.Text = weak;
                            lblRightWeakness.ForeColor = System.Drawing.Color.Green;
                        });
                        break;
                    }
                }
                if (match != null)
                {
                    ret.Add(match);
                }
                else
                {
                    //ddlRight.Enabled = true;
                    ddlRight.Invoke((MethodInvoker)delegate
                    {
                        ddlRight.Enabled = true;
                    });
                    pictureRight.Invoke((MethodInvoker)delegate
                    {
                        pictureRight.Image = rightname;
                    });
                    lblRightStatus.Invoke((MethodInvoker)delegate
                    {
                        lblRightStatus.Text = "No Match Found";
                        lblRightStatus.ForeColor = System.Drawing.Color.Red;
                    });
                    MakePingNoise();
                    ret.Add(new TemTem()
                    {
                        name = "Unknown",
                        image_left = new TemTemImage() { image = rightmagic }
                    });

                }
                ret.Last().left = false;
                ret.Last().level = GetRightLevel();
                ret.Last().current_health_percent = GetRightHealthPercent();
            }
            return ret;
        }

        public void MakePingNoise()
        {
            SoundPlayer player = new SoundPlayer();
            player.SoundLocation = AppDomain.CurrentDomain.BaseDirectory + "\\ding.wav";
            player.Play();
        }

        public bool TemtemMatch(MagickImage input, TemTem t, bool leftslot)
        {
            TemTemImage primary = leftslot ? t.image_left : t.image_right;
            TemTemImage secondary = leftslot ? t.image_right : t.image_left;
            if (primary != null && primary.image.Width == input.Width)
            {
                double comp = input.Compare(leftslot ? t.image_left.image : t.image_right.image, ErrorMetric.PeakSignalToNoiseRatio);
                if (comp > 23)
                {
                    Debug.WriteLine("Matched " + (leftslot ? "left" : "right") + " as " + t.name);
                    return true;
                }
            }
            else //if primary isnt null we don't need to check secondary. 
            {
                if (secondary != null && secondary.image.Width == input.Width)
                {
                    double comp = input.Compare(leftslot ? t.image_right.image : t.image_left.image, ErrorMetric.PeakSignalToNoiseRatio);
                    if (comp > 19)
                    {
                        //learn it!
                        if (leftslot)
                        {
                            t.image_left = new TemTemImage();
                            t.image_left.need_save = true;
                            t.image_left.image = input;
                        }
                        else
                        {
                            t.image_right = new TemTemImage();
                            t.image_right.need_save = true;
                            t.image_right.image = input;
                        }
                        helper.SaveTemImages();
                        return true;
                    }
                }
            }

            return false;
        }

        public void RunColorLoop()
        {
            while (true)
            {
                string active = GetActiveWindowTitle()?.ToLower();
                if (active == "temtem")
                {
                    TestColorAtCursor(null, null);
                }
                System.Threading.Thread.Sleep(500);

            }
        }

        private void KeyboardListener_KeyDown(object sender, KeyEventArgs e)
        {
            Keys key = e.KeyCode;

            if (key == Keys.L)
            {
                TestColorAtCursor(null, null, true);
            }
            if (key == Keys.P)
            {
                helper.paused = !helper.paused;
            }
            if (recording)
            {
                if (key == Keys.A || key == Keys.S || key == Keys.D || key == Keys.W || key == Keys.Escape || key == Keys.F || key == Keys.M || key == Keys.X)
                {
                    if (recordingroute.LastOrDefault(p => p.key == key) == null || recordingroute.Last(p => p.key == key).uptime != null)
                        recordingroute.Add(new RouteKeyPressEvent()
                        {
                            key = key,
                            downtime = DateTime.Now,
                        });
                }
                if (key == Keys.G)//Mouse!
                {
                    ClickHere();
                    if (recordingroute.LastOrDefault(p => p.key == key) == null || recordingroute.Last(p => p.key == key).uptime != null)
                        recordingroute.Add(new RouteKeyPressEvent()
                        {
                            key = Keys.LButton,
                            downtime = DateTime.Now,
                            mousePoint = new Point(Cursor.Position.X, Cursor.Position.Y)
                        });
                }
            }

        }
        private void KeyboardListener_KeyUp(object sender, KeyEventArgs e)
        {
            if (recording)
            {
                Keys key = e.KeyCode;
                if (key == Keys.A || key == Keys.S || key == Keys.D || key == Keys.W || key == Keys.Escape || key == Keys.F || key == Keys.M || Keys.X == key)
                {
                    recordingroute.Last(p => p.key == key).uptime = DateTime.Now;
                }
                if (key == Keys.G)
                {
                    recordingroute.Last(p => p.key == Keys.LButton).uptime = DateTime.Now;
                }
            }
        }

        private string GetActiveWindowTitle()
        {
            const int nChars = 256;
            StringBuilder Buff = new StringBuilder(nChars);
            IntPtr handle = GetForegroundWindow();

            if (GetWindowText(handle, Buff, nChars) > 0)
            {
                return Buff.ToString();
            }
            return null;
        }

        public ScreenFinder.screen GetCurrentScreen()
        {
            if (InOverworld())
                return ScreenFinder.screen.overworld;
            if (InMoveSelect())
                return ScreenFinder.screen.battlemove;
            if (InDeadTem())
                return ScreenFinder.screen.deadtem;
            if (InCaughtTem())
                return ScreenFinder.screen.caughttem;
            if (InBattle().Any(p => p))
                return ScreenFinder.screen.battleunknown;
            if (InExperience())
                return ScreenFinder.screen.experience;
            return ScreenFinder.screen.unknown;
        }

        public bool InOverworld()
        {
            //look for minimap blacks? and other nonblacks 
            Point minimap1 = new Point(1842, 250);
            Point minimap2 = new Point(1877, 187);
            Color minigrey = Color.FromArgb(27, 28, 30);
            Color miniblue = Color.FromArgb(59, 233, 232);
            Color m1 = GetColorAt(minimap1);
            if (GetDifference(m1, minigrey) > 8)
                return false;
            Color m2 = GetColorAt(minimap2);
            if (GetDifference(m2, miniblue) > 8)
                return false;
            return true;
        }

        public bool InMoveSelect()
        {
            Point swappoint = new Point(869, 902);
            Point waitPoint = new Point(869, 989);
            Color swapyellow = Color.FromArgb(255, 167, 50);
            Color waitblue = Color.FromArgb(28, 209, 211);
            Color m1 = GetColorAt(swappoint);
            if (GetDifference(m1, swapyellow) > 5)
                return false;
            Color m2 = GetColorAt(waitPoint);
            if (GetDifference(m2, waitblue) > 5)
                return false;
            return true;
        }

        public List<bool> InBattle()
        {
            //ingame enemy black bar locations
            //X: 1165 Y: 94 RGB: Color[A = 255, R = 30, G = 31, B = 30]
            //X: 1376 Y: 53 RGB: Color[A = 255, R = 30, G = 31, B = 30]
            //X: 1565 Y: 148 RGB: Color[A = 255, R = 30, G = 31, B = 30]
            //X: 1750 Y: 109 RGB: Color[A = 255, R = 30, G = 31, B = 30]
            Color ingameblack = Color.FromArgb(30, 31, 30);
            Point EnemyRight1 = new Point(1565, 148);
            Point EnemyRight2 = new Point(1750, 109);
            //Point enemy2_1 = new Point(1165, 94);
            Point enemyLeft1 = new Point(1167, 80);
            Point enemyLeft2 = new Point(1376, 53);
            List<bool> ret = new List<bool>();
            if (GetDifference(GetColorAt(enemyLeft1), ingameblack) < 5 && GetDifference(GetColorAt(enemyLeft2), ingameblack) < 5)
            {
                ret.Add(true);
            }
            else
            {
                ret.Add(false);
            }
            if (GetDifference(GetColorAt(EnemyRight1), ingameblack) < 5 && GetDifference(GetColorAt(EnemyRight2), ingameblack) < 5)
            {
                ret.Add(true);
            }
            else
            {
                ret.Add(false);
            }
            return ret;
        }

        public bool InDeadTem()
        {
            List<Point> deathpoints = new List<Point>();
            deathpoints.Add(new Point(918, 248));
            deathpoints.Add(new Point(919, 503));
            deathpoints.Add(new Point(1779, 906));
            deathpoints.Add(new Point(188, 843));
            Color c1 = Color.FromArgb(30, 31, 30);//, 1, 1);
            foreach (Point p in deathpoints)
            {
                if (GetDifference(GetColorAt(p), c1) > 6)
                    return false;
            }
            return true;
        }
        public bool InCaughtTem()
        {
            Point p1 = new Point(678, 354);//blue next to number
            Color c1 = Color.FromArgb(27, 210, 211);
            Point p2 = new Point(1159, 401);//black after traits
            Color c2 = Color.FromArgb(30, 31, 30);
            Point p3 = new Point(1467, 322);
            Color c3 = Color.FromArgb(255, 147, 57);//SVs button
            if (GetDifference(GetColorAt(p1), c1) > 6)
                return false;
            if (GetDifference(GetColorAt(p2), c2) > 6)
                return false;
            if (GetDifference(GetColorAt(p3), c3) > 6)
                return false;
            return true;
        }

        public void CheckDeadTem()
        {
            List<Point> hppoints = new List<Point>();

            hppoints.Add(new Point(1425, 1028));
            hppoints.Add(new Point(1505, 1028));
            hppoints.Add(new Point(1585, 1028));
            hppoints.Add(new Point(1665, 1028));
            hppoints.Add(new Point(1745, 1028));
            hppoints.Add(new Point(1825, 1028));
            Color cdead = Color.FromArgb(106, 38, 46);
            hppoints.Reverse();
            int counter = 0;
            bool needsave = false;
            int countdead = 0;
            foreach (Point p in hppoints)
            {
                //chekc 1 and 2 always. If they pass break. 
                if (helper.currentTeam.Count <= counter)
                    continue;
                if (GetDifference(GetColorAt(p), cdead) > 6)
                {
                    //is alive!
                    //if we are checking second slot or after, and the count dead isnt > current location, we can stop. 
                    if (helper.currentTeam.Reverse<TemTem>().ToList()[counter].dead)
                    {
                        helper.currentTeam[counter].dead = false;
                        needsave = true;
                    }
                }
                else
                {
                    countdead++;
                    if (!helper.currentTeam[counter].dead)
                    {
                        helper.currentTeam[counter].dead = true;
                        needsave = true;
                    }

                }

                counter++;
            }
            if (needsave)
            {
                helper.SaveTeam();
            }
            RebindTeam(true);
        }

        public Color LearnBushColor(ArrowDirection? direction = null)
        {

            List<Point> arroundarrow = new List<Point>();
            if (!direction.HasValue)
            {
                arroundarrow.Add(new Point(1752, 150));
                arroundarrow.Add(new Point(1765, 136));
                arroundarrow.Add(new Point(1776, 150));
                arroundarrow.Add(new Point(1765, 163));
            }
            else
            {
                switch (direction.Value)
                {
                    case ArrowDirection.Down:
                        arroundarrow.Add(new Point(1765, 163));
                        break;
                    case ArrowDirection.Left:
                        arroundarrow.Add(new Point(1752, 150));
                        break;
                    case ArrowDirection.Right:
                        arroundarrow.Add(new Point(1776, 150));
                        break;
                    case ArrowDirection.Up:
                        arroundarrow.Add(new Point(1765, 136));
                        break;
                }
            }

            List<Color> colors = new List<Color>();
            foreach (Point p in arroundarrow)
            {
                colors.Add(GetColorAt(p));
            }
            //average them?
            while (colors.Count > 2 && colors.Any(p => !colors.All(x => GetDifference(x, p) < 6)))
            {

                //outlier, remove it?
                colors.Remove(colors.FirstOrDefault(p => !colors.All(x => GetDifference(x, p) < 6)));
            }
            if (colors.Count == 2 && GetDifference(colors[0], colors[1]) >= 6)
            {
                return GetColorAt(arroundarrow.Last());
            }
            Color ret = Color.FromArgb((int)colors.Average(p => p.R), (int)colors.Average(p => p.G), (int)colors.Average(p => p.B));
            return ret;
        }

        public bool InExperience()
        {
            //2 exps (or 4 exps?)
            Point p1 = new Point(695, 760);//blue next to spatk
            Color c1 = Color.FromArgb(27, 208, 209);
            Point p2 = new Point(784, 686);//black after attack
            Color c2 = Color.FromArgb(33, 29, 27);
            Point p3 = new Point(1030, 350);//blue border around portrait
            Color c3 = Color.FromArgb(28, 209, 211);
            if (GetDifference(GetColorAt(p1), c1) < 6 &&
                GetDifference(GetColorAt(p2), c2) < 6 &&
                GetDifference(GetColorAt(p3), c3) < 6)
                return true;
            //middle exps.
            Point p4 = new Point(851, 762);//blue next to spatk
            Color c4 = Color.FromArgb(27, 210, 211);
            Point p5 = new Point(940, 689);//black after attack
            Color c5 = Color.FromArgb(30, 31, 30);
            Point p6 = new Point(1039, 429);//blue border around portrait
            Color c6 = Color.FromArgb(28, 209, 211);
            if (GetDifference(GetColorAt(p4), c4) < 6 &&
                 GetDifference(GetColorAt(p5), c5) < 6 &&
                 GetDifference(GetColorAt(p6), c6) < 6)
                return true;
            return false;
        }

        /// <summary>
        /// First int is a non dead tem. Second int is how many tem are dead (for using vial)
        /// </summary>
        /// <returns></returns>
        public List<int> findNonDeadTem()
        {
            Color deadhpbar = Color.FromArgb(90, 31, 38);
            List<Point> hpbarsexcepttops = GetDeadTemPointList();
            List<int> ret = new List<int>();
            for (int i = 0; i < 6; i++)
            {
                if (GetDifference(deadhpbar, GetColorAt(hpbarsexcepttops[i])) > 4)
                {
                    //alive
                    if (i > 1)
                    {
                        //first alive one
                        if (ret.Count > 1)//if 2 died
                        {
                            ret.Add(i);
                            ret.Add(i + 1);//we need 2 to select. 
                        }
                        else
                        {
                            ret.Add(i);
                        }
                        break;
                    }
                }
                else
                {
                    if (i < 2)//who died?
                    {
                        if (ret.Count < 1)
                            ret.Add(i);
                        else
                        {
                            //both died? interesting logic implications. 
                            ret.Add(i);
                        }
                        //set them dead. 
                        //assuming no swap we do this
                        if (!helper.tempswapuntilbattle)
                        {
                            helper.currentTeam.Skip(i).FirstOrDefault(p => !p.dead).dead = true;
                        }
                        else
                        {
                            if (i == 0)
                                helper.currentTeam.Where(p => !p.dead).Skip(i + 1).FirstOrDefault().dead = true;
                            else//if i == 1, we kill first. 
                                helper.currentTeam.FirstOrDefault(p => !p.dead).dead = true;
                        }

                    }
                }
            }
            return ret;
        }

        public List<Point> GetDeadTemPointList()
        {
            List<Point> hpbarsexcepttops = new List<Point>();
            hpbarsexcepttops.Add(new Point(396, 216));
            hpbarsexcepttops.Add(new Point(1256, 339));
            hpbarsexcepttops.Add(new Point(396, 484));
            hpbarsexcepttops.Add(new Point(1256, 606));
            hpbarsexcepttops.Add(new Point(396, 753));
            hpbarsexcepttops.Add(new Point(1256, 873));
            return hpbarsexcepttops;
        }

        public Point findNearbyPointofColor(Point p, Color c)
        {
            int closestsum = 10000;
            Point closest = new Point();
            for (int x = -10; x <= 10; x++)
            {
                for (int y = -10; y <= 10; y++)
                {
                    if (GetDifference(c, GetColorAt(new Point(p.X + x, p.Y + y))) < 1)
                    {
                        int distance = Math.Abs(x) + Math.Abs(y);
                        if (distance < closestsum)
                        {
                            closestsum = distance;
                            closest = new Point(p.X + x, p.Y + y);
                        }
                    }
                }
            }
            Debug.WriteLine(closest);
            return closest;

        }
        public Point findRightBoundofTTNameRight()
        {
            Point p = new Point(1600, 100);
            Color white = Color.FromArgb(255, 255, 255);//yellow
            Color yellow = Color.FromArgb(255, 178, 90);
            Point FurthestMatch = new Point(p.X, p.Y);                                   //left of name = 1573,95;
            for (int x = 0; x <= 140; x++)
            {
                Color cm = GetColorAt(new Point(p.X + x, 100));
                if (GetDifference(cm, white) < 6)
                {
                    FurthestMatch = new Point(p.X + x, 100);
                }
                if (GetDifference(cm, yellow) < 10)//stop when we hit yellow. 
                    return FurthestMatch;
            }
            return FurthestMatch;

            throw new Exception("we failed to find the gender icon. RIP");

        }

        public Point findRightBoundofTTNameLeft()
        {
            //FUck it. Get last full white right pixel. use that. 
            Point p = new Point(1210, 45);
            Color white = Color.FromArgb(255, 255, 255);//yellow
            Color yellow = Color.FromArgb(255, 178, 90);//yellow[A = 255, R = 255, G = 178, B = 90]
            Point FurthestMatch = new Point(p.X, p.Y);                                   //left of name = 1573,95;
            for (int x = 0; x <= 140; x++)
            {

                Color cm = GetColorAt(new Point(p.X + x, 45));
                if (GetDifference(cm, white) < 6)
                {
                    FurthestMatch = new Point(p.X + x, 45);
                }
                if (GetDifference(cm, yellow) < 10)
                    return FurthestMatch;
            }
            return FurthestMatch;
        }

        public Bitmap GetNameImageLeft(int widthoverride = 0)
        {
            //Upper left is static. 
            Point upleft = new Point(1176, 35);

            //right side is a bit weirder with the changing lengths of names. 
            //move back 16 from yellow
            Point rightside = new Point(upleft.X + widthoverride, 55);
            if (widthoverride == 0)
                rightside = findRightBoundofTTNameLeft();
            Point lowright = new Point(rightside.X, 55);
            return CaptureImage(upleft, lowright);
        }

        public Bitmap GetNameImageRight(int widthoverride = 0)
        {
            //Upper left is static. 
            Point upleft = new Point(1574, 90);

            //right side is a bit weirder with the changing lengths of names. 
            //move back 16 from yellow
            Point rightside = new Point(upleft.X + widthoverride, 55);
            if (widthoverride == 0)
                rightside = findRightBoundofTTNameRight();
            Point lowright = new Point(rightside.X, 110);
            return CaptureImage(upleft, lowright);
        }

        public Bitmap GetRightLevelImage()
        {
            //Upper left is static. 
            Point upright = new Point(1832, 98);
            Point downleft = new Point(1850, 112);

            //right side is a bit weirder with the changing lengths of names. 
            //move back 16 from yellow
            return CaptureImage(upright, downleft);
        }

        public Bitmap GetLeftLevelImage()
        {
            //Upper left is static. 
            //Point upright = new Point(1452, 43);
            //Point downleft = new Point(1434, 57);
            Point upright = new Point(1434, 43);
            Point downleft = new Point(1452, 57);
            //right side is a bit weirder with the changing lengths of names. 
            //move back 16 from yellow
            return CaptureImage(upright, downleft);
        }

        public int GetLeftLevel(WildTemConfig wildtem = null)
        {
            Bitmap leftlevel = GetLeftLevelImage();
            MagickImage leftmagicklevel = new MagickImage(leftlevel);
            int level = helper.last_seen_level;
            foreach (KeyValuePair<int, MagickImage> i in helper.rightLevelImages)
            {
                if (wildtem != null && wildtem.minLevel != 0)
                {
                    if (i.Key < wildtem.minLevel || i.Key > wildtem.maxLevel)
                        continue;
                }
                double comp = leftmagicklevel.Compare(i.Value, ErrorMetric.PeakSignalToNoiseRatio);
                if (comp > 20)
                {
                    level = i.Key;
                    lblLeftLvl.Invoke((MethodInvoker)delegate
                    {
                        lblLeftLvl.Text = i.Key.ToString();
                        lblLeftLvl.ForeColor = System.Drawing.Color.Green;
                    });
                    break;
                }
            }
            if (level == -1 && wildtem != null && wildtem.minLevel != 0)
            {
                level = wildtem.minLevel;
                lblLeftLvl.Invoke((MethodInvoker)delegate
                {
                    lblLeftLvl.Text = "Auto: " + level;
                    lblLeftLvl.ForeColor = System.Drawing.Color.Yellow;
                });
            }
            if (level == -1)
            {
                lblLeftLvl.Invoke((MethodInvoker)delegate
                {
                    lblLeftLvl.Text = "???";
                    lblLeftLvl.ForeColor = System.Drawing.Color.Red;
                });
            }
            helper.last_seen_level = level;
            return level;
        }
        public int GetRightLevel(WildTemConfig wildtem = null)
        {
            Bitmap rightlevel = GetRightLevelImage();
            MagickImage rightmagicklevel = new MagickImage(rightlevel);
            int level = helper.last_seen_level;
            foreach (KeyValuePair<int, MagickImage> i in helper.rightLevelImages)
            {
                if (wildtem != null && wildtem.minLevel != 0)
                {
                    if (i.Key < wildtem.minLevel || i.Key > wildtem.maxLevel)
                        continue;
                }
                double comp = rightmagicklevel.Compare(i.Value, ErrorMetric.PeakSignalToNoiseRatio);
                if (comp > 20)
                {
                    level = i.Key;
                    lblRightLvl.Invoke((MethodInvoker)delegate
                    {
                        lblRightLvl.Text = i.Key.ToString();
                        lblRightLvl.ForeColor = System.Drawing.Color.Green;
                    });
                    break;
                }
            }
            if (level == -1 && wildtem != null && wildtem.minLevel != 0)
            {
                level = wildtem.minLevel;
                lblRightLvl.Invoke((MethodInvoker)delegate
                {
                    lblRightLvl.Text = "Auto: " + level;
                    lblRightLvl.ForeColor = System.Drawing.Color.Yellow;
                });
            }
            if (level == -1)
            {
                lblRightLvl.Invoke((MethodInvoker)delegate
                {
                    lblRightLvl.Text = "???";
                    lblRightLvl.ForeColor = System.Drawing.Color.Red;
                });
            }
            helper.last_seen_level = level;
            return level;
        }

        public decimal GetLeftHealthPercent()
        {
            Point startingPoint = new Point(1193, 70);
            Point endPoint = new Point(1438, 70);
            List<Point> points = new List<Point>();
            decimal difference = (endPoint.X - startingPoint.X) / 19;
            for (int i = 0; i < 20; i++)
            {
                points.Add(new Point((int)(startingPoint.X + i * difference), 70));
            }
            //10 points in points. 
            decimal counter = 0;
            points.Reverse();
            Color greenfilled = Color.FromArgb(134, 194, 73);
            Color yellowfilled = Color.FromArgb(245, 147, 56);
            Color redfilled = Color.FromArgb(219, 42, 56);
            foreach (Point p in points)
            {
                //right to left
                Color c = GetColorAt(p);
                if (GetDifference(c, greenfilled) < 10)
                    break;
                if (GetDifference(c, yellowfilled) < 10)
                    break;
                if (GetDifference(c, redfilled) < 10)
                    break;
                counter++;
            }
            return 1 - counter / 20;
        }

        public decimal GetRightHealthPercent()
        {
            Point startingPoint = new Point(1593, 124);
            Point endPoint = new Point(1837, 124);
            List<Point> points = new List<Point>();
            decimal difference = (endPoint.X - startingPoint.X) / 19;
            for (int i = 0; i < 20; i++)
            {
                points.Add(new Point((int)(startingPoint.X + i * difference), 124));
            }
            //10 points in points. 
            decimal counter = 0;
            points.Reverse();
            Color greenfilled = Color.FromArgb(134, 194, 73);
            Color yellowfilled = Color.FromArgb(245, 147, 56);
            Color redfilled = Color.FromArgb(219, 42, 56);
            foreach (Point p in points)
            {
                //right to left
                Color c = GetColorAt(p);
                if (GetDifference(c, greenfilled) < 10)
                    break;
                if (GetDifference(c, yellowfilled) < 10)
                    break;
                if (GetDifference(c, redfilled) < 10)
                    break;
                counter++;
            }
            return 1 - counter / 20;
        }

        public decimal GetSelfLeftHealthPercent()
        {
            Point startingPoint = new Point(77, 714);
            Point endPoint = new Point(320, 714);
            List<Point> points = new List<Point>();
            decimal difference = (endPoint.X - startingPoint.X) / 19;
            for (int i = 0; i < 20; i++)
            {
                points.Add(new Point((int)(startingPoint.X + i * difference), 714));
            }
            //10 points in points. 
            decimal counter = 0;
            points.Reverse();
            Color greenfilled = Color.FromArgb(135, 194, 71);
            Color yellowfilled = Color.FromArgb(245, 147, 56);
            Color redfilled = Color.FromArgb(220, 37, 53);
            foreach (Point p in points)
            {
                //right to left

                Color c = GetColorAt(p);
                if (GetDifference(c, greenfilled) < 10)
                    break;
                if (GetDifference(c, yellowfilled) < 10)
                    break;
                if (GetDifference(c, redfilled) < 10)
                    break;
                counter++;
            }
            return 1 - counter / 20;
        }
        public decimal GetSelfRightHealthPercent()
        {
            Point startingPoint = new Point(493, 768);
            Point endPoint = new Point(736, 768);
            List<Point> points = new List<Point>();
            decimal difference = (endPoint.X - startingPoint.X) / 19;
            for (int i = 0; i < 20; i++)
            {
                points.Add(new Point((int)(startingPoint.X + i * difference), 768));
            }
            //10 points in points. 
            decimal counter = 0;
            points.Reverse();
            Color greenfilled = Color.FromArgb(135, 195, 71);
            Color yellowfilled = Color.FromArgb(245, 148, 53);
            Color redfilled = Color.FromArgb(220, 37, 53);
            foreach (Point p in points)
            {
                //right to left
                //Color c = bmp.GetPixel(p.X, p.Y);//
                Color c = GetColorAt(p);
                if (GetDifference(c, greenfilled) < 10)
                    break;
                if (GetDifference(c, yellowfilled) < 10)
                    break;
                if (GetDifference(c, redfilled) < 10)
                    break;
                counter++;
            }
            return 1 - counter / 20;
        }

        public void KoishReadWeekly()
        {
            //TODO jason borne code. 
            //TODO FIXME 

            this.helper.sub_config.KoishLowerTail = GetColorAt(1263, 448);
            this.helper.sub_config.KoishMiddleTail = GetColorAt(1263, 505);
            this.helper.sub_config.KoishUpperTail = GetColorAt(1263, 561);
            this.helper.sub_config.koish_last_gotten = DateTime.Now;
            this.helper.sub_config.learned_lower = false;
            this.helper.sub_config.learned_middle = false;
            this.helper.sub_config.learned_upper = false;
            this.helper.sub_config.KoishType = KoishGetType();
            this.SetMainStatus("Koish type: " + this.helper.sub_config.KoishType.ToString());
            this.helper.SaveSubConfig();
            MagickImage koish = new MagickImage(CaptureImage(new Point(571, 277), new Point(1458, 893)));
            koish.Write("koish.png");
        }

        public TemTem.temtype KoishGetType(DateTime? now = null)
        {
            if (now == null)
                now = DateTime.Now;
            List<TemTem.temtype> typeorder = new List<TemTem.temtype>();
            DateTime startdate = new DateTime(2022, 10, 24);
            typeorder.Add(TemTem.temtype.Digital);
            typeorder.Add(TemTem.temtype.Melee);
            typeorder.Add(TemTem.temtype.Crystal);
            typeorder.Add(TemTem.temtype.Toxic);
            typeorder.Add(TemTem.temtype.Neutral);
            typeorder.Add(TemTem.temtype.Wind);
            typeorder.Add(TemTem.temtype.Earth);
            typeorder.Add(TemTem.temtype.Water);
            typeorder.Add(TemTem.temtype.Fire);
            typeorder.Add(TemTem.temtype.Nature);
            typeorder.Add(TemTem.temtype.Earth);
            typeorder.Add(TemTem.temtype.Water);
            typeorder.Add(TemTem.temtype.Fire);
            typeorder.Add(TemTem.temtype.Nature);
            typeorder.Add(TemTem.temtype.Electric);
            typeorder.Add(TemTem.temtype.Mental);

            int weekdiff = (int)Math.Floor(now.Value.Subtract(startdate).TotalDays / 7d);

            return typeorder[weekdiff % (typeorder.Count)];
        }

        public bool KoishOutDated(DateTime? lastkoish = null, DateTime? now = null)
        {



            if (lastkoish != null)
                this.helper.sub_config.koish_last_gotten = lastkoish.Value;
            if (now == null)
                now = DateTime.Now;
            int diff = now.Value.DayOfYear - this.helper.sub_config.koish_last_gotten.DayOfYear;
            if (diff >= 7)
                return true;
            //see if we have crossed a monday? 
            int dayofweek = (int)this.helper.sub_config.koish_last_gotten.DayOfWeek;
            dayofweek = (dayofweek + 6) % 7;

            if ((dayofweek + diff) % 7 < dayofweek)
                return true;
            return false;
        }

        public TurnAction.Target KoishMatches(List<TemTem> enemies)
        {
            if (KoishOutDated())
                return TurnAction.Target.none;

            TemTem firsttem = helper.currentTeam.FirstOrDefault();
            Technique move = firsttem.GetUseableMoves().FirstOrDefault(p => p.target_type != Technique.TargetType.All && p.target_type != Technique.TargetType.Self && p.target_type != Technique.TargetType.AllOtherTemtem);


            //Pressing an action to just get consistent camera placement! 
            TurnAction.TurnActionenum act = (TurnAction.TurnActionenum)(firsttem.moves.IndexOf(move) + 1);

            string key1 = ((int)act).ToString();
            SendKey(key1);

            Point plowerleft = new Point(1394, 235);
            Point pmidleft = new Point(1425, 254);
            Point pupperleft = new Point(1460, 233);

            Point plowerright = new Point(1636, 531);
            Point pmidright = new Point(1690, 540);
            Point pupperright = new Point(1731, 535);

            Point plowremiddle = new Point(1501, 360);
            Point pmidmiddle = new Point(1537, 360);
            Point puppermiddle = new Point(1569, 370);

            if (DateTime.Now.Subtract(helper.sub_config.last_koish_time).TotalMinutes > 4)
            {
                helper.sub_config.koish_learn_discord = true;
            }
            List<string> learnFlags = new List<string>();
            if (helper.sub_config.koish_learn_discord && (!helper.sub_config.learned_lower || !helper.sub_config.learned_middle || !helper.sub_config.learned_upper))
            {
                if (enemies.Count > 1)
                {
                    SendScreen("Koish Match. anything for no match. L1 = lower, 2 = mid, 3 = up. R for right. MatchL/R", 75);
                    discord.SendImage("koish.png", "koish");
                    string reply = WaitDiscordReply(60);
                    if (reply.ToLower().Contains("Match"))
                    {
                        //TODO fixme learn all?
                        if (reply.ToLower().Contains("l"))
                        {
                            learnFlags.Add("l1");
                            learnFlags.Add("l2");
                            learnFlags.Add("l3");
                        }
                        else
                        {
                            learnFlags.Add("r1");
                            learnFlags.Add("r2");
                            learnFlags.Add("r3");
                        }
                    }
                    if (!string.IsNullOrEmpty(reply))
                    {
                        reply = reply.ToLower();
                        if (reply.Contains("l1"))
                        {
                            learnFlags.Add("l1");
                        }
                        if (reply.Contains("l2"))
                        {
                            learnFlags.Add("l2");
                        }
                        if (reply.Contains("l3"))
                        {
                            learnFlags.Add("l3");
                        }
                        if (reply.Contains("r1"))
                        {
                            learnFlags.Add("r1");
                        }
                        if (reply.Contains("r2"))
                        {
                            learnFlags.Add("r2");
                        }
                        if (reply.Contains("r3"))
                        {
                            learnFlags.Add("r3");
                        }
                    }
                }
                else
                {
                    SendScreen("Koish Match. anything for no match. 1 = lower, 2 = mid, 3 = up, or match", 75);
                    string reply = WaitDiscordReply(60);
                    if (reply.ToLower().Contains("match"))
                    {
                        return enemies.FirstOrDefault().left ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right;
                    }
                    if (!string.IsNullOrEmpty(reply))
                    {
                        reply = reply.ToLower();
                        if (reply.Contains("1"))
                        {
                            learnFlags.Add("1");
                        }
                        if (reply.Contains("2"))
                        {
                            learnFlags.Add("2");
                        }
                        if (reply.Contains("3"))
                        {
                            learnFlags.Add("3");
                        }
                    }
                }
            }


            bool Lhaslower = false;
            bool Lhasmid = false;
            bool Lhasup = false;
            bool Rhaslower = false;
            bool Rhasmid = false;
            bool Rhasup = false;
            DateTime start = DateTime.Now;

            if (learnFlags.Count > 0)
            {
                Dictionary<string, List<Color>> averages = new Dictionary<string, List<Color>>();
                averages.Add("l1", new List<Color>());
                averages.Add("l2", new List<Color>());
                averages.Add("l3", new List<Color>());
                averages.Add("r1", new List<Color>());
                averages.Add("r2", new List<Color>());
                averages.Add("r3", new List<Color>());
                for (int tries = 0; DateTime.Now.Subtract(start).TotalSeconds <= 20; tries++)
                {
                    if (learnFlags.Contains("l1"))
                    {
                        averages["l1"].Add(GetColorAt(plowerleft));
                    }
                    if (learnFlags.Contains("l2"))
                    {
                        averages["l2"].Add(GetColorAt(pmidleft));
                    }
                    if (learnFlags.Contains("l3"))
                    {
                        averages["l3"].Add(GetColorAt(pupperleft));
                    }
                    if (learnFlags.Contains("r1"))
                    {
                        averages["r1"].Add(GetColorAt(plowerright));
                    }
                    if (learnFlags.Contains("r2"))
                    {
                        averages["r2"].Add(GetColorAt(pmidright));
                    }
                    if (learnFlags.Contains("r3"))
                    {
                        averages["r3"].Add(GetColorAt(pupperright));
                    }
                }

                foreach (KeyValuePair<string, List<Color>> kvp in averages.Where(p => p.Value.Count > 0))
                {
                    Color average = Color.FromArgb((int)kvp.Value.Average(p => p.R), (int)kvp.Value.Average(p => p.G), (int)kvp.Value.Average(p => p.B));
                    List<Color> finalavg = kvp.Value.Where(p => GetDifference(average, p) < 30).ToList();
                    Color finalColor = Color.FromArgb((int)finalavg.Average(p => p.R), (int)finalavg.Average(p => p.G), (int)finalavg.Average(p => p.B));
                    switch (kvp.Key)
                    {
                        case "l1":
                        case "r1":
                            helper.sub_config.KoishLowerTail = finalColor;
                            helper.sub_config.learned_lower = true;
                            break;
                        case "l2":
                        case "r2":
                            helper.sub_config.KoishMiddleTail = finalColor;
                            helper.sub_config.learned_middle = true;
                            break;
                        case "l3":
                        case "r3":
                            helper.sub_config.KoishUpperTail = finalColor;
                            helper.sub_config.learned_upper = true;
                            break;
                    }
                }
            }
            else
            {
                for (int tries = 0; DateTime.Now.Subtract(start).TotalSeconds <= 2; tries++)
                {
                    if (enemies.Count > 1)
                    {
                        if (!Lhaslower && GetDifference(GetColorAt(plowerleft), helper.sub_config.KoishLowerTail) < 45)
                        {
                            Lhaslower = true;
                        }
                        if (!Lhasmid && GetDifference(GetColorAt(pmidleft), helper.sub_config.KoishMiddleTail) < 45)
                        {
                            Lhasmid = true;
                        }
                        if (!Lhasup && GetDifference(GetColorAt(pupperleft), helper.sub_config.KoishUpperTail) < 45)
                        {
                            Lhasup = true;
                        }
                        if (Lhasup && Lhasmid && Lhaslower)
                            return TurnAction.Target.enemy_left;
                        if (!Rhaslower && GetDifference(GetColorAt(plowerright), helper.sub_config.KoishLowerTail) < 45)
                        {
                            Rhaslower = true;
                        }
                        if (!Rhasmid && GetDifference(GetColorAt(pmidright), helper.sub_config.KoishMiddleTail) < 45)
                        {
                            Rhasmid = true;
                        }
                        if (!Rhasup && GetDifference(GetColorAt(pupperright), helper.sub_config.KoishUpperTail) < 45)
                        {
                            Rhasup = true;
                        }
                        if (Rhasup && Rhasmid && Rhaslower)
                            return TurnAction.Target.enemy_right;
                    }
                    else
                    {
                        if (!Rhaslower && GetDifference(GetColorAt(plowremiddle), helper.sub_config.KoishLowerTail) < 45)
                        {
                            Rhaslower = true;
                        }
                        if (!Rhasmid && GetDifference(GetColorAt(pmidmiddle), helper.sub_config.KoishMiddleTail) < 45)
                        {
                            Rhasmid = true;
                        }
                        if (!Rhasup && GetDifference(GetColorAt(puppermiddle), helper.sub_config.KoishUpperTail) < 45)
                        {
                            Rhasup = true;
                        }
                        if (Rhasup && Rhasmid && Rhaslower)
                            return TurnAction.Target.enemy_right;
                    }

                }
                int count = 0;
                if (Rhasup) count++;
                if (Rhasmid) count++;
                if (Rhaslower) count++;
                if (count == 2)
                {
                    MakePingNoise();
                    System.Threading.Thread.Sleep(6000);
                }
                count = 0;
                if (Lhasup) count++;
                if (Lhasmid) count++;
                if (Lhaslower) count++;
                if (count == 2)
                {
                    MakePingNoise();
                    System.Threading.Thread.Sleep(6000);
                }
                if (Rhasup || Rhasmid || Rhaslower || Lhasup || Lhasmid || Lhaslower)
                {
                    Debug.WriteLine("Matched Koish:" + (Rhaslower ? " RLower" : "") + (Rhasmid ? " Rmid" : "") + (Rhasup ? " Rup" : "")
                        + (Lhaslower ? " LLower" : "") + (Lhasmid ? " Lmid" : "") + (Lhasup ? " Lup" : ""));
                    this.helper.sub_config.last_koish_time = DateTime.Now;
                }
            }

            if (learnFlags.Count > 2)
            {
                return learnFlags.FirstOrDefault().ToLower().Contains("l") ? TurnAction.Target.enemy_left : TurnAction.Target.enemy_right;
            }

            return TurnAction.Target.none;
        }

        private int GetDifference(Color c1, Color c2)
        {
            return Math.Abs(c1.R - c2.R) + Math.Abs(c1.G - c2.G) + Math.Abs(c1.B - c2.B);

        }

        private bool maxDifferenceLessThan(Color c1, Color c2, int max)
        {
            return Math.Abs(c1.R - c2.R) < max && Math.Abs(c1.G - c2.G) < max && Math.Abs(c1.B - c2.B) < max;
        }


        private void TestColorAtCursor(object sender, EventArgs e, bool force = false)
        {
            Point checkBattle = new Point()
            {
                X = 3120,
                Y = 574
            };

            GetCursorPos(ref checkBattle);

            Color c = GetColorAt(checkBattle);
            if (c != lastc || force)
            {
                lastc = c;
                Debug.WriteLine("X: " + checkBattle.X + " Y: " + checkBattle.Y + " RGB: " + c.ToString());
            }

        }

        System.Drawing.Bitmap screenPixel = new System.Drawing.Bitmap(1, 1, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        public Color GetColorAt(Point location)
        {
            using (Graphics gdest = Graphics.FromImage(screenPixel))
            {
                using (Graphics gsrc = Graphics.FromHwnd(IntPtr.Zero))
                {
                    IntPtr hSrcDC = gsrc.GetHdc();
                    IntPtr hDC = gdest.GetHdc();
                    int retval = BitBlt(hDC, 0, 0, 1, 1, hSrcDC, location.X, location.Y, (int)CopyPixelOperation.SourceCopy);
                    gdest.ReleaseHdc();
                    gsrc.ReleaseHdc();
                }
            }

            return screenPixel.GetPixel(0, 0);
        }
        public Color GetColorAt(int x, int y)
        {
            return GetColorAt(new Point(x, y));
        }

        private static System.Drawing.Bitmap CaptureImage(Point p1, Point p2)
        {
            if (Math.Abs(Cursor.Position.X - ((p1.X + p2.X) / 2)) < 100 && Math.Abs(Cursor.Position.Y - ((p1.Y + p2.Y) / 2)) < 100)
            {
                Random r = new Random();
                MoveMouseFromHere(r.Next(-150, -100), r.Next(-80, -60));
                System.Threading.Thread.Sleep(40);
            }

            System.Drawing.Bitmap b = new System.Drawing.Bitmap(Math.Abs(p2.X - p1.X), Math.Abs(p2.Y - p1.Y));

            using (Graphics g = Graphics.FromImage(b))
            {
                g.CopyFromScreen(p1.X, p1.Y, 0, 0, new Size(p2.X - p1.X, p2.Y - p1.Y), CopyPixelOperation.SourceCopy);
                //g.DrawLine(Pens.Black, new Point(0, 27), new Point(99, 27));
                //g.DrawLine(Pens.Black, new Point(0, 73), new Point(99, 73));
                //g.DrawLine(Pens.Black, new Point(52, 0), new Point(52, 99));
                //g.DrawLine(Pens.Black, new Point(14, 0), new Point(14, 99));
                //g.DrawLine(Pens.Black, new Point(85, 0), new Point(85, 99));
            }
            //b.Save("Test.jpg", System.Drawing.Imaging.ImageFormat.Jpeg);
            return b;
        }
        public static void MoveMouseFromHere(int x, int y)
        {
            Point p = new Point(Cursor.Position.X + x, Cursor.Position.Y + y);
            MoveMouseHuman(p);
        }

        public static void MoveMouseHuman(Point target)
        {
            //20% of the way, or rest of the way, max 20 units?
            int xDiff = target.X - Cursor.Position.X;
            int yDiff = target.Y - Cursor.Position.Y;
            Random rand = new Random();
            double modX = rand.NextDouble() + 1;
            double modY = rand.NextDouble() + 1;
            while (true)
            {
                int XMoving = Math.Max(Math.Min(Math.Abs(xDiff), 5), (int)Math.Min(.1 * Math.Abs(xDiff) * modX, 10 * modX));
                int YMoving = Math.Max(Math.Min(Math.Abs(yDiff), 5), (int)Math.Min(.1 * Math.Abs(yDiff) * modY, 10 * modY));
                if (XMoving == 0 && YMoving == 0)
                    break;
                if (xDiff < 0)
                    XMoving = XMoving * -1;
                if (yDiff < 0)
                    YMoving = YMoving * -1;
                MoveMouse(XMoving, YMoving);
                xDiff = target.X - Cursor.Position.X;
                yDiff = target.Y - Cursor.Position.Y;
                System.Threading.Thread.Sleep(6 + rand.Next(5));//20-30?
            }

        }
        public static void MoveMouse(int x, int y)
        {
            Cursor.Position = new Point(Cursor.Position.X + x, Cursor.Position.Y + y);
        }

        public void ClickHere()
        {
            //if (!isActive())
            //{
            //    return;
            //}
            //if the last 5 were all within 3 seconds, too fast?
            if (lastactions.q.Count == lastactions.Limit)
            {
                //if not 5, ignore. need to build up buffer
                if (DateTime.Now.Subtract(lastactions.q.Dequeue()).TotalSeconds < 3)
                {
                    System.Threading.Thread.Sleep(1000);
                }
            }
            lastactions.Enqueue(DateTime.Now);

            InputSimulator sim = new InputSimulator();
            //sim.Keyboard.KeyDown(WindowsInput.Native.VirtualKeyCode.LCONTROL);
            sim.Mouse.LeftButtonClick();
            //sim.Keyboard.KeyUp(WindowsInput.Native.VirtualKeyCode.LCONTROL);
        }

        private void SendKey(string key, bool ctrl = false, bool shift = false)
        {
            if (!isActive())
            {
                return;
            }
            Debug.WriteLine("Sending :" + key);
            //if the last 10 were all within 3 seconds, too fast?
            if (lastactions.q.Count == lastactions.Limit)
            {
                //if not 5, ignore. need to build up buffer
                if (DateTime.Now.Subtract(lastactions.q.Dequeue()).TotalSeconds < 3)
                {
                    System.Threading.Thread.Sleep(1000);
                }
            }
            lastactions.Enqueue(DateTime.Now);
            string press = "{" + key + "}";
            if (ctrl)
            {
                press = "^" + press;
            }
            if (shift)
                press = "+" + press;
            SendKeys.SendWait(press);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!InBattle().Any(p => p))
            {

            }
            else
            {
                bool save = false;
                if (ddlLeft.SelectedIndex != -1)
                {
                    TemTem t = helper.knowntemtem[ddlLeft.SelectedValue.ToString()];
                    t.image_left = new TemTemImage();

                    Bitmap pokename = GetNameImageLeft();
                    t.image_left.need_save = true;
                    t.image_left.image = new MagickImage(pokename);
                    save = true;
                    ddlLeft.Enabled = false;
                    pictureLeft.Visible = false;
                    lblLeftStatus.Text = "Learned " + t.name;
                    lblLeftStatus.ForeColor = System.Drawing.Color.Green;
                }
                if (ddlRight.SelectedIndex != -1)
                {
                    TemTem t = helper.knowntemtem[ddlRight.SelectedValue.ToString()];
                    t.image_right = new TemTemImage();

                    Bitmap pokename = GetNameImageRight();
                    t.image_right.need_save = true;
                    t.image_right.image = new MagickImage(pokename);
                    save = true;
                    ddlRight.Enabled = false;
                    pictureRight.Visible = false;
                    lblRightStatus.Text = "Learned " + t.name;
                    lblRightStatus.ForeColor = System.Drawing.Color.Green;
                }
                if (save)
                {
                    helper.SaveTemImages();
                }

                if (!string.IsNullOrWhiteSpace(txtLevelLeft.Text))
                {
                    Bitmap level = GetLeftLevelImage();
                    helper.SaveLevelImage(new MagickImage(level), int.Parse(txtLevelLeft.Text));
                    lblLeftLvl.Text = txtLevelLeft.Text;
                    lblLeftLvl.ForeColor = Color.Green;
                    txtLevelLeft.Text = "";
                }
                if (!string.IsNullOrWhiteSpace(txtLevelRight.Text))
                {
                    Bitmap level = GetRightLevelImage();
                    helper.SaveLevelImage(new MagickImage(level), int.Parse(txtLevelRight.Text));
                    lblRightLvl.Text = txtLevelRight.Text;
                    lblRightLvl.ForeColor = Color.Green;
                    txtLevelRight.Text = "";
                }
            }

            ddlLeft.SelectedIndex = -1;
            ddlRight.SelectedIndex = -1;

        }

        private Routine GetSelectedRoutine()
        {
            return (Routine)ddlRoutines.SelectedValue;
        }

        private void RebindRoutineText()
        {
            Routine selectedroutine = GetSelectedRoutine();
            StringBuilder sb = new StringBuilder();
            foreach (WildTemConfig wtc in selectedroutine.wildtems)
            {
                sb.AppendLine(wtc.temtem.name + ": " + wtc.action.ToString() + (wtc.avgLevel != 0 ? " AvgLevel: " + wtc.avgLevel : ""));
            }
            txtRoutineDetails.Text = sb.ToString();
        }

        private void btnStartStop_Click(object sender, EventArgs e)
        {
            if (helper.currentRoutine == null)
            {
                btnStartStop.Text = "Stop";
                //System.Threading.Thread.Sleep(2000);

                DisableEditRoutineUI();
                this.ddlRoutines.Enabled = false;
                
                helper.currentRoutine = (Routine)ddlCurrentRoutine.SelectedValue;
                SetMainStatus("Started Route: " + helper.currentRoutine.name);
                richCounter.Visible = true;
                helper.ResetRunCounter();
                helper.currentRoutine.currentTeam = new List<Guid>();
                foreach (TemTem tt in helper.currentTeam)
                    helper.currentRoutine.currentTeam.Add(tt.id);
                foreach (WildTemConfig wtc in helper.currentRoutine.wildtems)
                {
                    helper.run_counter.Add(wtc.temtem.name, 0);
                }

                if (string.IsNullOrEmpty(txtAFK.Text))
                    txtAFK.Text = "23";
                if (string.IsNullOrEmpty(txtLogOut.Text))
                    txtLogOut.Text = "-1";
                if (string.IsNullOrEmpty(txtLogOutDuration.Text))
                    txtLogOutDuration.Text = "180";

                helper.time_started = DateTime.Now;

                helper.AFKMinutes = Convert.ToInt32(txtAFK.Text);
                helper.nextAFKTime = DateTime.Now.AddMinutes(helper.AFKMinutes * (1 + (rand.NextDouble() - .5)));
                if (!string.IsNullOrEmpty(txtLogOut.Text))
                    helper.log_out_timer = Convert.ToDouble(txtLogOut.Text);
                if (!string.IsNullOrEmpty(txtLogOutDuration.Text))
                    helper.log_out_duration = Convert.ToDouble(txtLogOutDuration.Text);
                //if (helper.log_out_timer != -1)
                //    helper.NextLogOutTime = DateTime.Now.AddHours(helper.log_out_timer);

                helper.log_out_duration = Convert.ToDouble(txtLogOutDuration.Text);

                helper.LoggingInSetTimers(rand);

                if (string.IsNullOrEmpty(txtMinutesRun.Text))
                {
                    if (helper.log_out_timer == -1)
                        txtMinutesRun.Text = "180";
                    else
                        txtMinutesRun.Text = "-1";
                }
                helper.RunMinutes = Convert.ToInt32(txtMinutesRun.Text);

                BindCounter(true);

                
                helper.sub_config.temcards_left = Convert.ToInt32(this.txtTemCards.Text);
                helper.sub_config.tem_release_goal = Convert.ToInt32(this.txtReleaseGoal.Text);
                if(helper.currentRoutine.freetemshaolin)
                {
                    helper.sub_config.last_long_release = (helper.lifetime_counter["Released Tem"] + helper.sub_config.tem_release_goal)-200;
                }
                helper.sub_config.last_routine_name = helper.currentRoutine.name;
                if (helper.currentRoutine.potentialDirections.Count > 0 && helper.currentRoutine.potentialDirections.Count != 8)
                    potentialDirections = helper.currentRoutine.potentialDirections;
                else
                    helper.currentRoutine.potentialDirections = GetKnownDirections();
                helper.sub_config.last_koish_time = DateTime.Now;
                
                
                variable_card_use = false;
                if (InOverworld())
                {
                    Color bush = LearnBushColor(ArrowDirection.Up);
                    if (chkLearnColor.Checked || helper.currentRoutine.knownColors.Count == 0)
                    {
                        if (!helper.currentRoutine.knownColors.Any(p => GetDifference(p, bush) < 5))
                        {
                            helper.currentRoutine.knownColors.Add(bush);
                            helper.minimap_bush_color = bush;
                        }
                        else
                        {
                            helper.minimap_bush_color = helper.currentRoutine.knownColors.OrderBy(p => GetDifference(p, bush)).FirstOrDefault();
                        }
                    }
                    else
                    {
                        helper.minimap_bush_color = helper.currentRoutine.knownColors.OrderBy(p => GetDifference(p, bush)).FirstOrDefault();
                    }

                }
                helper.SaveSubConfig();
                helper.SaveRoutines();
                helper.paused = false;
                if (!IsTemTemRunning())
                {
                    Login();
                }
            }
            else
            {
                btnStartStop.Text = "Start";
                SetMainStatus("Stopped");
                this.ddlRoutines.Enabled = true;
                helper.currentRoutine = null;
                richCounter.Visible = false;
            }

        }

        private void btnStartStop_ClickInvoke()
        {
            if (helper.currentRoutine == null)
            {
                btnStartStop.Invoke((MethodInvoker)delegate
                {
                    btnStartStop.Text = "Stop";
                });
                System.Threading.Thread.Sleep(2000);

                if (!IsTemTemRunning())
                {
                    Login();
                }
                helper.currentRoutine = (Routine)ddlCurrentRoutine.SelectedValue;
                SetMainStatus("Started Route: " + helper.currentRoutine.name);
                richCounter.Invoke((MethodInvoker)delegate
                {
                    richCounter.Visible = true;
                });
                helper.ResetRunCounter();
                helper.currentRoutine.currentTeam = new List<Guid>();
                foreach (TemTem tt in helper.currentTeam)
                    helper.currentRoutine.currentTeam.Add(tt.id);
                foreach (WildTemConfig wtc in helper.currentRoutine.wildtems)
                {
                    helper.run_counter.Add(wtc.temtem.name, 0);
                }

                helper.time_started = DateTime.Now;

                helper.AFKMinutes = Convert.ToInt32(txtAFK.Text);
                helper.nextAFKTime = DateTime.Now.AddMinutes(helper.AFKMinutes * (1 + (rand.NextDouble() - .5)));
                if (!string.IsNullOrEmpty(txtLogOut.Text))
                    helper.log_out_timer = Convert.ToDouble(txtLogOut.Text);
                if (!string.IsNullOrEmpty(txtLogOutDuration.Text))
                    helper.log_out_duration = Convert.ToDouble(txtLogOutDuration.Text);
                //if (helper.log_out_timer != -1)
                //    helper.NextLogOutTime = DateTime.Now.AddHours(helper.log_out_timer);

                helper.log_out_duration = Convert.ToDouble(txtLogOutDuration.Text);

                helper.LoggingInSetTimers(rand);

                helper.RunMinutes = Convert.ToInt32(txtMinutesRun.Text);

                BindCounter(true);

                helper.sub_config.temcards_left = Convert.ToInt32(this.txtTemCards.Text);
                helper.sub_config.tem_release_goal = Convert.ToInt32(this.txtReleaseGoal.Text);
                helper.sub_config.last_routine_name = helper.currentRoutine.name;
                if (helper.currentRoutine.potentialDirections.Count > 0 && helper.currentRoutine.potentialDirections.Count != 8)
                    potentialDirections = helper.currentRoutine.potentialDirections;
                else
                    potentialDirections = GetKnownDirections();// helper.currentRoutine.potentialDirections = potentialDirections;
                helper.sub_config.last_koish_time = DateTime.Now;
                helper.SaveSubConfig();
                helper.SaveRoutines();
                helper.paused = false;
                variable_card_use = false;
            }
            else
            {
                btnStartStop.Invoke((MethodInvoker)delegate
                {
                    btnStartStop.Text = "Start";
                });
                SetMainStatus("Stopped");
                btnStartStop.Invoke((MethodInvoker)delegate
                {
                    btnStartStop.Text = "Start";
                });
                ddlRoutines.Invoke((MethodInvoker)delegate
                {
                    ddlRoutines.Enabled = true;
                });
                richCounter.Invoke((MethodInvoker)delegate
                {
                    richCounter.Visible = false;
                });
            }

        }

        private void BindCounter(bool invoke)
        {
            if (invoke)
                richCounter.Invoke((MethodInvoker)delegate
                {
                    richCounter.Text = GetRichText(true);
                    richCounter.Visible = true;
                });
            else
            {
                richCounter.Text = GetRichText(false);
                richCounter.Visible = true;
            }

        }

        public void SetActiveWindow()
        {
            IntPtr h = FindWindow(null, "TemTem");
            //ShowWindow(h, ShowWindowCommands.Show);
            SetForegroundWindow(h);
            //SetFocus(h);
        }

        public void TerminateDiscord()
        {
            System.Diagnostics.Process[] procs = null;
            try
            {
                procs = Process.GetProcessesByName("discord");
                foreach (Process p in procs)
                {
                    if (!p.HasExited)
                    {
                        p.Kill();
                    }
                }
            }
            finally
            {
                if (procs != null)
                {
                    foreach (Process p in procs)
                    {
                        p.Dispose();
                    }
                }
            }
        }

        public bool IsTemTemRunning()
        {
            int tries = 0;
            while (tries++ < 4)
            {

                System.Diagnostics.Process[] procs = null;
                try
                {
                    procs = Process.GetProcessesByName("temtem");
                    if (procs.Count() > 0)
                    {
                        //fix timings
                        return true;

                    }
                }
                catch (Exception e)
                {

                }
                System.Threading.Thread.Sleep(500);
            }
            return false;
        }

        public bool Logout(bool pause = false)
        {
            discord.SendMessage("Logging Out, waiting 60 seconds");
            ProcessDiscordMessages("status");
            Debug.WriteLine(DateTime.Now + " logged out");
            SetMainStatus("Logged Out");
            string reply = WaitDiscordReply(20);
            if (!string.IsNullOrEmpty(reply))
            {
                this.helper.paused = true;
                return true;
            }
            //helper.LogOutTimes();
            helper.NextLogOutTime = null;
            //if (helper.NextLogOutTime.HasValue && helper.NextLogOutTime > DateTime.Now)
            //{
            //    if (helper.NextLogInTime.Value > DateTime.Now)
            //    {
            //        //improper logout
            //        helper.NextLogInTime = DateTime.Now.AddMinutes(5);
            //    }
            //}

            DateTime endtime = helper.time_started.AddMinutes(helper.RunMinutes);
            int tries = 0;
            while (tries++ < 4)
            {

                System.Diagnostics.Process[] procs = null;
                try
                {
                    procs = Process.GetProcessesByName("temtem");
                    if (procs.Count() == 0)
                    {
                        //fix timings
                        if (pause || helper.NextLogInTime > endtime)
                        {
                            //next login time is after we would hard quit. just quit
                            this.helper.paused = true;
                        }
                        return true;

                    }

                    foreach (Process p in procs)
                    {
                        if (!p.HasExited)
                        {
                            p.Kill();
                        }
                    }
                }
                finally
                {
                    if (procs != null)
                    {
                        foreach (Process p in procs)
                        {
                            p.Dispose();
                        }
                    }
                    System.Threading.Thread.Sleep(500);
                }
            }

            if (pause || helper.NextLogInTime > endtime)
            {
                //next login time is after we would hard quit. just quit
                this.helper.paused = true;
            }

            return false;
            //string active = GetActiveWindowTitle()?.ToLower();
            //if (active == "temtem")
            //{

            //    InputSimulator sim = new InputSimulator();
            //    sim.Keyboard.KeyDown(WindowsInput.Native.VirtualKeyCode.MENU);
            //    sim.Keyboard.KeyPress(WindowsInput.Native.VirtualKeyCode.F4);
            //    sim.Keyboard.KeyUp(WindowsInput.Native.VirtualKeyCode.MENU);
            //}
            //else
            //{

            //}
        }

        public void OpenGame()
        {
            //steam steam://rungameid/{YourGameID}
            string strCmdText = "steam steam://rungameid/745920";
            Process.Start("CMD.exe", strCmdText);

            System.Diagnostics.Process process = new System.Diagnostics.Process();
            System.Diagnostics.ProcessStartInfo startInfo = new System.Diagnostics.ProcessStartInfo();
            //startInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;
            startInfo.FileName = "cmd.exe";
            startInfo.Arguments = "/C \"C:\\Program Files (x86)\\Steam\\steam.exe\" steam://rungameid/745920";
            process.StartInfo = startInfo;
            process.Start();
            System.Threading.Thread.Sleep(25555);
            process.Close();
        }

        public bool Login()
        {
            discord.SendMessage("Logging in");
            SetMainStatus("Logging in");
            helper.nextAFKTime = DateTime.Now.AddMinutes(helper.AFKMinutes * (1 + (rand.NextDouble() - .5)));
            helper.LoggingInSetTimers(rand);
            //helper.NextLogInTime = null;
            //helper.NextLogOutTime = DateTime.Now.AddHours(helper.log_out_timer);
            OpenGame();// Process.Start(TemTemExeLocation);
                       //System.Threading.Thread.Sleep(20000);
            MoveMouseHuman(new Point(rand.Next(-99, 99) + 171, rand.Next(-15, 15) + 463));
            System.Threading.Thread.Sleep(rand.Next(66, 99));
            ClickHere();
            System.Threading.Thread.Sleep(rand.Next(1111, 1333));
            ClickHere();
            System.Threading.Thread.Sleep(rand.Next(2222, 3333));
            ClickHere();
            MoveMouseHuman(new Point(rand.Next(-33, 33) + 171, rand.Next(-15, 15) + 463));
            ClickHere();
            System.Threading.Thread.Sleep(rand.Next(2222, 3333));
            ClickHere();
            System.Threading.Thread.Sleep(20000);
            ScreenFinder.screen current = GetCurrentScreen();
            string active = GetActiveWindowTitle()?.ToLower();
            if (active == "temtem")
            {
                if (current != ScreenFinder.screen.unknown)
                    return true;
            }
            return false;

        }

        public string GetRichText(bool invoke)
        {
            StringBuilder sb = new StringBuilder();
            Dictionary<string, int> dict = helper.run_counter.ToDictionary(p => p.Key, p => p.Value);
            if (dict == null || dict.Count == 3)
            {

                Routine r = new Routine();
                if (invoke)
                {
                    ddlCurrentRoutine.Invoke((MethodInvoker)delegate
                    {
                        r = (Routine)ddlCurrentRoutine.SelectedValue;
                    });
                }
                else
                    r = (Routine)ddlCurrentRoutine.SelectedValue;
                if (r != null)
                    foreach (WildTemConfig wtc in r.wildtems)
                    {
                        dict.Add(wtc.temtem.name, 0);
                    }
            }
            foreach (KeyValuePair<string, int> kvp in dict)
            {
                if (kvp.Value == 0)
                    continue;
                sb.AppendLine(kvp.Key + ": " + kvp.Value + (helper.lifetime_counter.ContainsKey(kvp.Key) ? " / " + helper.lifetime_counter[kvp.Key].ToString() : ""));
            }
            return sb.ToString();
        }

        public void SetCards(int c)
        {
            txtTemCards.Invoke((MethodInvoker)delegate
            {
                txtTemCards.Text = c.ToString();
            });
            helper.SaveSubConfig();
        }

        public void IncrementCounters(string tem, bool dototal = true)
        {
            if (dototal)
            {
                if (!helper.lifetime_counter.ContainsKey("Total"))
                    helper.lifetime_counter.Add("Total", 0);
                helper.lifetime_counter["Total"]++;
                if (!helper.run_counter.ContainsKey("Total"))
                    helper.run_counter.Add("Total", 0);
                helper.run_counter["Total"]++;
                //goal isnt zero, and we aren't releasing tems at the same time as that is the real goal. 
                if (helper.sub_config.tem_release_goal > 0 && helper.run_counter["Released Tem"] == 0 && helper.run_counter["Total"] >= helper.sub_config.tem_release_goal)
                {
                    SetMainStatus("Quitting cause reached goal");
                    helper.sub_config.tem_release_goal = 0;
                    Logout();
                    this.helper.currentRoutine = null;
                    this.helper.paused = true;
                }

            }
            if (!helper.lifetime_counter.ContainsKey(tem))
                helper.lifetime_counter.Add(tem, 0);
            helper.lifetime_counter[tem]++;
            helper.SaveLifetime();
            if (!helper.run_counter.ContainsKey(tem))
                helper.run_counter.Add(tem, 0);
            helper.run_counter[tem]++;
            try
            {
                BindCounter(true);
            }
            catch (Exception e)
            {

            }

        }

        private void btnAddTemRoutine_Click(object sender, EventArgs e)
        {
            //adds a tem to a routine
            WildTemConfig wtc = new WildTemConfig()
            {

            };
            wtc.temtem = (TemTem)ddlTemAdd.SelectedValue;
            wtc.action = (WildTemConfig.Action)Enum.Parse(typeof(WildTemConfig.Action), ddlActionAdd.SelectedValue.ToString());
            int.TryParse(txtMinLevel.Text, out int minl);
            wtc.minLevel = minl;
            int.TryParse(txtAverageLevel.Text, out int avglvl);
            wtc.avgLevel = avglvl;
            int.TryParse(txtMaxLevel.Text, out int maxlvl);
            wtc.maxLevel = maxlvl;
            Routine selectedroutine = (Routine)ddlRoutines.SelectedValue;
            if (wtc.action == WildTemConfig.Action.nothing)
            {
                //remove
                if (selectedroutine.wildtems.Any(p => p.temtem.name == wtc.temtem.name))
                    selectedroutine.wildtems.Remove(selectedroutine.wildtems.FirstOrDefault(p => p.temtem.name == wtc.temtem.name));
            }
            else
            {
                if (!selectedroutine.wildtems.Any(p => p.temtem.name == wtc.temtem.name))
                {
                    selectedroutine.wildtems.Add(wtc);
                }
                else
                {
                    var tem = selectedroutine.wildtems.FirstOrDefault(p => p.temtem.name == wtc.temtem.name);
                    tem.action = wtc.action;
                    tem.avgLevel = wtc.avgLevel;
                    tem.minLevel = wtc.minLevel;
                    tem.maxLevel = wtc.maxLevel;
                }
            }
            btnSaveChanges.Enabled = true;
            RebindRoutineText();

        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            //force save to config file. 
            Routine selectedroutine = (Routine)ddlRoutines.SelectedValue;
            var directions = GetKnownDirections();
            selectedroutine.potentialDirections = new List<RunDirection>();
            if (this.cE.Checked)
                selectedroutine.potentialDirections.Add(directions.FirstOrDefault(p => p.direction == RunDirection.Direction.E));
            if (this.cN.Checked)
                selectedroutine.potentialDirections.Add(directions.FirstOrDefault(p => p.direction == RunDirection.Direction.N));
            if (this.cNE.Checked)
                selectedroutine.potentialDirections.Add(directions.FirstOrDefault(p => p.direction == RunDirection.Direction.NW));
            if (this.cNW.Checked)
                selectedroutine.potentialDirections.Add(directions.FirstOrDefault(p => p.direction == RunDirection.Direction.NE));
            if (this.cS.Checked)
                selectedroutine.potentialDirections.Add(directions.FirstOrDefault(p => p.direction == RunDirection.Direction.S));
            if (this.cSE.Checked)
                selectedroutine.potentialDirections.Add(directions.FirstOrDefault(p => p.direction == RunDirection.Direction.SE));
            if (this.cSW.Checked)
                selectedroutine.potentialDirections.Add(directions.FirstOrDefault(p => p.direction == RunDirection.Direction.SW));
            if (this.cW.Checked)
                selectedroutine.potentialDirections.Add(directions.FirstOrDefault(p => p.direction == RunDirection.Direction.W));
            selectedroutine.potentialDirections = OrderDirections(selectedroutine.potentialDirections);
            helper.SaveRoutines();
            btnSaveChanges.Enabled = false;
        }

        private void btnNewRoutine_Click(object sender, EventArgs e)
        {
            Routine r = new Routine()
            {
                name = this.txtNewName.Text,
                keep_all = false,
            };
            helper.routines.Add(r);
            btnSaveChanges.Enabled = true;
            RebindRoutines();
        }

        public void RebindRoutines()
        {

            this.ddlRoutines.DataSource = this.helper.routines.OrderBy(p => p.name).ToList();
            this.ddlRoutines.DisplayMember = "name";
            this.ddlRoutines.SelectedIndex = -1;
            this.ddlCurrentRoutine.DataSource = this.helper.routines.OrderBy(p => p.name).ToList();
            this.ddlCurrentRoutine.DisplayMember = "name";
            this.ddlCurrentRoutine.SelectedIndex = -1;
        }



        private void ddlTV1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            GetSelectedRoutine().tv_type = (Stats.stat_type)Enum.Parse(typeof(Stats.stat_type), ddlTV1.SelectedValue.ToString());
            btnSaveChanges.Enabled = true;
        }

        private void ddlTV2_SelectionChangeCommitted(object sender, EventArgs e)
        {
            GetSelectedRoutine().tv_type_2 = (Stats.stat_type)Enum.Parse(typeof(Stats.stat_type), ddlTV2.SelectedValue.ToString());
            btnSaveChanges.Enabled = true;
        }

        private void ddlRoutines_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (ddlRoutines.SelectedValue != null)
            {
                Routine selectedroutine = GetSelectedRoutine();
                ddlTemAdd.Enabled = true;
                ddlTemAdd.DataSource = helper.knowntemtem.OrderBy(p => p.Key).ToList();
                ddlTemAdd.DisplayMember = "key";
                ddlTemAdd.ValueMember = "value";
                ddlActionAdd.Enabled = true;
                ddlActionAdd.DataSource = Enum.GetNames(typeof(WildTemConfig.Action));

                chkKeepAll.Enabled = true;
                chkKeepAll.Checked = selectedroutine.keep_all;
                chkNesslaHealing.Enabled = true;
                chkNesslaHealing.Checked = selectedroutine.enable_nessla_healing;
                btnAddTemRoutine.Enabled = true;

                ddlTV1.Enabled = true;
                ddlTV1.DataSource = Enum.GetNames(typeof(Stats.stat_type));
                ddlTV1.SelectedItem = selectedroutine.tv_type.HasValue ? selectedroutine.tv_type.Value.ToString() : "Nothing";
                ddlTV2.Enabled = true;
                ddlTV2.DataSource = Enum.GetNames(typeof(Stats.stat_type));
                ddlTV2.SelectedItem = selectedroutine.tv_type_2.HasValue ? selectedroutine.tv_type_2.Value.ToString() : "Nothing";

                ddlDefault.Enabled = true;
                ddlDefault.DataSource = Enum.GetNames(typeof(WildTemConfig.Action));
                ddlDefault.SelectedItem = selectedroutine.unset_default_action.ToString();
                btnRouteRecord.Enabled = true;
                btnPlayRoute.Enabled = true;
                btnAddTemRoutine.Enabled = true;
                if (selectedroutine.runRoute != null)
                    btnRouteRecord.Text = "Override Recording";
                if (selectedroutine.potentialDirections.Count > 0)
                {
                    this.cN.Checked = selectedroutine.potentialDirections.Any(p => p.direction == RunDirection.Direction.N);
                    this.cNE.Checked = selectedroutine.potentialDirections.Any(p => p.direction == RunDirection.Direction.NE);
                    this.cNW.Checked = selectedroutine.potentialDirections.Any(p => p.direction == RunDirection.Direction.NW);
                    this.cE.Checked = selectedroutine.potentialDirections.Any(p => p.direction == RunDirection.Direction.E);
                    this.cW.Checked = selectedroutine.potentialDirections.Any(p => p.direction == RunDirection.Direction.W);
                    this.cSW.Checked = selectedroutine.potentialDirections.Any(p => p.direction == RunDirection.Direction.SW);
                    this.cS.Checked = selectedroutine.potentialDirections.Any(p => p.direction == RunDirection.Direction.S);
                    this.cSE.Checked = selectedroutine.potentialDirections.Any(p => p.direction == RunDirection.Direction.SE);
                }

                RebindRoutineText();
            }
            else
            {
                DisableEditRoutineUI();
            }
        }

        public void DisableEditRoutineUI()
        {
            ddlTemAdd.Enabled = false;
            ddlActionAdd.Enabled = false;
            chkKeepAll.Enabled = false;
            chkNesslaHealing.Enabled = false;
            btnAddTemRoutine.Enabled = false;
            ddlTV1.Enabled = false;
            ddlTV2.Enabled = false;
            ddlDefault.Enabled = false;
            txtRoutineDetails.Text = "";
            btnRouteRecord.Enabled = false;
            btnAddTemRoutine.Enabled = false;
        }

        private void btnEditTeam_Click(object sender, EventArgs e)
        {
            EditTeam editt = new EditTeam(helper);
            editt.ShowDialog(this);
        }

        private void btnDamageSim_Click(object sender, EventArgs e)
        {
            DamageSim editt = new DamageSim(helper);
            editt.ShowDialog(this);
        }


        public void SetMainStatus(string s, System.Drawing.Color? c = null)
        {
            if (helper.sub_until.HasValue && helper.sub_until.Value > DateTime.Now)
            {
                discord.SendMessage("Status Changed: " + s);
            }
            if (!c.HasValue)
            {
                c = Color.Green;
            }
            try
            {
                lblCurrentRoutine.Invoke((MethodInvoker)delegate
                {
                    lblCurrentRoutine.Text = s;
                    lblCurrentRoutine.ForeColor = c.Value;
                });
            }
            catch
            {
                //probably debugging ignore?
            }
        }

        private void ddlDefault_SelectionChangeCommitted(object sender, EventArgs e)
        {
            GetSelectedRoutine().unset_default_action = (WildTemConfig.Action)Enum.Parse(typeof(WildTemConfig.Action), ddlDefault.SelectedValue.ToString());
            btnSaveChanges.Enabled = true;
        }

        private void btnHeal_Click(object sender, EventArgs e)
        {
            HealTem(false);
        }

        public void HealTem(bool invoke = true)
        {
            foreach (TemTem t in helper.currentTeam)
                t.dead = false;
            helper.SaveTeam();
            if (!helper.sub_config.has_tem_vial)
            {
                helper.sub_config.has_tem_vial = true;
                helper.SaveSubConfig();
            }
            RebindTeam(invoke);
        }

        private void txtTemVial_Leave(object sender, EventArgs e)
        {
            int newloc = Convert.ToInt32(txtTemVial.Text);
            if (helper.sub_config.tem_vial_location != newloc)
            {
                helper.sub_config.tem_vial_location = newloc;
                helper.SaveSubConfig();
            }
        }

        private void btnRouteRecord_Click(object sender, EventArgs e)
        {
            this.recording = !this.recording;
            if (recording)
            {
                this.recordingroute = new List<RouteKeyPressEvent>();
                this.btnRouteRecord.Text = "Recording (r for scent)";
            }
            else
            {
                //close the recording and save it?
                this.btnRouteRecord.Text = "Override Recording";
                Routine selectedroutine = GetSelectedRoutine();
                selectedroutine.runRoute = this.recordingroute;
                helper.SaveRoutines();
            }
        }

        private void txtScent_Leave(object sender, EventArgs e)
        {
            int newloc = Convert.ToInt32(txtScent.Text);
            if (helper.sub_config.scent_location != newloc)
            {
                helper.sub_config.scent_location = newloc;
                helper.SaveSubConfig();
            }
        }

        private void txtSmoke_Leave(object sender, EventArgs e)
        {
            int newloc = Convert.ToInt32(txtSmoke.Text);
            if (helper.sub_config.smoke_bomb_location != newloc)
            {
                helper.sub_config.smoke_bomb_location = newloc;
                helper.SaveSubConfig();
            }
        }

        private void chkNesslaHealing_CheckedChanged(object sender, EventArgs e)
        {
            GetSelectedRoutine().enable_nessla_healing = chkNesslaHealing.Checked;
            btnSaveChanges.Enabled = true;
        }

        private void ddlCurrentRoutine_SelectionChangeCommitted(object sender, EventArgs e)
        {

        }

        private void chkKeepAll_CheckedChanged(object sender, EventArgs e)
        {

            GetSelectedRoutine().keep_all = chkKeepAll.Checked;
            btnSaveChanges.Enabled = true;

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            this.helper.sub_config.temcards_left = 5;
            SetCards(5);
        }

        private void txtDiscord_Leave(object sender, EventArgs e)
        {
            ulong newloc = Convert.ToUInt64(txtDiscord.Text);
            if (helper.sub_config.owner_discord_id != newloc)
            {
                helper.sub_config.owner_discord_id = newloc;
                helper.SaveSubConfig();
                discord.owner_id = newloc;
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLearnKoish_Click(object sender, EventArgs e)
        {
            //GetSelfLeftHealthPercent();
            //KoishMatches(new List<TemTem>() { new TemTem() { left = true }, new TemTem() { left = false } });
            KoishReadWeekly(); //TODO REMOVE ME FIXME FIX ME 
        }

        private void btnPlayRoute_Click(object sender, EventArgs e)
        {
            System.Threading.Thread.Sleep(2000);
            HandleRunRoute(((Routine)ddlRoutines.SelectedValue).runRoute);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            TeamStatMoveDisplay editt = new TeamStatMoveDisplay(helper);
            editt.ShowDialog(this);
        }

        private void ddlCurrentRoutine_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindCounter(true);
            }
            catch (Exception eeee)
            {
                BindCounter(false);
            }



            Routine temp = (Routine)ddlCurrentRoutine.SelectedValue;
            if (temp != null && temp.currentTeam.Count > 0)
            {
                helper.currentTeam = new List<TemTem>();
                helper.team_ids = new List<Guid>();
                foreach (Guid id in temp.currentTeam)
                {
                    helper.currentTeam.Add(helper.owned_tems.FirstOrDefault(p => p.id == id));
                    helper.team_ids.Add(id);
                }
                    

                if (helper.sub_config.last_long_release > 0 && temp.freetemshaolin)
                {
                    //trying to smartly decide next goal 
                    if (helper.lifetime_counter["Released Tem"] > helper.sub_config.last_long_release)
                    {
                        helper.sub_config.tem_release_goal = 200 - (helper.lifetime_counter["Released Tem"] - helper.sub_config.last_long_release);
                        if (helper.sub_config.tem_release_goal < 10)
                            helper.sub_config.tem_release_goal = 200;//new week?
                        this.txtReleaseGoal.Text = helper.sub_config.tem_release_goal.ToString();
                    }
                    else
                    {
                        helper.sub_config.tem_release_goal = 200;
                        this.txtReleaseGoal.Text = helper.sub_config.tem_release_goal.ToString();
                    }

                }
            }
            RebindTeam(false);
        }
    }
}
