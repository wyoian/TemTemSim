using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TTHelper
{
    public partial class EditTemTem : Form
    {
        TemTem t1;
        TTHelperConfig helper;
        public EditTemTem(TTHelperConfig halp, TemTem intem)
        {
            InitializeComponent();
            t1 = intem;
            helper = halp;

            lblTemName.Text = t1.name;

            List<Technique> moves = helper.knownTechniques.Values.OrderBy(p => p.name).ToList();
            T1M1.DataSource = moves.ToList();
            T1M2.DataSource = moves.ToList();
            T1M3.DataSource = moves.ToList();
            T1M4.DataSource = moves.ToList();

            txtTemName.Text = t1.name;
            txtTrait.Text = t1.trait;
            HP1.Text = t1.current_stats.HP.ToString();
            STA1.Text = t1.current_stats.STA.ToString();
            SPD1.Text = t1.current_stats.SPD.ToString();
            ATK1.Text = t1.current_stats.ATK.ToString();
            DEF1.Text = t1.current_stats.DEF.ToString();
            SPATK1.Text = t1.current_stats.SPATK.ToString();
            SPDEF1.Text = t1.current_stats.SPDEF.ToString();
            Lvl1.Text = t1.level.ToString();
            T1M1.SelectedItem = t1.moves.FirstOrDefault();
            T1M2.SelectedItem = t1.moves.Skip(1).FirstOrDefault();
            T1M3.SelectedItem = t1.moves.Skip(2).FirstOrDefault();
            T1M4.SelectedItem = t1.moves.Skip(3).FirstOrDefault();



        }

        private void btnSaveTem_Click(object sender, EventArgs e)
        {
            t1.moves = new List<Technique>();
            t1.moves.Add((Technique)T1M1.SelectedItem);
            t1.moves.Add((Technique)T1M2.SelectedItem);
            t1.moves.Add((Technique)T1M3.SelectedItem);
            t1.moves.Add((Technique)T1M4.SelectedItem);
            t1.current_stats.HP = Convert.ToInt32(HP1.Text);
            t1.current_stats.STA = Convert.ToInt32(STA1.Text);
            t1.current_stats.SPD = Convert.ToInt32(SPD1.Text);
            t1.current_stats.ATK = Convert.ToInt32(ATK1.Text);
            t1.current_stats.DEF = Convert.ToInt32(DEF1.Text);
            t1.current_stats.SPATK = Convert.ToInt32(SPATK1.Text);
            t1.current_stats.SPDEF = Convert.ToInt32(SPDEF1.Text);
            t1.level = Convert.ToInt32(Lvl1.Text);
            t1.name = txtTemName.Text.Trim();
            t1.trait = txtTrait.Text.Trim();
            if (!helper.team_ids.Any(p => p == t1.id))
                helper.owned_tems.Add(t1);
            helper.SaveTeam();
            Close();
        }
    }
}
