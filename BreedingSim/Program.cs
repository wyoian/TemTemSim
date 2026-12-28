using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BreedingSim
{
    class BreedingSim
    {
        static void Main(string[] args)
        {
            BreedingSim bs = new BreedingSim();
            bs.run();
        }

        Random r = new Random();

        public void run()
        {
            List<BreedTem> startingtem = GenerateEveryVariationOf2SV();
            //for 7 gens?
            List<BreedingTree> possibletrees = new List<BreedingTree>();
            List<List<BreedingPair>> poss = GenerateEveryPairing(startingtem);
        }

        public List<List<BreedingPair>> GenerateEveryPairing(List<BreedTem> tem)
        {

            //breed 0 with every other tem as different starting parents. 
            List<List<BreedingPair>> ret = new List<List<BreedingPair>>();
            for (int x = 1; x < tem.Count; x++)
            {
                BreedingPair bp = new BreedingPair(tem[0], tem[x], 0);
                List<List<BreedingPair>> pairs = new List<List<BreedingPair>>();
                if (tem.Count <= 2)
                    pairs.Add(new List<BreedingPair>() { bp });
                foreach(List<BreedingPair> children in GenerateEveryPairing(tem.Where(p => !bp.pair.Any(z => z.AreEqual(p))).ToList()))
                {
                    pairs.Add(new List<BreedingPair>());
                    pairs.Last().Add(bp);
                    pairs.Last().AddRange(children);
                }
                
                ret.AddRange(pairs);
            }
            return ret;
        }

        public List<BreedTem> GenerateEveryVariationOf2SV()
        {
            List<BreedTem> ret = new List<BreedTem>();
            ret.Add(new BreedTem(1, 7));
            ret.Add(new BreedTem(2, 7));
            ret.Add(new BreedTem(3, 7));
            ret.Add(new BreedTem(4, 7));
            ret.Add(new BreedTem(5, 7));
            ret.Add(new BreedTem(6, 7));

            return ret;
        }
    }
}
