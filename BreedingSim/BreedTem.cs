using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BreedingSim
{
    public class BreedTem
    {
        public BreedTem(params int[] svs)
        {
            ferts = new Dictionary<int, bool>();
            foreach(int i in svs)
            {
                ferts.Add(i, true);
            }
            fert = 7;
        }

        public bool AreEqual(BreedTem comp)
        {
            return this.ferts.Keys.All(p => comp.ferts.ContainsKey(p));
        }

        public override string ToString()
        {
            return string.Join(",", this.ferts.Keys);
        }

        Dictionary<int,bool> ferts { get; set; }
        
        public int fert { get; set; }

        public static Dictionary<int,int> GetGroupings()
        {
            Dictionary<int, int> ret = new Dictionary<int, int>();
            ret.Add(1, 2);
            ret.Add(2, 1);
            ret.Add(3, 4);
            ret.Add(4, 3);
            ret.Add(5, 6);
            ret.Add(6, 5);
            ret.Add(7, 7);
            return ret;
        }

        public BreedTem copy()
        {
            BreedTem ret = new BreedTem(ferts.Keys.ToArray());
            ret.fert = this.fert;
            return ret;
        }
    }
}
