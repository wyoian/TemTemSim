using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TTHelper
{
    public partial class TeamStatMoveDisplay : Form
    {
        public TTHelperConfig helper;
        public List<TableOutput> outputs = new List<TableOutput>();


        public TeamStatMoveDisplay(TTHelperConfig help)
        {
            InitializeComponent();
            helper = help;
            RebindTemTemLists();

            dataGridView1.RowTemplate.Height = 55;
        }

        public void RebindTemTemLists()
        {
            comboBox0.DataSource = helper.knowntemtem.Values.OrderBy(p => p.name).ToList();
            comboBox0.DisplayMember = "name";
            comboBox0.ValueMember = "name";
            if (helper.known_enemies.Count > 0)
                comboBox0.SelectedValue = helper.known_enemies[0].name;
            else
                comboBox0.SelectedIndex = -1;

            comboBox1.DataSource = helper.knowntemtem.Values.OrderBy(p => p.name).ToList();
            comboBox1.DisplayMember = "name";
            comboBox1.ValueMember = "name";
            if (helper.known_enemies.Count > 1)
                comboBox1.SelectedValue = helper.known_enemies[1].name;
            else
                comboBox1.SelectedIndex = -1;

            comboBox2.DataSource = helper.knowntemtem.Values.OrderBy(p => p.name).ToList();
            comboBox2.DisplayMember = "name";
            comboBox2.ValueMember = "name";
            if (helper.known_enemies.Count > 2)
                comboBox2.SelectedValue = helper.known_enemies[2].name;
            else
                comboBox2.SelectedIndex = -1;

            comboBox3.DataSource = helper.knowntemtem.Values.OrderBy(p => p.name).ToList();
            comboBox3.DisplayMember = "name";
            comboBox3.ValueMember = "name";
            if (helper.known_enemies.Count > 3)
                comboBox3.SelectedValue = helper.known_enemies[3].name;
            else
                comboBox3.SelectedIndex = -1;

            comboBox4.DataSource = helper.knowntemtem.Values.OrderBy(p => p.name).ToList();
            comboBox4.DisplayMember = "name";
            comboBox4.ValueMember = "name";
            if (helper.known_enemies.Count > 4)
                comboBox4.SelectedValue = helper.known_enemies[4].name;
            else
                comboBox4.SelectedIndex = -1;

            comboBox5.DataSource = helper.knowntemtem.Values.OrderBy(p => p.name).ToList();
            comboBox5.DisplayMember = "name";
            comboBox5.ValueMember = "name";
            if (helper.known_enemies.Count > 5)
                comboBox5.SelectedValue = helper.known_enemies[5].name;
            else
                comboBox5.SelectedIndex = -1;

            comboBox6.DataSource = helper.knowntemtem.Values.OrderBy(p => p.name).ToList();
            comboBox6.DisplayMember = "name";
            comboBox6.ValueMember = "name";
            if (helper.known_enemies.Count > 6)
                comboBox6.SelectedValue = helper.known_enemies[6].name;
            else
                comboBox6.SelectedIndex = -1;

            comboBox7.DataSource = helper.knowntemtem.Values.OrderBy(p => p.name).ToList();
            comboBox7.DisplayMember = "name";
            comboBox7.ValueMember = "name";
            if (helper.known_enemies.Count > 7)
                comboBox7.SelectedValue = helper.known_enemies[7].name;
            else
                comboBox7.SelectedIndex = -1;





            //my team 

            comboBox8.DataSource = helper.owned_tems.OrderBy(p => p.name).ToList();
            comboBox8.DisplayMember = "name";
            comboBox8.ValueMember = "id";
            comboBox8.SelectedValue = helper.currentTeam[0]?.id;

            comboBox9.DataSource = helper.owned_tems.OrderBy(p => p.name).ToList();
            comboBox9.DisplayMember = "name";
            comboBox9.ValueMember = "id";
            comboBox9.SelectedValue = helper.currentTeam.Count > 1 ? helper.currentTeam[1].id : Guid.NewGuid();

            comboBox10.DataSource = helper.owned_tems.OrderBy(p => p.name).ToList();
            comboBox10.DisplayMember = "name";
            comboBox10.ValueMember = "id";
            comboBox10.SelectedValue = helper.currentTeam.Count > 3 ? helper.currentTeam[3].id : Guid.NewGuid();

            comboBox11.DataSource = helper.owned_tems.OrderBy(p => p.name).ToList();
            comboBox11.DisplayMember = "name";
            comboBox11.ValueMember = "id";
            comboBox11.SelectedValue = helper.currentTeam.Count > 2 ? helper.currentTeam[2].id : Guid.NewGuid();

            comboBox12.DataSource = helper.owned_tems.OrderBy(p => p.name).ToList();
            comboBox12.DisplayMember = "name";
            comboBox12.ValueMember = "id";
            comboBox12.SelectedValue = helper.currentTeam.Count > 7 ? helper.currentTeam[7].id : Guid.NewGuid();

            comboBox13.DataSource = helper.owned_tems.OrderBy(p => p.name).ToList();
            comboBox13.DisplayMember = "name";
            comboBox13.ValueMember = "id";
            comboBox13.SelectedValue = helper.currentTeam.Count > 6 ? helper.currentTeam[6].id : Guid.NewGuid();

            comboBox14.DataSource = helper.owned_tems.OrderBy(p => p.name).ToList();
            comboBox14.DisplayMember = "name";
            comboBox14.ValueMember = "id";
            comboBox14.SelectedValue = helper.currentTeam.Count > 5 ? helper.currentTeam[5].id : Guid.NewGuid();

            comboBox15.DataSource = helper.owned_tems.OrderBy(p => p.name).ToList();
            comboBox15.DisplayMember = "name";
            comboBox15.ValueMember = "id";
            comboBox15.SelectedValue = helper.currentTeam.Count > 4 ? helper.currentTeam[4].id : Guid.NewGuid();


            this.dataGridView1.RowTemplate.Height = 110;
            this.dataGridView1.RowTemplate.MinimumHeight = 110;
            

        }

        private void btnRunSim_Click(object sender, EventArgs e)
        {
            List<TemTem> myteam = new List<TemTem>();
            List<TemTem> enemies = new List<TemTem>();

            List<Control> controls = new List<Control>();
            foreach (Control C in this.Controls)
            {
                if (C.GetType() == typeof(System.Windows.Forms.ComboBox))
                {
                    controls.Add(C);
                }
            }
            foreach (Control C in controls.OrderBy(p => Convert.ToInt32(p.Name.Substring(8))))
            {
                ComboBox box = (ComboBox)C;
                int num = Convert.ToInt32(C.Name.Substring(8));
                if (num < 8)
                {
                    //enemies
                    if (box.SelectedIndex == -1)
                        continue;
                    TemTem enemy = helper.knowntemtem[box.SelectedValue.ToString()].copy();
                    if (helper.known_enemies.Any(p => p.name == enemy.name))
                    {
                        enemy = helper.known_enemies.FirstOrDefault(p => p.name == enemy.name);
                    }
                    else
                    {
                        enemy.level = 100;
                        enemy.FillInCurrentStats(50);
                        helper.known_enemies.Add(enemy);
                    }

                    enemies.Add(enemy);
                }
                else
                {
                    TemTem team = helper.owned_tems.FirstOrDefault(p => p.id.ToString() == box.SelectedValue.ToString());
                    myteam.Add(team);
                }

            }

            helper.SaveTeam();

            tableOutputBindingSource = new BindingSource();
            foreach (TemTem t in myteam)
            {
                TableOutput to = new TableOutput();
                Type myType = to.GetType();
                IList<PropertyInfo> props = new List<PropertyInfo>(myType.GetProperties());
                int enemycounter = 1;
                foreach (TemTem enemy in enemies)
                {
                    List<string> myattacks = new List<string>();
                    List<string> theirattacks = new List<string>();
                    StringBuilder sb = new StringBuilder();
                    int counter = 1;
                    bool highteamdmg = false;
                    bool highenemydmg = false;
                    foreach (Technique tech in t.moves)
                    {
                        if (tech.dmg > 0)
                        {
                            int exact = enemy.ExactHPPercentDone(t, tech);
                            if (exact > 50)
                                highteamdmg = true;
                            myattacks.Add(tech.NameHoldAndPrio() + " " + exact+"%");
                        }
                    }
                    foreach (Technique tech in enemy.moves)
                    {
                        if (tech.dmg > 0)
                        {
                            int exact = t.ExactHPPercentDone(enemy, tech);
                            if (exact > 50) 
                                highenemydmg = true;
                            theirattacks.Add(tech.NameHoldAndPrio() + " " + exact+"%");
                        }
                    }
                    if (highteamdmg)
                        sb.Append("!");
                    if (t.current_stats.SPD > enemy.current_stats.SPD)
                        sb.Append("*");
                    foreach (string s in myattacks)
                        sb.AppendLine(s);
                    PropertyInfo match = props.FirstOrDefault(p => p.Name.Contains(enemycounter.ToString()));
                    match.SetValue(to, sb.ToString());
                    sb = new StringBuilder();
                    if (highenemydmg)
                        sb.Append("#");
                    if (t.current_stats.SPD < enemy.current_stats.SPD)
                        sb.Append("*");
                    foreach (string s in theirattacks)
                        sb.AppendLine(s);
                    PropertyInfo match2 = props.FirstOrDefault(p => p.Name.Contains(enemycounter.ToString() + enemycounter.ToString()));
                    match2.SetValue(to, sb.ToString());
                    enemycounter++;
                }

                tableOutputBindingSource.Add(to);
            }
            dataGridView1.DataSource = tableOutputBindingSource;
            foreach (System.Windows.Forms.DataGridViewRow row in dataGridView1.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value.ToString().StartsWith("!"))
                    {
                        cell.Style.BackColor = Color.FromArgb(138,255,162);
                    }
                    else if(cell.Value.ToString().StartsWith("#"))
                    {
                        cell.Style.BackColor = Color.FromArgb(255, 143, 162);
                    }
                    if(cell.Value.ToString().Contains("*"))
                    {
                        cell.Style.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, FontStyle.Bold);
                    }
                }

            }
            this.dataGridView1.ClearSelection();
        }





    }

    public class TableOutput
    {
        public string x1 { get; set; }
        public string x11 { get; set; }
        public string x2 { get; set; }
        public string x22 { get; set; }
        public string x3 { get; set; }
        public string x33 { get; set; }
        public string x4 { get; set; }
        public string x44 { get; set; }
        public string x5 { get; set; }
        public string x55 { get; set; }
        public string x6 { get; set; }
        public string x66 { get; set; }
        public string x7 { get; set; }
        public string x77 { get; set; }
        public string x8 { get; set; }
        public string x88 { get; set; }
    }
}
