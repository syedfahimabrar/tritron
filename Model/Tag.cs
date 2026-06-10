using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Tag:Entity
    {
        public string Name { get; set; }
        public virtual List<Problem> Problems { get; set; }
    }
}
