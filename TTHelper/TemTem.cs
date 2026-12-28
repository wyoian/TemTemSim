using ImageMagick;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTHelper
{
    public class TemTem
    {
        public TemTem()
        {
            base_stats = new Stats();
            current_stats = new Stats();
            TVs = new List<Stats.stat_type>();
            moves = new List<Technique>();
            dead = false;
            id = Guid.NewGuid();
        }

        public TemTem copy()
        {
            return new TemTem()
            {
                base_stats = this.base_stats.Copy(),
                current_health_percent = 1,
                name = this.name,
                number = this.number,
                TVs = this.TVs.ToList(),
                type1 = this.type1,
                type2 = this.type2,
                 always_move_override=this.always_move_override,
                  CatchRate=this.CatchRate,
                   Gear=this.Gear,
                    left=this.left,
                     level=this.level,
                      moves=this.moves,
                       max_health=this.max_health,
                        current_stats=this.current_stats.Copy(),
                          dead=false,
                           trait=this.trait,
            };
        }

        public bool IsShiny
        {
            get
            {
                return this.name.ToLower() != "Unknown_Not_Shiny" && (this.name.ToLower().Contains("unknown") || this.name.ToLower().Contains("shiny"));
            }
        }

        public enum CardType
        {
            TemCard = 10,
            TemCardPlus = 15,
            TemCardPlusPlus = 25,
            Saicard = 20,
        }

        public void ApplyTechnique(Technique tech)
        {
            this.ApplyStatus(tech.status_effect1, tech.status_1_turns);
            if (tech.status_effect2 != Technique.StatusEffect.none)
                this.ApplyStatus(tech.status_effect2, tech.status_2_turns);
        }

        public void ApplyStatus(Technique.StatusEffect status, int turns)
        {
            if (status == Technique.StatusEffect.just_cold)
            {
                if (this.status1 == Technique.StatusEffect.just_cold)
                {
                    this.status1 = Technique.StatusEffect.frozen;
                }
                else if (this.status2 == Technique.StatusEffect.just_cold)
                {
                    this.status2 = Technique.StatusEffect.frozen;
                }
                else if (this.status1 == Technique.StatusEffect.none)
                {
                    this.status1 = Technique.StatusEffect.just_cold;
                    this.status1turns = turns;
                }
                else if (this.status2 == Technique.StatusEffect.none)
                {
                    this.status2 = Technique.StatusEffect.just_cold;
                    this.status2turns = turns;
                }
                else
                {
                    //2 statuses already???
                    if (this.status1turns <= this.status2turns)
                    {
                        this.status1 = Technique.StatusEffect.just_cold;
                        this.status1turns = turns;
                    }
                    else
                    {
                        this.status2 = Technique.StatusEffect.just_cold;
                        this.status2turns = turns;
                    }
                }
            }
            else
            {
                if (status == Technique.StatusEffect.asleep && (this.status1 == Technique.StatusEffect.alerted || this.status2 == Technique.StatusEffect.alerted))
                {
                    Debug.WriteLine("Tried to sleep an alert tem? ");
                    return;
                }
                if (this.status1 == Technique.StatusEffect.none)
                {
                    this.status1 = status;
                    this.status1turns = turns;
                }
                else if (this.status2 == Technique.StatusEffect.none)
                {
                    this.status2 = status;
                    this.status2turns = turns;
                }
                else
                {
                    //2 statuses already???
                    if (this.status1turns <= this.status2turns)
                    {
                        this.status1 = status;
                        this.status1turns = turns;
                    }
                    else
                    {
                        this.status2 = status;
                        this.status2turns = turns;
                    }
                }
            }

        }

        public static CardType CardFromSubAction(TurnAction.SubAction sub)
        {
            switch (sub)
            {
                case TurnAction.SubAction.temcard:
                    return CardType.TemCard;
                case TurnAction.SubAction.temcardplus:
                    return CardType.TemCardPlus;
                case TurnAction.SubAction.temcardplusplus:
                    return CardType.TemCardPlusPlus;
                case TurnAction.SubAction.temcardsaipark:
                    return CardType.Saicard;
            }
            return CardType.TemCard;
        }

        public double GetCatchRate(CardType card, double statusMultiplier, double fourleaf = 1.1, int hpSV = 15)
        {
            decimal cardmultiplier = ((decimal)card) / 10;

            if (this.status1 != Technique.StatusEffect.none)
                statusMultiplier = Technique.GetStatusEffectMultiplier(this.status1);
            if (this.status2 != Technique.StatusEffect.none)
                statusMultiplier = statusMultiplier * Technique.GetStatusEffectMultiplier(this.status2);

            int maxhealth = this.EstimateMaxHealth(this.level, hpSV, 0);
            double a = (double)(((4 * maxhealth) - (3 * current_health)) * this.CatchRate * cardmultiplier);
            a = a / ((2 * maxhealth) + (10 * this.level));
            a = a * statusMultiplier * fourleaf;

            if (a >= 140)
                return 1;

            double b = 1000000 / (Math.Sqrt(Math.Sqrt((double)(21000000 / a))));
            double chancefailshake = (50000 - b) / 50000;
            double chanceSuccess = Math.Pow((1 - chancefailshake), 4);
            return chanceSuccess;
            //TODO FIXME 
        }


        //public override bool Equals(object obj)
        //{
        //    if (obj == null)
        //        return false;
        //    if (obj.GetType() != typeof(TemTem))
        //        return false;
        //    TemTem comp = (TemTem)obj;
        //    return comp.name == name && comp.base_stats.Equals(this.base_stats);
        //}

        //public bool TeamCompareEquals(TemTem comp)
        //{
        //    return this.Equals(comp) && this.current_stats.Equals(comp.current_stats);
        //}

        //public override int GetHashCode()
        //{
        //    return this.name.GetHashCode() + 7 * (this.base_stats.GetHashCode()+1);
        //}

        public override string ToString()
        {
            return this.name;
        }

        public string name { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public temtype type1 { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public temtype? type2 { get; set; }
        public int max_health { get; set; }
        public int current_health
        {
            get
            {
                if (this.current_stats.HP != 0)
                    return (int)(this.current_stats.HP * current_health_percent);
                return (int)(EstimateMaxHealth(this.level, 25) * current_health_percent);
            }
        }
        [JsonIgnore]
        public decimal current_health_percent { get; set; }
        public Guid id { get; set; }
        [JsonIgnore]
        public int current_stamina { get; set; }
        [JsonIgnore]
        public bool forced_wait { get; set; }
        public int level { get; set; }
        public TemTemImage image_left { get; set; }
        public TemTemImage image_right { get; set; }
        public Stats base_stats { get; set; }
        public Stats current_stats { get; set; }
        public List<Stats.stat_type> TVs { get; set; }
        [JsonIgnore]
        public Dictionary<Stats.stat_type, int> TV_trained { get; set; } = new Dictionary<Stats.stat_type, int>();
        [JsonIgnore]
        public Dictionary<Stats.stat_type, int> SVs { get; set; } = new Dictionary<Stats.stat_type, int>();
        public void FillSvs(int sv)
        {
            foreach(Stats.stat_type stat in (Stats.stat_type[]) Enum.GetValues(typeof(Stats.stat_type)))
            {
                SVs[stat] = sv;
            }
        }

        public int number { get; set; }
        [JsonIgnore]
        public bool left { get; set; }
        [JsonIgnore]
        public Technique.StatusEffect status1 { get; set; } = Technique.StatusEffect.none;
        [JsonIgnore]
        public int status1turns { get; set; }
        [JsonIgnore]
        public Technique.StatusEffect status2 { get; set; } = Technique.StatusEffect.none;
        [JsonIgnore]
        public int status2turns { get; set; }
        [JsonIgnore]
        public string Gear { get; set; }
        public decimal CatchRate { get; set; } = 100;
        public string trait { get; set; }

        public List<Technique> GetUseableMoves(bool only_singletarget = false)
        {
            List<Technique> ret = new List<Technique>();
            //hurry wart?
            if (forced_wait)
                return ret;
            foreach (Technique t in moves.Where(p => p.dmg > 0 && p.stam <= this.current_stamina + 5))
            {
                if (only_singletarget)
                {
                    if (t.name == "Chain Lightning")
                        continue;
                    if (t.target_type != Technique.TargetType.SingleOtherTarget && t.target_type != Technique.TargetType.SingleTarget)
                        continue;
                }
                if (t.IsUseable())
                    ret.Add(t);
            }
            return ret;
        }

        public List<Technique> GetStatusMoves(bool allow_damage, bool negativeEffects, Technique.StatusEffect? specificStatus = null, bool only_singletarget = false, TemTem target = null)
        {
            List<Technique> ret = new List<Technique>();
            //hurry wart?
            if (forced_wait)//Strangle? why did i program this. 
                return ret;
            foreach (Technique t in moves.Where(p => p.status_effect1 != Technique.StatusEffect.none &&
            (negativeEffects == (int)p.status_effect1 < 10)))
            {
                if (!allow_damage && t.dmg != 0)
                    continue;
                if (only_singletarget && t.dmg != 0)//allow single target statuses through? is this sketchy? 
                {
                    if (t.target_type != Technique.TargetType.SingleOtherTarget && t.target_type != Technique.TargetType.SingleTarget)
                        continue;
                }
                if (target != null)
                {
                    if (target.status1 == t.status_effect1 || target.status2 == t.status_effect1)
                        continue;//re applying same status?
                    if (t.status_effect1 == Technique.StatusEffect.asleep && target.status2 == Technique.StatusEffect.alerted || target.status1 == Technique.StatusEffect.alerted)
                        continue;//alerted
                    //TODO if would kill the target?
                }
                if (t.IsUseable())
                    ret.Add(t);
            }
            return ret;
        }


        public void UsedMove(Technique t)
        {
            foreach (Technique tmove in moves)
            {
                if (tmove == t)
                    tmove.current_hold = 1;
                else
                    tmove.current_hold++;
            }
            if (t.name == "Strangle")
                this.forced_wait = true;
            else
                this.forced_wait = false;
            this.current_stamina -= t.stam;
        }

        public void OutOfBattleReset()
        {
            this.current_stamina = this.current_stats.STA;
            ResetHolds();
        }

        public void ResetHolds()
        {
            this.moves.ForEach(p => p.current_hold = 1);
            if (!string.IsNullOrEmpty(this.trait) && this.trait.ToLower().StartsWith("hurry"))
                this.moves.ForEach(p => p.current_hold++);
        }

        public void RecoverTurnStaminaEndOfTurnCleanup()
        {
            if (current_stats == null || current_stats.STA == 0)
                return;
            else // 2 + 1 per 20 past 20. 
            {
                int healed = 2 + (int)Math.Ceiling((current_stats.STA - 20) / 20m);
                current_stamina += healed;
            }
            if (this.status1 != Technique.StatusEffect.none)
            {
                this.status1turns--;
                if (this.status1turns == 0)
                    if (this.status1 == Technique.StatusEffect.asleep)
                        this.status1 = Technique.StatusEffect.alerted;
                    else
                        this.status1 = Technique.StatusEffect.none;
            }
            if (this.status2 != Technique.StatusEffect.none)
            {
                this.status2turns--;
                if (this.status2turns == 0)
                    if (this.status2 == Technique.StatusEffect.asleep)
                        this.status2 = Technique.StatusEffect.alerted;
                    else
                        this.status2 = Technique.StatusEffect.none;
            }
        }


        public int GetButtonToUseMove(Technique t)
        {
            return moves.Any(p => p.name == t.name) ? moves.IndexOf(moves.FirstOrDefault(p => p.name == t.name)) + 1 : -1;
        }

        public string GetImagePathLeft()
        {
            return "Images/" + this.number + "_" + this.name.Replace(" ", "_") + "_left.png";
        }
        public string GetImagePathRight()
        {
            return "Images/" + this.number + "_" + this.name.Replace(" ", "_") + "_right.png";
        }
        //party info?
        public List<Technique> moves { get; set; }

        public int always_move_override { get; set; }
        public bool dead { get; set; }

        public Dictionary<temtype, decimal> GetEffectivenesses()
        {
            if (this.type2.HasValue)
            {
                return GetDualEffectiveness(type1, type2.Value);
            }
            else
                return GetEffectivenesses(type1);
        }

        public enum last_move_slot
        {
            attack1 = 1,
            attack2 = 2,
            attack3 = 5,
            attack4 = 6,
            swap = 3,
            wait = 7,
            run = 4,
            item = 8,
        }

        public enum temtype
        {
            Crystal = 1,
            Digital = 2,
            Earth = 3,
            Electric = 4,
            Fire = 5,
            Melee = 6,
            Mental = 7,
            Nature = 8,
            Neutral = 9,
            Toxic = 10,
            Water = 11,
            Wind = 12,
            Unknown = 100,//all unknown bs
            Temtem = 101,
            TemTem = 102,
        }

        public static Dictionary<temtype, decimal> GetDualEffectiveness(temtype t1, temtype t2)
        {
            Dictionary<temtype, decimal> d1 = GetEffectivenesses(t1);
            Dictionary<temtype, decimal> d2 = GetEffectivenesses(t2);
            foreach (temtype t in d2.Keys)
            {
                if (!d1.ContainsKey(t))
                    d1.Add(t, d2[t]);
                else
                {
                    d1[t] = d1[t] * d2[t];
                }
            }
            return d1;
        }

        public int EstimateMaxHealth(int level, int sv = 0, int tv = 0)
        {
            //assume 0 sv;
            //hp = 15 + 1.1*(basestat*1.5+sv)/86
            //HP = (((1.5*base + SV + TV/5)) * level)/80 + (SV * base * level / 20000)+ level + 15;
            int hp = (int)(((1.5 * this.base_stats.HP + sv + tv / 5)) * level) / 80 + (sv * this.base_stats.HP * level / 20000) + level + 15;
            return hp;

        }

        public int EstimateStamina(int level, int sv = 0, int tv = 0)
        {
            //assume 0 sv;
            //hp = 15 + 1.1*(basestat*1.5+sv)/86
            //HP = (((1.5*base + SV + TV/5)) * level)/80 + (SV * base * level / 20000)+ level + 15;
            int sta = (int)(this.base_stats.STA / 4 + Math.Pow(this.level, .35) * 6 + sv * this.level * this.base_stats.STA / 20000 + tv * level * base_stats.STA / 30000);
            //int sta = (int)(((1.5 * this.base_stats.STA + sv + tv / 5)) * level / 2) / 100 + (sv * this.base_stats.STA * level / 25000) + level + 20;
            return sta;

        }
        public int EstimateOtherSkill(int level, Stats.stat_type stat, int sv = 0, int tv = 0)
        {
            int basestat = 0;
            switch (stat)
            {
                case Stats.stat_type.HP:
                    return EstimateMaxHealth(level, sv, tv);
                case Stats.stat_type.STA:
                    return EstimateStamina(level, sv, tv);
                case Stats.stat_type.ATK:
                    basestat = this.base_stats.ATK;
                    break;
                case Stats.stat_type.DEF:
                    basestat = this.base_stats.DEF;
                    break;
                case Stats.stat_type.SPD:
                    basestat = this.base_stats.SPD;
                    break;
                case Stats.stat_type.SPATK:
                    basestat = this.base_stats.SPATK;
                    break;
                case Stats.stat_type.SPDEF:
                    basestat = this.base_stats.SPDEF;
                    break;
            }
            int ret = (int)((((1.5m * (decimal)basestat + sv + tv / 5)) * (decimal)level) / 100 + (sv * (decimal)basestat * level / 25000) + 10);
            return ret;
        }

        public List<int> EstimateDamageDone(TemTem attacker, Technique move)
        {
            //damage formula
            //damage = (7 + attack.level*move.damage*attacker.(attack or spatk) / defender.(def or spdef))*weaknessmod;
            int attacker_attackstat = 0;
            int deffender_defstat = 0;
            List<int> ret = new List<int>();
            for (int sv = 1; sv < 51; sv += 1)
            {
                if (move.move_class == Technique.MoveClass.Physical)
                {
                    attacker_attackstat = attacker.current_stats.ATK;//need to actually set these for team and not use base stats. 
                    deffender_defstat = EstimateOtherSkill(this.level, Stats.stat_type.DEF, sv);
                }
                else if (move.move_class == Technique.MoveClass.Special)
                {
                    attacker_attackstat = attacker.current_stats.SPATK;//need to actually set these for team and not use base stats. 
                    deffender_defstat = EstimateOtherSkill(this.level, Stats.stat_type.SPDEF, sv);
                }
                else
                {
                    return new List<int>();//no damage done?
                }

                decimal multiplier = GetEffectivenessOfMove(move.movetype);


                if (move.movetype == attacker.type1 || move.movetype == attacker.type2)
                {
                    multiplier = multiplier * 1.5m;
                }
                int dmg = (int)((7 + (decimal)attacker.level / 200 * (Decimal)move.dmg * (decimal)attacker_attackstat / (decimal)deffender_defstat) * multiplier);
                ret.Add(dmg);
                if (this.name == "Koish")
                {
                    multiplier = 1m / GetEffectivenessOfMove(move.movetype);


                    if (move.movetype == attacker.type1 || move.movetype == attacker.type2)
                    {
                        multiplier = multiplier * 1.5m;
                    }
                    dmg = (int)((7 + (decimal)attacker.level / 200 * (Decimal)move.dmg * (decimal)attacker_attackstat / (decimal)deffender_defstat) * multiplier);
                    ret.Add(dmg);
                }

            }
            ret = ret.OrderBy(p => p).ToList();
            return ret;
        }

        public int ExactDamageDone(TemTem attacker, Technique move)
        {
            //damage formula
            //damage = (7 + attack.level*move.damage*attacker.(attack or spatk) / defender.(def or spdef))*weaknessmod;
            int attacker_attackstat = 0;
            int deffender_defstat = 0;
            
            if (move.move_class == Technique.MoveClass.Physical)
            {
                attacker_attackstat = attacker.current_stats.ATK;//need to actually set these for team and not use base stats. 
                deffender_defstat = this.current_stats.DEF;// (this.level, Stats.stat_type.DEF, sv);
            }
            else if (move.move_class == Technique.MoveClass.Special)
            {
                attacker_attackstat = attacker.current_stats.SPATK;//need to actually set these for team and not use base stats. 
                deffender_defstat = this.current_stats.SPDEF;
            }


            decimal multiplier = GetEffectivenessOfMove(move.movetype);


            if (move.movetype == attacker.type1 || move.movetype == attacker.type2)
            {
                multiplier = multiplier * 1.5m;
            }
            int dmg = (int)((7 + (decimal)attacker.level / 200 * (Decimal)move.dmg * (decimal)attacker_attackstat / (decimal)deffender_defstat) * multiplier);
            return dmg;
        }

        public int ExactHPPercentDone(TemTem attacker, Technique move)
        {
            int dmg = ExactDamageDone(attacker, move);
            return dmg * 100 / this.current_stats.HP;
        }


        public decimal percentSurvive(TemTem attacker, Technique move)
        {
            List<int> damage_possibles = EstimateDamageDone(attacker, move);
            List<int> healthpossibles = new List<int>();//
            for (int i = 0; i < 51; i += 5)
            {
                healthpossibles.Add(EstimateMaxHealth(this.level, i));
            }
            decimal countsurvive = 0;
            foreach (int hpmax in healthpossibles)
            {
                int currenthp = (int)(current_health_percent * hpmax);
                countsurvive += damage_possibles.Count(p => p < currenthp);
            }
            return countsurvive / (damage_possibles.Count * healthpossibles.Count);
        }

        public decimal percentSurviveDouble(TemTem attacker, Technique move, TemTem attacker2, Technique move2)
        {
            List<int> damage_possibles = EstimateDamageDone(attacker, move);
            List<int> damage_possibles2 = EstimateDamageDone(attacker2, move2);
            List<int> damage_final = new List<int>();
            if (move.move_class == move2.move_class)
            {
                //they share defensiveness
                for (int i = 0; i < damage_possibles.Count; i++)
                {
                    damage_final.Add(damage_possibles[i] + damage_possibles2[i]);
                }
            }
            else
            {
                //every combo? 
                foreach (int dmg in damage_possibles)
                {
                    foreach (int dmg2 in damage_possibles2)
                    {
                        damage_final.Add(dmg + dmg2);
                    }
                }
            }
            List<int> healthpossibles = new List<int>();//
            for (int i = 0; i < 51; i += 10)
            {
                healthpossibles.Add(EstimateMaxHealth(this.level, i));
            }
            decimal countsurvive = 0;
            foreach (int hpmax in healthpossibles)
            {
                int currenthp = (int)(current_health_percent * hpmax);
                countsurvive += damage_final.Count(p => p < currenthp);
            }
            return countsurvive / (damage_final.Count * healthpossibles.Count);
        }

        public decimal GetEffectivenessOfMove(temtype t)
        {
            Dictionary<temtype, decimal> types = GetEffectivenesses();
            if (this.name == "Nessla" && t == temtype.Electric)
                return .01m;
            if (types.ContainsKey(t))
                return types[t];
            return 1;
        }

        public void FillInCurrentStats(int SV, int[] TVs = null)
        {
            if (TVs == null)
                TVs = new int[] { 142, 142, 142, 142, 142, 142, 142 };
            if(this.TV_trained.Count>0)
            {
                TVs = new int[] { TV_trained[Stats.stat_type.HP], TV_trained[Stats.stat_type.STA], TV_trained[Stats.stat_type.SPD], TV_trained[Stats.stat_type.ATK],
                    TV_trained[Stats.stat_type.DEF], TV_trained[Stats.stat_type.SPATK], TV_trained[Stats.stat_type.SPDEF] };
            }
            this.current_stats.HP = EstimateOtherSkill(this.level, Stats.stat_type.HP, SV, TVs[0]);
            this.current_stats.STA = EstimateOtherSkill(this.level, Stats.stat_type.STA, SV, TVs[1]);
            this.current_stats.SPD = EstimateOtherSkill(this.level, Stats.stat_type.SPD, SV, TVs[2]);
            this.current_stats.ATK = EstimateOtherSkill(this.level, Stats.stat_type.ATK, SV, TVs[3]);
            this.current_stats.DEF = EstimateOtherSkill(this.level, Stats.stat_type.DEF, SV, TVs[4]);
            this.current_stats.SPATK = EstimateOtherSkill(this.level, Stats.stat_type.SPATK, SV, TVs[5]);
            this.current_stats.SPDEF = EstimateOtherSkill(this.level, Stats.stat_type.SPDEF, SV, TVs[6]);
            this.max_health = this.current_stats.HP;
        }


        public static Dictionary<temtype, decimal> GetEffectivenesses(temtype against)
        {
            Dictionary<temtype, decimal> ret = new Dictionary<temtype, decimal>();
            switch (against)
            {
                case temtype.Crystal:
                    {
                        ret.Add(temtype.Earth, 2m);
                        ret.Add(temtype.Fire, 2m);
                        ret.Add(temtype.Melee, 2m);
                        ret.Add(temtype.Electric, .5m);
                        ret.Add(temtype.Mental, .5m);
                        ret.Add(temtype.Toxic, .5m);
                        break;
                    }
                case temtype.Digital:
                    {
                        ret.Add(temtype.Digital, 2m);
                        ret.Add(temtype.Electric, 2m);
                        ret.Add(temtype.Water, 2m);
                        ret.Add(temtype.Toxic, .5m);
                        break;
                    }
                case temtype.Earth:
                    {
                        ret.Add(temtype.Melee, 2m);
                        ret.Add(temtype.Nature, 2m);
                        ret.Add(temtype.Water, 2m);
                        ret.Add(temtype.Crystal, .5m);
                        ret.Add(temtype.Electric, .5m);
                        ret.Add(temtype.Toxic, .5m);
                        ret.Add(temtype.Fire, .5m);
                        break;
                    }
                case temtype.Electric:
                    {
                        ret.Add(temtype.Crystal, 2m);
                        ret.Add(temtype.Earth, 2m);
                        ret.Add(temtype.Electric, .5m);
                        ret.Add(temtype.Wind, .5m);
                        break;
                    }
                case temtype.Fire:
                    {
                        ret.Add(temtype.Earth, 2m);
                        ret.Add(temtype.Water, 2m);
                        ret.Add(temtype.Crystal, .5m);
                        ret.Add(temtype.Fire, .5m);
                        ret.Add(temtype.Nature, .5m);
                        break;
                    }
                case temtype.Melee:
                    {
                        ret.Add(temtype.Digital, 2m);
                        ret.Add(temtype.Mental, 2m);
                        ret.Add(temtype.Melee, .5m);
                        break;
                    }
                case temtype.Mental:
                    {
                        ret.Add(temtype.Crystal, 2m);
                        ret.Add(temtype.Digital, 2m);
                        ret.Add(temtype.Electric, 2m);
                        ret.Add(temtype.Melee, .5m);
                        ret.Add(temtype.Neutral, .5m);
                        break;
                    }
                case temtype.Nature:
                    {
                        ret.Add(temtype.Fire, 2m);
                        ret.Add(temtype.Toxic, 2m);
                        ret.Add(temtype.Earth, .5m);
                        ret.Add(temtype.Electric, .5m);
                        ret.Add(temtype.Nature, .5m);
                        ret.Add(temtype.Water, .5m);
                        break;
                    }
                case temtype.Neutral:
                    {
                        ret.Add(temtype.Mental, 2m);
                        break;
                    }
                case temtype.Toxic:
                    {
                        ret.Add(temtype.Wind, 2m);
                        ret.Add(temtype.Nature, .5m);
                        ret.Add(temtype.Toxic, .5m);
                        ret.Add(temtype.Water, .5m);
                        break;
                    }
                case temtype.Water:
                    {
                        ret.Add(temtype.Electric, 2m);
                        ret.Add(temtype.Nature, 2m);
                        ret.Add(temtype.Toxic, 2m);
                        ret.Add(temtype.Earth, .5m);
                        ret.Add(temtype.Fire, .5m);
                        ret.Add(temtype.Water, .5m);
                        break;
                    }
                case temtype.Wind:
                    {
                        ret.Add(temtype.Electric, 2m);
                        ret.Add(temtype.Earth, .5m);
                        ret.Add(temtype.Wind, .5m);
                        break;
                    }

            }
            return ret;
        }
    }
}
