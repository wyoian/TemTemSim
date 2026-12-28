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
    public partial class EditTeam : Form
    {
        public TTHelperConfig helper { get; set; }
        public EditTeam(TTHelperConfig help)
        {
            this.helper = help;
            InitializeComponent();
            Rebind();
        }



        private void btnSave_Click(object sender, EventArgs e)
        {
            Guid g1 = (Guid)ddlTem1.SelectedValue;
            Guid g2 = (Guid)ddlTem2.SelectedValue;
            Guid g3 = (Guid)ddlTem3.SelectedValue;
            Guid g4 = (Guid)ddlTem4.SelectedValue;
            Guid g5 = (Guid)ddlTem5.SelectedValue;
            Guid g6 = (Guid)ddlTem6.SelectedValue;
            Guid g7 = (Guid)ddlTem7.SelectedValue;
            Guid g8 = (Guid)ddlTem8.SelectedValue;
            helper.team_ids = new List<Guid>();
            if (g1 != Guid.Empty)
                helper.team_ids.Add(g1);
            if (g2 != Guid.Empty)
                helper.team_ids.Add(g2);
            if (g3 != Guid.Empty)
                helper.team_ids.Add(g3);
            if (g4 != Guid.Empty)
                helper.team_ids.Add(g4);
            if (g5 != Guid.Empty)
                helper.team_ids.Add(g5);
            if (g6 != Guid.Empty)
                helper.team_ids.Add(g6);
            if (g7 != Guid.Empty)
                helper.team_ids.Add(g7);
            if (g8 != Guid.Empty)
                helper.team_ids.Add(g8);
            helper.SaveTeam();
            helper.LoadTeam();
            Close();
        }

        public void Rebind()
        {
            List<TemTem> knowns = helper.owned_tems.ToList();
            knowns.Add(new TemTem() { name = " No TemTem", id = Guid.Empty });
            knowns = knowns.OrderBy(p => p.name).ToList();

            ddlTem1.DataSource = knowns.ToList();
            ddlTem2.DataSource = knowns.ToList();
            ddlTem3.DataSource = knowns.ToList();
            ddlTem4.DataSource = knowns.ToList();
            ddlTem5.DataSource = knowns.ToList();
            ddlTem6.DataSource = knowns.ToList();
            ddlTem7.DataSource = knowns.ToList();
            ddlTem8.DataSource = knowns.ToList();
            ddlManageTem.DataSource = knowns.ToList();

            ddlTem1.DisplayMember = "name";
            ddlTem2.DisplayMember = "name";
            ddlTem3.DisplayMember = "name";
            ddlTem4.DisplayMember = "name";
            ddlTem5.DisplayMember = "name";
            ddlTem6.DisplayMember = "name";
            ddlTem7.DisplayMember = "name";
            ddlTem8.DisplayMember = "name";
            ddlManageTem.DisplayMember = "name";

            ddlTem1.ValueMember = "id";
            ddlTem2.ValueMember = "id";
            ddlTem3.ValueMember = "id";
            ddlTem4.ValueMember = "id";
            ddlTem5.ValueMember = "id";
            ddlTem6.ValueMember = "id";
            ddlTem7.ValueMember = "id";
            ddlTem8.ValueMember = "id";
            ddlManageTem.ValueMember = "id";

            ddlTem1.SelectedValue = helper.currentTeam.Count > 0 ? helper.currentTeam[0].id : Guid.Empty;
            ddlTem2.SelectedValue = helper.currentTeam.Count > 1 ? helper.currentTeam[1].id : Guid.Empty;
            ddlTem3.SelectedValue = helper.currentTeam.Count > 2 ? helper.currentTeam[2].id : Guid.Empty;
            ddlTem4.SelectedValue = helper.currentTeam.Count > 3 ? helper.currentTeam[3].id : Guid.Empty;
            ddlTem5.SelectedValue = helper.currentTeam.Count > 4 ? helper.currentTeam[4].id : Guid.Empty;
            ddlTem6.SelectedValue = helper.currentTeam.Count > 5 ? helper.currentTeam[5].id : Guid.Empty;
            ddlTem7.SelectedValue = helper.currentTeam.Count > 6 ? helper.currentTeam[6].id : Guid.Empty;
            ddlTem8.SelectedValue = helper.currentTeam.Count > 7 ? helper.currentTeam[7].id : Guid.Empty;

            ddlNewTem.DataSource = helper.knowntemtem.Values.OrderBy(p => p.name).ToList();
            ddlNewTem.DisplayMember = "name";
            ddlNewTem.ValueMember = "id";
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            TemTem knowntem = ((TemTem)ddlNewTem.SelectedItem).copy();
            knowntem.id = Guid.NewGuid();
            int count = helper.owned_tems.Count(p => p.name == knowntem.name);
            if (count > 0)
                knowntem.name += " " + (++count).ToString();
            EditTemTem editt = new EditTemTem(helper, knowntem);
            editt.ShowDialog(this);
        }

        private void btnEditTem_Click(object sender, EventArgs e)
        {
            Guid g = (Guid)ddlManageTem.SelectedValue;
            TemTem t = helper.owned_tems.FirstOrDefault(p => p.id == g);
            EditTemTem editt = new EditTemTem(helper, t);
            editt.ShowDialog(this);
        }

        private void btnDeleteTem_Click(object sender, EventArgs e)
        {
            Guid g = (Guid)ddlManageTem.SelectedValue;
            helper.owned_tems = helper.owned_tems.Where(p => p.id != g).ToList();
            helper.team_ids = helper.team_ids.Where(p => p != g).ToList();
            Rebind();
        }
    }
}
