using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Model
{
    public class Standing:Entity
    {
        public Contest Contest { get; set; }
        public Participant Participant { get; set; }
        public double score { get; set; }
    }
}
