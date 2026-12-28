using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTHelper
{
    public class FixedSizedQueue<T>
    {
        public Queue<T> q = new Queue<T>();

        public int Limit { get; set; }
        public void Enqueue(T obj)
        {
            q.Enqueue(obj);

            while (q.Count > Limit)
                q.Dequeue();

        }
    }
}
