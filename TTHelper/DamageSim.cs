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
using System.Windows.Forms.DataVisualization.Charting;

namespace TTHelper
{
    public partial class DamageSim : Form
    {
        public TTHelperConfig helper;

        public DamageSim(TTHelperConfig help)
        {

            helper = help;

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



            InitializeComponent();
            RebindTemTemLists();
            //this.StartPosition = FormStartPosition.Manual;
            //this.Location = new Point(-1000, 1);

            //this.Show();
        }

        public void RebindTemTemLists()
        {
            ddlDefender.DataSource = helper.knowntemtem.Values.OrderBy(p => p.name).ToList();
            ddlDefender.DisplayMember = "name";
            ddlDefender.ValueMember = "name";
            ddlDefender.SelectedIndex = -1;
            ddlAttacker.DataSource = helper.knowntemtem.Values.OrderBy(p => p.name).ToList();
            ddlAttacker.DisplayMember = "name";
            ddlAttacker.ValueMember = "name";
            ddlAttacker.SelectedIndex = -1;
            ddlLeft.DataSource = helper.knownTechniques.Values.OrderBy(p => p.name).ToList();
            ddlLeft.DisplayMember = "tostring";
            ddlLeft.ValueMember = "name";
            ddlLeft.SelectedIndex = -1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                TemTem att = helper.knowntemtem[ddlAttacker.SelectedValue.ToString()].copy();
                att.current_stats.ATK = int.Parse(txtAttack.Text);
                att.current_stats.SPATK = int.Parse(txtSpatk.Text);
                TemTem def = helper.knowntemtem[ddlDefender.SelectedValue.ToString()].copy();
                double catchmulti = Convert.ToDouble(this.txtCatchMultiplier.Text);
                def.level = int.Parse(txtLevelRight.Text);
                int maxLevel = int.Parse(txtLevelmax.Text);
                att.level = int.Parse(txtLevelLeft.Text);
                List<double> catchratesnormal = new List<double>();
                List<double> catchratesplus = new List<double>();
                List<double> catchratesplusplus = new List<double>();
                List<double> catchratessai = new List<double>();

                List<int> results = new List<int>();
                int kills = 0;
                decimal counter = 0;
                List<decimal> AliveRemainingHpPercents = new List<decimal>();
                this.chart1.Series.Clear();
                for (int lev = def.level; lev <= maxLevel; lev++)
                {
                    this.chart1.Series.Add("Level: " + lev);
                    this.chart1.Series.Last().ChartType = SeriesChartType.Area;
                    Dictionary<int, int> hpdefDeath = new Dictionary<int, int>();
                    def.level = lev;
                    List<int> resultsTemp = def.EstimateDamageDone(att, helper.knownTechniques[ddlLeft.SelectedValue.ToString()]);
                    List<int> hps = new List<int>();
                    for (int i = 50; i > 0; i--)
                    {
                        hps.Add(def.EstimateMaxHealth(def.level, i));
                    }
                    //resultsTemp.Reverse();
                    int defsv = 51;
                    foreach (int res in resultsTemp)
                    {
                        defsv--;
                        int hpsv = 51;
                        foreach (int hp in hps)
                        {
                            hpsv--;
                            def.current_health_percent = (hp - res) / (decimal)hp;
                            if (res == 181)
                            {

                            }

                            if (res >= hp)
                            {
                                kills++;
                                if (!hpdefDeath.ContainsKey(hpsv))
                                    hpdefDeath.Add(hpsv, defsv);
                            }
                            else
                            {
                                if (att.name == "Oceara")// && ((hp - res) / (decimal)hp) > .25m)
                                {
                                    int dmgkick = (int)def.EstimateDamageDone(att, helper.knownTechniques["Ice Shuriken"]).Average();
                                    def.current_health_percent = (hp - res - dmgkick) / (decimal)hp;
                                    if (def.current_health_percent <= 0)
                                    {
                                        kills++;
                                        if (!hpdefDeath.ContainsKey(hpsv))
                                            hpdefDeath.Add(hpsv, defsv);
                                    }
                                    else
                                    {
                                        AliveRemainingHpPercents.Add(def.current_health_percent);
                                    }
                                }
                                else
                                {
                                    def.current_health_percent = (hp - res) / (decimal)hp;
                                    AliveRemainingHpPercents.Add(def.current_health_percent);
                                }
                                catchratesnormal.Add(def.GetCatchRate(TemTem.CardType.TemCard, catchmulti, 1.1, hpsv));
                                catchratesplus.Add(def.GetCatchRate(TemTem.CardType.TemCardPlus, catchmulti, 1.1, hpsv));
                                catchratesplusplus.Add(def.GetCatchRate(TemTem.CardType.TemCardPlusPlus, catchmulti, 1.1, hpsv));
                                catchratessai.Add(def.GetCatchRate(TemTem.CardType.Saicard, catchmulti, 1.1, hpsv));
                            }

                            counter++;
                        }
                    }
                    results.AddRange(resultsTemp);
                    foreach (int key in hpdefDeath.Keys.OrderBy(p => p))
                    {
                        this.chart1.Series.Last().Points.AddXY(key, hpdefDeath[key]);
                    }
                }
                this.chart1.ChartAreas[0].AxisX.Maximum = 50;
                this.chart1.ChartAreas[0].AxisX.Minimum = 0;
                this.chart1.ChartAreas[0].AxisY.Maximum = 50;
                this.chart1.ChartAreas[0].AxisY.Minimum = 0;
                this.chart1.ChartAreas[0].AxisX.Title = "HP SV";
                this.chart1.ChartAreas[0].AxisY.Title = "Def SV";


                StringBuilder sb = new StringBuilder();

                sb.AppendLine("Average Damage done: " + results.Average());
                sb.AppendLine("Kills " + kills + " / " + counter + " avg: " + kills * 100 / (int)counter + "% of the time");
                sb.AppendLine("Average hp remaining " + (int)(AliveRemainingHpPercents.Average() * 100) + "%");
                sb.AppendLine("Catch Rate Normal " + catchratesnormal.Average().ToString("F") + " (double: " + ((1 - Math.Pow(1 - catchratesnormal.Average(), 2))).ToString("F") + ")");
                sb.AppendLine("Catch Rate Plus " + catchratesplus.Average().ToString("F") + " (double: " + ((1 - Math.Pow(1 - catchratesplus.Average(), 2))).ToString("F") + ")");
                sb.AppendLine("Catch Rate Sai " + catchratessai.Average().ToString("F") + " (double: " + ((1 - Math.Pow(1 - catchratessai.Average(), 2))).ToString("F") + ")");
                sb.AppendLine("Catch Rate PlusPlus " + catchratesplusplus.Average().ToString("F") + " (double: " + ((1 - Math.Pow(1 - catchratesplusplus.Average(), 2))).ToString("F") + ")");
                BindCounter(sb.ToString());
            }
            catch (Exception eeee)
            {

            }
        }

        private void BindCounter(string text)
        {
            richCounter.Invoke((MethodInvoker)delegate
            {
                richCounter.Text = text;
                richCounter.Visible = true;
            });
        }

        private void ddlDefender_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlDefender.SelectedIndex == -1)
                return;
            string x = ddlDefender.SelectedValue.ToString();
            if (x.Contains("TemTem"))
                return;
            if (x.Contains("0b1"))
                return;
            TemTem def = helper.knowntemtem[x];
            lblTypes.Invoke((MethodInvoker)delegate
            {
                lblTypes.Text = string.Join(", ", def.GetEffectivenesses().OrderByDescending(p => p.Value).Select(p => "(" + p.Key.ToString().Substring(0, 3) + ":" + p.Value + ")"));
                lblTypes.Visible = true;
            });
        }

        Point? prevPosition = null;
        ToolTip tooltip = new ToolTip();

        private void chart1_MouseMove_1(object sender, MouseEventArgs e)
        {
            var pos = e.Location;
            if (prevPosition.HasValue && pos == prevPosition.Value)
                return;
            tooltip.RemoveAll();
            prevPosition = pos;
            var results = chart1.HitTest(pos.X, pos.Y, true, ChartElementType.DataPoint).Where(p => p.Series!=null); // set ChartElementType.PlottingArea for full area, not only DataPoints
            foreach (var result in results.OrderByDescending(p => p.Series.Name))
            {
                if (result.ChartElementType == ChartElementType.DataPoint) // set ChartElementType.PlottingArea for full area, not only DataPoints
                {
                    var yVal = Math.Ceiling(result.ChartArea.AxisY.PixelPositionToValue(pos.Y));
                    var xVal = Math.Ceiling(result.ChartArea.AxisX.PixelPositionToValue(pos.X));

                    var ser = result.Series.Points.FirstOrDefault(p => p.XValue == xVal);// (x => x.XValue == xVal));
                    if (ser != null)
                    {
                        yVal = ser.YValues.Max();
                        tooltip.Show((((int)xVal).ToString() + "," + (int)yVal), chart1, pos.X, pos.Y - 15);
                        break;
                    }
                    else
                    {

                    }
                    
                }
            }
        }
    }
}
