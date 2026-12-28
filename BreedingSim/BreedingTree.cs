using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BreedingSim
{
    public class BreedingTree
    {
        public List<List<BreedingPair>> Generations { get; set; }

        public List<List<BreedingPair>> Copy()
        {
            List<List<BreedingPair>> ret = new List<List<BreedingPair>>();
            foreach(List<BreedingPair> gen in Generations)
            {
                ret.Add(gen.Select(p => p.copy()).ToList());
            }

            return ret;
        }

        public void AddToGen(BreedingPair bp, int gen)
        {
            if (Generations.Count < gen)
                Generations.Add(new List<BreedingPair>());
            Generations.Last().Add(bp);
        }
    }
}
