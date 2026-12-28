using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BreedingSim
{
    public class BreedingPair
    {
        public BreedingPair()
        {

        }
        public BreedingPair(BreedTem b1, BreedTem b2, int cost)
        {
            this.pair = new List<BreedTem>();
            this.pair.Add(b1.copy());
            this.pair.Add(b2.copy());
            this.cost = cost;
        }

        public override string ToString()
        {
            return string.Join(" - ", this.pair.Select(p => p.ToString()));
        }

        public List<BreedTem> pair { get; set; }
        public int cost { get; set; }

        public BreedingPair copy()
        {
            BreedingPair bp = new BreedingPair();
            bp.pair = this.pair.Select(p => p.copy()).ToList();
            return bp;
        }
    }
}
