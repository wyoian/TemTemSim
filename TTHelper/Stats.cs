using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTHelper
{
    public class Stats
    {
        public int HP { get; set; }
        public int STA { get; set; }
        public int SPD { get; set; }
        public int ATK { get; set; }
        public int DEF { get; set; }
        public int SPATK { get; set; }
        public int SPDEF { get; set; }

        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;
            if (obj.GetType() != typeof(Stats))
                return false;
            Stats comp = (Stats)obj;
            return comp.HP == this.HP &&
                comp.STA == this.STA &&
                comp.SPD == this.SPD &&
                comp.ATK == this.ATK &&
                comp.DEF == this.DEF &&
                comp.SPATK == this.SPATK &&
                comp.SPDEF == this.SPDEF;
        }

        public override int GetHashCode()
        {
            int hash = 7;
            hash = (hash * 3) + HP;
            hash = (hash * 3) + STA;
            hash = (hash * 3) + SPD;
            hash = (hash * 3) + ATK;
            hash = (hash * 3) + DEF;
            hash = (hash * 3) + SPATK;
            hash = (hash * 3) + SPDEF;
            return hash;
        }

        public enum stat_type
        {
            Nothing = -5,
            HP = 0,
            STA = 1,
            SPD = 2,
            ATK = 3,
            DEF = 4,
            SPATK = 5,
            SPDEF = 6,
        }

        public Stats Copy()
        {
            return new Stats()
            {
                ATK = this.ATK,
                DEF = this.DEF,
                HP = this.HP,
                SPATK = this.SPATK,
                SPD = this.SPD,
                SPDEF = this.SPDEF,
                STA = this.STA,
            };
        }
    }
}
