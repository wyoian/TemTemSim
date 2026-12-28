using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTHelper
{
    public class Technique
    {

        public Technique()
        {
            current_hold = 1;
        }

        public string name { get; set; }
        
        public decimal GetPrioritySpeedMultiplier()
        {
            switch (this.priority)
            {
                case 0:
                    return .01m;
                case 1:
                    return .5m;
                case 2: // normal
                    return 1m;
                case 3: // high
                    return 1.5m;
                case 4:
                    return 1.75m;
                case 5:
                    return 100;
            }
            return 1m;
        }

        public Technique Copy()
        {
            Technique ret = new Technique()
            {
                current_hold = this.current_hold,
                dmg = this.dmg,
                hold = this.hold,
                is_aoe = this.is_aoe,
                movetype = this.movetype,
                move_class = this.move_class,
                name = this.name,
                priority = this.priority,
                stam = this.stam,
                status_effect1 = this.status_effect1,
                target_type = this.target_type
            };
            return ret;
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;
            if (obj.GetType() != typeof(Technique))
                return false;
            Technique comp = (Technique)obj;
            return comp.name == name;
        }

        public bool IsUseable()
        {
            return this.current_hold >= hold + 1;
        }

        public override int GetHashCode()
        {
            return this.name.GetHashCode();
        }

        public override string ToString()
        {
            return NameHoldAndPrio() + " D" + dmg;
        }

        public string NameAndPrio()
        {
            return name + (!string.IsNullOrEmpty(PrioString()) ? " " + PrioString() : "");
        }

        public string NameHoldAndPrio()
        {
            return name + (this.hold != 0 ? " H" + this.hold : "")+(!string.IsNullOrEmpty(PrioString()) ? " " + PrioString() : "");
        }

        public string tostring
        {
            get
            {
                return this.ToString();
            }
        }



        public string PrioString()
        {
            if(this.priority == 2)
                return "";
            switch (this.priority)
            {
                case 0:
                    {
                        return "-";
                    }
                case 1:
                    {
                        return ">";
                    }
                case 2:
                    {
                        return ">>";
                    }
                case 3:
                    {
                        return ">>>";
                    }
                case 4:
                    {
                        return ">>>+";
                    }
                case 5:
                    {
                        return ">>>++";
                    }
            }

            return ">>";
        }

        public TemTem.temtype movetype { get; set; }

        public int hold { get; set; }
        [JsonIgnore]
        public int current_hold { get; set; }
        public int dmg { get; set; }

        public int stam { get; set; }

        public MoveClass move_class { get; set; }

        public int priority { get; set; }

        public bool is_aoe { get; set; }

        public StatusEffect status_effect1 { get; set; } = StatusEffect.none;
        public int status_1_turns { get; set; } = 2;
        public StatusEffect status_effect2 { get; set; } = StatusEffect.none;
        public int status_2_turns { get; set; } = 2;

        public TargetType target_type { get; set; }

        public bool isTargetAoe()
        {
            return target_type == TargetType.All || target_type == TargetType.AllOtherTemtem || target_type == TargetType.OtherTeamorAlly
                || target_type == TargetType.SingleTeam;
        }

        public enum StatusEffect
        {
            none = 0,
            just_cold = -1,
            frozen  = 1,
            asleep = 2,
            trapped = 3,
            doom = 4,
            seized = 5,
            poisoned = 6,
            burnt = 7,
            exausted = 8,
            vigorized = 11,
            immune = 12,
            regenerated = 13,
            neutralized = 14,
            evading = 15,
            alerted = 16,
            invigorated = 18,
        }

        public double GetMyStatusCatchRateMultiplier()
        {
            return GetStatusEffectMultiplier(this.status_effect1) * GetStatusEffectMultiplier(this.status_effect2);
        }

        public static double GetStatusEffectMultiplier(StatusEffect effect)
        {
            switch (effect)
            {
                case StatusEffect.asleep:
                    return 1.5;
                case StatusEffect.frozen:
                    return 1.5;
                case StatusEffect.burnt:
                    return 1.25;
                case StatusEffect.poisoned:
                    return 1.25;
                case StatusEffect.trapped:
                    return 1.2;
                case StatusEffect.just_cold:
                    return 1.2;
                case StatusEffect.exausted:
                    return 1.1;
                case StatusEffect.seized:
                    return 1.1;
                case StatusEffect.alerted:
                    return .8;
                case StatusEffect.invigorated:
                    return .8;
                case StatusEffect.evading:
                    return .5;
            }

            return 1;
        }

        public enum MoveClass
        {
            Physical = 1,
            Special = 2,
            Status = 3,
            Unknown = 100,
        }

        public enum TargetType
        {
            SingleOtherTarget = 1,
            OtherTeamorAlly = 2,
            AllOtherTemtem = 3,
            SingleTeam = 4,
            SingleTarget=5,
            Self=6,
            All=7,
        }

    }
}
