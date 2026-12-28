using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTHelper
{
    public class FightSimulationResult
    {
        /// <summary>
        /// do not pass 
        /// </summary>
        /// <param name="attackers"></param>
        /// <param name="defenders"></param>
        /// <returns></returns>
        public static List<MoveSetResult> RunSim(List<TemTem> attackers, bool only_single_target, params TemTem[] defenders)
        {
            List<MoveSetResult> ret = new List<MoveSetResult>();
            //single attack setups...
            foreach (TemTem attacker1 in attackers)
            {
                foreach (TemTem defender in defenders)
                {
                    TemTem otherdefender = defenders.FirstOrDefault(p => p != defender);
                    foreach (Technique move in attacker1.GetUseableMoves(only_single_target))
                    {
                        if (otherdefender != null)//only set when we want to attack it?
                        {
                            if (move.target_type == Technique.TargetType.OtherTeamorAlly || move.target_type == Technique.TargetType.SingleTeam)
                            {
                                MoveSetResult msr2 = new MoveSetResult()
                                {
                                    attacker = attacker1,
                                    technique = move,
                                    dmg = defender.EstimateDamageDone(attacker1, move)[1],
                                    dmg2 = otherdefender.EstimateDamageDone(attacker1, move)[1],
                                    survivalPercent = defender.percentSurvive(attacker1, move),
                                    survivalPercent2 = otherdefender.percentSurvive(attacker1, move),
                                    defender = defender,
                                    defender2 = otherdefender,
                                    stam = move.stam,
                                    priority = move.priority,
                                };
                                ret.Add(msr2);
                            }
                            else if (move.name == "Chain Lightning")
                            {
                                //only target left 
                                if (!defender.left)
                                    continue;
                                //not allowed to use this tecnique 
                                if (attacker1.trait != "Electric Synthesize" && attacker1.number != 123)
                                    continue;
                                Technique secondarychain = move.Copy();
                                secondarychain.dmg = (int)(secondarychain.dmg * .7);
                                MoveSetResult msr2 = new MoveSetResult()
                                {
                                    attacker = attacker1,
                                    technique = move,
                                    dmg = defender.EstimateDamageDone(attacker1, move)[1],
                                    dmg2 = otherdefender.EstimateDamageDone(attacker1, move)[1],
                                    survivalPercent = defender.percentSurvive(attacker1, move),
                                    survivalPercent2 = otherdefender.percentSurvive(attacker1, secondarychain),
                                    defender = defender,
                                    defender2 = otherdefender,
                                    stam = move.stam,
                                    priority = move.priority,
                                };
                                ret.Add(msr2);
                            }
                            else
                            {
                                MoveSetResult msr = new MoveSetResult()
                                {
                                    attacker = attacker1,
                                    technique = move,
                                    dmg = defender.EstimateDamageDone(attacker1, move)[1],
                                    survivalPercent = defender.percentSurvive(attacker1, move),
                                    stam = move.stam,
                                    priority = move.priority,
                                    defender = defender
                                };
                                ret.Add(msr);
                            }
                        }

                        else
                        {
                            MoveSetResult msr = new MoveSetResult()
                            {
                                attacker = attacker1,
                                technique = move,
                                dmg = defender.EstimateDamageDone(attacker1, move)[1],
                                survivalPercent = defender.percentSurvive(attacker1, move),
                                stam = move.stam,
                                priority = move.priority,
                                defender = defender
                            };
                            ret.Add(msr);
                        }

                    }
                }
            }

            if (attackers.Count > 1 && attackers.All(p => p.GetUseableMoves(only_single_target).Count > 0))
            {
                TemTem attacker1 = attackers.First();
                TemTem attacker2 = attackers.Last();


                //Doubles
                TemTem faster = attacker1.current_stats.SPD >= attacker2.current_stats.SPD ? attacker1 : attacker2;
                TemTem slower = attacker1.current_stats.SPD >= attacker2.current_stats.SPD ? attacker2 : attacker1;


                foreach (TemTem defender in defenders)
                {
                    TemTem otherdefender = defenders.FirstOrDefault(p => p != defender);
                    foreach (Technique t in faster.GetUseableMoves(only_single_target))
                    {
                        foreach (Technique t2 in slower.GetUseableMoves(only_single_target))
                        {
                            if (otherdefender != null)//only set when we want to attack it?
                            {
                                if (t.target_type == Technique.TargetType.OtherTeamorAlly || t.target_type == Technique.TargetType.SingleTeam || t.name == "Chain Lightning")
                                {
                                    if (t2.target_type == Technique.TargetType.OtherTeamorAlly || t2.target_type == Technique.TargetType.SingleTeam || t2.name == "Chain Lightning")
                                    {
                                        //DOUBLE AOES?
                                        MoveSetResult msr2 = new MoveSetResult()
                                        {
                                            attacker = faster,
                                            attacker2 = slower,
                                            technique2 = t2,
                                            technique = t,
                                            dmg = defender.EstimateDamageDone(faster, t)[1] + defender.EstimateDamageDone(slower, t2)[1],
                                            dmg2 = otherdefender.EstimateDamageDone(faster, t)[1] + otherdefender.EstimateDamageDone(slower, t2)[1],
                                            survivalPercent = defender.percentSurviveDouble(faster, t, slower, t2),
                                            survivalPercent2 = otherdefender.percentSurviveDouble(faster, t, slower, t2),
                                            defender = defender,
                                            defender2 = otherdefender,
                                            stam = t.stam + t2.stam,
                                            priority = Math.Min(t.priority, t2.priority)
                                        };
                                        ret.Add(msr2);
                                    }
                                    else
                                    {

                                        MoveSetResult msr2 = new MoveSetResult()
                                        {
                                            attacker = faster,
                                            attacker2 = slower,
                                            technique2 = t2,
                                            technique = t,
                                            dmg = defender.EstimateDamageDone(faster, t)[1] + defender.EstimateDamageDone(slower, t2)[1],
                                            dmg2 = otherdefender.EstimateDamageDone(faster, t)[1],
                                            survivalPercent = defender.percentSurviveDouble(faster, t, slower, t2),
                                            survivalPercent2 = otherdefender.percentSurvive(faster, t),
                                            defender = defender,
                                            defender2 = defender,
                                            stam = t.stam,
                                            priority = t.priority,
                                        };
                                        ret.Add(msr2);
                                    }
                                }
                                else if (t2.target_type == Technique.TargetType.OtherTeamorAlly || t2.target_type == Technique.TargetType.SingleTeam || t2.name == "Chain Lightning")
                                {
                                    MoveSetResult msr2 = new MoveSetResult()
                                    {
                                        attacker = faster,
                                        attacker2 = slower,
                                        technique2 = t2,
                                        technique = t,
                                        dmg = defender.EstimateDamageDone(faster, t)[1] + defender.EstimateDamageDone(slower, t2)[1],
                                        dmg2 = otherdefender.EstimateDamageDone(slower, t2)[1],
                                        survivalPercent = defender.percentSurviveDouble(faster, t, slower, t2),
                                        survivalPercent2 = otherdefender.percentSurvive(slower, t2),
                                        defender = defender,
                                        defender2 = defender,
                                        stam = t.stam,
                                        priority = t.priority,
                                    };
                                    ret.Add(msr2);
                                }
                                else
                                {
                                    MoveSetResult msr = new MoveSetResult()
                                    {
                                        attacker = faster,
                                        attacker2 = slower,
                                        technique = t,
                                        technique2 = t2,
                                        dmg = defender.EstimateDamageDone(faster, t)[1] + defender.EstimateDamageDone(slower, t2)[1],
                                        survivalPercent = defender.percentSurviveDouble(faster, t, slower, t2),
                                        stam = t.stam + t2.stam,
                                        priority = t.priority,
                                        defender = defender,
                                    };
                                    ret.Add(msr);
                                }
                            }
                            else
                            {
                                MoveSetResult msr = new MoveSetResult()
                                {
                                    attacker = faster,
                                    attacker2 =     slower,
                                    technique = t,
                                    technique2 = t2,
                                    dmg = defender.EstimateDamageDone(faster, t)[1] + defender.EstimateDamageDone(slower, t2)[1],
                                    survivalPercent = defender.percentSurviveDouble(faster, t, slower, t2),
                                    stam = t.stam + t2.stam,
                                    priority = t.priority,
                                    defender = defender,

                                };
                                ret.Add(msr);
                            }

                        }
                    }


                }


            }
            return ret;
        }

        public static List<MoveSetResult> RunSim(TemTem attacker, bool only_single_target, TemTem defender)
        {
            return RunSim(new List<TemTem>() { attacker }, only_single_target, defender);
        }
    }

    public class MoveSetResult
    {
        public Technique technique { get; set; }
        public Technique technique2 { get; set; }
        public decimal survivalPercent { get; set; }
        public decimal survivalPercent2 { get; set; } = -1;
        public int dmg { get; set; }
        public int dmg2 { get; set; } = 0;
        public int stam { get; set; }
        public TemTem attacker { get; set; }
        public TemTem attacker2 { get; set; }
        public int priority { get; set; }
        public TemTem defender { get; set; }
        public TemTem defender2 { get; set; }

        public int speedSum
        {
            get
            {
                return (int) technique.GetPrioritySpeedMultiplier() * attacker.current_stats.SPD;
            }
        }

        public decimal hpDmgPercent
        {
            get
            {
                return dmg / defender.current_health;
            }
        }
        public decimal hpDmgPercent2
        {
            get
            {
                return dmg2 / defender2.current_health;
            }
        }



        public override string ToString()
        {
            return technique.name + (technique2 != null ? " + " + technique2.name : "") + "dmg:" + dmg + " surv:" + survivalPercent + (dmg2 != 0 ? " + dmg2: " + dmg2 + " surv2: " + survivalPercent2 : "");
        }
    }
}
