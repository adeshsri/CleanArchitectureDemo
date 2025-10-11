using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyAppcoreCA.Primitives
{
    public  class Entity
    {
        public readonly List<DominEvent> _dominEvents=new();
        protected void RaiseEvent(DominEvent dominEvent)
        {
            _dominEvents.Add(dominEvent);
        }
    }
}
