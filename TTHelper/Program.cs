using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TTHelper
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //TTHelperConfig config = new TTHelperConfig();
            //Form1 f1 = new Form1();
            //System.Threading.Thread.Sleep(3000);
            //f1.Logout();

            //f1.HandleRunRoute(config.routines[2].runRoute);


            //List<int> testsort = new List<int>() { 1, 2, 3, 4, 5, 6 };


            //testsort = testsort.OrderByDescending(p => p).ToList();
            //testsort = testsort.OrderByDescending(p => p == 1).ToList();
            //int x = 5;
            //TTHelperConfig config = new TTHelperConfig();
            //TemTem um = config.knowntemtem["Umishi"];
            //um.current_stats.STA = 41;
            //um.level = 18;
            //um.RecoverTurnStamina();
            //int hp = um.EstimateMaxHealth(18, 20);
            //Form1 f1 = new Form1();
            //decimal d1 = f1.GetSelfLeftHealthPercent();
            //decimal d2 = f1.GetSelfRightHealthPercent();

            //TemTem t = config.knowntemtem["Loali"];
            //t.level = 14;
            //t.current_health_percent = 1m;
            //TemTem t2 = config.knowntemtem["Banapi"];
            //t2.level = 42;
            //t2.current_health_percent = 1m;
            //List<TemTem> enemies = new List<TemTem>();
            //enemies.Add(t);
            //enemies.Add(t2);
            //f1.helper.currentRoutine = f1.helper.routines[1];
            //f1.HandleCurrentBattle(enemies);

            ////List<MoveSetResult> results = FightSimulationResult.RunSim(config.currentTeam[0], t, config.currentTeam[1]);
            //survival = t.percentSurvive(attacker, attacker.moves[1]);
            Application.EnableVisualStyles(); 
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
